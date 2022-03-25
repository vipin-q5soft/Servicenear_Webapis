using Framework.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class BranchParams
    {
        public int ID { get; set; }
        public int CompanyID { get; set; }
        public string Name { get; set; }
        public string ShopName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public int BranchID { get; set; }
        public string Place { get; set; }
        public string BranchCode { get; set; }
        public int CreatedBy { get; set; }
        public int StaffID { get; set; }
        public void Validate()
        {
            if (string.IsNullOrEmpty(ShopName))
                throw new DomainException("Shop name is required");
            if (BranchID < 1)
                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                    throw new DomainException("Username and password is required");
        }
    }
}
