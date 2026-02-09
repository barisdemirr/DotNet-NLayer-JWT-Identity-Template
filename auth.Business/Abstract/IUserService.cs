using auth.Business.DTOs;
using auth.Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auth.Business.Abstract
{
    public interface IUserService : IGenericService<User>
    {
        Task TUserRegister(UserRegisterDto dto);
        Task<TokenResponseDto> TUserLogin(UserLoginDto dto);
        Task<TokenResponseDto> TCreateTokenByRefreshToken(string refToken);
    }
}
