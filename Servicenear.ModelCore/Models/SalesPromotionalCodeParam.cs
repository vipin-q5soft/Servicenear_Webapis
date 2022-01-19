using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SalesPromotionalCodeParam
    {

        public string PromotionalCode { get; set; }
        public bool IsDateChecked { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int SellerID { get; set; }
    }
}
