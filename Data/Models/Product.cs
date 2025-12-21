using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    public class Product
    {
        public int ProductId { get; set; }           // PK 
        public string Code { get; set; }// = null!;    // NVARCHAR(50) NOT NULL, UNIQUE 
        public string Name { get; set; }// = null!;    // NVARCHAR(300) NOT NULL 
        public string GenericName { get; set; }     // NVARCHAR(300) NULL 
        public decimal UnitCost { get; set; } = 0m;  // DECIMAL(18,4) NOT NULL DEFAULT(0 ( 
        public decimal SellingPrice { get; set; } = 0m; // DECIMAL(18,4) NOT NULL  DEFAULT(0)
        public int ReorderLevel { get; set; } = 0;   // INT NOT NULL DEFAULT(0)
        public bool IsActive { get; set; } = true;   // BIT NOT NULL DEFAULT(1) 
        public DateTime CreatedAt { get; set; }      // DATETIME2 NOT NULL DEFAULT  SYSUTCDATETIME()
        public DateTime? UpdatedAt { get; set; }// DATETIME2 NULL 
    }


}
