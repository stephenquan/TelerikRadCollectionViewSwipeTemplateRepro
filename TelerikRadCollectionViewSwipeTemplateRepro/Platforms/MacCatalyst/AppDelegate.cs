// AppDelegate.cs

using Foundation;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Provides the application delegate for the Mac Catalyst app.
/// </summary>
[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	/// <summary>
	/// Creates the configured MAUI application.
	/// </summary>
	/// <returns>The configured MAUI application.</returns>
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
