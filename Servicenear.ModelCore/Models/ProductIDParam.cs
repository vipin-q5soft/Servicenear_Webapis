using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class ProductIDParam :DateFilter
    {
        public int ProductID { get; set; }
        public int OrganisationID { get; set; }
    }
}
