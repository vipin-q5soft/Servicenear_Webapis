using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ServicenearBillModel
    {
        public string BillForMonth { get; set; }
        public float BillAmount { get; set; }
        public bool IsPaid { get; set; }

    }
}
