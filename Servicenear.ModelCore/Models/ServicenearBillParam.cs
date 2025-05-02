using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ServicenearBillParam
    {
        public int BranchId { get; set; }

        public string BillForMonth { get; set; }
        public float BillAmount { get; set; }
        public float Discount { get; set; }
        public string ThirdPartyId { get; set; }
        public int CreatedBy { get; set; }
        public string BillDetails { get; set; }
    }
}
