using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ServicelistSummaryModel
    {
        public float TotalDeliveredCost { get; set; }
        public float TotalServiceCost { get; set; }
        public int TotalPartsQty { get; set; }
        public float TotalReturnedCost { get; set; }
        public float TotalCredit { get; set; }
    }
}
