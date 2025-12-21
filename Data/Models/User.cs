using PharmaManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{



    public class User
    {
        public int UserId { get; set; }              // PK 
        public string Username { get; set; }// = null!; // NOT NULL UNIQUE 
        public byte[] PasswordHash { get; set; } //= null!; // VARBINARY(512) NOT NULL 
        public byte[] PasswordSalt { get; set; }// = null!; // VARBINARY(256) NOT NULL 
        public int RoleId { get; set; }              // FK -> Roles(RoleId ( 
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; } = true;   // BIT NOT NULL DEFAULT(1 ( 
        public DateTime CreatedAt { get; set; }// = //SYSUTCDATETIME()    // DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
        public DateTime? UpdatedAt { get; set; }     // DATETIME2 NULL 
    }
}
