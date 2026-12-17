// App.xaml.cs

using Microsoft.Extensions.DependencyInjection;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Represents the application and creates its main window.
/// </summary>
public partial class App : Application
{
	/// <summary>
	/// Initializes a new instance of the App class.
	/// </summary>
	public App()
	{
		InitializeComponent();
	}

	/// <summary>
	/// Creates the application's main window.
	/// </summary>
	/// <param name="activationState">The state associated with application activation.</param>
	/// <returns>A window containing the application's shell.</returns>
	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}
