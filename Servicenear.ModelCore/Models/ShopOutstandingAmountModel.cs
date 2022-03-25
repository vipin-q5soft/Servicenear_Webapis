using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class ShopOutstandingAmountModel
    {
        public string BranchName { get; set; }
        public int ShopID { get; set; }
        public string Place { get; set; }
        public int NoOfJobs { get; set; }
        public float AccountAmount { get; set; }
        public float WorkOrderAmount { get; set; }
        public float DifferenceAmount { get; set; }
        public string AdminName { get; set; }
        public int ShopLedgerID { get; set; }

    }
}
