using Business.Shared.Security;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Servicenear.ModelCore.Models
{
    public class StaffMaster
    {
        public string ID { get; set; }
        public string Name { get; set; }
        //public string UserType { get; set; }
        public string Designation { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string BasicSalary { get; set; }
        public string BranchID { get; set; }
        public string CreatedBy { get; set; }
        public int UserID { get; set; }
        public string SalesPosId { get; set; }
        public Dictionary<UserFunctionality, bool> Features { get; set; }
        public Dictionary<StatusFunctionality, bool> JobStatusPrivileges { get; set; }

        public string UserPrivilages { get; set; }


        public void Validate()
        {
            if (string.IsNullOrEmpty(Username))
                throw new ValidationException("Username is required");

            if (!Features.Any())
                throw new ValidationException("Functionalites are empty");
        }
    }
}
