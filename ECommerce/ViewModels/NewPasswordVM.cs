using System.ComponentModel.DataAnnotations;

namespace ECommerce.ViewModels
{
    public class NewPasswordVM
    {
        public int Id { get; set; }

        [Required,DataType(DataType.Password)]
        public string Password { get; set; }
        [Required,DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
        public string ApplicationUserId { get; set; }

    }
}
