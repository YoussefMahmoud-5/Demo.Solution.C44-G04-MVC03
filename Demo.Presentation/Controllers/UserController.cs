using Demo.DataAccess.Models.IdentityModels;
using Demo.Presentation.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        #region Index
        public async Task<IActionResult> Index(string? SearchInput)
        {
            // 1️⃣ هات كل المستخدمين الأول
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(SearchInput))
            {
                query = query.Where(u => u.NormalizedEmail.Contains(SearchInput.ToUpper()));
            }

            var usersList = await query.ToListAsync();

            // 2️⃣ بعدين لف عليهم وجيب الـ Roles لكل واحد
            var users = new List<UserViewModel>();
            foreach (var u in usersList)
            {
                var roles = await _userManager.GetRolesAsync(u);

                users.Add(new UserViewModel
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Roles = roles
                });
            }

            return View(users);
        }

        #endregion

        #region Details
        public IActionResult Details(string? id, string viewname = "Details")
        {
            if (id is null) return BadRequest();
            var user = _userManager.FindByIdAsync(id).Result;
            if (user is null) return NotFound();
            var userVM = new UserViewModel()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Roles = _userManager.GetRolesAsync(user).Result
            };
            return View(viewname, userVM);
        }

        #endregion

        #region Edit
        public IActionResult Edit(string? id)
        {
            return Details(id, "Edit");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] string? id, UserViewModel viewModel)
        {
            if (id is null || id != viewModel.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                var user = _userManager.FindByIdAsync(id).Result;
                if (user is null) return NotFound();
                user.Email = viewModel.Email;
                user.FirstName = viewModel.FirstName;
                user.LastName = viewModel.LastName;
                var result = _userManager.UpdateAsync(user).Result;
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }

                }
            }
            return View(viewModel);
        }
        #endregion

        #region Delete
        public IActionResult Delete(string? id)
        {
            return Details(id, "Delete");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute] string? id, UserViewModel viewModel)
        {
            if (id is null || id != viewModel.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                var user = _userManager.FindByIdAsync(id).Result;
                if (user is null) { return NotFound(); }
                var result = _userManager.DeleteAsync(user).Result;
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }
            return View(viewModel);
        }
        #endregion

    }
}
