using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class JobDetailsModel
    {
        public int JobId { get; set; }
        public decimal JobCost { get; set; }
        public bool IsPartial { get; set; }
    }
}
