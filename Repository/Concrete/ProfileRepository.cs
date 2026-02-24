using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserProfileApp.DataAccess;
using UserProfileApp.Entities;
using UserProfileApp.Repository.Abstract;

namespace UserProfileApp.Repository.Concrete
{
    public class ProfileRepository : IRepository<Profile>
    {
        private readonly AppDbContext _context;
        public ProfileRepository() => _context = new AppDbContext();

        public void Add(Profile entity) => _context.Profiles.Add(entity);

        public IEnumerable<Profile> GetAll() => _context.Profiles.ToList();

        public Profile GetById(int id) => _context.Profiles.Find(id);

        public void Delete(int id)
        {
            var profile = _context.Profiles.Find(id);
            if (profile != null) _context.Profiles.Remove(profile);
        }

        public void Save() => _context.SaveChanges();
    }
}