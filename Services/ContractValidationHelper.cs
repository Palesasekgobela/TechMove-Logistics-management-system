namespace GLMS.Services
{
    public class ContractValidationHelper
    {
        public bool CanCreateServiceRequest(string status)
        {
            return status != "Expired"
                && status != "On Hold";
        }
    }
}