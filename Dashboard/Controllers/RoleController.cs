using Dashboard.BLL.DTOs.Role;
using Dashboard.Common;
using Dashboard.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager<ApplicationRole> roleManager;

        public RoleController(RoleManager<ApplicationRole> roleManager)
        {
            this.roleManager = roleManager;
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<CreateRoleDto>>> CreateRole(CreateRoleDto createRoleDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(GeneralResult<CreateRoleDto>.FailResult());
            }
            ApplicationRole role = new ApplicationRole()
            {
                Name= createRoleDto.RoleName
            };
           await roleManager.CreateAsync(role);
            return Ok(GeneralResult<CreateRoleDto>.SuccessResult(createRoleDto));
        }
    }
}
