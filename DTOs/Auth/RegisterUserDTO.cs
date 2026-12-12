using System.ComponentModel.DataAnnotations;

namespace QueueLess.DTOs.Auth
{
    public class UserRegisterDTO
    {
        [Required]
        [StringLength(100)]
        public string FullName {get; set;} = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(250)]
        public string Email {get; set;} = string.Empty;

        [Required]
        [StringLength(8)]
        public string Password {get; set;} = string.Empty;

    }
}