using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Maps;
using LocationHeatMap.Services;
using LocationHeatMap.Views;

namespace LocationHeatMap;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiMaps()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Singletons share one DB connection and one GPS tracker for the app lifetime
		builder.Services.AddSingleton<LocationDatabase>();
		builder.Services.AddSingleton<LocationTrackingService>();
		builder.Services.AddTransient<MapPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
