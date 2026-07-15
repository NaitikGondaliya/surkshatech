using System.ComponentModel.DataAnnotations.Schema;

namespace SurkshaBillingSystem.Models
{
    public class QuotationItem
    {
        public int Id { get; set; }
        public int QuotationId { get; set; }

        public string Description { get; set; }
        public int Qty { get; set; }
        public decimal Rate { get; set; }

        // Base amount (Qty * Rate) — persisted
        public decimal Amount { get; set; }

        // Tax/GST percent (persisted) — default 18%
        public decimal TaxPercent { get; set; } = 18.0m;

        // Tax amount for this item (persisted), computed on server when saving
        public decimal TaxAmount { get; set; } = 0m;

        public Quotation Quotation { get; set; }
    }
}
