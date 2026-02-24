using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserProfileApp.Entities
{
    public class Profile
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Address { get; set; }

        public User User { get; set; }
    }
}
