using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class UploadImageParam
    {
       

        public int GalleryID { get; set; }
        public int ProductID { get; set; }
        public string ImageStr { get; set; }
        public int SellerID { get; set; }
        public int CreatedBy { get; set; }
        public bool DefaultImage { get; set; }
        public string ImageType { get; set; }
    }

}
