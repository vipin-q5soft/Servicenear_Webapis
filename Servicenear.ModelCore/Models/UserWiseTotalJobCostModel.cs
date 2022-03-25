using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public  class UserWiseTotalJobCostModel
    {
	public int	TotalJobCount { get; set; }
		public int TotalPendingJobCount { get; set; }
		public float TotalJobCost { get; set; }
		public float TotalJobCostPaid { get; set; }
		public float TotalJobCostToPay { get; set; }
		public string Username { get; set; }
		public string Name { get; set; }
		public int UserID { get; set; }
	}
}
