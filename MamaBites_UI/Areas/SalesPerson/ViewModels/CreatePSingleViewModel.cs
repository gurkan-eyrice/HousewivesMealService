using MamaBites_UI.Dtos.AmenitiesSubDtos;
using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.PSingleImgDtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MamaBites_UI.Areas.SalesPerson.ViewModels
{
    public class CreatePSingleViewModel
    {
        public CreatePSingleDto CreatePSingleDto { get; set; } = new CreatePSingleDto();
        public CreatePSingleImgDto CreatePSingleImgDto { get; set; } = new CreatePSingleImgDto();
        public CreateAmenitiesSubDto CreateAmenitiesSubDto { get; set; } = new CreateAmenitiesSubDto();
        public ResultAmenitiesSubDto ResultAmenitiesSubDto { get; set; } = new ResultAmenitiesSubDto();
    }
}
