

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Moq;
using Smartwyre.DeveloperTest.Data.Interfaces;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Helpers;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.Interfaces;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators.RequestValidator;
using Smartwyre.DeveloperTest.Services.RebateCalculators.Interfaces;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services;

public class RebateServiceTests
    {
        private readonly Mock<IProductDataStore> _productDataStoreMock;
        private readonly Mock<IRebateDataStore> _rebateDataStoreMock;
        private readonly Mock<ICalculatorSelector> _calculatorSelectorMock;
        private readonly Mock<ILogger<RebateService>> _loggerMock;
        private readonly Mock<IRebateRequestValidator> _validatorMock;

        private readonly RebateService _service;

        public RebateServiceTests()
        {
            _productDataStoreMock = new Mock<IProductDataStore>();
            _rebateDataStoreMock = new Mock<IRebateDataStore>();
            _calculatorSelectorMock = new Mock<ICalculatorSelector>();
            _loggerMock = new Mock<ILogger<RebateService>>();
            _validatorMock = new Mock<IRebateRequestValidator>();

            _service = new RebateService(
                _productDataStoreMock.Object,
                _rebateDataStoreMock.Object,
                _calculatorSelectorMock.Object,
                _validatorMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public void Calculate_Should_Return_Failure_When_Validation_Fails()
        {
            // Arrange
            var request = new CalculateRebateRequest { RebateIdentifier = "", ProductIdentifier = "", Volume = 0 };
            _validatorMock.Setup(v => v.Validate(It.IsAny<CalculateRebateRequest>()))
                          .Returns((false, "Invalid request"));

            // Act
            var result = _service.Calculate(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid request", result.ErrorMessage);
        }

        [Fact]
        public void Calculate_Should_Return_Failure_When_Rebate_Or_Product_Not_Found()
        {
            // Arrange
            var request = new CalculateRebateRequest
            {
                RebateIdentifier = "R1",
                ProductIdentifier = "P1",
                Volume = 10
            };

            _validatorMock.Setup(v => v.Validate(It.IsAny<CalculateRebateRequest>()))
                          .Returns((true, string.Empty));

            _rebateDataStoreMock.Setup(r => r.GetRebate("R1")).Returns((Rebate)null);

            // Act
            var result = _service.Calculate(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Rebate or product not found.", result.ErrorMessage);
        }

        [Fact]
        public void Calculate_Should_Return_Failure_When_No_Calculator_Found()
        {
            // Arrange
            var rebate = new Rebate { Identifier = "R1", Incentive = IncentiveType.FixedRateRebate, Amount = 100 };
            var product = new Product { Identifier = "P1", Price = 50, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };

            var request = new CalculateRebateRequest
            {
                RebateIdentifier = "R1",
                ProductIdentifier = "P1",
                Volume = 10
            };

            _validatorMock.Setup(v => v.Validate(It.IsAny<CalculateRebateRequest>()))
                          .Returns((true, string.Empty));

            _rebateDataStoreMock.Setup(r => r.GetRebate("R1")).Returns(rebate);
            _productDataStoreMock.Setup(p => p.GetProduct("P1")).Returns(product);

            _calculatorSelectorMock.Setup(c => c.SelectCalculator(It.IsAny<IncentiveType>()))
                                   .Returns((IRebateCalculator)null);

            // Act
            var result = _service.Calculate(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Unsupported incentive type.", result.ErrorMessage);
        }

        [Fact]
        public void Calculate_Should_Return_Success_When_All_Validations_Pass()
        {
            // Arrange
            var rebate = new Rebate { Identifier = "R1", Incentive = IncentiveType.FixedRateRebate, Amount = 100, Percentage = 0.1m };
            var product = new Product { Identifier = "P1", Price = 50, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
            var request = new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 };

            _validatorMock.Setup(v => v.Validate(It.IsAny<CalculateRebateRequest>()))
                          .Returns((true, string.Empty));

            _rebateDataStoreMock.Setup(r => r.GetRebate("R1")).Returns(rebate);
            _productDataStoreMock.Setup(p => p.GetProduct("P1")).Returns(product);

            var calculatorMock = new Mock<IRebateCalculator>();
            calculatorMock.Setup(c => c.Calculate(It.IsAny<Rebate>(), It.IsAny<Product>(), It.IsAny<CalculateRebateRequest>()))
                          .Returns(50m);

            _calculatorSelectorMock.Setup(c => c.SelectCalculator(rebate.Incentive))
                                   .Returns(calculatorMock.Object);

            // Act
            var result = _service.Calculate(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(50m, result.Amount);
            _rebateDataStoreMock.Verify(r => r.StoreCalculationResult(rebate, 50m), Times.Once);
        }
    }