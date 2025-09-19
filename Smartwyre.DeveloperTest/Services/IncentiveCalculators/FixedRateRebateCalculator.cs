using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators
{
    public class FixedRateRebateCalculator : IIncentiveCalculator
    {
        public IncentiveType IncentiveType => IncentiveType.FixedRateRebate;

        public bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal amount)
        {
            amount = 0m;
            if (rebate == null || product == null || request == null) return false;
            if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate)) return false;
            if (rebate.Percentage <= 0m || product.Price <= 0m || request.Volume <= 0m) return false;

            amount = product.Price * rebate.Percentage * request.Volume;
            return true;
        }
    }
}