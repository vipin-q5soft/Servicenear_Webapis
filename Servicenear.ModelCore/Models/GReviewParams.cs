using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    [Serializable]
    public class GReviewParams 
    {
        public string CustomerMobile { get; set; }
        public int BranchId { get; set; }
        public string CustomerName { get; set; }
        public string BranchName { get; set; }
        public string ReviewConfig { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string JobNumber { get; set; }
    }
}
