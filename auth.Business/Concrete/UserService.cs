using auth.Business.Abstract;
using auth.Business.DTOs;
using auth.DataAccess.Abstract;
using auth.Entity.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auth.Business.Concrete
{
    public class UserService : GenericService<User>, IUserService
    {
        private readonly IUserDal _userDal;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;

        public UserService(IPasswordHasher<User> passwordHasher, IUserDal userDal, ITokenService tokenService) : base(userDal)
        {
            _userDal = userDal;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }


        public async Task TUserRegister(UserRegisterDto dto) 
        {
            bool exists = await _userDal.UsernameCheckBoolAsync(dto.Username);

            if (exists)
            {
                throw new Exception("Bu kullanıcı adı dolu, başkasını seç.");
            }


            User user = new User
            {
                Username = dto.Username,
                Name = dto.Name,
                Lastname = dto.Lastname,
                PasswordHash = dto.Password
            };


            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            await TInsertAsync(user);
        }


        public async Task<TokenResponseDto> TUserLogin(UserLoginDto dto)
        {
            var user = await _userDal.GetByUsernameAsync(dto.Username);

            if (user == null)
            {
                throw new Exception("User not found!");
            }


            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (result != PasswordVerificationResult.Success)
            {
                throw new Exception("Password is incorrect!");
            }



            var response = _tokenService.GenerateToken(user);


            user.RefreshToken = response.RefreshToken;
            user.RefreshTokenExpiration = response.AccessTokenExpiration.AddDays(7);

            await TUpdateAsync(user);

            return response;
        }


        public async Task<TokenResponseDto> TCreateTokenByRefreshToken(string refToken)
        {
            var user = await _userDal.GetByRefTokenAsync(refToken);

            if (user == null || user.RefreshTokenExpiration < DateTime.UtcNow)
            {
                throw new Exception("Refresh Token geçersiz veya süresi dolmuş.");
            }

            var response = _tokenService.GenerateToken(user);

            user.RefreshToken = response.RefreshToken;
            await TUpdateAsync(user);

            return response;        
        }
    }
}
