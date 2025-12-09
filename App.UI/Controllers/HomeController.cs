using App.Services.UserServiceItems;
using App.UI.Models;
using App.UI.RefitItems;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace App.UI.Controllers
{
    public class HomeController(IUserClient userClient,IUserService userService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            //var users=await userClient.GetAllUsers();
            var users = await userService.GetAlUser();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
