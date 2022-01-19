using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class InsertBannerImageParam
    {
     
        public string BannerFor { get; set; }
        
        public int SellerID { get; set; }
        public int CreatedBy { get; set; }
        public string ImageStr { get; set; }
    }
}
