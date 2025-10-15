using BlazorApp1;
using BlazorApp1.Components;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<ISessionManager,SessionManager>();
builder.Services.AddTransient<ISqlKataCrud,SqlKataCrudService>();
builder.Services.AddScoped<Idataservice, dataservice>();
builder.Services.AddTransient<ISample, Sample>();

builder.Services.AddScoped<ProtectedSessionStorage>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
