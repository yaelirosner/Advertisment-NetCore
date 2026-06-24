using Advertisment.Core.Entities;
using Advertisment.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advertisment.Data.Repositories
{
    public class UserRepository : IUserRepositoy
    {
        private readonly DataContext _dataContext;
        public UserRepository(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<User> GetByUserNameAsync(string userName, string Password)
        {
            return await _dataContext.User.FirstOrDefaultAsync(u => u.UserName == userName && u.Password == Password);
        }

        public async Task<User> AddUserAsync(User user)
        {
            _dataContext.User.Add(user);
             await _dataContext.SaveChangesAsync();
            return user;
        }
        // צריך להוסיף מחיקה ועידכון
    }
}
