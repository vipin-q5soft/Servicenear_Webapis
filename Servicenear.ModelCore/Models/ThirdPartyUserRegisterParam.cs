using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyUserRegisterParam : SellerAuthParam
    {
        public string SellerUUID { get; set; }
        public string FirstName { get; set; }
        public string MobileNo { get; set; }
        public string UserType { get; set; }
    }
}
