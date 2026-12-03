//(what Angular sends to log in)

using System.ComponentModel.DataAnnotations;

namespace SplitSmart.Api.DTOs
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}