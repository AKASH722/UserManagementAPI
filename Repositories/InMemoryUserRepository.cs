using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<Guid, User> _store = new();

        public IEnumerable<User> GetAll() => _store.Values;

        public User? GetById(Guid id) => _store.TryGetValue(id, out var user) ? user : null;

        public void Add(User user)
        {
            user.Id = user.Id == Guid.Empty ? Guid.NewGuid() : user.Id;
            _store[user.Id] = user;
        }

        public bool Update(User user)
        {
            if (!_store.ContainsKey(user.Id)) return false;
            _store[user.Id] = user;
            return true;
        }

        public bool Delete(Guid id) => _store.TryRemove(id, out _);
    }
}
