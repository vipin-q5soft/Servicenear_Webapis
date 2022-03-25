using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class DateFilter: Paging
    {
        public bool IsDateChecked { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }
}
