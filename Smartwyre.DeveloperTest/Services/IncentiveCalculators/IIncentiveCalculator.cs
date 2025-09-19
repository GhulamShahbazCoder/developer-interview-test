using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators
{
    public interface IIncentiveCalculator
    {
        IncentiveType IncentiveType { get; }

        bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal amount);
    }
}