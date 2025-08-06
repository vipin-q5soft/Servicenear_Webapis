using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ServiceListFilterParam : DateFilter
    {
        public string SellerUnique { get; set; }
        public bool IsShopWise { get; set; }
        public bool IsCustomerWise { get; set; }
        public bool IsCreditWise { get; set; }
        public string SearchKeyWord { get; set; }
        public int WorkId { get; set; }
        public int AssignedById { get; set; }
    }
}
