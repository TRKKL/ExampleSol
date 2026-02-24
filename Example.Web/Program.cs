using System;
using Example.Web.Components;
using Example.Shared.Models;
using Example.Shared.Services;
using Example.Client;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();


builder.Services.AddScoped<IServiceBase<UserPaymentSummary>, ClientBase<UserPaymentSummary>>();

builder.Services.AddScoped<IServiceBase<UserPaymentSummary>, ClientBase<UserPaymentSummary>>();
builder.Services.AddScoped<IServiceBase<CreateOrder>, ClientBase<CreateOrder>>();

var apiBase = builder.Configuration["Api:BaseAddress"] ?? "https://localhost:7188";


builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBase) });


builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
