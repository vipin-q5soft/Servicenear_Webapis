using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class MonthlyCreditLimitParam:SecurityKeyParam
    {
        public int BranchId { get; set; }
        public int MonthlyCreditLimit { get; set; }
    }
}
