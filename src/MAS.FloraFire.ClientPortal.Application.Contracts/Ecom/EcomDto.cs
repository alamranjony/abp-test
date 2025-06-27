using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Ecom
{
    public class LoginDto
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; }
    }

    public class EcomPasswordDto
    {
        [Required]
        public string ClientEmail { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class PasswordDto
    {
        [Required]
        public string TenantName { get; set; }

        [Required]
        public string ClientEmail { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
