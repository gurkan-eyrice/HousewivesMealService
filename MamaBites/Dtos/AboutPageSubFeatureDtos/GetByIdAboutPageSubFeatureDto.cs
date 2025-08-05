namespace MamaBites_Api.Dtos.AboutPageSubFeatureDtos
{
    public class GetByIdAboutPageSubFeatureDto
    {
        public int SubFeatureId { get; set; }
        public string Icon { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
