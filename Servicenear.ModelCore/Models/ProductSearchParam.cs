using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class ProductSearchParam:Paging
    {
        public int CategoryID { get; set; }
        public string Keyword { get; set; }
        public int SellerID { get; set; }
        public string ProductsFor { get; set; }
        public int OrganisationID { get; set; }
        public string DrugIndex { get; set; }
    }
}
