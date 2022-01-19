using Business.Shared.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class BranchUserModel
    {
        public string UserType { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string UserID { get; set; }
        public string Designation { get; set; }

        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string BranchID { get; set; }
        public string BranchName { get; set; }

        public bool IsAdmin { get; set; }
        internal string PrivilegeJson { get; set; }
        internal string StatusPrivilegeJson { get; set; }



        public Dictionary<UserFunctionality, bool> Features { get; set; }
        public Dictionary<StatusFunctionality, bool> JobStatusPrivileges { get; set; }
    }
}
