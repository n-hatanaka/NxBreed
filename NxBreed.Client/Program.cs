using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using NxBreed.Client;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
// ② 具体型としても登録（これが必要）
builder.Services.AddScoped<CustomAuthStateProvider>();

//builder.Services.AddScoped(sp => new HttpClient
//{
//    BaseAddress = new Uri("http://localhost:7205/") // API の URL
//});

builder.Services.AddSingleton<SessionEvents>();

// jwt自動付与ハンドラーをDIコンテナに登録
builder.Services.AddTransient<JwtAuthorizationMessageHandler>();
builder.Services.AddTransient<NetworkErrorHandler>();   // これが無いと、NetworkErrorHandler が DI コンテナに登録されない

// ハンドラー付きの HttpClient を設定(これが無いと、HttpClient にハンドラーが付与されない)
builder.Services.AddHttpClient("SecureClient", client =>
{
    Uri baseAddress;

    if (builder.HostEnvironment.IsDevelopment())
    {
        baseAddress = new Uri("https://localhost:7205/");
    }
    else
    {
        baseAddress = new Uri(builder.HostEnvironment.BaseAddress);
    }

    client.BaseAddress = baseAddress;
})
.AddHttpMessageHandler<NetworkErrorHandler>()            // 外側(先に登録)
.AddHttpMessageHandler<JwtAuthorizationMessageHandler>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>()
        .CreateClient("SecureClient"));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddMudServices();

// ★ インメモリDB管理サービスをシングルトンとして登録
builder.Services.AddSingleton<InMemoryDatabaseState>();

await builder.Build().RunAsync();