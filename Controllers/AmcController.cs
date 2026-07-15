using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using SurkshaBillingSystem.Data;
using SurkshaBillingSystem.Models;

namespace SurkshaBillingSystem.Controllers
{
    public class AMCController : Controller
    {
        private readonly AppDbContext _context;

        public AMCController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.AMCs.Include(a => a.Items).ToList();
            return View(data);
        }

        public IActionResult Create()
        {
            var model = new AMC
            {
                Items = new List<AMCItem>() // initialize empty list
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(AMC amc)
        {
            // Ensure Items list is not null
            if (amc.Items == null) amc.Items = new List<AMCItem>();

            // Calculate amounts based on Type
            foreach (var item in amc.Items)
            {
                if (item.Type == "Qty")
                {
                    item.Amount = item.Qty * item.Rate;
                }
                // else Lumpsum: Amount is already entered
            }

            // Total Amount
            amc.TotalAmount = amc.Items.Sum(x => x.Amount);

            // Generate AMCNo automatically
            amc.AMCNo = $"AMC-{DateTime.Now:yyyyMMddHHmmss}";

            // Default status
            amc.Status = "Draft";

            _context.AMCs.Add(amc);
            _context.SaveChanges();

            // Redirect to Index
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var amc = _context.AMCs.Include(a => a.Items).FirstOrDefault(a => a.Id == id);
            if (amc == null) return NotFound();
            return View(amc);
        }

        [HttpPost]
        public IActionResult Edit(AMC amc)
        {
            if (amc.Items == null) amc.Items = new List<AMCItem>();

            foreach (var item in amc.Items)
            {
                if (item.Type == "Qty")
                {
                    item.Amount = item.Qty * item.Rate;
                }
            }

            amc.TotalAmount = amc.Items.Sum(x => x.Amount);

            _context.AMCs.Update(amc);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var amc = _context.AMCs.Find(id);
            if (amc != null)
            {
                _context.AMCs.Remove(amc);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Change Status to Finalised and create Invoice (if not exists)
        public IActionResult Finalize(int id)
        {
            var amc = _context.AMCs.Include(a => a.Items).FirstOrDefault(a => a.Id == id);
            if (amc == null) return NotFound();

            amc.Status = "Finalised";
            _context.SaveChanges();

            // Create invoice similar to quotations flow (if not already created)
            var existingInvoice = _context.Invoices.FirstOrDefault(i => i.AMCId == id);
            if (existingInvoice == null)
            {
                var invoice = new Invoice
                {
                    AMCId = amc.Id,
                    CustomerName = amc.CustomerName,
                    InvoiceDate = DateTime.Now,
                    TotalAmount = amc.TotalAmount,
                    InvoiceNo = $"INV-AMC-{amc.Id + 1000}",
                    Items = amc.Items.Select(i => new InvoiceItem
                    {
                        Description = i.Description,
                        Qty = i.Qty,
                        Rate = i.Rate,
                        Amount = i.Amount
                    }).ToList()
                };

                _context.Invoices.Add(invoice);
                _context.SaveChanges();

                // Redirect to print the newly created invoice PDF
                return RedirectToAction("PrintInvoicePdf", "Invoice", new { id = invoice.Id });
            }

            return RedirectToAction("Index");
        }

        // Change Status to Billed and generate PDF
        public IActionResult Bill(int id)
        {
            var amc = _context.AMCs.Include(a => a.Items).FirstOrDefault(a => a.Id == id);
            if (amc != null)
            {
                amc.Status = "Billed";
                _context.SaveChanges();

                return RedirectToAction("PrintPdf", new { id = id });
            }
            return NotFound();
        }

        // PDF Generation
        public IActionResult PrintPdf(int id)
        {
            var amc = _context.AMCs.Include(a => a.Items).FirstOrDefault(a => a.Id == id);
            if (amc == null) return NotFound();

            var pdf = new AMCPdfDocument(amc).GeneratePdf();

            return File(pdf, "application/pdf", $"AMC_{amc.AMCNo}.pdf");
        }
    }
}
