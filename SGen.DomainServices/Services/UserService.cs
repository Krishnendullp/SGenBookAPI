using SGen.DataAccess.Interfaces;
using SGen.DomainServices.Interfaces;
using System;


namespace SGen.DomainServices.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public string GetUserName(int id)
        {
            var user = _userRepository.GetById(id);
            return user?.Name ?? "Unknown";
        }
    }
}
