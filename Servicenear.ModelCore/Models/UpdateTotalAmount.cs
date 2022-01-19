using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class UpdateTotalAmount
    {
        public float TotalAmount { get; set; }
        public int OrderID { get; set; }
        public int UpdatedBy { get; set; }
        public string PhoneNumber { get; set; }
        public int SellerID { get; set; }
    }
}
