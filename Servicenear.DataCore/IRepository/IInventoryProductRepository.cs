
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IInventoryProductRepository
    {
        Task<IEnumerable<CategoryModel>> GetCategories(SellerIDParam parm);
        Task<string> AddCategory(CategoryParam parm);
        Task<IEnumerable<ProductModel>> GetProducts(ProductSearchParam parm);
        Task<IEnumerable<ProductModel>> GetNewProducts(SellerIDParam parm);
        Task<IEnumerable<ProductModel>> GetFeaturedProducts(SellerIDParam parm);
        Task<IEnumerable<ProductModel>> GetTrendingProducts(SellerIDParam parm);
        Task<IEnumerable<ProductModel>> GetProductDetails(DeleteProductParam parm);
        Task<IEnumerable<ProductModel>> GetSellerWiseProducts(ProductParam parm);
        Task<string> UpdateProduct(UpdateProductParam parm);
        Task<string> AddProduct(ProductParam parm);
        Task<string> AddMultipleProduct(List<ProductParam> parm);
        //Task<int> InsertProductFromExcel(ProductNameParm parm);
        Task<string> DeleteProduct(DeleteProductParam parm);
        Task<string> UpdateProductImage(int ProductID, string ImageName);
        Task<InventoryDashbordModel> GetInventoryDashbord(SellerIDParam parm);
    }
}
