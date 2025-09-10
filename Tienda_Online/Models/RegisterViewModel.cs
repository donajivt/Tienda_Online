using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Models
{
    public class RegisterViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required, Phone]
        public string PhoneNumber { get; set; }
    }

}
