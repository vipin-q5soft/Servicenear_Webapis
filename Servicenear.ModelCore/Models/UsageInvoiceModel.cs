using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class UsageInvoiceModel
    {
        public string InvoiceDate { get; set; }
        public int BranchID { get; set; }
        public float TotalCount { get; set; }
        public string BranchName { get; set; }
        public string BillMessage { get; set; }
        public int CompanyCount { get; set; }
        public int ShopCount { get; set; }
        public int SMSUsed { get; set; }
        public string CreatedOn { get; set; }
        public float CompanyCost { get; set; }
        public int TotalCountFromStart { get; set; }
        public float ShopCost { get; set; }
        public float TotalCost { get; set; }
        public string BranchContact { get; set; }
    }
}