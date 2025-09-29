using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyBillingIdParam : AppAuthParam
    {
        public int Id { get; set; }
        public int UserID { get; set; }
    }
}
