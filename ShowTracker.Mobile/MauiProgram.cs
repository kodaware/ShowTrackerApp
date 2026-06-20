using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ShowTracker.Application.BackgroundServices;
using ShowTracker.Application.Interfaces;
using ShowTracker.Infrastructure.Data;
using ShowTracker.Infrastructure.Repositories;
using System.Reflection;

namespace ShowTracker.Mobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "showtracker.db");

		builder.Services.AddDbContextFactory<AppDbContext>(options =>
			options.UseSqlite($"Data Source={dbPath}"));

		// Load appsettings.json file embedded as a resource
		try
		{
			var assembly = Assembly.GetExecutingAssembly();
			using var stream = assembly.GetManifestResourceStream("ShowTracker.Mobile.wwwroot.appsettings.json");

			if (stream != null)
			{
				var config = new ConfigurationBuilder()
					.AddJsonStream(stream)
					.Build();

				builder.Configuration.AddConfiguration(config);
			}
			else
			{
				System.Diagnostics.Debug.WriteLine("WARNING: appsettings.json not found as embedded resource");
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"ERROR loading configuration: {ex.Message}");
		}

		builder.Services.AddScoped<IShowTrackerRepository, ShowTrackerRepository>();
		builder.Services.AddScoped<IShowTrackerAzureRepository, ShowTrackerAzureRepository>();
		builder.Services.AddScoped<NewSeasonStartupService>();

		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		var app = builder.Build();

		// Run startup service asynchronously without blocking app initialization
		Task.Run(async () =>
		{
			try
			{
				using var scope = app.Services.CreateScope();
				var startupService = scope.ServiceProvider.GetRequiredService<NewSeasonStartupService>();
				await startupService.CheckForNewSeasonAsync();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"ERROR during startup service: {ex.Message}");
				System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
			}
		});

		return app;
	}
}
