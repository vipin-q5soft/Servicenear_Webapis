using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class JobReportModel
    {
       public string ModelName { get; set; }
         public string WorkDescription { get; set; }
        public DateTime CreatedOn { get; set; }
        public string WorkStatus { get; set; }
        public long BranchID { get; set; }
        public long CollectedPerson { get; set; }
        public long AssignedUserID { get; set; }
        public long  CreatedBy { get; set; }
    }
}
