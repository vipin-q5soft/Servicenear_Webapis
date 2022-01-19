using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class CompareOtpModel
    {
        public string PhoneNumber { get; set; }
        public string OTP { get; set; }
        public int  SellerID { get; set; }
    }
}
