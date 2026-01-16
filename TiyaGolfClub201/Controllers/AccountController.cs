using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TiyaGolfClub201.Models;
using TiyaGolfClub201.ViewModels.UserViewModel;

namespace TiyaGolfClub201.Controllers
{
    public class AccountController(UserManager<AppUser> _usermanager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            AppUser user = new()
            {
                Fullname=vm.Fullname,
                UserName=vm.UserName,
                Email=vm.Email
            };
            var userCode = await _usermanager.CreateAsync(user, vm.Password);
            if (!userCode.Succeeded)
            {
                foreach (var error in userCode.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }

            await _usermanager.AddToRoleAsync(user, "Member");
            await _signInManager.SignInAsync(user, false);

            return RedirectToAction("Index", "Home");
        }


        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var user = await _usermanager.FindByEmailAsync(vm.Email);
            if(user == null)
            {
                ModelState.AddModelError("", "Email or password is wrong");
                return View(vm);
            }
            var signInUser = await _signInManager.PasswordSignInAsync(user, vm.Password, false, true);
            if (!signInUser.Succeeded)
            {
                ModelState.AddModelError("", "Email or password is wrong");
                return View(vm);
            }
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        
        public async Task<IActionResult> CreateRoles()
        {
            await _roleManager.CreateAsync(new() { Name = "Admin" });
            await _roleManager.CreateAsync(new() { Name = "Member" });
            await _roleManager.CreateAsync(new() { Name = "Moderator" });

            return Ok("Roles was created");
        }
    }
}
