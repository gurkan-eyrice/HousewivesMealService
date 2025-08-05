using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.UserDtos;

namespace MamaBites_UI.Models
{
    public class PSBuyingViewModel
    {
        public GetByIdPSingleWithUserCityDto PropertySingle { get; set; }
        public List<ResultUserDto> Branches { get; set; }
    }
}
