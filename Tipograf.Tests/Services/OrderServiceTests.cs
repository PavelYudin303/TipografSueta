using System;
using Tipograf.Api.Services;
using Xunit;

namespace Tipograf.Tests.Services
{
    public class OrderServiceTests
    {
        private readonly OrderService _service = new();

        [Fact]
        public void CalculateOrderSum_ValidData_ReturnsCorrectValue()
        {
            // arrange
            int quantity = 100;
            decimal price = 25;

            // act
            var result = _service.CalculateOrderSum(quantity, price);

            // assert
            Assert.Equal(2500, result);
        }

        [Fact]
        public void CalculateOrderSum_ZeroQuantity_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.CalculateOrderSum(0, 10));
        }

        [Fact]
        public void CalculateOrderSum_NegativePrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.CalculateOrderSum(10, -5));
        }

        [Fact]
        public void IsValidStatus_KnownStatus_ReturnsTrue()
        {
            var result = _service.IsValidStatus("Новый");
            Assert.True(result);
        }

        [Fact]
        public void IsValidStatus_UnknownStatus_ReturnsFalse()
        {
            var result = _service.IsValidStatus("Удалён");
            Assert.False(result);
        }
    }
}
