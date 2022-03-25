using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class AnalyserParams:DateFilter
    {
        public DateTime ToDay { get; set; }
        public string AuthKey { get; set; }
        public int UserID { get; set; }
    }
}
