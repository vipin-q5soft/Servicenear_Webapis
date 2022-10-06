using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ShopOutstandingCheckModel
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
