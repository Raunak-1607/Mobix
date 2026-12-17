using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mobix.DTOs;
using Mobix.Guard;
using Tier_X_App.BLL.Services;

namespace Mobix.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IApplicationUserService _userService;
        private readonly IMapper _mapper;

        public AuthController(
            IAuthService authService,
            IApplicationUserService userService,
            IMapper mapper)
        {
            _authService = authService;
            _userService = userService;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var user = await _authService.RegisterCustomer(dto.Name, dto.Email, dto.Password, dto.Phone);
                var userDto = _mapper.Map<UserDto>(user);
                return Ok(new { message = "Registration successful", user = userDto });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var authUser = await _authService.Login(dto.Email, dto.Password);
            if (authUser == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            HttpContext.Session.SetString("UserId", authUser.Id);
            HttpContext.Session.SetString("Email", authUser.Email);
            HttpContext.Session.SetString("Role", authUser.Role);

            if (authUser.Employee != null)
            {
                HttpContext.Session.SetString("EmployeeId", authUser.Employee.Id.ToString());
                HttpContext.Session.SetString("BranchId", authUser.Employee.BranchId.ToString());
                HttpContext.Session.SetString("Designation", authUser.Employee.Designation);
            }
            else
            {
                HttpContext.Session.Remove("EmployeeId");
                HttpContext.Session.Remove("BranchId");
                HttpContext.Session.Remove("Designation");
            }

            var userDto = _mapper.Map<UserDto>(authUser);
            return Ok(new { message = "Login successful", user = userDto });
        }

        [HttpPost("logout")]
        [SessionAuthorizer]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Logout successful" });
        }

        [HttpGet("me")]
        [SessionAuthorizer]
        public async Task<IActionResult> GetProfile()
        {
            var userId = HttpContext.Session.GetString("UserId")!;
            var user = await _userService.GetUserById(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(_mapper.Map<UserDto>(user));
        }

        [HttpPatch("profile")]
        [SessionAuthorizer]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId")!;
                await _userService.UpdateProfile(userId, dto.Name, dto.Phone);
                return Ok(new { message = "Profile updated successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("change-password")]
        [SessionAuthorizer]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId")!;
                await _authService.ChangePassword(userId, dto.CurrentPassword, dto.NewPassword);
                return Ok(new { message = "Password changed successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
