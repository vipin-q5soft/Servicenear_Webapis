using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class StaffModel
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string ShopName { get; set; }
        public string PhoneNumber { get; set; }
        public string BranchName { get; set; }
        public string BranchID { get; set; }
        public string ShopID { get; set; }
        public string UserTypeID { get; set; }
        public string UserTypeName { get; set; }
        

        //Password should only sent from client to server not reverse
        //public string Password { get; set; }

    }
}
