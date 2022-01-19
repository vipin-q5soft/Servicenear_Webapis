using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class UserModel
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MobileNo { get; set; }
        public string Location { get; set; }
        public string Email { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int NumberOfOrders { get; set; }

        public int SellerID { get; set; }
        public string UserType { get; set; }
        public bool IsActive { get; set; }
        public string Lastorderdate { get; set; }
        public string UserName { get; set; }

    }
}
