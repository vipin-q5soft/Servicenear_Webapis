using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class PollutionSMSModel
    {
        public int PollutionID { get; set; }
        public string PhoneNumber { get; set; }
        public string VehicleNumber { get; set; }
        public string DueDate { get; set; }
    }
}
