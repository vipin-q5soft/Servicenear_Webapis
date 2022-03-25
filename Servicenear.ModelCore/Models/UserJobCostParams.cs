using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class UserJobCostParams
    {
        public DataTable jobsList { get; set; }
        public string JobsListJson { get; set; }
        public string WorkDescription { get; set; }
        public string CustomerDescription { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public float ServiceCost { get; set; }
    }
}
