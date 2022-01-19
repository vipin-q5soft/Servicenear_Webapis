using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Servicenear.ModelCore.Models
{
    [Serializable]
    public class WorkOrderUpdatedQueue : InsertWorkOrderQueue
    {
        public string BranchName { get; set; }
        public string WorkStatus { get; set; }
        

        public void Validate()
        {
            if (string.IsNullOrEmpty(WorkStatus))
                throw new ArgumentException("Work status is empty");

            if(!IsValid())
            {
                throw new ArgumentException("Mobile number or details are invalid");
            }
        }
    }
}
