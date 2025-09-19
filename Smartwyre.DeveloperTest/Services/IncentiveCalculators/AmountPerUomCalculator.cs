using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators
{
    public class AmountPerUomCalculator : IIncentiveCalculator
    {
        public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

        public bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal amount)
        {
            amount = 0m;
            if (rebate == null || product == null || request == null) return false;
            if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom)) return false;
            if (rebate.Amount <= 0m || request.Volume <= 0m) return false;

            amount = rebate.Amount * request.Volume;
            return true;
        }
    }
}