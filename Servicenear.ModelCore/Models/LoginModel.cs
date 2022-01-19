using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class LoginModel
    {
        public int ID { get; set; }
        public string UserID { get; set; }
        public string UserName { get; set; }
        //public string yes_no { get; set; }
        public string Password { get; set; }
        public string UserType { get; set; }
        public string SellerID { get; set; }
        public string Logo { get; set; }
        public int OrganisationID { get; set; }
    }
}
