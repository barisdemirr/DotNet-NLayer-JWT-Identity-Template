using auth.DataAccess.Abstract;
using auth.DataAccess.Context;
using auth.DataAccess.Repositories;
using auth.Entity.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auth.DataAccess.EFCore
{
    public class EfUserDal : GenericRepository<User>, IUserDal
    {
        public EfUserDal(UserDbContext context) : base(context)
        {
        }

        public async Task<bool> UsernameCheckBoolAsync(string username)
        {
            return await _context.Users.AnyAsync(x => x.Username == username);
        }


        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }


        public async Task<User?> GetByRefTokenAsync(string refToken)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == refToken);
        }
    }
}
