using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class SellerIDWithPaging:Paging
    {
        public int SellerID { get; set; }
        public int OrganisationID { get; set; }

        public bool ForAdmin { get; set; }

    }
}
