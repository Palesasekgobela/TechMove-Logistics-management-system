using GLMS.Testing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLMS.Testing
{
    public class FileValidationHelperTests
    {
        [Fact]
        public void IsPdfFile_WithPdf_ReturnsTrue()
        {
            var helper =
                new FileValidationHelper();

            bool result =
                helper.IsPdfFile("agreement.pdf");

            Assert.True(result);
        }

        [Fact]
        public void IsPdfFile_WithExe_ReturnsFalse()
        {
            var helper =
                new FileValidationHelper();

            bool result =
                helper.IsPdfFile("virus.exe");

            Assert.False(result);
        }
    }
}