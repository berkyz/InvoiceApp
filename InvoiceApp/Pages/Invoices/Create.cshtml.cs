using System.Linq;
using InvoiceApp.Models;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InvoiceApp.Pages.Invoices
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InvoiceDto InvoiceDto { get; set; } = new();

        public void OnGet()
        {
            // Initialize with an empty item row by default
            InvoiceDto.Items.Add(new InvoiceItemDto { Service = "", Quantity = 1, UnitPrice = 0 });
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            if (InvoiceDto.Items == null || InvoiceDto.Items.Count == 0)
            {
                ModelState.AddModelError("InvoiceDto.Items", "At least one invoice line item is required.");
                return Page();
            }

            Invoice invoice = new()
            {
                Number = InvoiceDto.Number,
                Status = InvoiceDto.Status,
                IssueDate = InvoiceDto.IssueDate,
                DueDate = InvoiceDto.DueDate,
                ClientName = InvoiceDto.ClientName,
                Email = InvoiceDto.Email,
                Phone = InvoiceDto.Phone,
                Address = InvoiceDto.Address,
                Items = InvoiceDto.Items.Select(item => new InvoiceItem
                {
                    Service = item.Service,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                }).ToList()
            };

            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Invoice created successfully!";

            return RedirectToPage("/Invoices/Index");
        }
    }
}
