using Ecommerse.Model.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.DataCore.IRepository
{
  public  interface IPurchaseRepository
    {
        #region Purchase
        Task<IEnumerable<PurchaseHeaderModel>> GetPurchases(BranchIDParam parm);
        Task<PurchaseModel> GetPurchaseDetailsByID(PurchaseIDParam parm);
        Task<string> SavePurchaseDetails(PurchaseParam parm);
        Task<string> UpdatePurchaseDetails(PurchaseUpdateParam parm);
        Task<string> UpdateProductStock(UpdateStockParam parm);
        #endregion
    }
}
