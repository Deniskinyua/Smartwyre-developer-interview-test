using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators;

/**
 * Decouple calculation for FixedRate incentive type
 */
public class FixedRateRebateCalculator : IRebateCalculator
{
    //Validates whether the incentiveType is FixedRate
    public bool CanCalculate(IncentiveType incentiveType)
    {
        return incentiveType == IncentiveType.FixedRateRebate;
    }
    
    // Calculates the rebate amount for FixedRate IncentiveType
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
     
        if (rebate == null || product == null)
            return 0m;

        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate))
            return 0m;

        if (rebate.Percentage <= 0 || product.Price <= 0 || request.Volume <= 0)
            return 0m;

        return product.Price * rebate.Percentage * request.Volume;
        
    }
}