using System.Globalization;
using TAPPAY.Shared.Payments;
using static System.Net.Mime.MediaTypeNames;

namespace TAPPAY
{
	public partial class MainPage : ContentPage
	{
		public MainPage()
		{
			InitializeComponent();
		}

		// Botões de atalho de valor
		private void OnQuickAmountClicked(object? sender, EventArgs e)
		{
			if (sender is Button btn)
				AmountEntry.Text = btn.Text; // já vem no formato "xx,yy"
		}

		private void OnClearClicked(object? sender, EventArgs e)
		{
			AmountEntry.Text = string.Empty;
			StatusLabel.Text = "Aguardando…";
			DetailsLabel.Text = "—";
		}

		private async void OnPayClicked(object? sender, EventArgs e)
		{
			try
			{
				if (DeviceInfo.Platform != DevicePlatform.Android)
				{
					await DisplayAlert("Não suportado", "O Tap On funciona somente no Android.", "OK");
					return;
				}

				if (!TryParseBRL(AmountEntry.Text, out var amount) || amount <= 0)
				{
					await DisplayAlert("Valor inválido", "Informe um valor maior que zero. Ex.: 25,90", "OK");
					return;
				}

				PayButton.IsEnabled = false;
				StatusLabel.Text = "Abrindo Tap On… aproxime o cartão/contactless quando solicitado.";

				// Serviço exposto pela sua implementação Android do PagBank Tap On
				var svc = DependencyService.Get<ITapOnService>();
				if (svc is null)
				{
					await DisplayAlert("Serviço indisponível",
						"ITapOnService não encontrado. Verifique a implementação em Platforms/Android.",
						"OK");
					StatusLabel.Text = "Falha ao localizar serviço de pagamento.";
					return;
				}

				var result = await svc.PayAsync(amount);

				if (result is null)
				{
					StatusLabel.Text = "Transação cancelada ou não concluída.";
					DetailsLabel.Text = "—";
					return;
				}

				StatusLabel.Text = "Pagamento aprovado!";
				DetailsLabel.Text =
					$"Valor: R$ {amount.ToString("N2", new CultureInfo("pt-BR"))}\n" +
					$"Transação: {result.TransactionCode}\n" +
					$"Data/Hora: {result.TransactionDateTime}\n" +
					$"Bandeira: {result.CardBrand}\n" +
					$"Método: {result.PaymentMethod}\n" +
					(result.Installments is not null
						? $"Parcelas: {result.Installments} de R$ {(result.InstallmentValue ?? 0).ToString("N2", new CultureInfo("pt-BR"))} ({result.InstallmentMethod})"
						: "À vista");


			}
			catch (Exception ex)
			{
				StatusLabel.Text = "Erro na transação.";
				DetailsLabel.Text = ex.Message;
			}
			finally
			{

				PayButton.IsEnabled = true;
			}
		}

		// Parse seguro no padrão pt-BR: aceita "12,34", "12.34" e "12"
		private static bool TryParseBRL(string? input, out double value)
		{
			value = 0;
			if (string.IsNullOrWhiteSpace(input))
				return false;

			var txt = input.Trim();

			// Normaliza: troca ponto por vírgula se vier no padrão en-US
			// e remove espaços e símbolos não numéricos (exceto vírgula).
			txt = txt.Replace("R$", "", StringComparison.OrdinalIgnoreCase)
					 .Replace(" ", "")
					 .Replace(".", ",");

			return double.TryParse(txt, NumberStyles.Number,
				new CultureInfo("pt-BR"), out value);
		}
	}
}
