using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class BranchWorkCountModel
    {
        public int RegisteredOnUnix { get; set; }
        public DateTime RegisteredOn { get; set; }
        public int BranchID { get; set; }
        public int TodayOrderCount { get; set; }
        public string BranchName { get; set; }
        public string ParentBranchName { get; set; }
        public int OrderCount { get; set; }
        public string Password { get; set; }
        public string Username { get; set; }
        public string IsShop { get; set; }
        public string Place { get; set; }
        public string BranchType { get; set; }
        public string BranchContact { get; set; }
        public string BranchAddress { get;set;}
        
}
}
