using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    public class SaleItem
    {
        public int SaleItemId { get; set; }          // PK 
        public int SaleId { get; set; }              // FK -> Sales(SaleId ( 
        public int ProductId { get; set; }           // FK -> Products(ProductId ( 
        public int? BatchId { get; set; }            // FK -> Batches(BatchId) NULLABLE 
        public int Quantity { get; set; }            // INT NOT NULL 
        public decimal UnitPrice { get; set; }       // DECIMAL(18,4) NOT NULL 
        public decimal Discount { get; set; } = 0m;  // DECIMAL(18,4) NOT NULL DEFAULT(0 ( 
        public decimal Total { get; set; }           // DECIMAL(18,4) NOT NULL 
        public DateTime CreatedAt { get; set; }      // DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    }
}
    