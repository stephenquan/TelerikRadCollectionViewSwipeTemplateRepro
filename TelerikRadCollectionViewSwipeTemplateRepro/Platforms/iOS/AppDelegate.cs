// AppDelegate.cs

using Foundation;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Represents the application delegate for the iOS app.
/// </summary>
[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	/// <summary>
	/// Creates the configured MAUI application.
	/// </summary>
	/// <returns>The configured <see cref="MauiApp"/>.</returns>
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
