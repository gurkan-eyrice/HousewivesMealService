using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.PSingleImgDtos;

namespace MamaBites_UI.Models
{
    public class ResultPSingleViewModel
    {
        public List<ResultPSingleWithMealUserByUserDto> PSingleDetails { get; set; }
        public List<ResultPSingleImgDto> PSingleImages { get; set; }
    }
}
