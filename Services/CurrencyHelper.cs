using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLMS.Testing.Services
{
    public class CurrencyHelper
    {
        public decimal ConvertUsdToZar(
            decimal usd,
            decimal rate)
        {
            return usd * rate;
        }
    }
}
