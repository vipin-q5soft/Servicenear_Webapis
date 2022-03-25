using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class AnalysticsModel
    {

        public int BranchID { get; set; }
        public DateTime RegisteredOn { get; set; }
        public int TodayOrderCount { get; set; }
        public int OrderCount { get; set; }
        public int CompanyOrderCount { get; set; }
        public int TotalSMSCount { get; set; }
        public string BranchName { get; set; }
        public string ContactNo { get; set; }
        public string AccountType { get; set; }
        public string Place { get; set; }
        public DateTime LastJobEntered { get; set; }
        public int SelectedMonthOrderCount { get; set; }
        public int SelectedMonthShopOrderCount { get; set; }
        public int SelectedMonthCompanyOrderCount { get; set; }
        public int SelectedMonthSMSCount { get; set; }
    }
}
