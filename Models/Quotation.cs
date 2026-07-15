namespace SurkshaBillingSystem.Models
{
    using System;
    using System.Collections.Generic;

    public class Quotation
    {
        public int Id { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationDate { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        // ✅ NEW STATUS
        public string Status { get; set; } = "Draft"; // Default status

        public List<QuotationItem> Items { get; set; }
    }

}
