using PharmaManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data.Models
{
    
    public class Role
    {
    public int RoleId { get; set; }              // PK 
        public string Name { get; set; }  // NOT NULL UNIQUE 
    public string Description { get; set; }     // NULLABLE 
  

    }
}
