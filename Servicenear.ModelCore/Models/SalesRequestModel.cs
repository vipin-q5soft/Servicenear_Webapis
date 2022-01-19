using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class SalesRequestModel
    {
        public SalesRequestHeaderModel Header { get; set; }
        public IEnumerable<SalesRequestDetailsModel> Details { get; set; }
    }
}
