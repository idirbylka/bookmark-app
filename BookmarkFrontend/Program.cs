using System.Net.Http;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Configuration;
using BookmarkFrontend;
using BookmarkFrontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 1) Load appsettings.json over HTTP (served by nginx)
var configClient = new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
};

using var configStream = await configClient.GetStreamAsync("appsettings.json");
builder.Configuration.AddJsonStream(configStream);

// 2) Read ApiBaseUrl from config (this is what nginx generated)
var apiBase = builder.Configuration["ApiBaseUrl"]
    ?? throw new Exception("ApiBaseUrl is missing in configuration.");

// 3) Your API HttpClient
builder.Services.AddHttpClient("BookmarkApi", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
});


builder.Services.AddScoped<BookmarkService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var client = factory.CreateClient("BookmarkApi");
    return new BookmarkService(client);
});

await builder.Build().RunAsync();
