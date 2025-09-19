using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators
{
    public interface IIncentiveCalculatorFactory
    {
        IIncentiveCalculator GetCalculator(IncentiveType incentiveType);
    }
}