using auth.Business.DTOs;
using auth.Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auth.Business.Abstract
{
    public interface ITokenService
    {
        TokenResponseDto GenerateToken(User user);
        string GenerateRefreshToken();
    }
}
