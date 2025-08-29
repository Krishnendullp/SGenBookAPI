using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Interfaces
{
    public interface IUserRepository
    {
        User GetById(int id);
    }
}
