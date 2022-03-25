using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class IncomeListModel
    {
        public decimal Amount { get; set; }
        public string JobsIDs { get; set; }
        public string JobDetails { get; set; }
        public string BranchName { get; set; }
        public string CollectedBy { get; set; }
        public string BranchID { get; set; }
        public DateTime CollectedOn { get; set; }
        public string AdminName { get; set; }
    }
}
