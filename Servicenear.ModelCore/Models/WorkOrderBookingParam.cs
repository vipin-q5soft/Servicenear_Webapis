using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class WorkOrderBookingParam
    {

        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Location { get; set; }
        public string DeviceType { get; set; }
        public string Manufacture { get; set; }
        public string PhoneModel { get; set; }
        public string WorkingConditions { get; set; }
        public string WorkCaption { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStaus { get; set; }
        public int BranchID { get; set; }

        public string BranchName { get; set; }

    }
}
