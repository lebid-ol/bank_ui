using MainUI;
using MainUI.Clients;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<IBankAPIClient, BankAPIClient>();
builder.Services.AddHttpClient<IBankAPIClient, BankAPIClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7112");
});


builder.Services.AddMudServices();


await builder.Build().RunAsync();
