using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class BranchStatusChangeParam:SecurityKeyParam
    {
        public int FromBranch { get; set; }
        public int ToBranch { get; set; }

    }
}
