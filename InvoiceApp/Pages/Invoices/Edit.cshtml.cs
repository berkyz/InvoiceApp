using System;
using System.Collections.Generic;
using System.Linq;
using InvoiceApp.Models;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Pages.Invoices
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InvoiceDto InvoiceDto { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string Mode { get; set; } = "edit"; // edit, details, delete

        [BindProperty]
        public int Id { get; set; }

        public IActionResult OnGet(int id)
        {
            Id = id;
            var invoice = _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefault(i => i.Id == id);

            if (invoice == null)
            {
                TempData["ErrorMessage"] = "Invoice not found.";
                return RedirectToPage("/Invoices/Index");
            }

            InvoiceDto = new InvoiceDto
            {
                Number = invoice.Number,
                Status = invoice.Status,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                ClientName = invoice.ClientName,
                Email = invoice.Email,
                Phone = invoice.Phone,
                Address = invoice.Address,
                Items = invoice.Items.Select(item => new InvoiceItemDto
                {
                    Service = item.Service,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                }).ToList()
            };

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Id = id;
            var invoice = _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefault(i => i.Id == id);

            if (invoice == null)
            {
                TempData["ErrorMessage"] = "Invoice not found.";
                return RedirectToPage("/Invoices/Index");
            }

            if (Mode.Equals("delete", StringComparison.OrdinalIgnoreCase))
            {
                // Delete all children first
                if (invoice.Items.Any())
                {
                    _context.InvoiceItems.RemoveRange(invoice.Items);
                }
                _context.Invoices.Remove(invoice);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Invoice deleted successfully.";
                return RedirectToPage("/Invoices/Index");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (InvoiceDto.Items == null || InvoiceDto.Items.Count == 0)
            {
                ModelState.AddModelError("InvoiceDto.Items", "At least one invoice line item is required.");
                return Page();
            }

            // Update main details
            invoice.Number = InvoiceDto.Number;
            invoice.Status = InvoiceDto.Status;
            invoice.IssueDate = InvoiceDto.IssueDate;
            invoice.DueDate = InvoiceDto.DueDate;
            invoice.ClientName = InvoiceDto.ClientName;
            invoice.Email = InvoiceDto.Email;
            invoice.Phone = InvoiceDto.Phone;
            invoice.Address = InvoiceDto.Address;

            // Clear old items and add new items
            if (invoice.Items.Any())
            {
                _context.InvoiceItems.RemoveRange(invoice.Items);
            }
            invoice.Items = InvoiceDto.Items.Select(item => new InvoiceItem
            {
                Service = item.Service,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            }).ToList();

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Invoice updated successfully.";

            return RedirectToPage("/Invoices/Index");
        }
    }
}
