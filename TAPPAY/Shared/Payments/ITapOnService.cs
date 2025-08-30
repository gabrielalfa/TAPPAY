using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAPPAY.Shared.Payments
{
	public record TapOnSuccess(
	double SaleValue, string PaymentMethod, string TransactionCode,
	string TransactionDateTime, string CardBrand, string? CardHolder,
	int? Installments, double? InstallmentValue, string? InstallmentMethod);

	public interface ITapOnService
	{
		Task<TapOnSuccess?> PayAsync(double amount, CancellationToken ct = default);
	}
}
