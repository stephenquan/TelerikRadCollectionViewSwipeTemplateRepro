// MainApplication.cs

using Android.App;
using Android.Runtime;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Provides the entry point for the Android application.
/// </summary>
[Application]
public class MainApplication : MauiApplication
{
	/// <summary>
	/// Initializes a new instance of the <see cref="MainApplication"/> class.
	/// </summary>
	/// <param name="handle">A pointer to the unmanaged object.</param>
	/// <param name="ownership">The ownership transfer for the JNI handle.</param>
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
