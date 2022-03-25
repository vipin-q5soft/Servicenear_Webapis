using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SMSResponse
    {
        public string status { get; set; }
        public SMSReturnData data { get; set; }
    }
}
