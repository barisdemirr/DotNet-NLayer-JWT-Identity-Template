using auth.Business.Abstract;
using auth.Business.DTOs;
using auth.Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace auth.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto userDto)
        {
            if (userDto == null)
                return BadRequest("Avukat bilgileri boş olamaz.");

            await _userService.TUserRegister(userDto);

            return Ok("Successful");
        }



        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto userDto)
        {
            if (userDto == null)
                return BadRequest("Giriş bilgileri boş olamaz.");

            var res = await _userService.TUserLogin(userDto);

            return Ok(res);
        }


        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(string refToken)
        {
            var res = await _userService.TCreateTokenByRefreshToken(refToken);
            return Ok(res);
        }
    }
}
