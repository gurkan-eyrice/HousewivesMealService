using MamaBites_Api.Dtos.PSingleDtos;

namespace MamaBites_Api.Repositories.DashBoardRepository
{
    public interface IDashBoardRepository
    {
        int ActiveSalerCount();
        int ActiveCustomerCount();
        int ActiveBranchCount();
        int TotalPSCount();
        int TotalOrderCountDaily();
        decimal TotalOrderPriceDaily();
        string BestMealHasPS();
        string LeastMealHasPS();
        string BestSellingMealToday();
        string LeastSellingMealToday();
        string BestSellingDealerToday();
        string BestSellingPropertySingleToday();
        Task<List<ResultPSingleWithImagesDto>> GetLast5PSingleAsync();
    }
}
