using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class BranchProfileEdit
    {
        public int ID { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string BranchAddress { get; set; }
        public string SMSNumber { get; set; }
        public string Place { get; set; }
        public string District { get; set; }
        public string CustomerCare { get; set; }
        public string AdminName { get; set; }
        public string Username { get; set; }

        public int UpdatedBy { get; set; }
    }
}
