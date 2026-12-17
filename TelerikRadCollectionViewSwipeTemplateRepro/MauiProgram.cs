// MauiProgram.cs

using Microsoft.Extensions.Logging;
using Telerik.Maui.Controls;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Provides application startup configuration and creates the MAUI application.
/// </summary>
public static class MauiProgram
{
	/// <summary>
	/// Creates and configures the MAUI application.
	/// </summary>
	/// <returns>The configured MAUI application.</returns>
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseTelerikControls()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		Routing.RegisterRoute(nameof(SecondPage), typeof(SecondPage));

		return builder.Build();
	}
}
