using SGen.DataAccess.Interfaces;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private static readonly List<User> users = new()
        {
            new User { Id = 1, Name = "Krish" },
            new User { Id = 2, Name = "Miraj" },
            new User { Id = 3, Name = "Himu" }
        };
        public User GetById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }
    }
}
