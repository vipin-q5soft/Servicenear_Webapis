using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
   public class CategoryModel
    {
        public int ID { get; set; }
        public string CategoryName { get; set; }
        public string Icon { get; set; }
        public int SellerID { get; set; }
        public string ParentCategoryName { get; set; }
        public int ParentCategoryID { get; set; }

    }
}
