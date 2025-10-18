using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class WorkDetailModelForSMS
    {
        public string MobileModel { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNo { get; set; }
        public string BranchName { get; set; }
        public string PassCode { get; set; }
        public string JobNo { get; set; }
        public string ShopName { get; set; }
        public int JobBranchID { get; set; }
        public string SalesPosOrderId { get; set; }

        /// <summary>
        /// Work Description for Whatsapp
        /// </summary>
        public string WorkDescription { get; set; }

        /// <summary>
        /// Created On Date for Whatsapp
        /// </summary>
        public DateTime CreatedOn { get; set; }
    }
}
