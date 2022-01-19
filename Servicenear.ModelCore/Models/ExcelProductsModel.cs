using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class ExcelProductsModel
    {
        public string ItemName { get; set; }
        public string UnitName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Manufacture { get; set; }
        public float MRP { get; set; }
        public float UnitPrice { get; set; }
        public float Discount { get; set; }
        public string Image { get; set; }
        public int SellerID { get; set; }
    }
}
