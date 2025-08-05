namespace MamaBites_Api.Dtos.OrderDtos
{
    public class ResultOrderWithDealerNameDto
    {
        public int OrderId { get; set; }
        public int DealerId { get; set; }
        public string DealerFirstName { get; set; }
        public string DealerLastName { get; set; }
        public int BuyerId { get; set; }
        public int PSingleId { get; set; }
        public string PSingleName { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string OrderCode { get; set; }
        public decimal PSinglePrice { get; set; }
        public bool IsAccepted { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelivered { get; set; }
        public bool IsPayment { get; set; }
        public bool IsReceived { get; set; }
        public bool IsHiddenForSeller { get; set; }
        public bool IsHiddenForCustomer { get; set; }
        public bool IsHiddenForBranch { get; set; }
    }
}
