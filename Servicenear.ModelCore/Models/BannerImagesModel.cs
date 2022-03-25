using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
   public class BannerImagesModel
    {
        public string ImagePath { get; set; }
        public string ImageFor { get; set; }
        public bool LimitedForBranch { get; set; }
        public int BranchID { get; set; }
        public string EventConfig { get; set; }
        public string Priority { get; set; }
        public int EventID { get; set; }
        public string EventName { get; set; }
        public string EventValidityType { get; set; }
        public long ValidityFrom { get; set; }
        public long ValidityTo { get; set; }
        private string Status { get; set; }
    }
}
