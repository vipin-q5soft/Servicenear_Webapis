using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class UserPasswordParams
    {
        public string ID { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
