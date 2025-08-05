using MamaBites_Api.Repositories.DashBoardRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashBoardController : ControllerBase
    {
        private readonly IDashBoardRepository _dashBoardRepository;

        public DashBoardController(IDashBoardRepository dashBoardRepository)
        {
            _dashBoardRepository = dashBoardRepository;
        }

        [HttpGet("ActiveSalerCount")]
        public IActionResult ActiveSalerCount()
        {
            return Ok(_dashBoardRepository.ActiveSalerCount());
        }

        [HttpGet("ActiveCustomerCount")]
        public IActionResult ActiveCustomerCount()
        {
            return Ok(_dashBoardRepository.ActiveCustomerCount());
        }

        [HttpGet("ActiveBranchCount")]
        public IActionResult ActiveBranchCount()
        {
            return Ok(_dashBoardRepository.ActiveBranchCount());
        }

        [HttpGet("TotalPSCount")]
        public IActionResult TotalPSCount()
        {
            return Ok(_dashBoardRepository.TotalPSCount());
        }

        [HttpGet("TotalOrderCountDaily")]
        public IActionResult TotalOrderCountDaily()
        {
            return Ok(_dashBoardRepository.TotalOrderCountDaily());
        }

        [HttpGet("TotalOrderPriceDaily")]
        public IActionResult TotalOrderPriceDaily()
        {
            return Ok(_dashBoardRepository.TotalOrderPriceDaily());
        }

        [HttpGet("BestMealHasPS")]
        public IActionResult BestMealHasPS()
        {
            return Ok(_dashBoardRepository.BestMealHasPS());
        }

        [HttpGet("LeastMealHasPS")]
        public IActionResult LeastMealHasPS()
        {
            return Ok(_dashBoardRepository.LeastMealHasPS());
        }

        [HttpGet("BestSellingMealToday")]
        public IActionResult BestSellingMealToday()
        {
            return Ok(_dashBoardRepository.BestSellingMealToday());
        }

        [HttpGet("LeastSellingMealToday")]
        public IActionResult LeastSellingMealToday()
        {
            return Ok(_dashBoardRepository.LeastSellingMealToday());
        }

        [HttpGet("BestSellingDealerToday")]
        public IActionResult BestSellingDealerToday()
        {
            return Ok(_dashBoardRepository.BestSellingDealerToday());
        }

        [HttpGet("BestSellingPropertySingleToday")]
        public IActionResult BestSellingPropertySingleToday()
        {
            return Ok(_dashBoardRepository.BestSellingPropertySingleToday());
        }

        [HttpGet("GetLast5PSingleAsync")]
        public async Task<IActionResult> GetLast5PSingleAsync()
        {
            var values = await _dashBoardRepository.GetLast5PSingleAsync();
            return Ok(values);
        }
    }
}
