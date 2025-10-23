using Demo.DataAccess.Models.IdentityModels;
using Demo.Presentation.Utilites;
using Demo.Presentation.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManger;
        private readonly SignInManager<ApplicationUser> _signInManger;

        public AccountController(UserManager<ApplicationUser> userManger,
                                 SignInManager<ApplicationUser> signInManger)
        {
            _userManger = userManger;
            _signInManger = signInManger;
        }
        
        #region Register
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var user = _userManger.FindByNameAsync(viewModel.UserName).Result;
                if (user is null)
                {
                    user = new ApplicationUser()
                    {
                        FirstName = viewModel.FirstName,
                        LastName = viewModel.LastName,
                        Email = viewModel.Email,
                        UserName = viewModel.UserName
                    };
                    var result = _userManger.CreateAsync(user, viewModel.Password).Result;
                    if (result.Succeeded)
                        return RedirectToAction("LogIn");
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "This User Name is Exits Already , Please try anther one :(");
                }

            }
            return View(viewModel);

        }
        #endregion

        #region LogIn
        //Login
        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LogIn(LoginViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var user = _userManger.FindByEmailAsync(viewModel.Email).Result;
                if (user is not null)
                {
                    var flag = _userManger.CheckPasswordAsync(user, viewModel.Password).Result;
                    if (flag)
                    {
                        var result = _signInManger.PasswordSignInAsync(user, viewModel.Password, viewModel.RememberMe, false).Result;
                        if (result.IsNotAllowed)
                        {
                            ModelState.AddModelError(string.Empty, "Your Account is not allowed");
                        }
                        if (result.IsLockedOut)
                        {
                            ModelState.AddModelError(string.Empty, "Your Account is Locked Out");
                        }
                        if (result.Succeeded)
                        {
                            return RedirectToAction(nameof(HomeController.Index), "Home");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Incorrect Email Or Password");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid Login");

                }
            }
            return View(viewModel);
        }
        #endregion

        //SignOut
        [Authorize]
        public IActionResult LogOut()
        {
            _signInManger.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(LogIn));
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SendResetPasswordLink(ForgetPasswordViewModel viewModel)
        {
            if(ModelState.IsValid)
            {
                var user = _userManger.FindByEmailAsync(viewModel.Email).Result;
                if(user is not null)
                {
                    var Token = _userManger.GeneratePasswordResetTokenAsync(user).Result;
                    var ResetPasswordLink = Url.Action("ResetPassword", "Account", new { email = viewModel.Email , Token}, Request.Scheme);
                    var email = new Email()
                    {
                        To = viewModel.Email,
                        Subject = "Reset Password",
                        Body = ResetPasswordLink
                    };
                    EmailSettings.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInbox));
                }
            }
            ModelState.AddModelError(string.Empty, "Invaled Operation");
            return View(nameof(ForgetPassword) , viewModel);
        }

        public IActionResult CheckYourInbox()
        {
            return View();
        }

        public IActionResult ResetPassword(string email, string Token)
        {
            TempData["email"] = email;
            TempData["Token"] = Token;
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);
            string email = TempData["email"] as string ?? string.Empty;
            string Token = TempData["Token"] as string ?? string.Empty;
            var user = _userManger.FindByEmailAsync(email).Result;
            if(user is not null)
            {
                var result = _userManger.ResetPasswordAsync(user, Token, viewModel.Password).Result;
                if(result.Succeeded)
                {
                    return RedirectToAction(nameof(LogIn));
                }
                else
                {
                    foreach(var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty,error.Description);
                    }
                }
            }
            return View(viewModel);
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
