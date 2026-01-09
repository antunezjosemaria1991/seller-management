using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Sellers.Worker.Persistence;
using System.Text;
using System.Text.Json;

namespace Sellers.Worker.Messaging;

public sealed class BulkSellerConsumer : BackgroundService
{
    private readonly ILogger<BulkSellerConsumer> _logger;
    private readonly RabbitMqOptions _opt;
    private readonly IServiceScopeFactory _scopeFactory;

    private IConnection? _connection;
    private RabbitMQ.Client.IModel? _channel;

    public BulkSellerConsumer(
        ILogger<BulkSellerConsumer> logger,
        IOptions<RabbitMqOptions> opt,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _opt = opt.Value;
        _scopeFactory = scopeFactory;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _opt.Host,
            Port = _opt.Port,
            UserName = _opt.User,
            Password = _opt.Pass,
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(5)
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.QueueDeclare(
            queue: _opt.Queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        _channel.BasicQos(prefetchSize: 0, prefetchCount: 10, global: false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += OnMessageAsync;

        _channel.BasicConsume(queue: _opt.Queue, autoAck: false, consumer: consumer);

        _logger.LogInformation("BulkSellerConsumer started. Listening queue={Queue}", _opt.Queue);

        return Task.CompletedTask;
    }

    private async Task OnMessageAsync(object sender, BasicDeliverEventArgs ea)
    {
        if (_channel is null) return;

        try
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var msg = JsonSerializer.Deserialize<BulkSellerMessage>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (msg is null)
            {
                _logger.LogWarning("Invalid message (null). Acking to discard.");
                _channel.BasicAck(ea.DeliveryTag, multiple: false);
                return;
            }

            var name = (msg.Name ?? "").Trim();
            var email = (msg.Email ?? "").Trim();

            // validación mínima
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                _logger.LogWarning("Row {Row} Job {Job}: Invalid data. Name='{Name}' Email='{Email}'. Discard.",
                    msg.RowNumber, msg.JobId, name, email);

                _channel.BasicAck(ea.DeliveryTag, multiple: false);
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<ISellerWriter>();

            var created = await repo.CreateIfNotExistsAsync(name, email);

            _logger.LogInformation(
                "Row {Row} Job {Job}: {Result} Email={Email}",
                msg.RowNumber, msg.JobId,
                created ? "CREATED" : "SKIPPED (already exists)",
                email);

            _channel.BasicAck(ea.DeliveryTag, multiple: false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message. Nack requeue=true");
            _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
        }
    }

    public override void Dispose()
    {
        try { _channel?.Close(); } catch { }
        try { _connection?.Close(); } catch { }
        base.Dispose();
    }
}
