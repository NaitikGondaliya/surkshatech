using System.ComponentModel.DataAnnotations;

namespace SurkshaBillingSystem.Models
{
    public class AMC
    {
        public int Id { get; set; }

        [Required]
        public string AMCNo { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public DateTime AMCDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Draft";

        // New Fields
        public string VisitFrequency { get; set; }  // e.g., "4 times/year", "Every month"
        public string SupportResponse { get; set; } // e.g., "Within 24 hrs", "Within 48 hrs"

        public DateTime StartDate { get; set; }  // NEW
        public DateTime EndDate { get; set; }    // NEW

        public List<AMCItem> Items { get; set; } = new List<AMCItem>();
    }

}
