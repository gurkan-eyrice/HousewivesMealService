using MamaBites_UI.Dtos.MealDtos;
using MamaBites_UI.Dtos.UserDtos;

namespace MamaBites_UI.Models
{
    public class DefaultTitleViewModel
    {
        public List<ResultMealDto> Meals { get; set; }
        public List<ResultUserDto> Users { get; set; }
    }
}
