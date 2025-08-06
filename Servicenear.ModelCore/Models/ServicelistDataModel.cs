using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ServicelistDataModel
    {

        public int BranchId { get; set; }
        public int WorkId { get; set; }

        public float Advance { get; set; }
        public float ServiceCost { get; set; }
        public int PartsQty { get; set; }
        public float PartsCost { get; set; }
        public float TotalAmount { get; set; }
        public float Cash { get; set; }
        public float UPI { get; set; }
        public float Credit { get; set; }
        public string ThirdPartyOrderId { get; set; }
        public string CustomerName { get; set; }
        public string WorkCode { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStatus { get; set; }
        public string AssignedUser { get; set; }
        public string ShopName { get; set; }
        public string CreatedOn { get; set; }
        public string WorkCreatedDate { get; set; }
        public string WorkCompletedDate { get; set; }
        public string WorkDeliveredDate { get; set; }
    }
}
