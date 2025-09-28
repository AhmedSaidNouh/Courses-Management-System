using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Shared;

namespace Ums.DAL.Models
{
    public class Course:BaseEntity
    {
        public string Name { get; set; } = null!;
    }
}
