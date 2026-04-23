using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using OmdbBlazor;
using OmdbBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7074/"),
    Timeout = TimeSpan.FromSeconds(10)
});

builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<SearchStateService>();

await builder.Build().RunAsync();