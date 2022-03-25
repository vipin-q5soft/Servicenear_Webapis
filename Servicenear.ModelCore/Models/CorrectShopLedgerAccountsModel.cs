using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class CorrectShopLedgerAccountsModel:SecurityKeyParam
    {
		public int ShopLedgerID { get; set; }
		public float Amount { get; set; }
		public int ParentBranchID { get; set; }
		public int ShopID { get; set; }
		public int CreatedBy { get; set; }
		
	}
}
