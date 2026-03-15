using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.BLL.DTOs.Role
{
    public sealed record CreateRoleDto
        (
          [Required]
        [MinLength(3)]
        [MaxLength(100)]
        string RoleName
        );
    
}
