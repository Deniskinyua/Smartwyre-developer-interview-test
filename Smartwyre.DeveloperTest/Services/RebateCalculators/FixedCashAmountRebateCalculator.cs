using System.Security.Cryptography.X509Certificates;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators;

/**
 * Decouple calculation for FixedCashAmount incentive type
 */
public class FixedCashAmountRebateCalculator : IRebateCalculator
{
    //Validates whether the incentiveType is FixedCashAmount
    public bool CanCalculate(IncentiveType incentiveType)
    {
        return incentiveType == IncentiveType.FixedCashAmount;
    }
    
    // Calculates the rebate amount for FixedCashAmount IncentiveType
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest calculateRebateRequest)
    {
        if (rebate == null || product == null)
        {
            return 0m;
        }

        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount))
        {
            return 0m;
        }

        if (rebate.Amount <= 0)
        {
            return 0m;
        }

        return rebate.Amount;
    }
}