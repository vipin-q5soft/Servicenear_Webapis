using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class DeleteProductParam
    {
        public int ID { get; set; }
        public int UpdatedBy { get; set; }
        public int SellerID { get; set; }
    }
}
