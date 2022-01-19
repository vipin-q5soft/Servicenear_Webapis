using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SellerDashboardModel
    {
        public float TotalTransaction { get; set; }
        public int TotalProducts { get; set; }
        public int TotalProductsSold { get; set; }
        public int UsersCount { get; set; }

    }
}
