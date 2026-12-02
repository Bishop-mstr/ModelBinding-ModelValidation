using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using ProductsValidation.Models;
using ProductsValidation.Services;

namespace ProductsValidation.Controllers
{
    public class UsersController : Controller
    {
        private readonly List<User> users;

        public UsersController(Data data)
        {
            users = data.Users;
        }

        public IActionResult Index(string id)
        {
            return View("Index", users);
        }

        [HttpGet]
        public IActionResult Create([FromQuery] User user)
        {
            return View(user ?? new User());
        }

        [HttpPost]
        [ActionName("Create")]
        public IActionResult CreatePost([FromQuery] User user)
        {
            if (user == null)
            {
                return View("Create", new User());
            }

            users.Add(user);
            return View("View", user);
        }
    }
}