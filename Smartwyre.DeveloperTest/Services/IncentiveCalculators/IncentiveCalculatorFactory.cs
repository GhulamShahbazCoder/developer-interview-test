using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators
{
    public class IncentiveCalculatorFactory(IEnumerable<IIncentiveCalculator> calculators) : IIncentiveCalculatorFactory
    {
        private readonly IReadOnlyDictionary<IncentiveType, IIncentiveCalculator> _calculators = calculators?.ToDictionary(static c => c.IncentiveType)
                           ?? throw new ArgumentNullException(nameof(calculators));

        public IIncentiveCalculator GetCalculator(IncentiveType incentiveType)
            => _calculators.TryGetValue(incentiveType, out var calc) ? calc : null;
    }
}