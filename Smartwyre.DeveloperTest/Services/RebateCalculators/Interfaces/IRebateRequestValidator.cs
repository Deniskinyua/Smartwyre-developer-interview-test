using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;

public interface IRebateRequestValidator
{
    (bool IsValid, string ErrorMessage) Validate(CalculateRebateRequest request);
}