using System.Text;
using System.Text.Json;
using Sellers.Application.Contracts;
using RabbitMQ.Client;


namespace Sellers.Api.Messaging;

public sealed class RabbitMqPublisher : IDisposable
{
    private readonly IConfiguration _cfg;
    private IConnection? _conn;
    private IModel? _ch;
    private string? _queue;

    public RabbitMqPublisher(IConfiguration cfg)
    {
        _cfg = cfg;
    }

    private void EnsureConnection()
    {
        if (_conn != null) return;

        var s = _cfg.GetSection("RabbitMq");

        _queue = s["Queue"]!;

        var factory = new ConnectionFactory
        {
            HostName = s["Host"],
            Port = int.Parse(s["Port"] ?? "5672"),
            UserName = s["User"],
            Password = s["Pass"]
        };

        _conn = factory.CreateConnection();
        _ch = _conn.CreateModel();

        _ch.QueueDeclare(
            queue: _queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);
    }

    public void Publish(BulkSellerMessage msg)
    {
        EnsureConnection();

        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(msg));

        var props = _ch!.CreateBasicProperties();
        props.Persistent = true;

        _ch.BasicPublish(
            exchange: "",
            routingKey: _queue!,
            basicProperties: props,
            body: body);
    }

    public void Dispose()
    {
        _ch?.Dispose();
        _conn?.Dispose();
    }
}

