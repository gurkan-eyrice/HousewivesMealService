namespace MamaBites_Api.Dtos.LogoDtos
{
    public class GetByIdLogoDto
    {
        public int LogoId { get; set; }
        public string Url { get; set; }
        public bool IsActive { get; set; }
    }
}
