using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class PromotionalCodeReportHeader
    {
        public string PromotionalCode { get; set; }
        public float DiscountPercentage { get; set; }
        public float TotalAmount { get; set; }

        public string ValidityPeriod { get; set; }

    }
}
