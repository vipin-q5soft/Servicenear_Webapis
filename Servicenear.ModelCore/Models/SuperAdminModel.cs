using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class SuperAdminModel
    {
        public string Name { get; set; }
        public string SuperAdminName { get; set; }
        public int CurrentUserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string SuperAdminUsername { get; set; }
        public string SuperAdminPassword { get; set; }
        public int BranchID { get; set; }

    }
}
