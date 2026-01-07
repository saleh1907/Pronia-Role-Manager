using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProniaTwo.Context;
using ProniaTwo.Models;
using ProniaTwo.ViewModels.UserViewModels;
using System.Threading.Tasks;

namespace ProniaTwo.Controllers;

public class AccountController(UserManager<AppUser>_userManager,SignInManager<AppUser>_signInManager,RoleManager<IdentityRole>_roleManager) : Controller
{
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register (RegisterVM vm)
    {
        if(!ModelState.IsValid)
        {
            return View(vm);
        }

        var existUser=await _userManager.FindByNameAsync(vm.UserName);

        if(existUser is { })
        {
            ModelState.AddModelError("UserName", "This username is already exist");
            return View(vm);
        }


         existUser = await _userManager.FindByEmailAsync(vm.EmailAddress);
        if(existUser is { })
        {
            ModelState.AddModelError(nameof(vm.EmailAddress),"This email is already exist");
            return View(vm);
        }


        AppUser user = new()
        {
            FullName = vm.FirstName + " " + vm.LastName,
            Email = vm.EmailAddress,
            UserName=vm.UserName,
        };
    var result= await _userManager.CreateAsync(user,vm.Password);

        if(!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(vm);    
        }
        await _signInManager.SignInAsync(user, false);
        return RedirectToAction(nameof(Index),"Home");
    }

public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid)
        
            return View(vm);
        var user = await _userManager.FindByEmailAsync(vm.EmailAddress);

        if(user is null)
        {
            ModelState.AddModelError("","Email or password is wrong");
            return View(vm);
        }

   var loginResult=await _userManager.CheckPasswordAsync(user,vm.Password);
        if (!loginResult)
        {
            ModelState.AddModelError("", "Email or password is wrong");
            return View(vm);
        }
        await _signInManager.SignInAsync(user,vm.IsRemember);
        return RedirectToAction(nameof(Index),"Home");

    }
    public async Task<IActionResult> LogOut()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    //public async Task<IActionResult> CreateRoles()
    //{
    //    await _roleManager.CreateAsync(new IdentityRole() { 
    //    Name="User"
        
    //    });
    //    await _roleManager.CreateAsync(new IdentityRole() { 
    //    Name="Admin"
        
    //    });
    //    await _roleManager.CreateAsync(new IdentityRole() { 
    //    Name="Moderator"
        
    //    });
    //    return Ok("Roles Created");
    //}
}
