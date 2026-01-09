using Microsoft.EntityFrameworkCore;
using Sellers.Api.Messaging;
using Sellers.Application.Services.Sellers;
using Sellers.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Controllers (necesario para usar SellersController)
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ CORS para Blazor (http://localhost:7150 y https://localhost:7150)
builder.Services.AddCors(options =>
{
    options.AddPolicy("Blazor", policy =>
        policy.WithOrigins("http://localhost:7150", "https://localhost:7150")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI de tu caso de uso
builder.Services.AddScoped<ISellerService, SellerService>();
builder.Services.AddScoped<RabbitMqPublisher>();


var app = builder.Build();


app.UseHttpsRedirection();

// ✅ IMPORTANTE: CORS antes de MapControllers
app.UseCors("Blazor");

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sellers.Api v1");
});



// Mapear controllers
app.MapControllers();

app.Run();