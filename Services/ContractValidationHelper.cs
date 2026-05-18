using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLMS.Testing.Services
{
    public class ContractValidationHelper
    {
        public bool CanCreateServiceRequest(
            string status)
        {
            return status == "Active";
        }
    }
}
