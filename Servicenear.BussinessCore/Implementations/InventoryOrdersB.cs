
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
    public class InventoryOrdersB :IInventoryOrderB
    {
        readonly IInventoryOrderRepository _orderRepo;
        
        public InventoryOrdersB(IInventoryOrderRepository orderRepository)
        {
            _orderRepo = orderRepository;
        }
        #region Orders
        public async Task<string> GetBillNumber()
        {
            return await _orderRepo.GetBillNumber();
        }
        public async Task<string> CreateOrderFromAdmin(AnonymousOrderDetails param)
        {
            return await _orderRepo.CreateOrderFromAdmin(param);
        }
        public async Task<IEnumerable<OrderModel>> GetAllOrdersByUser(UserIDParam parm)
        {
            return await _orderRepo.GetAllOrdersByUser(parm);
        }
        public async Task<IEnumerable<OrderModel>> GetAllOrdersByDateWise(OrderSearchParam parm)
        {
            return await _orderRepo.GetAllOrdersByDateWise(parm);
        }
        public async Task<IEnumerable<OrderModel>> GetAllOrdersByStatus(OrderByStatusParam parm)
        {
            return await _orderRepo.GetAllOrdersByStatus(parm);
        }
        public async Task<IEnumerable<OrderModel>> GetNonDeliveredOrders(Paging parm)
        {
            return await _orderRepo.GetNonDeliveredOrders(parm);
        }
        public async Task<IEnumerable<DeliveryAddressModel>> GetDeliveryAddressByUser(UserIDParam parm)
        {
            return await _orderRepo.GetDeliveryAddressByUser(parm);
        }
        public async Task<IEnumerable<DeliveryAddressModel>> GetDeliveryAddressByID(UserAddressIDParam parm)
        {
            return await _orderRepo.GetDeliveryAddressByID(parm);
        }
        public async Task<OrderEditModel> GetOrderDetails(DetailParam parm)
        {
            return await _orderRepo.GetOrderDetails(parm);
        }
        public async Task<IEnumerable<OrderDetails>> GetUserCart(UserIDParam parm)
        {
            return await _orderRepo.GetUserCart(parm);
        }
        public async Task<IEnumerable<OrderDetails>> GetJobBasedProducts(JobIDModel parm)
        {
            return await _orderRepo.GetJobBasedProducts(parm);
        }
        public async Task<ProductsUsedCountModel> GetJobWiseProductsUsedCount(JobIDModel parm)
        {
            return await _orderRepo.GetJobWiseProductsUsedCount(parm);
        }
        public async Task<IEnumerable<UsedProductsListModel>> GetUsedProductsList(BranchParms parm)
        {
            return await _orderRepo.GetUsedProductsList(parm);
        }
        public async Task<int> GetUserCartCount(UserIDParam parm)
        {
            return await _orderRepo.GetUserCartCount(parm);
        }

        public async Task<int> GetJobCartCount(JobIDModel parm)
        {
            return await _orderRepo.GetJobCartCount(parm);
        }
        public async Task<string> AddCartItemsOnCheckout(List<CartParam> parm)
        {
            return await _orderRepo.AddCartItemsOnCheckout(parm);
        }
        public async Task<string> InventoryAddCart(CartParam parm)
        {
            return await _orderRepo.InventoryAddCart(parm);
        }

        public async Task<string> AddUsedDeviceCart(CartParam parm)
        {
            return await _orderRepo.AddUsedDeviceCart(parm);
        }

        public async Task<string> UpdateUsedDeviceCart(UpdateCartParam parm)
        {
            return await _orderRepo.UpdateUsedDeviceCart(parm);
        }
        public async Task<string> InventoryUpdateCart(UpdateCartParam parm)
        {
            return await _orderRepo.InventoryUpdateCart(parm);
        }
        public async Task<string> AddOrder(OrderParam parm)
        {
            return await _orderRepo.AddOrder(parm);
        }

        public async Task<string> CreateUserAddress(DeliveryAddressParam parm)
        {
            return await _orderRepo.CreateUserAddress(parm);
        }
        public async Task<string> UpdateUserAddress(DeliveryAddressUpdateParam parm)
        {
            return await _orderRepo.UpdateUserAddress(parm);
        }
        public async Task<string> InventoryDeleteCart(DeleteParam parm)
        {
            return await _orderRepo.InventoryDeleteCart(parm);
        }
        public async Task<string> DeleteUsedDviceCart(DeleteParam parm)
        {
            return await _orderRepo.DeleteUsedDviceCart(parm);
        }
        public async Task<string> UpdateOrderStatus(ChangeOrderStatus parm)
        {
            return await _orderRepo.UpdateOrderStatus(parm);
        }
        public async Task<string> UpdateOrderTotalAmount(UpdateTotalAmount parm)
        {
            return await _orderRepo.UpdateOrderTotalAmount(parm);
        }
        public async Task<IEnumerable<OrderDetails>> GetUsedDeviceCart(JobIDModel parm)
        {
            return await _orderRepo.GetUsedDeviceCart(parm);
        }
        public async Task<OrderEditModel> GetOrderDetailsByOrder(OrderHeaderIDModel parm)
        {
            return await _orderRepo.GetOrderDetailsByOrder(parm);
        }
        public async Task<int> GetUserIDByUsername(UserExcistParam parm)
        {
            return await _orderRepo.GetUserIDByUsername(parm);
        }
        #endregion

    }
}
