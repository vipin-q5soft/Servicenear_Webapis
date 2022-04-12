using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class JobRepoertParam
    {
        public long CreatedBy { get; set; }
        public long Assignedto { get; set; }
        public string WorkStatus { get; set; }
        public string startdate { get; set; }
        public string enddate { get; set; }

       
    }
}
