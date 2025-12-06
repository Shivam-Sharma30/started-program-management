using Microsoft.EntityFrameworkCore;
using StarTED.Components;
using StarTEDSystem;

namespace StarTED
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string connectionString = builder.Configuration.GetConnectionString("StarTEDDb");

            builder.Services.AddRazorComponents()
                            .AddInteractiveServerComponents();
            builder.Services.AddBlazorBootstrap();

            builder.Services.StarTEDExtensionServices(db => db.UseSqlServer(connectionString));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error", createScopeForErrors: true);
            }

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
               .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
