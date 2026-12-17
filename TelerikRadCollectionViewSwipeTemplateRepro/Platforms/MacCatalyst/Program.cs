// Program.cs

using UIKit;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Provides the application entry point for Mac Catalyst.
/// </summary>
public class Program
{
	/// <summary>
	/// The main entry point of the application.
	/// </summary>
	/// <param name="args">The command-line arguments.</param>
	static void Main(string[] args)
	{
		// if you want to use a different Application Delegate class from "AppDelegate"
		// you can specify it here.
		UIApplication.Main(args, null, typeof(AppDelegate));
	}
}
