using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    public class Sale
    {
        public int SaleId { get; set; }              // PK 
        public int? CustomerId { get; set; }         // FK -> Customers(CustomerId) NULLABLE 
        public string InvoiceNumber { get; set; }// = null!; // NVARCHAR(100) NOT NULL 
        public DateTime SaleDate { get; set; }       // DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
        public decimal TotalAmount { get; set; } = 0m; // DECIMAL(18,4) NOT NULL DEFAULT(0)
        public string PaymentMethod { get; set; }   // NVARCHAR(50) NULL 
        public string Notes { get; set; }           // NVARCHAR(1000) NULL 
        public int? CreatedBy { get; set; }          // UserId nullable 
        public DateTime CreatedAt { get; set; }      // DATETIME2 NOT NULL DEFAULT  SYSUTCDATETIME()
        public string Status { get; set; } = "Draft";//AR(50) NOT NULL DEFAULT('Draft')
    }
}
    
