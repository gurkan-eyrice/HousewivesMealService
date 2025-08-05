using MamaBites_Api.Dtos.OrderDtos;

namespace MamaBites_Api.Repositories.OrderRepository
{
    public interface IOrderRepository
    {
        Task<List<ResultOrderDto>> GetAllOrder();
        Task<int> CreateOrder(CreateOrderDto createOrderDto);
        Task DeleteOrder(int id);
        Task UpdateOrder(UpdateOrderDto updateOrderDto);
        Task<GetByIdOrderDto> GetOrder(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
        Task IsAcceptedIsTrue(int id);
        Task IsAcceptedIsFalse(int id);
        Task IsDeliveredIsTrue(int id);
        Task IsDeliveredIsFalse(int id);
        Task IsPaymentIsTrue(int id);
        Task IsPaymentIsFalse(int id);
        Task IsReceivedIsTrue(int id);
        Task IsReceivedIsFalse(int id);
        Task IsHiddenForSellerIsTrue(int id);
        Task IsHiddenForSellerIsFalse(int id);
        Task IsHiddenForCustomerIsTrue(int id);
        Task IsHiddenForCustomerIsFalse(int id);
        Task IsHiddenForBranchIsTrue(int id);
        Task IsHiddenForBranchIsFalse(int id);
        Task UpdateDateUpdate(int id);
        Task<List<ResultOrderWithPSingleNameDto>> GetOrdersNotApprovedByUserId(int id);
        Task<List<ResultOrderWithPSingleNameDto>> GetOrdersActiveByUserId(int id);
        Task<List<ResultOrderWithPSingleNameDto>> GetOrdersDeliveredByUserId(int id);
        Task<List<ResultOrderWithPSingleNameDto>> GetOrdersPaymentWaiterByUserId(int id);
        Task<List<ResultOrderWithDealerNameDto>> GetOrdersNotApprovedByCustomerId(int id);
        Task<List<ResultOrderWithDealerNameDto>> GetOrdersPaymentWaiterByCustomerId(int id);
        Task<List<ResultOrderWithDealerNameDto>> GetOrdersActiveByCustomerId(int id);
        Task<List<ResultOrderWithDealerNameDto>> GetOrdersReceivedByCustomerId(int id);
        Task<List<ResultOrderWithBuyerDealerNameDto>> GetOrdersActiveByDistrictId(int id);
        Task<List<ResultOrderWithBuyerDealerNameDto>> GetOrdersWaiterByDistrictId(int id);
        Task<List<ResultOrderWithBuyerDealerNameDto>> GetOrdersPastByDistrictId(int id);
    }
}
