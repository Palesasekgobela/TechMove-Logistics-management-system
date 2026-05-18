using GLMS.Testing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLMS.Testing
{
    public class CurrencyHelperTests
    {
        [Fact]
        public void ConvertUsdToZar_ShouldReturnCorrectAmount()
        {
            // Arrange
            var helper = new CurrencyHelper();

            decimal usd = 100;
            decimal rate = 18.50m;

            // Act
            decimal result =
                helper.ConvertUsdToZar(usd, rate);

            // Assert
            Assert.Equal(1850, result);
        }
    }
}
