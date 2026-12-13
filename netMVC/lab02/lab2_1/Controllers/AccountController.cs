using lab2_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab2_1.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            List<Account> accounts = new List<Account>
            {
                new Account()
                {
                    Id = 1,
                    Name = "Nguyễn Văn A",
                    Email = "nguyen@gmail.com",
                    Phone = "0912345678",
                    Address = "Hà Nội",
                    Avatar = Url.Content("~/Avatar/01.jpg"),
                    Gender = 1,
                    Bio = "My name is small",
                    Birthday = new DateTime(1988,7,15)

                },
                new Account()
                {
                    Id = 2,
                    Name = "Nguyễn Văn B",
                    Email = "nguyen@gmail.com",
                    Phone = "0912345678",
                    Address = "Hà Nội",
                    Avatar = Url.Content("~/Avatar/01.jpg"),
                    Gender = 1,
                    Bio = "My name is small",
                    Birthday = new DateTime(1988,7,15)

                },
                new Account()
                {
                    Id = 3,
                    Name = "Nguyễn Văn C",
                    Email = "nguyen@gmail.com",
                    Phone = "0912345678",
                    Address = "Hà Nội",
                    Avatar = Url.Content("~/Avatar/01.jpg"),
                    Gender = 1,
                    Bio = "My name is small",
                    Birthday = new DateTime(1988,7,15)

                },
                new Account()
                {
                    Id = 4,
                    Name = "Nguyễn Văn D",
                    Email = "nguyen@gmail.com",
                    Phone = "0912345678",
                    Address = "Hà Nội",
                    Avatar = Url.Content("~/Avatar/01.jpg"),
                    Gender = 1,
                    Bio = "My name is small",
                    Birthday = new DateTime(1988,7,15)

                },
            };
            return View();
        }
    }
}
