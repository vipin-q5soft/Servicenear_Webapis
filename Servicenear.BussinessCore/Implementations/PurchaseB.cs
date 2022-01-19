using Ecommerse.BussinessCore.Interfaces;
using Ecommerse.DataCore.IRepository;
using Ecommerse.Model.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.BussinessCore.Implementations
{
    public class PurchaseB : IPurchaseB
    {
        private readonly IPurchaseRepository _purchaseRepo;
        public PurchaseB(IPurchaseRepository purchaseRepo)
        {

            _purchaseRepo = purchaseRepo;
        }




        #region Purchase
        public async Task<IEnumerable<PurchaseHeaderModel>> GetPurchases(BranchIDParam parm)
        {
            return await _purchaseRepo.GetPurchases(parm);
        }
        public async Task<PurchaseModel> GetPurchaseDetailsByID(PurchaseIDParam parm)
        {
            return await _purchaseRepo.GetPurchaseDetailsByID(parm);
        }
        public async Task<string> SavePurchaseDetails(PurchaseParam parm)
        {
            return await _purchaseRepo.SavePurchaseDetails(parm);
        }
        public async Task<string> UpdatePurchaseDetails(PurchaseUpdateParam parm)
        {
            return await _purchaseRepo.UpdatePurchaseDetails(parm);
        }

        public async Task<string> UpdateProductStock(UpdateStockParam parm)
        {
            return await _purchaseRepo.UpdateProductStock(parm);
        }
        #endregion
    }
}
