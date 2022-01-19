using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class SellerModel
    {
        public int ID { get; set; }
        public int OrganisationID { get; set; }
        public string organisationName { get; set; }
        public string ShopName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public int TotalOrders { get; set; }
        public float TotalSales { get; set; }
        public string State { get; set; }
        public int Pin { get; set; }
        public string PaymentMethods { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
       
    }
}
