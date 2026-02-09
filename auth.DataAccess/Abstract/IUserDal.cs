using auth.Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auth.DataAccess.Abstract
{
    public interface IUserDal : IGenericDal<User>
    {
        Task<bool> UsernameCheckBoolAsync(string username);
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByRefTokenAsync(string refToken);
    }
}

