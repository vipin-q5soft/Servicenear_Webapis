using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyTempKeyParam :AppAuthParam
    {
        public string OrderID { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }

        public string SellerUnique { get; set; }
        public string TempAuthKey { get; set; }= string.Empty;
    }
}
