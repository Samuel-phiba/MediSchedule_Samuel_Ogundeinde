using MediSchedule.Models; using Microsoft.AspNetCore.Identity; using Microsoft.AspNetCore.Mvc;
namespace MediSchedule.Controllers;
public class AccountController(UserManager<ApplicationUser> users,SignInManager<ApplicationUser> signIn):Controller {
 [HttpGet] public IActionResult Login(string? returnUrl=null){ViewBag.ReturnUrl=returnUrl;return View(new LoginVm());}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginVm vm,string? returnUrl=null){if(!ModelState.IsValid)return View(vm);var r=await signIn.PasswordSignInAsync(vm.Email,vm.Password,vm.RememberMe,false);if(r.Succeeded)return LocalRedirect(returnUrl??"/");ModelState.AddModelError("","Invalid email or password.");return View(vm);}
 [HttpGet] public IActionResult Register()=>View(new RegisterVm());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Register(RegisterVm vm){if(!ModelState.IsValid)return View(vm);var u=new ApplicationUser{FullName=vm.FullName,Email=vm.Email,UserName=vm.Email,EmailConfirmed=true};var r=await users.CreateAsync(u,vm.Password);if(r.Succeeded){await users.AddToRoleAsync(u,"Patient");await signIn.SignInAsync(u,false);return RedirectToAction("Index","Appointments");}foreach(var e in r.Errors)ModelState.AddModelError("",e.Description);return View(vm);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await signIn.SignOutAsync();return RedirectToAction("Index","Home");} public IActionResult AccessDenied()=>View(); }
