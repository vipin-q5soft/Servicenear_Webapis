using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class BranchParamForThirdPartyBilling
    {
        public int BranchId { get; set; }
        public string BillForMonth { get; set; }
        public string BranchContact { get; set; }
        public string BranchName { get; set; }
        public int UserId { get; set; }
    }
}
