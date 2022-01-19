using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class PromotionalCodeParam
    {
        public string PromotionalCode { get; set; }
        public float DiscountPercentage { get; set; }
        public int SellerID { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }

     
    }
}
