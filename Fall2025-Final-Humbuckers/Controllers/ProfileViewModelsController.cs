using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Fall2025_Final_Humbuckers.Data;
using Fall2025_Final_Humbuckers.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Fall2025_Final_Humbuckers.Models;
using Fall2025_Final_Humbuckers.Services;

namespace Fall2025_Final_Humbuckers.Controllers
{
    public class ProfileViewModelsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileViewModelsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            var profileViewModel = new ProfileViewModel
            {
                UserId = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Bio = user.Bio,
                Location = user.Location,
                ProfilePic = user.ProfilePic
            };

            return View(profileViewModel);
        }

        // GET: ProfileViewModels/Edit/5
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            var profileViewModel = new ProfileViewModel
            {
                UserId = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Bio = user.Bio,
                Location = user.Location,
                ProfilePic = user.ProfilePic,
                CountryCodes = CountryCodes.Codes
            };

            return View(profileViewModel);
        }

        // POST: ProfileViewModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel profileViewModel, IFormFile? ProfilePic)
        {
            var user = await _userManager.FindByIdAsync(profileViewModel.UserId);

            if (user == null)
            {
                return NotFound();
            }
            user.DisplayName = profileViewModel.DisplayName;
            user.Email = profileViewModel.Email;
            user.Bio = profileViewModel.Bio;
            if (profileViewModel.Location != null)
            {
                if (!CountryCodes.Codes.Contains(profileViewModel.Location.ToUpper()))
                {
                    ModelState.AddModelError("Location", "Invalid ISO country code.");
                    profileViewModel.CountryCodes = CountryCodes.Codes;
                    return View(profileViewModel);
                }
                user.Location = profileViewModel.Location.ToUpper();
            }
            
            if (ModelState.IsValid)
            {
                if (ProfilePic != null && ProfilePic.Length > 0)
                {
                    using var memoryStream = new MemoryStream();
                    await ProfilePic.CopyToAsync(memoryStream);
                    user.ProfilePic = memoryStream.ToArray();
                }
                await _userManager.UpdateAsync(user);
                
                return RedirectToAction(nameof(Index));
            }
            return View(profileViewModel);
        }
    }
}
