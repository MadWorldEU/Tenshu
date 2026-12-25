using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MadWorldEU.Tenshu;
using MadWorldEU.Tenshu.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var apiUrl = builder.Configuration["URLs:Api"] ?? throw new ArgumentException($"Missing configuration URLs:Api");

builder.Services.AddHttpClient(HttpClientTypes.AnonymousApi, client =>
{
    client.BaseAddress = new Uri(apiUrl);
});

builder.Services.AddHttpClient(HttpClientTypes.AuthenticatedApi, client =>
{
    client.BaseAddress = new Uri(apiUrl);
});

builder.Services.AddSingleton<IMailService, MailService>();

await builder.Build().RunAsync();