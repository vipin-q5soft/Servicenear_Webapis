using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class InventoryDashbordModel
    {
        public ProductCountModel ProductCount { get; set; }
        public PurchaseCountModel PurchaseCount { get; set; }
        public PurchaseCountModel ThisMonthPurchaseCount { get; set; }
        public PurchaseCountModel ThisYearPurchaseCount { get; set; }
        public int VenderCount { get; set; }
        public int CategoriesCount { get; set; }
        public int ExternalSalesCount {get;set;}
        public int JobWiseSalesCunt { get; set; }
    }
}
