using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Services
{
    public class RebateService : IRebateService
    {
        private readonly IRebateDataStore _rebateDataStore;
        private readonly IProductDataStore _productDataStore;
        private readonly IIncentiveCalculatorFactory _calculatorFactory;

        public RebateService(
            IRebateDataStore rebateDataStore,
            IProductDataStore productDataStore,
            IIncentiveCalculatorFactory calculatorFactory)
        {
            _rebateDataStore = rebateDataStore;
            _productDataStore = productDataStore;
            _calculatorFactory = calculatorFactory;
        }

        public CalculateRebateResult Calculate(CalculateRebateRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
            var product = _productDataStore.GetProduct(request.ProductIdentifier);

            var result = new CalculateRebateResult { Success = false, Amount = 0m };

            if (rebate == null || product == null)
            {
                return result;
            }

            var calculator = _calculatorFactory.GetCalculator(rebate.Incentive);
            if (calculator == null)
            {
                return result;
            }

            if (calculator.TryCalculate(rebate, product, request, out var amount))
            {
                _rebateDataStore.StoreCalculationResult(rebate, amount);
                result.Success = true;
                result.Amount = amount;
            }

            return result;
        }
    }
}
