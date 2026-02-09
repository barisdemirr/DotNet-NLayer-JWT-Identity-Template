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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.TGetAllAsync();

            if (users != null)
            {
                return Ok(users); 
            }

            return BadRequest("Veriler getirilemedi.");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.TGetByIdAsync(id);

            if (user == null)
                return NotFound($"{id} numaralı avukat bulunamadı.");

            return Ok(user);
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userService.TGetByIdAsync(id);

            if (user == null) return NotFound();

            await _userService.TDeleteAsync(user);

            return Ok("Successful");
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
