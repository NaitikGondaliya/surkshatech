using Microsoft.EntityFrameworkCore;
using SurkshaBillingSystem.Models;

namespace SurkshaBillingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options) { }

        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<QuotationItem> QuotationItems { get; set; }

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }

        public DbSet<AMC> AMCs { get; set; }
        public DbSet<AMCItem> AMCItems { get; set; }


    }

}
