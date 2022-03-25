using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class PasscodeParams
    {
        public string ID { get; set; }
        public string Password { get; set; }
        public string NewPinNumber { get; set; }
        public string BranchID { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
