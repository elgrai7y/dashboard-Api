using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard
{
    public sealed record LoginDto(
       [Required]
        [EmailAddress]
        string Email,

       [Required]
        [DataType(DataType.Password)]
        string Password,

       bool RememberMe
      
   );

}
