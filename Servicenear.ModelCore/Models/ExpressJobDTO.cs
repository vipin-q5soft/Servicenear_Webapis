using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public   class ExpressJobDTO
    {
       
        public string BranchID { get; set; }
        public string CreatedBy { get; set; }
        public string Manufacture { get; set; }
        public string WorkCaption { get; set; }
        public string IMEI { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNo { get; set; }
        public string MaxServiceCost { get; set; }
        public string BranchType { get; set; }

        public string DeviceType { get; set; }
        public void Validate()
        {
            if (string.IsNullOrEmpty(Manufacture))
                throw new ArgumentNullException(Manufacture);

            if (string.IsNullOrEmpty(IMEI))
                throw new ArgumentNullException(IMEI);
        }
    }
}
