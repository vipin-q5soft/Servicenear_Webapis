using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class CategoryUpdateParam
    {
        public int ID { get; set; }
        
        public int ParentCategoryID { get; set; }
        public string Name { get; set; }
        public string ParentCategoryName { get; set; }
        public string Description { get; set; }
        public int UpdatedBy { get; set; }
        public int SellerID { get; set; }
        public string Icon { get; set; }
    }
}
