
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class InventoryProductB : IInventoryProductB
    {
        readonly IInventoryProductRepository _inventoryRepo;
        
        public InventoryProductB(IInventoryProductRepository inventoryRepository)
        {
            _inventoryRepo = inventoryRepository;
        }

        public async Task<IEnumerable<CategoryModel>> GetCategories(SellerIDParam parm)
        {
            return await _inventoryRepo.GetCategories(parm);
        }
        public async Task<IEnumerable<ProductModel>> GetProducts(ProductSearchParam parm)
        {
            return await _inventoryRepo.GetProducts(parm);
        }
        public async Task<IEnumerable<ProductModel>> GetNewProducts(SellerIDParam parm)
        {
            return await _inventoryRepo.GetNewProducts(parm);
        }
        public async Task<IEnumerable<ProductModel>> GetFeaturedProducts(SellerIDParam parm)
        {
            return await _inventoryRepo.GetFeaturedProducts(parm);
        }
        public async Task<IEnumerable<ProductModel>> GetTrendingProducts(SellerIDParam parm)
        {
            return await _inventoryRepo.GetTrendingProducts(parm);
        }

        public async Task<string> AddCategory(CategoryParam parm)
        {

            return await _inventoryRepo.AddCategory(parm);
        }
        public async Task<string> AddProduct(ProductParam parm)
        {
            return await _inventoryRepo.AddProduct(parm);
        }
        public async Task<string> AddMultipleProduct(List<ProductParam> parm)
        {
            return await _inventoryRepo.AddMultipleProduct(parm);
        }
        //public async Task<int> InsertProductFromExcel(ProductNameParm parm)
        //{
        //    return await _inventoryRepo.InsertProductFromExcel(parm);
        //}

        public async Task<IEnumerable<ProductModel>> GetProductDetails(DeleteProductParam parm)
        {
            return await _inventoryRepo.GetProductDetails(parm);
        }
        public async Task<IEnumerable<ProductModel>> GetSellerWiseProducts(ProductParam parm)
        {
            return await _inventoryRepo.GetSellerWiseProducts(parm);
        }
        public async Task<string> UpdateProduct(UpdateProductParam parm)
        {
            return await _inventoryRepo.UpdateProduct(parm);
        }

        public async Task<string> DeleteProduct(DeleteProductParam parm)
        {
            return await _inventoryRepo.DeleteProduct(parm);
        }
        public async Task<string> UpdateProductImage(int ProductID, string ImageName)
        {
            return await _inventoryRepo.UpdateProductImage(ProductID, ImageName);
        }
        public async Task<InventoryDashbordModel> GetInventoryDashbord(SellerIDParam parm)
        {
            return await _inventoryRepo.GetInventoryDashbord(parm);
        }
       

    }
}
