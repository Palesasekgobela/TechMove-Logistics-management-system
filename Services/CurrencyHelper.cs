namespace GLMS.Services
{
    public class CurrencyHelper
    {
        public decimal ConvertUsdToZar(
            decimal usdAmount,
            decimal exchangeRate)
        {
            return usdAmount * exchangeRate;
        }
    }
}