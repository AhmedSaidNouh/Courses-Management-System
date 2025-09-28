using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Shared;

namespace Ums.DAL.Models
{
    public class Student:BaseEntity
    {
        
     
      public  string FName { get; set; } = null!;
        public  string LName { get; set; } = null!;
        public string Email { get; set; } = null!;


    }
}
