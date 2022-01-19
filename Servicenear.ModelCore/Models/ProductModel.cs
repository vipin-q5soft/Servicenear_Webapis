using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ProductModel
    {
        public int ID { get; set; }
        public string ProductName { get; set; }
        public int UnitPrice { get; set; }
        public int MRP { get; set; }
        public int Discount { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public IEnumerable<GalleryModel> Images { get; set; }
        public string CustomDetails { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int CategoryID { get; set; }
        public int OrganisationID { get; set; }
        public int SellerID { get; set; }
        public string CategoryName { get; set; }
        public string SellerName { get; set; }
        public string UnitName { get; set; }
        public bool IsMandatory { get; set; }
        public bool OutOfStock { get; set; }
        public bool Disabled { get; set; }
        public int TotalOrdered { get; set; }
        public int DrugIndex { get; set; }
        public string ItemVariants { get; set; }
        public int VariantGroup { get; set; }
    }
}
