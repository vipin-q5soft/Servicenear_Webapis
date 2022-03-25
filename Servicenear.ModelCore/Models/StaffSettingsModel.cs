using Business.Shared.Security;
using System.Collections.Generic;

namespace Servicenear.ModelCore.Models
{
    public class StaffSettingsModel
    {
        public string Name { get; set; }
        public string UserType { get; set; }
        public string SettingsData { get; set; }
        public string PhoneNumber { get; set; }
        public string Username { get; set; }
        public string UserID { get; set; }
        internal string PrivilegeJson { get; set; }
        internal string StatusPrivilegeJson { get; set; }

        public Dictionary<UserFunctionality, bool> Functionalities { get; set; }
        public Dictionary<StatusFunctionality, bool> JobStatusPrivileges { get; set; }
    }
}
