using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class OrderByStatusParam:Paging
    {
        /// <summary>
        /// Parameter Status
        /// eg 1 : "Delivered"
        /// eg 2 : "Delivered,Created"
        /// </summary>
        public string Status { get; set; }
        public int SellerID { get; set; }
        public int OrganisationID { get; set; }

    }
}
