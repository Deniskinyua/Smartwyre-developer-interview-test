using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators;

/**
 * Decouple calculation for AmountPerUom incentive type
 */
public class AmountPerUomCalculator :  IRebateCalculator
{
    //Validates whether the incentiveType is AmountPerUom
    public bool CanCalculate(IncentiveType incentiveType)
    {
        return incentiveType == IncentiveType.AmountPerUom;
    }
    
    // Calculates the rebate amount for AmountPerUom IncentiveType
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (rebate == null || product == null)
            return 0m;

        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
            return 0m;

        if (rebate.Amount <= 0 || request.Volume <= 0)
            return 0m;

        return rebate.Amount * request.Volume;
    }
}