using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard
{
    public sealed record RegisterDto
    (
    [Required]
    [MinLength(2)]
    [MaxLength(100)]
    string FirstName,

    [Required]
    [MinLength(2)]
    [MaxLength(100)]
     string LastName,

    [Required]
    [EmailAddress]
     string Email,

    [Required]
    [MinLength(2)]
    [MaxLength(100)]
     string UserName,

    [Required]
    [DataType(DataType.Password)]
     string Password


    );
}
