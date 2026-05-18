using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLMS.Testing.Services
{
    public class FileValidationHelper
    {
        public bool IsPdfFile(string fileName)
        {
            return Path.GetExtension(fileName)
                .ToLower() == ".pdf";
        }
    }
}
