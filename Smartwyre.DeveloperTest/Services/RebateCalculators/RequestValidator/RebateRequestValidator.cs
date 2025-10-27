using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators.RequestValidator;
/**
 * Decouples validation: Validates all the requests coming in to Rebase service
 */
public class RebateRequestValidator
{
    public (bool IsValid, string ErrorMessage) Validate(CalculateRebateRequest request)
    {
        if (request == null)
            return (false, "Request cannot be null.");

        if (string.IsNullOrWhiteSpace(request.RebateIdentifier))
            return (false, "Rebate identifier is required.");

        if (string.IsNullOrWhiteSpace(request.ProductIdentifier))
            return (false, "Product identifier is required.");

        if (request.Volume <= 0)
            return (false, "Volume must be greater than zero.");

        return (true, string.Empty);
    }
}