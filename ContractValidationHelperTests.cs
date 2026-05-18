using GLMS.Testing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLMS.Testing
{
    public class ContractValidationHelperTests
    {
        [Fact]
        public void CanCreateServiceRequest_Active_ReturnsTrue()
        {
            var helper =
                new ContractValidationHelper();

            bool result =
                helper.CanCreateServiceRequest("Active");

            Assert.True(result);
        }

        [Fact]
        public void CanCreateServiceRequest_Expired_ReturnsFalse()
        {
            var helper =
                new ContractValidationHelper();

            bool result =
                helper.CanCreateServiceRequest("Expired");

            Assert.False(result);
        }

        [Fact]
        public void CanCreateServiceRequest_OnHold_ReturnsFalse()
        {
            var helper =
                new ContractValidationHelper();

            bool result =
                helper.CanCreateServiceRequest("On Hold");

            Assert.False(result);
        }
    }
}