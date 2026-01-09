using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Sellers.Blazor;
using Sellers.Blazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");

// HttpClient apuntando a la API (Swagger: https://localhost:7233)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7233/")
});

builder.Services.AddScoped<SellersApiClient>();

await builder.Build().RunAsync();