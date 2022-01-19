using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class OrganisatioSellerConnectionParam
    {
        public int OrganisationID { get; set; }
        public int SellerID { get; set; }
        public float SellingPercentage { get; set; }
        public int CreatedBy { get; set; }
    }
}
