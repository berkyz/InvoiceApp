using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InvoiceApp.Models
{
    public class InvoiceDto
    {
        [Required(ErrorMessage = "Invoice Number is required.")]
        public string? Number { get; set; } = "";

        [Required(ErrorMessage = "Payment Status is required.")]
        public string? Status { get; set; } = "";

        [Required(ErrorMessage = "Issue Date is required.")]
        public DateOnly? IssueDate { get; set; }

        [Required(ErrorMessage = "Due Date is required.")]
        public DateOnly? DueDate { get; set; }

        // Cari
        [Required(ErrorMessage = "Client Name is required.")]
        public string? ClientName { get; set; } = "";

        [Required(ErrorMessage = "Email is required."), EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string? Email { get; set; } = "";

        [Phone(ErrorMessage = "Invalid Phone Number.")]
        public string? Phone { get; set; } = "";

        public string? Address { get; set; } = "";

        // Multiple Items
        public List<InvoiceItemDto> Items { get; set; } = new();
    }

    public class InvoiceItemDto
    {
        [Required(ErrorMessage = "Service name is required.")]
        public string? Service { get; set; } = "";

        [Range(0.01, 99999999, ErrorMessage = "Unit price must be greater than 0.")]
        public decimal UnitPrice { get; set; }

        [Range(1, 99999, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
