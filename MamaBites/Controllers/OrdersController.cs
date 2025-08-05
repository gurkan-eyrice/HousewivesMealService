using Hangfire;
using MamaBites_Api.Dtos.OrderDtos;
using MamaBites_Api.Repositories.OrderRepository;
using MamaBites_Api.Repositories.OrderRepository;
using MamaBites_Api.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;

        public OrdersController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderList()
        {
            var value = await _orderRepository.GetAllOrder();
            return Ok(value);
        }

        [HttpGet("GetOrdersNotApprovedByUserId")]
        public async Task<IActionResult> GetOrdersNotApprovedByUserId(int id)
        {
            var value = await _orderRepository.GetOrdersNotApprovedByUserId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersActiveByUserId")]
        public async Task<IActionResult> GetOrdersActiveByUserId(int id)
        {
            var value = await _orderRepository.GetOrdersActiveByUserId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersDeliveredByUserId")]
        public async Task<IActionResult> GetOrdersDeliveredByUserId(int id)
        {
            var value = await _orderRepository.GetOrdersDeliveredByUserId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersPaymentWaiterByUserId")]
        public async Task<IActionResult> GetOrdersPaymentWaiterByUserId(int id)
        {
            var value = await _orderRepository.GetOrdersPaymentWaiterByUserId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersNotApprovedByCustomerId")]
        public async Task<IActionResult> GetOrdersNotApprovedByCustomerId(int id)
        {
            var value = await _orderRepository.GetOrdersNotApprovedByCustomerId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersPaymentWaiterByCustomerId")]
        public async Task<IActionResult> GetOrdersPaymentWaiterByCustomerId(int id)
        {
            var value = await _orderRepository.GetOrdersPaymentWaiterByCustomerId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersActiveByCustomerId")]
        public async Task<IActionResult> GetOrdersActiveByCustomerId(int id)
        {
            var value = await _orderRepository.GetOrdersActiveByCustomerId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersReceivedByCustomerId")]
        public async Task<IActionResult> GetOrdersReceivedByCustomerId(int id)
        {
            var value = await _orderRepository.GetOrdersReceivedByCustomerId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersActiveByDistrictId")]
        public async Task<IActionResult> GetOrdersActiveByDistrictId(int id)
        {
            var value = await _orderRepository.GetOrdersActiveByDistrictId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersWaiterByDistrictId")]
        public async Task<IActionResult> GetOrdersWaiterByDistrictId(int id)
        {
            var value = await _orderRepository.GetOrdersWaiterByDistrictId(id);
            return Ok(value);
        }

        [HttpGet("GetOrdersPastByDistrictId")]
        public async Task<IActionResult> GetOrdersPastByDistrictId(int id)
        {
            var value = await _orderRepository.GetOrdersPastByDistrictId(id);
            return Ok(value);
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _orderRepository.IsActiveIsTrue(id);
            return Ok("Sipariş, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _orderRepository.IsActiveIsFalse(id);
            return Ok("Sipariş, Artık Pasif");
        }

        [HttpGet("IsAcceptedIsTrue/{id}")]
        public async Task<IActionResult> IsAcceptedIsTrue(int id)
        {
            _orderRepository.IsAcceptedIsTrue(id);
            BackgroundJob.Schedule<RequestTimeoutService>(service => service.DeleteRequestIfNotPaymentAsync(id), TimeSpan.FromMinutes(10));
            return Ok("Sipariş, Kabul Edildi");
        }

        [HttpGet("IsAcceptedIsFalse/{id}")]
        public async Task<IActionResult> IsAcceptedIsFalse(int id)
        {
            _orderRepository.IsAcceptedIsFalse(id);
            return Ok("Sipariş, Kabul Edilmedi");
        }

        [HttpGet("IsDeliveredIsTrue/{id}")]
        public async Task<IActionResult> IsDeliveredIsTrue(int id)
        {
            _orderRepository.IsDeliveredIsTrue(id);
            return Ok("Sipariş, Teslim Edildi");
        }

        [HttpGet("IsDeliveredIsFalse/{id}")]
        public async Task<IActionResult> IsDeliveredIsFalse(int id)
        {
            _orderRepository.IsDeliveredIsFalse(id);
            return Ok("Sipariş, Teslim Edilmedi");
        }

        [HttpGet("IsPaymentIsTrue/{id}")]
        public async Task<IActionResult> IsPaymentIsTrue(int id)
        {
            _orderRepository.IsPaymentIsTrue(id);
            return Ok("Sipariş, Ödendi");
        }

        [HttpGet("IsPaymentIsFalse/{id}")]
        public async Task<IActionResult> IsPaymentIsFalse(int id)
        {
            _orderRepository.IsPaymentIsFalse(id);
            return Ok("Sipariş, Ödenmedi");
        }

        [HttpGet("IsReceivedIsTrue/{id}")]
        public async Task<IActionResult> IsReceivedIsTrue(int id)
        {
            _orderRepository.IsReceivedIsTrue(id);
            return Ok("Sipariş, Teslim Alındı");
        }

        [HttpGet("IsReceivedIsFalse/{id}")]
        public async Task<IActionResult> IsReceivedIsFalse(int id)
        {
            _orderRepository.IsReceivedIsFalse(id);
            return Ok("Sipariş, Teslim Alınmadı");
        }

        [HttpGet("IsHiddenForSellerIsTrue/{id}")]
        public async Task<IActionResult> IsHiddenForSellerIsTrue(int id)
        {
            _orderRepository.IsHiddenForSellerIsTrue(id);
            return Ok("Sipariş, Satıcı İçin Gizlendi");
        }

        [HttpGet("IsHiddenForSellerIsFalse/{id}")]
        public async Task<IActionResult> IsHiddenForSellerIsFalse(int id)
        {
            _orderRepository.IsHiddenForSellerIsFalse(id);
            return Ok("Sipariş, Satıcı İçin Gizlenmedi");
        }

        [HttpGet("IsHiddenForCustomerIsTrue/{id}")]
        public async Task<IActionResult> IsHiddenForCustomerIsTrue(int id)
        {
            _orderRepository.IsHiddenForCustomerIsTrue(id);
            return Ok("Sipariş, Müşteri İçin Gizlendi");
        }

        [HttpGet("IsHiddenForCustomerIsFalse/{id}")]
        public async Task<IActionResult> IsHiddenForCustomerIsFalse(int id)
        {
            _orderRepository.IsHiddenForCustomerIsFalse(id);
            return Ok("Sipariş, Müşteri İçin Gizlenmedi");
        }

        [HttpGet("IsHiddenForBranchIsTrue/{id}")]
        public async Task<IActionResult> IsHiddenForBranchIsTrue(int id)
        {
            _orderRepository.IsHiddenForBranchIsTrue(id);
            return Ok("Sipariş, Şube İçin Gizlendi");
        }

        [HttpGet("IsHiddenForBranchIsFalse/{id}")]
        public async Task<IActionResult> IsHiddenForBranchIsFalse(int id)
        {
            _orderRepository.IsHiddenForBranchIsFalse(id);
            return Ok("Sipariş, Şube İçin Gizlenmedi");
        }

        [HttpGet("UpdateDateUpdate/{id}")]
        public async Task<IActionResult> UpdateDateUpdate(int id)
        {
            _orderRepository.UpdateDateUpdate(id);
            return Ok("Sipariş, UpdatedDate Güncellendi");
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto createOrderDto)
        {
            var orderId = await _orderRepository.CreateOrder(createOrderDto);
            BackgroundJob.Schedule<RequestTimeoutService>(service => service.DeleteRequestIfNotApprovedAsync(orderId), TimeSpan.FromMinutes(3));
            return Ok("Sipariş Kısmı Başarılı Bir Şekilde Eklendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            await _orderRepository.DeleteOrder(id);
            return Ok("Order Kısmı Başarılı Bir Şekilde Silindi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrder(UpdateOrderDto updateOrderDto)
        {
            await _orderRepository.UpdateOrder(updateOrderDto);
            return Ok("Order Kısmı Başarıyla Güncellendi");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var value = await _orderRepository.GetOrder(id);
            return Ok(value);
        }
    }
}
