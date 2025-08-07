using InventoryUI.Components;
using Infrastructure.DependencyInjection;
using Application.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using InventoryUI.Components.Layout.Identity;
using Microsoft.AspNetCore.Components.Authorization;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthStateProvider>();


builder.Services.AddInfrastructureService(builder.Configuration);
builder.Services.AddApplicationService();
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


//I was running into the same issue and fixed it by adding app.UseAntiforgery() between calls to app.UseAuthorization() and app.MapRazorComponents() in program.cs. Not having the call to UseAntiforgery() at all, or having it placed before the UseAuth... calls was causing the issue.

//I cloned the example project given in the original issue description and was able to resolve the problem using this

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapSignOutEndPoint();


app.Run();
