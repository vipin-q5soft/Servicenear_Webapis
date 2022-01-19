using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class ProductReportBySellerModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int ItemCount { get; set; }
        public float TotalPrice { get; set; }
    }
}
