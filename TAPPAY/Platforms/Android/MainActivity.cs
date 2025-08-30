using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace TAPPAY
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, 
        LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize 
        | ConfigChanges.Orientation 
        | ConfigChanges.UiMode 
        | ConfigChanges.ScreenLayout 
        | ConfigChanges.SmallestScreenSize 
        | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
		public static MainActivity? Current { get; private set; }

		private readonly Dictionary<int, Action<Result, Intent?>> _resultHandlers = new();

		protected override void OnCreate(Bundle? savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			Current = this;
		}

		public void SetActivityResultHandler(int requestCode, Action<Result, Intent?> handler)
			=> _resultHandlers[requestCode] = handler;

		protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
		{
			base.OnActivityResult(requestCode, resultCode, data);
			if (_resultHandlers.TryGetValue(requestCode, out var handler))
			{
				handler(resultCode, data);
				_resultHandlers.Remove(requestCode);
			}
		}
	}
}
