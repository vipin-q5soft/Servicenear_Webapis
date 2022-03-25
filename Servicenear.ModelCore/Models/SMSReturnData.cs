using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SMSReturnData
    {
        public string status { get; set; }
        public string campid { get; set; }
        public int count { get; set; }
        public int smslen { get; set; }
        public string date { get; set; }

    }
}
