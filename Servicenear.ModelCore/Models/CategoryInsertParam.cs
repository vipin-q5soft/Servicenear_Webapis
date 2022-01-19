using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class CategoryInsertParam
    {
        public string ParentCategoryID { get; set; }
        public string Name { get; set; }
        public string ParentCategoryName { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public int SellerID { get; set; }
        public string Icon { get; set; }
    }
}
