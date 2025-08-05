using MamaBites_UI.Dtos.DocumentDtos;
using MamaBites_UI.Dtos.UserDtos;

namespace MamaBites_UI.Models
{
    public class UserWithDocumentsViewModel
    {
        public ResultUserWithRoleIdDto User { get; set; }
        public List<ResultDocumentsDto> Documents { get; set; }
    }
}
