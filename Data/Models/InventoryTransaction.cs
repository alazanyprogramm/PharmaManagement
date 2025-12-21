using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    //namespace PharmaManagement.WinForms.Data.Models

    public class InventoryTransaction
    {
        public long InventoryTransactionId { get; set; } // BIGINT PK 
        public int ProductId { get; set; }               // FK -> Products(ProductId ( 
        public int BatchId { get; set; }                // FK -> Batches(BatchId) NULLABLE 
        public int WarehouseId { get; set; }            // FK -> Warehouses(WarehouseId) NULLABLE
        public string TransactionType { get; set; }// = null!; // NVARCHAR(50) NOT NULL 
        public string ReferenceType { get; set; }       // NVARCHAR(50) NULL 
        public int? ReferenceId { get; set; }            // INT NULL (PurchaseId or SaleId or custom)
        public int QuantityDelta { get; set; }           // INT NOT NULL (+ve in, -ve out ( 
        public int BalanceAfter { get; set; }           // INT NULL 
        public DateTime TransactionDate { get; set; }    // DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
        public int CreatedBy { get; set; }              // UserId nullable 
        public string Note { get; set; }     // NVARCHAR(1000) NULL 
    }

}
