using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.UserDtos
{
    public class UpdateUserDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PostalCode { get; set; }
        public string Neighbourhood { get; set; }
        public string Street { get; set; }
        public string BuildingNumber { get; set; }
        public string Apartment { get; set; }
        public string Address { get; set; }
        public string ImgUrl { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsPopular { get; set; }
        public int Role { get; set; }
        public string PasswordHash { get; set; }
        public bool IsConfirm { get; set; }
        public string ConfirmCode { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
        [NotMapped]
        public string PasswordHashInput { get; set; }
    }
}
