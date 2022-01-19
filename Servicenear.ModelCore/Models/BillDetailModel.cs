using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class BillDetailModel
    {
        public string ItemName { get; set; }
        public string Qty { get; set; }
        public string Price { get; set; }
        public string Total { get; set; }
        public string Discount { get; set; }
        public string MRP { get; set; }
        public string VatP { get; set; }
        public string VatAmt { get; set; }
    }
}
