using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class TodayUpdateReurnModel
    {
        public int ID {get;set;}
        public string WorkName { get; set; }
        public string ServiceDescription { get; set; }
        public string PreviousStatus { get; set; }
        public string CurrentStatus { get; set; }
    }
}
