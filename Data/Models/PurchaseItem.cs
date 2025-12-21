using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    public class PurchaseItem
    {

        public int PurchaseItemId { get; set; }      // PK 
        public int PurchaseId { get; set; }          // FK -> Purchases(PurchaseId ( 
        public int ProductId { get; set; }           // FK -> Products(ProductId ( 
        public int? BatchId { get; set; }            // FK -> Batches(BatchId) NULLABLE 
        public int Quantity { get; set; }            // INT NOT NULL 
        public decimal UnitCost { get; set; }        // DECIMAL(18,4) NOT NULL 
        public decimal Total { get; set; }           // DECIMAL(18,4) NOT NULL 
        public DateTime CreatedAt { get; set; }      // DATETIME2 NOT NULL DEFAULT  SYSUTCDATETIME
    }
   
}
   

   
