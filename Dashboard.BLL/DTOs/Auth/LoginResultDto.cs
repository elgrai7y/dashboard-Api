using System.ComponentModel.DataAnnotations;

namespace Dashboard.BLL.DTOs.Auth
{
    public sealed record LoginResultDto
    (
         [Required]
        [EmailAddress]
        string Email,
         [Required]
         string Token
        );



}
