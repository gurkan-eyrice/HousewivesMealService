using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.PSingleImgDtos;

namespace MamaBites_UI.Areas.SalesPerson.ViewModels
{
    public class UpdatePSingleViewModel
    {
        public UpdatePSingleDto UpdatePSingleDto { get; set; }
        public List<UpdatePSingleImgDto> UpdatePSingleImgDtos { get; set; }
        public CreatePSingleImgDto CreatePSingleImgDto { get; set; } = new CreatePSingleImgDto();
    }
}
