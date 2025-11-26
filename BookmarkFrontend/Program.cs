using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BookmarkFrontend;
using BookmarkFrontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Load config (appsettings.json)
var apiBase = builder.Configuration["ApiBaseUrl"]
    ?? throw new Exception("ApiBaseUrl is missing in configuration.");

/// <summary>
/// Registers the HttpClient used for calling the backend API.
/// </summary>
builder.Services.AddHttpClient("BookmarkApi", client =>
{
    client.BaseAddress = new Uri(apiBase);
});

/// <summary>
/// Injects the BookmarkService using the named HttpClient.
/// </summary>
builder.Services.AddScoped<BookmarkService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var client = factory.CreateClient("BookmarkApi");
    return new BookmarkService(client);
});

await builder.Build().RunAsync();
