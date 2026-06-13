using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;
using ClientApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Activity 1: HttpClient configured to call the Minimal API back-end (not the Blazor host).
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5117";
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// Activity 4: Scoped service caches product data and prevents duplicate API calls.
builder.Services.AddScoped<ProductService>();

await builder.Build().RunAsync();
