using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ServicelistDataParam
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public int WorkId { get; set; }
        public float Advance { get; set; }
        public float ServiceCost { get; set; }
        public float PartsQty { get; set; }
        public float PartsCost { get; set; }
        public float TotalAmount { get; set; }
        public float Cash { get; set; }
        public float UPI { get; set; }
        public float Credit { get; set; }
        public string ThirdPartyOrderId { get; set; }
        public int CreatedBy { get; set; }
    }
}
