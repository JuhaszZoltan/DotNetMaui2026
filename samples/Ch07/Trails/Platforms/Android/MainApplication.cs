using Android.App;
using Android.Runtime;

namespace Trails;

// A titkosítatlan HTTP csak a fejlesztői (Debug) változatban engedélyezett: a saját gépen futó TrailsApi miatt kell.
#if DEBUG
[Application(UsesCleartextTraffic = true)]
#else
[Application]
#endif
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
