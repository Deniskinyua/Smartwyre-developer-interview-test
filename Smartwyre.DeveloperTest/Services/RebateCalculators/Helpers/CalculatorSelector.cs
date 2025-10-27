using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;
using Smartwyre.DeveloperTest.Services.RebateCalculators.Interfaces;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators.Helpers;

public class CalculatorSelector : ICalculatorSelector
    
{
    private readonly IEnumerable<IRebateCalculator> _calculators;

    public CalculatorSelector(IEnumerable<IRebateCalculator> calculators)
    {
        _calculators = calculators;
    }

    public IRebateCalculator? SelectCalculator(IncentiveType incentiveType)
    {
        return _calculators.FirstOrDefault(c => c.CanCalculate(incentiveType));
    }
}