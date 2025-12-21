using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }          // PK 
        public string Name { get; set; }   // NOT NULL 
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; } = true;   // BIT NOT NULL DEFAULT(1 ( 
        public DateTime CreatedAt { get; set; }
        // DATETIME2 NOT NULL DEFAULT 
        // SYSUTCDATETIME(
    }
}