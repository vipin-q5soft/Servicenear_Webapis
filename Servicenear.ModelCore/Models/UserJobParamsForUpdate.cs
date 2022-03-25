using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
 public   class UserJobParamsForUpdate
    {
        public int JobID { get; set; }
        public int UserID { get; set; }
        public float JobCost { get; set; }
        public int UpdatedBy { get; set; }
        public string JobType { get; set; }
        public int BranchID { get; set; }
    }
}
