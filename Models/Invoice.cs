using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SurkshaBillingSystem.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }

        // Keep QuotationId nullable so invoice can be created from either Quotation or AMC
        public int? QuotationId { get; set; }

        // Link back to AMC (nullable)
        public int? AMCId { get; set; }

        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }

        // Track amount paid by customer
        public decimal PaidAmount { get; set; } = 0m;

        // Computed pending amount (not stored in DB)
        [NotMapped]
        public decimal PendingAmount => Math.Max(0, TotalAmount - PaidAmount);

        public string Status { get; set; } = "Unpaid";

        public Quotation Quotation { get; set; }
        public AMC AMC { get; set; }
        public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
