using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SellerIDParam:DateFilter
    {
        public int SellerID { get; set; }
        public int OrganisationID { get; set; }
        
    }
}
