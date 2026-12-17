// Program.cs

using UIKit;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Provides the application's iOS entry point.
/// </summary>
public class Program
{
	// This is the main entry point of the application.
	static void Main(string[] args)
	{
		// if you want to use a different Application Delegate class from "AppDelegate"
		// you can specify it here.
		UIApplication.Main(args, null, typeof(AppDelegate));
	}
}
