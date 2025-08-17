using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TaskTracker.Client;
using TaskTracker.Client.Services;
using Blazored.LocalStorage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<AuthService>();


// Подключаем LocalStorage
builder.Services.AddBlazoredLocalStorage();

// HttpClient без токена (для /register, /login)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7095/") // URL API
});

// HttpClient с токеном (для защищённых запросов)
builder.Services.AddScoped<AuthHttpClient>();

await builder.Build().RunAsync();
