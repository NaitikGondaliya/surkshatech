using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using SurkshaBillingSystem.Data;
using SurkshaBillingSystem.Models;

namespace SurkshaBillingSystem.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly AppDbContext _context;

        public InvoiceController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var invoices = _context.Invoices
                .Include(i => i.Items)
                .ToList();

            return View(invoices);
        }

        // GET: /Invoice/Payment/5
        public IActionResult Payment(int id)
        {
            var invoice = _context.Invoices.FirstOrDefault(i => i.Id == id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }

        // POST: /Invoice/Payment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Payment(int id, decimal amount)
        {
            var invoice = _context.Invoices.FirstOrDefault(i => i.Id == id);
            if (invoice == null) return NotFound();

            if (amount <= 0) ModelState.AddModelError(nameof(amount), "Amount must be greater than zero.");

            if (!ModelState.IsValid)
            {
                return View(invoice);
            }

            invoice.PaidAmount += amount;

            // update status based on paid amount
            if (invoice.PaidAmount >= invoice.TotalAmount)
                invoice.Status = "Paid";
            else
                invoice.Status = "Partially Paid";

            _context.Invoices.Update(invoice);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult PrintInvoicePdf(int id)
        {
            var invoice = _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefault(i => i.Id == id);

            if (invoice == null) return NotFound();

            var document = new InvoicePdfDocument(invoice);
            var pdfBytes = document.GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Invoice_{invoice.InvoiceNo}.pdf");
        }
    }
}
