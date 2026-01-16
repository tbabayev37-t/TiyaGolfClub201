using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TiyaGolfClub201.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
