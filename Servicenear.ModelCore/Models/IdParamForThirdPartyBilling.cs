using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class IdParamForThirdPartyBilling : SellerAuthParam
    {
        public int Id { get; set; }
        public int UserID { get; set; }
    }
}
