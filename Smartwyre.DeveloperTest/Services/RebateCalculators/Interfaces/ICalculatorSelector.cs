using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.RebateCalculators.Interfaces;

public interface ICalculatorSelector
{
    IRebateCalculator? SelectCalculator(IncentiveType incentiveType);
}