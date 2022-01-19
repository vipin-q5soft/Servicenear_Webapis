using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class TodayUpdatesModel
    {
        public int ID { get; set; }
        public string Manufacture { get; set; }
        public string PreviousColour { get; set; }
        public string StatusColour { get; set; }
        public string CurrentColour { get; set; }
        public string ModelName { get; set; }
        public string WorkStatus { get; set; }
        public string WorkCode { get; set; }
        public string ServiceDescription { get; set; }
        public string PreviousStatus { get; set; }
        public string CurrentStatus { get; set; }
    }
}
