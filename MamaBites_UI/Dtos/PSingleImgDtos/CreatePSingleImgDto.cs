using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.PSingleImgDtos
{
    public class CreatePSingleImgDto
    {
        public string Url { get; set; }
        public int PSId { get; set; }
    }
}
