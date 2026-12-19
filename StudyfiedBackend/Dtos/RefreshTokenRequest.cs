using System.ComponentModel.DataAnnotations;

namespace StudyfiedBackend.Dtos
{
    public class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
