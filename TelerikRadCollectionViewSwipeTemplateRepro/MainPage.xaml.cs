using Microsoft.Extensions.Logging;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Represents the main page of the application.
/// </summary>
public partial class MainPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="MainPage"/> class.
	/// </summary>
	public MainPage()
	{
		InitializeComponent();
	}

	void OnOpenRepro(object? sender, EventArgs e)
	{
		_ = Shell.Current.GoToAsync(nameof(SecondPage), new Dictionary<string, object>
		{
			[SecondPage.UseWorkaroundParameter] = false,
		}).ContinueWith(LogNavigationFailure, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
	}

	void OnOpenWithWorkaround(object? sender, EventArgs e)
	{
		_ = Shell.Current.GoToAsync(nameof(SecondPage), new Dictionary<string, object>
		{
			[SecondPage.UseWorkaroundParameter] = true,
		}).ContinueWith(LogNavigationFailure, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
	}

	static void LogNavigationFailure(Task task) =>
		IPlatformApplication.Current?.Services.GetService<ILogger<MainPage>>()?
			.LogError(task.Exception, "Could not open the swipe template repro.");
}
