using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyRegistrationModel
    {
        public int OrderID { get; set; }
        public string BillNo { get; set; }
        public string OrderNumber { get; set; }
        public float BillAmount { get; set; }
    }
}
