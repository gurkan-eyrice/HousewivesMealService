using MamaBites_UI.Dtos.LocationDtos;
using MamaBites_UI.Dtos.UserDtos;

namespace MamaBites_UI.Models
{
    public class SettingsInfoViewModel
    {
        public UpdateUserDto User { get; set; }
        public List<ResultCityDto> Cities { get; set; }
    }
}
