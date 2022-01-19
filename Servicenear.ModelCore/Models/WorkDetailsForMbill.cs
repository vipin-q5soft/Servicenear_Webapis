using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
 public   class WorkDetailsForMbill
    {
     public string   Manufacture { get; set; }
        public float AdvanceServiceCost { get;set;}
        public float MaxServiceCost { get; set; }
        public float ServiceCost { get; set; }
        public string ContactPerson { get; set; }
        public string DeliveryDate { get; set; }
        public string ContactNo { get; set; }
        public string WorkCode { get; set; }
        public string ID { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStatus { get; set; }
        public string ServiceDescription { get; set; }
        public string CustomerDescription { get; set; }
        public string TrackStatus { get; set; }
        public string TrackDate { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchPlace { get; set; }
        public string Accessories { get; set; }

    }
}
