using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class BillHeaderModel
    {
        public string ShopName { get; set; }
        public string Address { get; set; }
        public string Place { get; set; }
        public string District { get; set; }
        public string PhoneNumber { get; set; }
        public string WhatsAppNumber { get; set; }
        public string TinNo { get; set; }
        public string RegName { get; set; }
        public string CustomerCare { get; set; }
        public string Email { get; set; }
        public string Extras { get; set; }
        public string Discount { get; set; }
        public string DiscountOnMRP { get; set; }
        public string Total { get; set; }
        public string GrandTotal { get; set; }
        public string BillDate { get; set; }
        public string BillNo { get; set; }
        public string ReturnedAmt { get; set; }
        public string CustomerName { get; set; }
        public string InvoiceType { get; set; }
        public string User { get; set; }
        public string Time { get; set; }
    }
}
