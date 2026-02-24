
using UserProfileApp.Entities;
using UserProfileApp.Repository.Concrete;
using Microsoft.EntityFrameworkCore;
namespace UserProfileApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            UserRepository userRepo = new UserRepository();

            User newUser = new User
            {
                Username = "Vusal01",
                Email = "vusal@example.com"
            };

            newUser.Profile = new Profile
            {
                FullName = "Vusal Aliyev",
                Address = "Baku, Azerbaijan"
            };

            userRepo.Add(newUser);
            userRepo.Save();

            Console.WriteLine("User ve Profile ugurla yaradıldı!");

            var users = userRepo.GetAll();
            foreach (var u in users)
            {
                Console.WriteLine($"Istifadeciadi: {u.Username}, Profil: {u.Profile?.FullName}, Ünvan: {u.Profile?.Address}");
            }
        }
    }
}
