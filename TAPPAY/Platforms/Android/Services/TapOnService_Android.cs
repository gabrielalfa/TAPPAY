// Platforms/Android/Services/TapOnService_Android.cs
using Android.App;
using Android.Content;
using Android.Provider;
using Android.Runtime;                 // [Preserve]
using Microsoft.Maui.ApplicationModel; // Platform, AppInfo
using Microsoft.Maui.Controls;         // [assembly: Dependency]
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TAPPAY;
// >>>> troque pelo SEU namespace compartilhado <<<<
using TAPPAY.Shared.Payments;   // onde está o record TapOnSuccess e a interface ITapOnService

[assembly: Dependency(typeof(TAPPAY.Platforms.Android.Services.TapOnService_Android))]

namespace TAPPAY.Platforms.Android.Services
{
	[Preserve(AllMembers = true)]
	public class TapOnService_Android : Java.Lang.Object, ITapOnService
	{
		private const int RequestCodeTapOn = 0xBEEF;

		private const string TapOnAction = "br.com.uol.ps.tapon.OPEN_APP";
		// Se o PagBank fornecer um pacote específico de QA, troque aqui.
		private const string TapOnPackage = "br.com.uol.ps.tapon";

		private const string ExtraPaymentData = "TAP_ON_PAYMENT_DATA";
		private const string ExtraSuccessJson = "resultTapOnSuccessJson";

		private TaskCompletionSource<TapOnSuccess?>? _tcs;

		public Task<TapOnSuccess?> PayAsync(double amount, CancellationToken ct = default)
		{
			var activity = Platform.CurrentActivity ?? throw new InvalidOperationException("No Activity");

			_tcs = new TaskCompletionSource<TapOnSuccess?>();

			var payload = new
			{
				appKey = TapOnConfig.AppKey,                   // <<<< defina sua chave aqui
				appName = AppInfo.Current.Name,
				appVersion = AppInfo.Current.VersionString,
				androidId = Settings.Secure.GetString(activity.ContentResolver, Settings.Secure.AndroidId),
				saleAmount = amount,
				themeSettings = (object?)null                      // opcional
			};

			var json = JsonSerializer.Serialize(payload);

			var intent = new Intent(TapOnAction)
				.AddCategory(Intent.CategoryDefault)
				.SetPackage(TapOnPackage)                          // segurança: força o pacote
				.PutExtra(ExtraPaymentData, json);

			// Usa o helper da MainActivity para capturar o retorno da intent
			MainActivity.Current?.SetActivityResultHandler(RequestCodeTapOn, (resultCode, data) =>
			{
				try
				{
					if (resultCode == Result.Ok && data?.HasExtra(ExtraSuccessJson) == true)
					{
						var resultJson = data.GetStringExtra(ExtraSuccessJson);
						var result = string.IsNullOrWhiteSpace(resultJson)
							? null
							: JsonSerializer.Deserialize<TapOnSuccess>(resultJson!);

						_tcs?.TrySetResult(result);
					}
					else
					{
						_tcs?.TrySetResult(null); // cancelado/erro
					}
				}
				catch (System.Exception ex)
				{
					_tcs?.TrySetException(ex);
				}
			});

			activity.StartActivityForResult(intent, RequestCodeTapOn);

			if (ct.CanBeCanceled)
				ct.Register(() => _tcs?.TrySetCanceled(ct));

			return _tcs.Task;
		}
	}

	/// <summary>
	/// Centralize a AppKey aqui (ou leia de configuração segura).
	/// </summary>
	public static class TapOnConfig
	{
		public const string AppKey = "2e3207fd-70bb-4a58-9311-5e8fd9de6827714078434735a29fe4df59d1bacb20c9255c-b633-4099-bd3a-d09166bb630c";
	}
}



//// Platforms/Android/Services/TapOnService_Android.cs
//using Android.App;
//using Android.Content;
//using Android.Provider;
//using Java.Lang;
//using System.Text.Json;
//using TAPPAY;
//using TAPPAY.Shared.Payments;

//[assembly: Dependency(typeof(TapOnService_Android))]
//public class TapOnService_Android : Java.Lang.Object, ITapOnService
//{
//	const int RequestCodeTapOn = 1234;
//	const string TapOnAction = "br.com.uol.ps.tapon.OPEN_APP";
//	const string TapOnPackage = "br.com.uol.ps.tapon"; // use o pacote QA em tests se preciso
//	const string ExtraPaymentData = "TAP_ON_PAYMENT_DATA";
//	const string ExtraSuccessJson = "resultTapOnSuccessJson";

//	TaskCompletionSource<TapOnSuccess?>? _tcs;

//	public Task<TapOnSuccess?> PayAsync(double amount, CancellationToken ct = default)
//	{
//		var activity = Platform.CurrentActivity ?? throw new InvalidOperationException("No Activity");
//		_tcs = new TaskCompletionSource<TapOnSuccess?>();

//		// Monta o payload exigido pelo Tap On
//		var paymentData = new
//		{
//			appKey = "2e3207fd-70bb-4a58-9311-5e8fd9de6827714078434735a29fe4df59d1bacb20c9255c-b633-4099-bd3a-d09166bb630c",
//			appName = "TORNFY",
//			appVersion = "1.0.0",
//			androidId = Settings.Secure.GetString(activity.ContentResolver, Settings.Secure.AndroidId),
//			saleAmount = amount,
//			themeSettings = (object?)null // opcional
//		};
//		var json = JsonSerializer.Serialize(paymentData);

//		var intent = new Intent(TapOnAction)
//			.AddCategory(Intent.CategoryDefault)
//			.SetPackage(TapOnPackage) // obrigatório por segurança
//			.PutExtra(ExtraPaymentData, json);

//		// Encaminha para a MainActivity tratar o resultado
//		MainActivity.Current?.SetActivityResultHandler(RequestCodeTapOn, (resultCode, data) =>
//		{
//			if (resultCode == Result.Ok && data?.HasExtra(ExtraSuccessJson) == true)
//			{
//				var resultJson = data.GetStringExtra(ExtraSuccessJson);
//				var result = JsonSerializer.Deserialize<TapOnSuccess>(resultJson!);
//				_tcs?.TrySetResult(result);
//			}
//			else
//			{
//				_tcs?.TrySetResult(null);
//			}
//		});

//		activity.StartActivityForResult(intent, RequestCodeTapOn);
//		ct.Register(() => _tcs?.TrySetCanceled(ct));
//		return _tcs.Task;
//	}
//}
