using System.ComponentModel.DataAnnotations.Schema;

namespace GLMS.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        [ForeignKey("Contract")]
        public int ContractId { get; set; }

        public Contract? Contract { get; set; }

        public string Description { get; set; }
            = string.Empty;

        
        [NotMapped]
        public decimal USDAmount { get; set; }

        
        public decimal Cost { get; set; }

        public string Status { get; set; }
            = string.Empty;
    }
}

