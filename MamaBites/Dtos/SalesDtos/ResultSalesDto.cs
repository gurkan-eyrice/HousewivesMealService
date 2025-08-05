namespace MamaBites_Api.Dtos.SalesDtos
{
    public class ResultSalesDto
    {
        public int SaleId { get; set; }
        public int PSingleId { get; set; }
        public int BuyerId { get; set; }
        public int SalesmanId { get; set; }
        public DateTime Date {  get; set; }
        public TimeSpan Time {  get; set; }
        public int DistrictId { get; set; }
    }
}
