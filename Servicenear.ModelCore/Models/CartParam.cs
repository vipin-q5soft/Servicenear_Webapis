using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class CartParam
    {
        public int BranchID { get; set; }
        public int JobId { get; set; }
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public float Price { get; set; }
        public int Quantity { get; set; }
        public int CreatedBy { get; set; }
        public string JobNumber { get; set; }
        public string Username { get; set; }
        public bool DirectOrder { get; set; }
        public bool IsUsedDevice { get; set; }
        public int SellerID { get; set; }
    }
}
