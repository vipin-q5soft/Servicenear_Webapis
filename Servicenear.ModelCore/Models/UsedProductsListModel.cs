using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class UsedProductsListModel
    {
        public int JobId { get; set; }
        public string JobNumber { get; set; }
        public string Username { get; set; }
        public DateTime CreatedOn { get; set; }
        public double TotalPrice { get; set; }
        public int TotalNoOfProduct { get; set; }
    }
}
