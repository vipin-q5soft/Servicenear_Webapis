using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class ExpressJobReturnModel
    {
        public string BranchName { get; set; }
        public bool WhatsAppApiEnabled { get; set; }
        public string Place { get; set; }
        public string ContactNo { get; set; }
        public string PassCode { get; set; }
        public string JobNo { get; set; }
    }
}
