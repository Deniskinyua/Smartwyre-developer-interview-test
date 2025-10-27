using System;
using Microsoft.Extensions.Logging;
using Smartwyre.DeveloperTest.Data.Interfaces;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Helpers;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.RequestValidator;
using Smartwyre.DeveloperTest.Services.RebateCalculators.Interfaces;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IProductDataStore _productDataStore;
    private readonly IRebateDataStore _rebateDataStore;
    private readonly ICalculatorSelector _calculatorSelector;
    private readonly IRebateRequestValidator _validator;
    private readonly ILogger<RebateService> _logger;

    public RebateService(
        IProductDataStore productDataStore,
        IRebateDataStore rebateDataStore,
        ICalculatorSelector calculatorSelector,
        IRebateRequestValidator validator,
        ILogger<RebateService> logger)
    {
        _productDataStore = productDataStore;
        _rebateDataStore = rebateDataStore;
        _calculatorSelector = calculatorSelector;
        _validator = validator;
        _logger = logger;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var result = new CalculateRebateResult();

        try
        {
            _logger.LogInformation("Starting rebate calculation for Rebate Identifier={RebateIdentifier}, Product Identifier={ProductIdentifier}", 
                request.RebateIdentifier, request.ProductIdentifier);

            // Validate request
            var validationResult = _validator.Validate(request);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Validation failed: {Message}", validationResult.ErrorMessage);
                return new CalculateRebateResult { Success = false, ErrorMessage = validationResult.ErrorMessage };
            }

            // Get rebate and product from the store.
            var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
            var product = _productDataStore.GetProduct(request.ProductIdentifier);
            if (rebate == null || product == null)
            {
                _logger.LogWarning("Rebate or Product not found for Identifiers {RebateIdentifier}, {ProductIdentifier}", 
                    request.RebateIdentifier, request.ProductIdentifier);
                return new CalculateRebateResult { Success = false, ErrorMessage = "Rebate or product not found." };
            }

            // Choose rebate calculator
            var calculator = _calculatorSelector.SelectCalculator(rebate.Incentive);
            if (calculator == null)
            {
                _logger.LogError("No calculator found for incentive type {Incentive}", rebate.Incentive);
                return new CalculateRebateResult { Success = false, ErrorMessage = "Unsupported incentive type." };
            }

            // Perform calculation
            var amount = calculator.Calculate(rebate, product, request);
            if (amount <= 0)
            {
                _logger.LogWarning("Calculated rebate amount was zero or negative.");
                return new CalculateRebateResult { Success = false, ErrorMessage = "Invalid rebate amount." };
            }

            // Save the data in the store
            _rebateDataStore.StoreCalculationResult(rebate, amount);
            _logger.LogInformation("Successfully stored rebate result: Amount={Amount}", amount);

            result.Success = true;
            result.Amount = amount;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error during rebate calculation for Rebate Identifier={RebateIdentifier}, Product Identifier={ProductIdentifier}", 
                request.RebateIdentifier, request.ProductIdentifier);

            result.Success = false;
            result.ErrorMessage = "Unexpected error occurred.";
        }

        return result;
    }
}
