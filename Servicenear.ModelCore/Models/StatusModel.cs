using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class StatusModel
    {
        public string ID { get; set; }
        public string Status { get; set; }
        public string CanMove { get; set; }
        public string SortOrder { get; set; }
        public bool CustomerShow { get; set; }
    }
}
