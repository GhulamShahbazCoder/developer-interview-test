using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators
{
    public class FixedCashAmountCalculator : IIncentiveCalculator
    {
        public IncentiveType IncentiveType => IncentiveType.FixedCashAmount;

        public bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal amount)
        {
            amount = 0m;
            if (rebate == null || product == null) return false;
            if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount)) return false;
            if (rebate.Amount <= 0m) return false;

            amount = rebate.Amount;
            return true;
        }
    }
}