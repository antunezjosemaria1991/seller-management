using Microsoft.EntityFrameworkCore;
using Sellers.Infrastructure.Persistence;
using Sellers.Worker.Messaging;
using Sellers.Worker.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMq"));

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

builder.Services.AddScoped<ISellerWriter, SellerWriter>();
builder.Services.AddHostedService<BulkSellerConsumer>();

var host = builder.Build();
host.Run();