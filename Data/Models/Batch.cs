using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    public class Batch
    {
        public int BatchId { get; set; }             // PK 
        public int ProductId { get; set; }           // FK -> Products(ProductId ( 
        public string BatchNumber { get; set; } //= null!; // NVARCHAR(150) NOT NULL 
        public int? WarehouseId { get; set; }        // FK -> Warehouses(WarehouseId)  NULLABLE
        public int Quantity { get; set; } = 0;       // INT NOT NULL DEFAULT(0 ( 
        public int AvailableQuantity { get; set; }   // computed persisted in DB (Quantity) - fill from SELECT if needed
        public DateTime ExpiryDate { get; set; }     // DATE NOT NULL 
        public DateTime? ReceivedDate { get; set; }  // DATE NULL 
        public DateTime CreatedAt { get; set; }      // DATETIME2 NOT NULL DEFAULT  SYSUTCDATETIME()
    }
}

