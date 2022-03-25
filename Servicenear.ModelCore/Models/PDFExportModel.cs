using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class PDFExportModel
    {
        public int BranchID { get; set; }
        public string ReportType { get; set; }
        public string StatusType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
