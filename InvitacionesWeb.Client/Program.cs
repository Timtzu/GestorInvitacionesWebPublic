using InvitacionesWeb.Client.Controller;
using InvitacionesWeb.Client.Model;
using InvitacionesWeb.Client.Model.Modal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Blazor;
using System.Security.Claims;

namespace InvitacionesWeb.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            // Register Syncfusion localization service
            //builder.Services.AddSingleton<ISyncfusionStringLocalizer, CustomSyncfusionLocalizer>();
            //builder.Services.AddSyncfusionBlazor();
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
            builder.Services.AddScoped<CustomAuthStateProvider>();
            builder.Services.AddAuthorizationCore(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireClaim(ClaimTypes.Role, "admin"));
                options.AddPolicy("UserOnly", policy => policy.RequireClaim(ClaimTypes.Role, "regular"));
                options.AddPolicy("AllUsers", policy => policy.RequireClaim(ClaimTypes.Role, "admin", "regular"));
            });
            builder.Services.AddScoped<DataService>();
            builder.Services.AddAuthorizationCore();
            //builder.Services.AddSingleton<JsonService>();
            builder.Services.AddSingleton<ProcesamientoService>();
            builder.Services.AddSingleton<ErrorService>();
            builder.Services.AddSingleton<DetallesService>();
            builder.Services.AddSingleton<FormService>();

            // Register the singleton with a factory
            /*builder.Services.AddSingleton<DataService>(serviceProvider =>
            {
                var httpDependency = serviceProvider.GetRequiredService<HttpClient>();
                var NavDependency = serviceProvider.GetRequiredService<NavigationManager>();
                var service = new DataService(httpDependency, NavDependency);
                service.reLoadAll();
                return service;
            });*/

            await builder.Build().RunAsync();
        }
    }
}
