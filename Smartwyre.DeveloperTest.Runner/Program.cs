using System;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner
{
    class Program
    {
        static void Main(string[] args)
        {
            // Wire up dependencies
            var rebateStore = new RebateDataStore();
            var productStore = new ProductDataStore();
            var calculators = new IIncentiveCalculator[]
            {
                new FixedCashAmountCalculator(),
                new FixedRateRebateCalculator(),
                new AmountPerUomCalculator()
            };
            var factory = new IncentiveCalculatorFactory(calculators);
            var service = new RebateService(rebateStore, productStore, factory);

            // Get inputs from args or prompt
            string rebateId, productId;
            decimal volume;

            if (args.Length >= 3)
            {
                rebateId = args[0];
                productId = args[1];
                volume = decimal.TryParse(args[2], out var v) ? v : 0m;
            }
            else
            {
                Console.Write("Enter Rebate Identifier: ");
                rebateId = Console.ReadLine() ?? string.Empty;

                Console.Write("Enter Product Identifier: ");
                productId = Console.ReadLine() ?? string.Empty;

                Console.Write("Enter Volume: ");
                volume = decimal.TryParse(Console.ReadLine(), out var v) ? v : 0m;
            }

            var request = new CalculateRebateRequest
            {
                RebateIdentifier = rebateId,
                ProductIdentifier = productId,
                Volume = volume
            };

            var result = service.Calculate(request);

            Console.WriteLine($"Success: {result.Success}, Amount: {result.Amount}");
        }
    }
}
