
using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator _calculator;

        public DiscountCalculatorTests()
        {
            _calculator = new DiscountCalculator();
        }

        // Test 1: Standard Discount
        [Fact]
        public void CalculateFinalPrice_With10PercentDiscount_Returns900()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discount = 10;

            // Act
            decimal result = _calculator.CalculateFinalPrice(
                originalPrice, discount);

            // Assert
            Assert.Equal(900, result);
        }

        // Test 2: Zero Discount
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discount = 0;

            // Act
            decimal result = _calculator.CalculateFinalPrice(
                originalPrice, discount);

            // Assert
            Assert.Equal(1000, result);
        }

        // Test 3: Invalid Discount Exception
        [Fact]
        public void CalculateFinalPrice_With120PercentDiscount_ThrowsException()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discount = 120;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(
                () => _calculator.CalculateFinalPrice(
                    originalPrice, discount));

            Assert.Equal(
                "Discount must be between 0 and 100.",
                exception.Message);
        }

        // Additional Test 4: Negative Price
        [Fact]
        public void CalculateFinalPrice_WithNegativePrice_ThrowsException()
        {
            // Arrange
            decimal originalPrice = -100;
            decimal discount = 10;

            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => _calculator.CalculateFinalPrice(
                    originalPrice, discount));
        }
    }
}
