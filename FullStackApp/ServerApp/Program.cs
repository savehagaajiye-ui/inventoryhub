using Microsoft.Extensions.Caching.Memory;
using ServerApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Activity 4: In-memory cache reduces repeated catalog assembly on the server.
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ProductDataService>();
builder.Services.AddCors();

var app = builder.Build();

// Activity 2: CORS configuration suggested by Copilot so the Blazor WASM client
// can call the Minimal API from a different origin during development.
app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

// Activity 3: Returns structured JSON with nested category objects.
// Activity 4: ProductDataService applies server-side caching before responding.
app.MapGet("/api/productlist", (ProductDataService productService, IMemoryCache cache) =>
{
    return productService.GetProducts(cache);
});

app.Run();
