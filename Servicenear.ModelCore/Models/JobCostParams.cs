using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public   class JobCostParams
    {
        public int JobID { get; set; }
        
        public int BranchID { get; set; }
        public string WorkDescription { get; set; }
        public string CustomerDescription { get; set; }
        
        public int UpdatedBy { get; set; }
        public float ServiceCost { get; set; }
        public List<UserWiseJobParams> userJobCost { get; set; }

    }
}
