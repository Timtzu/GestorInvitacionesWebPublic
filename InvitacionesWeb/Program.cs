using Blazored.Toast;
using InvitacionesWeb.Client.Controller;
using InvitacionesWeb.Client.Model;
using InvitacionesWeb.Client.Model.Modal;
using InvitacionesWeb.Components;
using InvitacionesWeb.DbService;
using InvitacionesWeb.GoogleService;
using InvitacionesWeb.JwtServicio;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace InvitacionesWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents()
                .AddInteractiveWebAssemblyComponents();

            var mongoSettings = builder.Configuration.GetSection("MongoDbSettings");
            builder.Services.Configure<MongoDbSettings>(mongoSettings);
           
            builder.Services.AddSingleton<IMongoRepository<Usuario>, UsuarioRepository>();
            builder.Services.AddSingleton<IMongoRepository<InvitacionWeb>, InvitacionesRepository>();
            builder.Services.AddSingleton<IMongoRepository<Empleado>, EmpleadoRepository>();
            builder.Services.AddSingleton<IMongoRepository<Cliente>, ClienteRepository>();
            builder.Services.AddSingleton<IMongoRepository<AuditLog>, AuditRepository>();
            builder.Services.AddSingleton<IJwtService, JwtService>();

            builder.Services.AddSingleton<UsuarioRepository>();
            builder.Services.AddSingleton<EmpleadoRepository>();
            builder.Services.AddSingleton<InvitacionesRepository>();
            builder.Services.AddSingleton<ClienteRepository>();
            builder.Services.AddSingleton<AuditRepository>();
            builder.Services.AddSingleton<IGoogleDriveService, GoogleDriveService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                };
                
                // Read token from cookie instead of Authorization header
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Cookies["auth_token"];
                        if (!string.IsNullOrEmpty(token))
                        {
                            context.Token = token;
                        }
                        return Task.CompletedTask;
                    }
                };
            });
            builder.Services.AddAuthorization(options =>
            {
                // Define policy for Admin role
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireClaim(ClaimTypes.Role, "admin"));

                // Define policy for User role
                options.AddPolicy("AllUsers", policy =>
                    policy.RequireClaim(ClaimTypes.Role, "regular", "admin"));
            });
            // Register HttpClient for server-side prerendering
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<InvitacionesWeb.Client.Controller.CustomAuthStateProvider>();
            builder.Services.AddScoped<Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider>(sp => sp.GetRequiredService<InvitacionesWeb.Client.Controller.CustomAuthStateProvider>());
            // Register other services as singletons, matching client-side
            builder.Services.AddScoped<DataService>();
            builder.Services.AddSingleton<ProcesamientoService>();
            builder.Services.AddSingleton<ErrorService>();
            builder.Services.AddSingleton<DetallesService>();
            builder.Services.AddSingleton<FormService>();
            builder.Services.AddScoped<AuditLogClientService>();
            builder.Services.AddBlazoredToast();

            builder.Services.AddControllers(options =>
            {
                var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
                options.Filters.Add(new AuthorizeFilter(policy));
            });
            builder.Services.AddControllers();

            builder.Services.AddHttpClient();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }
            app.UseStaticFiles();
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddInteractiveWebAssemblyRenderMode()
                .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

            app.Run();
        }


    }
}
