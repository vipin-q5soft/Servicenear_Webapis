using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class CartParam
    {
     
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public float Price { get; set; }
        public int Quantity { get; set; }
        public int CreatedBy { get; set; }
        public int SellerID { get; set; }
        public int OrganisationID { get; set; }
    }
}
