using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserProfileApp.DataAccess;
using UserProfileApp.Entities;
using UserProfileApp.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
namespace UserProfileApp.Repository.Concrete
{
    public class UserRepository : IRepository<User>
    {
        private readonly AppDbContext _context;
        public UserRepository() => _context = new AppDbContext();

        public void Add(User entity) => _context.Users.Add(entity);

        public IEnumerable<User> GetAll() => _context.Users.Include(u => u.Profile).ToList();

        public User GetById(int id) => _context.Users.Include(u => u.Profile).FirstOrDefault(u => u.Id == id);

        public void Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null) _context.Users.Remove(user);
        }

        public void Save() => _context.SaveChanges();
    }
}
