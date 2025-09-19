using Moq;
using Xunit;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators;

namespace Smartwyre.DeveloperTest.Tests
{
    public class RebateServiceTests
    {
        private static RebateService CreateService(Mock<IRebateDataStore> rebateStore, Mock<IProductDataStore> productStore)
        {
            var calculators = new IIncentiveCalculator[]
            {
                new FixedCashAmountCalculator(),
                new FixedRateRebateCalculator(),
                new AmountPerUomCalculator()
            };
            var factory = new IncentiveCalculatorFactory(calculators);
            return new RebateService(rebateStore.Object, productStore.Object, factory);
        }

        [Fact]
        public void Calculate_FixedCashAmount_Succeeds_And_Stores()
        {
            var rebateStore = new Mock<IRebateDataStore>();
            var productStore = new Mock<IProductDataStore>();

            var rebate = new Rebate { Identifier = "R1", Incentive = IncentiveType.FixedCashAmount, Amount = 100m };
            var product = new Product { Identifier = "P1", SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

            rebateStore.Setup(s => s.GetRebate("R1")).Returns(rebate);
            productStore.Setup(s => s.GetProduct("P1")).Returns(product);

            var sut = CreateService(rebateStore, productStore);

            var result = sut.Calculate(new CalculateRebateRequest
            {
                RebateIdentifier = "R1",
                ProductIdentifier = "P1",
                Volume = 10m
            });

            Assert.True(result.Success);
            Assert.Equal(100m, result.Amount);
            rebateStore.Verify(s => s.StoreCalculationResult(rebate, 100m), Times.Once);
        }

        [Fact]
        public void Calculate_FixedRateRebate_Succeeds_And_Stores()
        {
            var rebateStore = new Mock<IRebateDataStore>();
            var productStore = new Mock<IProductDataStore>();

            var rebate = new Rebate { Identifier = "R2", Incentive = IncentiveType.FixedRateRebate, Percentage = 0.2m };
            var product = new Product
            {
                Identifier = "P2",
                Price = 10m,
                SupportedIncentives = SupportedIncentiveType.FixedRateRebate
            };

            rebateStore.Setup(s => s.GetRebate("R2")).Returns(rebate);
            productStore.Setup(s => s.GetProduct("P2")).Returns(product);

            var sut = CreateService(rebateStore, productStore);

            var result = sut.Calculate(new CalculateRebateRequest
            {
                RebateIdentifier = "R2",
                ProductIdentifier = "P2",
                Volume = 5m
            });

            Assert.True(result.Success);
            Assert.Equal(10m, result.Amount); // 10 * 0.2 * 5
            rebateStore.Verify(s => s.StoreCalculationResult(rebate, 10m), Times.Once);
        }

        [Fact]
        public void Calculate_AmountPerUom_Succeeds_And_Stores()
        {
            var rebateStore = new Mock<IRebateDataStore>();
            var productStore = new Mock<IProductDataStore>();

            var rebate = new Rebate { Identifier = "R3", Incentive = IncentiveType.AmountPerUom, Amount = 3m };
            var product = new Product
            {
                Identifier = "P3",
                SupportedIncentives = SupportedIncentiveType.AmountPerUom
            };

            rebateStore.Setup(s => s.GetRebate("R3")).Returns(rebate);
            productStore.Setup(s => s.GetProduct("P3")).Returns(product);

            var sut = CreateService(rebateStore, productStore);

            var result = sut.Calculate(new CalculateRebateRequest
            {
                RebateIdentifier = "R3",
                ProductIdentifier = "P3",
                Volume = 4m
            });

            Assert.True(result.Success);
            Assert.Equal(12m, result.Amount); // 3 * 4
            rebateStore.Verify(s => s.StoreCalculationResult(rebate, 12m), Times.Once);
        }

        [Fact]
        public void Calculate_UnsupportedIncentive_Fails_And_DoesNotStore()
        {
            var rebateStore = new Mock<IRebateDataStore>();
            var productStore = new Mock<IProductDataStore>();

            var rebate = new Rebate { Identifier = "R4", Incentive = IncentiveType.FixedRateRebate, Percentage = 0.5m };
            var product = new Product
            {
                Identifier = "P4",
                Price = 100m,
                SupportedIncentives = SupportedIncentiveType.FixedCashAmount // does not include FixedRateRebate
            };

            rebateStore.Setup(s => s.GetRebate("R4")).Returns(rebate);
            productStore.Setup(s => s.GetProduct("P4")).Returns(product);

            var sut = CreateService(rebateStore, productStore);

            var result = sut.Calculate(new CalculateRebateRequest
            {
                RebateIdentifier = "R4",
                ProductIdentifier = "P4",
                Volume = 1m
            });

            Assert.False(result.Success);
            Assert.Equal(0m, result.Amount);
            rebateStore.Verify(s => s.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
        }
    }
}