namespace GLMS.API.DTOs
{
    public class UpdateContractDto
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; }
            = string.Empty;

        public string ServiceLevel { get; set; }
            = string.Empty;

        public string AgreementFilePath { get; set; }
            = string.Empty;
    }
}