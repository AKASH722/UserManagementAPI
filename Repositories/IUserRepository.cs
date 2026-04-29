using System;
using System.Collections.Generic;
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User? GetById(Guid id);
        void Add(User user);
        bool Update(User user);
        bool Delete(Guid id);
    }
}
