using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using SurkshaBillingSystem.Data;
using SurkshaBillingSystem.Models;
using System.Linq;
using System;

namespace SurkshaBillingSystem.Controllers
{
    public class QuotationController : Controller
    {
        private readonly AppDbContext _context;

        public QuotationController(AppDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var data = _context.Quotations.Include(q => q.Items).ToList();
            return View(data);
        }

        // CREATE FORM (ensure Items initialized)
        public IActionResult Create()
        {
            var model = new Quotation
            {
                Items = new System.Collections.Generic.List<QuotationItem>()
            };
            return View(model);
        }

        // CREATE POST (compute tax amounts and include tax in total)
        [HttpPost]
        public IActionResult Create(Quotation quotation)
        {
            var lastQuotation = _context.Quotations
                .OrderByDescending(q => q.Id)
                .FirstOrDefault();

            int nextNumber = (lastQuotation != null) ? lastQuotation.Id + 1 : 1001;
            quotation.QuotationNo = $"QTN-{nextNumber}";
            quotation.QuotationDate = DateTime.Now;

            if (quotation.Items == null) quotation.Items = new System.Collections.Generic.List<QuotationItem>();

            // compute per-item TaxAmount and ensure Amount (base) is set
            foreach (var item in quotation.Items)
            {
                var baseAmount = (item.Qty) * (item.Rate);
                item.Amount = baseAmount;
                item.TaxAmount = Math.Round(baseAmount * (item.TaxPercent / 100m), 2);
            }

            // total includes base + tax for all items
            quotation.TotalAmount = quotation.Items.Sum(i => i.Amount + i.TaxAmount);

            _context.Quotations.Add(quotation);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var quotation = _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefault(q => q.Id == id);

            if (quotation == null) return NotFound();

            if (quotation.Items == null) quotation.Items = new System.Collections.Generic.List<QuotationItem>();

            return View(quotation);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Quotation quotation)
        {
            if (quotation == null) return BadRequest();

            var existing = _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefault(q => q.Id == quotation.Id);

            if (existing == null) return NotFound();

            existing.CustomerName = quotation.CustomerName;

            if (quotation.Items == null) quotation.Items = new System.Collections.Generic.List<QuotationItem>();

            // compute per-item TaxAmount and ensure Amount (base) is set
            foreach (var item in quotation.Items)
            {
                var baseAmount = (item.Qty) * (item.Rate);
                item.Amount = baseAmount;
                item.TaxAmount = Math.Round(baseAmount * (item.TaxPercent / 100m), 2);
            }

            existing.TotalAmount = quotation.Items.Sum(i => i.Amount + i.TaxAmount);
            existing.Status = quotation.Status ?? existing.Status;

            if (existing.Items != null && existing.Items.Count > 0)
            {
                _context.QuotationItems.RemoveRange(existing.Items);
            }

            foreach (var item in quotation.Items)
            {
                item.QuotationId = existing.Id;
                _context.QuotationItems.Add(item);
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult PrintPdf(int id)
        {
            var quotation = _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefault(q => q.Id == id);

            if (quotation == null)
                return NotFound();

            var document = new QuotationPdfDocument(quotation);
            var pdfBytes = document.GeneratePdf();

            return File(pdfBytes, "application/pdf",
                $"Quotation_{quotation.QuotationNo}.pdf");
        }

        // ✅ Update Status: Draft → Finalized
        public IActionResult Finalize(int id)
        {
            var quotation = _context.Quotations.Find(id);
            if (quotation == null) return NotFound();

            quotation.Status = "Finalized";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ✅ Update Status: Finalized → Billed
        public IActionResult Bill(int id)
        {
            var quotation = _context.Quotations.Find(id);
            if (quotation == null) return NotFound();

            quotation.Status = "Billed";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult GenerateInvoice(int id)
        {
            var quotation = _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefault(q => q.Id == id);

            if (quotation == null) return NotFound();
            if (quotation.Status != "Billed") return BadRequest("Quotation must be billed first");

            // ✅ Check if invoice already exists
            var existingInvoice = _context.Invoices.FirstOrDefault(i => i.QuotationId == id);
            if (existingInvoice != null)
                return RedirectToAction("PrintInvoicePdf", new { id = existingInvoice.Id });

            // ✅ Create Invoice
            var invoice = new Invoice
            {
                QuotationId = quotation.Id,
                CustomerName = quotation.CustomerName,
                InvoiceDate = DateTime.Now,
                TotalAmount = quotation.TotalAmount,
                InvoiceNo = $"INV-{quotation.Id + 1000}", // simple auto-generation
                Items = quotation.Items.Select(i => new InvoiceItem
                {
                    Description = i.Description,
                    Qty = i.Qty,
                    Rate = i.Rate,
                    Amount = i.Amount
                }).ToList()
            };

            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            return RedirectToAction("PrintInvoicePdf", new { id = invoice.Id });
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
