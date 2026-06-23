using ExpenseTracker.API.DTO;
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.API.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using ExpenseTracker.API.Services;
using Microsoft.AspNetCore.Authorization;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class authController : ControllerBase  
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly GenerateJwt _generateJWT;

        public authController (UserManager<AppUser> userManager,RoleManager<IdentityRole> _roleManager, GenerateJwt _generateJWT)
        {
            this.userManager = userManager;
            this._roleManager = _roleManager;
            this._generateJWT = _generateJWT;
        }
        //POST /auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO model)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            var user = new AppUser()
            {
                Name = model.Name,
                Email = model.Email,
                UserName = model.Email
            };
            var existUser = await userManager.FindByEmailAsync(model.Email);
            if(existUser != null)
            {
                return Conflict (new {message = "Email đã đưuọc sử dụng"});    
            } 
            //create hashPassWord, lưu vào  db
            var result = await userManager.CreateAsync(user, model.Password);
            if(!result.Succeeded) return BadRequest(result.Errors);   
            // gán role
            if(!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }
            
            var roleUser = await userManager.AddToRoleAsync(user, "User"); 
            if(!roleUser.Succeeded) return BadRequest(roleUser.Errors);
            return Ok(new
            {
                message = "Đăng ký thành công"
             });
         }

        //POST /auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login (LoginDTO model){
            if(!ModelState.IsValid) return BadRequest(ModelState);

            //check user
            var user = await userManager.FindByEmailAsync(model.Email);
            if(user == null) return NotFound("Email không tồn tại!");
            //check password
            if(!await userManager.CheckPasswordAsync(user, model.Password)) return Unauthorized("Sai mật khẩu");
            
            var token = await _generateJWT.Create(user);
            return Ok(new
            {
                token
            });

        }
       
        [Authorize]
        [HttpGet("check")]
        public IActionResult Checked() => Ok("checked");
    }
    
}