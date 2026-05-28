using System;
using System.Collections.Generic;

namespace InvoiceApp.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public string? Number { get; set; } = "";
        public string? Status { get; set; } = "";
        public DateOnly? IssueDate { get; set; }
        public DateOnly? DueDate { get; set; }

        // Cari
        public string? ClientName { get; set; } = "";
        public string? Email { get; set; } = "";
        public string? Phone { get; set; } = "";
        public string? Address { get; set; } = "";

        // Multiple Items
        public List<InvoiceItem> Items { get; set; } = new();
    }
}
