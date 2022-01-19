using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class CheckDateParam :Paging
    {
        public DateTime CheckDate { get; set; }
        public int BranchID { get; set; }
        public int UserID { get; set; }
        public new void FixUp()
        {
            base.FixUp();
        }
    }
}
