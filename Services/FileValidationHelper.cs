using System;

namespace GLMS.Services
{
    public class FileValidationHelper
    {
        public bool IsPdfFile(string fileName)
        {
            var extension =
                Path.GetExtension(fileName);

            return extension.Equals(
                ".pdf",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}