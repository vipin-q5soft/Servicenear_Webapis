using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SalesReportModel
    {
        public SalesReportHeader Header { get; set; }
        public IEnumerable<SalesDetailsReports> SalesDetails { get; set; }

    }
}
