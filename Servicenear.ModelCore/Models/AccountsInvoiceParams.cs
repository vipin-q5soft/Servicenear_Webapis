using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class AccountsInvoiceParams
    {
        public int ID { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string JobIDS { get; set; }
        public string JobDetails { get; set; }
        public int BranchID { get; set; }
        public int ShopID { get; set; }
        public int CreatedBy { get; set; }



    }
}
