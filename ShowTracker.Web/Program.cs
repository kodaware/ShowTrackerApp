using ShowTracker.Application.Interfaces;
using ShowTracker.Infrastructure.Repositories;
using ShowTracker.Application.BackgroundServices;
using ShowTracker.Web.Components;

namespace ShowTracker.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddScoped<IShowTrackerAzureRepository, ShowTrackerAzureRepository>();
        builder.Services.AddScoped<NewSeasonStartupService>();
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        using (var scope = app.Services.CreateScope())
        {
            var startupService = scope.ServiceProvider.GetRequiredService<NewSeasonStartupService>();
            await startupService.CheckForNewSeasonAsync();
        }

        app.Run();
    }
}
