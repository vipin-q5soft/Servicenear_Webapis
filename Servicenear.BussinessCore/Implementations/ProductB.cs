using Servicenear.BussinessCore.Interfaces;

using Servicenear.DataCore.IRepository;
using Servicenear.DataCore.Repository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class ProductB : IProductB
    {
        readonly IProductRepository _productRepo;
        
        public ProductB(IProductRepository productRepo)
        {

            _productRepo = productRepo;
        }
        //#region Products

      

        //public async Task<string> AddCategory(CategoryInsertParam parm)
        //{

        //    return await _productRepo.AddCategory(parm);
        //}
        //public async Task<string> UpdateCategory(CategoryUpdateParam parm)
        //{

        //    return await _productRepo.UpdateCategory(parm);
        //}
    
        //public async Task<string> UpdatePriceByItems(List<ProductPriceUpdateParam> parm)
        //{
        //    return await _productRepo.UpdatePriceByItems(parm);
        //}
        //public async Task<IEnumerable<ProductModel>> GetAllProducts(SellerIDParam parm)
        //{
        //    var products = await _productRepo.GetAllProducts(parm);
        //    return products;
        //}
       
        //public async Task<string> DeleteCategory(DeleteParam parm)
        //{
        //    return await _productRepo.DeleteCategory(parm);
        //}
        //#endregion
    }
}
