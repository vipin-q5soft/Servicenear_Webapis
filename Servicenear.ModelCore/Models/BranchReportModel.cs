using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
   public class BranchReportModel
    {
            public long branchkey { get; set; }
            public string BranchName{ get; set; }
            public string Place{ get; set; }
            public string ContactNo { get; set; }
            public long MonthlyUsage{ get; set; }
            public long MonthlyAvg{ get; set; }
            public DateTime LastJobEnteredDate{ get; set; }
            public DateTime registereddate{ get; set; }
            public Boolean PaidUser { get; set; }
            public long LastPaidDate{ get; set; }
            public long TodaysWorkOrder{ get; set; }
            public  long TotalEnteredCount{ get; set; }
            public Boolean IsShop{ get; set; }
            public string Username{ get; set; }
            public string Password{ get; set; }
    }
}
