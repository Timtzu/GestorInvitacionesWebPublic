using Blazored.Toast;
using InvitacionesWeb.Client.Controller;
using InvitacionesWeb.Client.Model.Modal;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Security.Claims;

namespace InvitacionesWeb.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
        
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
            builder.Services.AddScoped<CustomAuthStateProvider>();
            builder.Services.AddAuthorizationCore(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireClaim(ClaimTypes.Role, "admin"));
                options.AddPolicy("UserOnly", policy => policy.RequireClaim(ClaimTypes.Role, "regular"));
                options.AddPolicy("AllUsers", policy => policy.RequireClaim(ClaimTypes.Role, "admin", "regular"));
            });
            // Add HttpClient with base address
            builder.Services.AddScoped<AuditLogClientService>();
            builder.Services.AddScoped<DataService>();
            builder.Services.AddAuthorizationCore();
            builder.Services.AddSingleton<ProcesamientoService>();
            builder.Services.AddSingleton<ErrorService>();
            builder.Services.AddSingleton<DetallesService>();
            builder.Services.AddSingleton<FormService>();
            builder.Services.AddBlazoredToast();

            await builder.Build().RunAsync();
        }
    }
}
