
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IInventoryOrderRepository
    {
        #region Order
        Task<string> GetBillNumber();
        Task<IEnumerable<OrderModel>> GetAllOrdersByUser(UserIDParam parm);
        Task<string> CreateOrderFromAdmin(AnonymousOrderDetails parm);
        Task<string> UpdateOrderTotalAmount(UpdateTotalAmount parm);
        Task<IEnumerable<OrderModel>> GetAllOrdersByDateWise(OrderSearchParam parm);
        Task<IEnumerable<OrderModel>> GetAllOrdersByStatus(OrderByStatusParam parm);
        Task<IEnumerable<OrderModel>> GetNonDeliveredOrders(Paging parm);
        Task<IEnumerable<DeliveryAddressModel>> GetDeliveryAddressByUser(UserIDParam parm);
        Task<IEnumerable<DeliveryAddressModel>> GetDeliveryAddressByID(UserAddressIDParam parm);
        Task<OrderEditModel> GetOrderDetails(DetailParam parm);
        Task<string> AddOrder(OrderParam parm);
        Task<string> CreateUserAddress(DeliveryAddressParam parm);
        Task<string> UpdateUserAddress(DeliveryAddressUpdateParam parm);
        Task<string> AddCartItemsOnCheckout(List<CartParam> CartParms);
        Task<string> InventoryAddCart(CartParam parm);
        Task<string> AddUsedDeviceCart(CartParam parm);
        Task<IEnumerable<OrderDetails>> GetUserCart(UserIDParam parm);
        Task<IEnumerable<OrderDetails>> GetJobBasedProducts(JobIDModel parm);
        Task<ProductsUsedCountModel> GetJobWiseProductsUsedCount(JobIDModel parm);
        Task<IEnumerable<UsedProductsListModel>> GetUsedProductsList(BranchParms parm);
        Task<int> GetUserCartCount(UserIDParam parm);
        Task<int> GetJobCartCount(JobIDModel parm);
        Task<string> InventoryUpdateCart(UpdateCartParam parm);
        Task<string> UpdateUsedDeviceCart(UpdateCartParam parm);
        Task<string> InventoryDeleteCart(DeleteParam parm);
        Task<string> DeleteUsedDviceCart(DeleteParam parm);
        Task<string> UpdateOrderStatus(ChangeOrderStatus parm);
        Task<IEnumerable<OrderDetails>> GetUsedDeviceCart(JobIDModel parm);
        Task<OrderEditModel> GetOrderDetailsByOrder(OrderHeaderIDModel parm);
        Task<int> GetUserIDByUsername(UserExcistParam parm);
        #endregion
    }
}
