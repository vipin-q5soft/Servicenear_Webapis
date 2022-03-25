using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class UpdateCartParam
    {
        public int ID { get; set; }
        public int JobId { get; set; }
        public int ProductID { get; set; }
        public float Price { get; set; }
        public int Quantity { get; set; }
        public int PreviousQuantity { get; set; }
        public int UpdatedBy { get; set; }

        public int SellerID { get; set; }
    }
}
