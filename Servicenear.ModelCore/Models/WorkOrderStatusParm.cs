using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class WorkOrderStatusParm
    {
        public string ID { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public string CustomerDescription { get; set; }
        public string MinServiceCost { get; set; }
        public string MaxServiceCost { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStatus { get; set; }
        public string UpdatedOn { get; set; }
        public string BranchID { get; set; }
        public string ServiceCost { get; set; }
        public string FinalCost { get; set; }
        public string CollectedPerson { get; set; }
        public string CollectedPersonNo { get; set; }
        public int TransferBranch { get; set; }
        public string TransferType { get; set; }
        public string BranchType { get; set; }
        public string PartsCost { get; set; }
        public string WarrantyData { get; set; }
        public float ApprovedAmount { get; set; }
        public float Cost { get; set; }
        public float Payment { get; set; }
        public float Discount { get; set; }
        public float Balance { get; set; }
        public string ChangeOnly { get; set; }
        public bool ISSMS { get; set; }
        
    }
}
