using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class UpdateUserParam
    {
        public int ID { get; set; }
        public string SSDToken { get; set; }
        public int OrganisationID { get; set; }
        public string Email { get; set; }
        public int UpdatedBy { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MobileNo { get; set; } 
        public string Location { get; set; }
    }
}
