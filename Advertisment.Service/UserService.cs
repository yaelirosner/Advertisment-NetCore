using Advertisment.Core.Entities;
using Advertisment.Core.Repositories;
using Advertisment.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advertisment.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepositoy _userRepository;
        public UserService(IUserRepositoy userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> GetByUserNameAsync(string userName, string Password)
        {
            return await _userRepository.GetByUserNameAsync(userName, Password);
        }

        public async Task<User> AddUserAsync(User user)
        {
            return await _userRepository.AddUserAsync(user);
        }

    }
}
