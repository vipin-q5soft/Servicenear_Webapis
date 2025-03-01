using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class UserParamForIntegration : SellerAuthParam
    {
        public string FirstName { get; set; }
        public string MobileNo { get; set; }
        public int CreatedBy { get; set; }

    }
}
