using Dashboard.BLL.DTOs.Auth;
using Dashboard.Common;
using Dashboard.Common.Settings;
using Dashboard.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOptions<JwtSettings> _options;

        private readonly SignInManager<ApplicationUser> _siginManager;

        public AccountController(IOptions<JwtSettings> options, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> siginManager)
        {
            _userManager = userManager;
            _siginManager = siginManager;
            _options = options;
        }
        [HttpPost]
        public async Task<ActionResult<GeneralResult<RegisterDto>>> Register(RegisterDto registerDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(GeneralResult<RegisterDto>.FailResult());
            }
            var newUser = new ApplicationUser()
            {
                Email = registerDto.Email,
                UserName = registerDto.Email.Split('@')[0],
                FName = registerDto.FirstName,
                LName = registerDto.LastName,
            };


            await _userManager.CreateAsync(newUser, registerDto.Password);
            IdentityResult addRoleResult = await  _userManager.AddToRoleAsync(newUser,"Admin");
            if (!addRoleResult.Succeeded)
            {
                return BadRequest(addRoleResult);
            }   
            return Ok(GeneralResult<ApplicationUser>.SuccessResult(newUser));
        }
        [HttpPost("Login")]
        public async Task<ActionResult<GeneralResult<LoginResultDto>>> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GeneralResult<string>.FailResult());
            }
            var user =await _siginManager.UserManager.FindByEmailAsync(loginDto.Email);
            if (user is  null)
            {
                return Unauthorized(GeneralResult<LoginResultDto>.NotFound("Invalid email or password")); 
            }
            var login =await _siginManager.PasswordSignInAsync(user, loginDto.Password, loginDto.RememberMe,false);
            if (!login.Succeeded)
            {
                return Unauthorized(GeneralResult<LoginResultDto>.NotFound("Invalid email or password"));
            }

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
            claims.Add(new Claim(ClaimTypes.Name, user.UserName!));
            claims.Add(new Claim(ClaimTypes.Email, user.Email!));

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var token = GenerateToken(claims);
            LoginResultDto res = new LoginResultDto(Email:user.Email,Token:token);

            // ask about return type of log in ?????????????

            return Ok(GeneralResult<LoginResultDto>.SuccessResult(res));

        }

        private string GenerateToken(List<Claim> claims)
        {
            var keyFromSetting = _options.Value.SecretKey;
            var keyBase= Convert.FromBase64String(keyFromSetting);
            var key = new SymmetricSecurityKey(keyBase);
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiryDateTime = DateTime.UtcNow.AddMinutes(_options.Value.DurationInMinutes);

            var jwt = new JwtSecurityToken(
                issuer: _options.Value.Issuer,
                audience: _options.Value.Audience,
                claims: claims,
                signingCredentials: signingCredentials,
                expires: expiryDateTime
                );
            var token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return token;
        }
    }
}
