using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserProfileApp.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string? Username { get; set; }

        public string? Email  { get; set; }
        public Profile Profile { get; set; }
        
    }
}