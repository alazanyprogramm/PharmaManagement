using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }               // PK 
        public string InvoiceType { get; set; } //= null!; // NVARCHAR(20) NOT NULL ('Sale' or 'Purchase )        
        public int ReferenceId { get; set; }             // INT NOT NULL (SaleId or PurchaseId ( 
        public string InvoiceNumber { get; set; } //= null!; // NVARCHAR(100) NOT NULL 
        public decimal Amount { get; set; }              // DECIMAL(18,4) NOT NULL 
        public DateTime InvoiceDate { get; set; }        // DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
        public DateTime CreatedAt { get; set; }          // DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    }
    
}
