using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
  public  class ChangePasswordParam
    {
        public int UserId { get; set; }
        public string Password { get; set; }
        public string OldPassword { get; set; }
        public int UpdatedBy { get; set; }
    }
}
