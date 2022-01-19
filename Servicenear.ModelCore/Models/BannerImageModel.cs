using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class BannerImageModel
    {
        public int ID { get; set; }
        public string BannerImage { get; set; }
        public string BannerFor { get; set; }
        public int SellerID { get; set; }
        public int CreatedBy { get; set; }

    }
}
