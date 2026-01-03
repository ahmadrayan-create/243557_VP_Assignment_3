using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using _243557_VP_Assignment_3.Data;
using _243557_VP_Assignment_3.Models;
using Microsoft.AspNetCore.Mvc.Rendering; // Required for SelectList

namespace _243557_VP_Assignment_3.Controllers
{
    [Authorize]
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EmployeesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var employees = await _db.Employees.ToListAsync();
            return View(employees);
        }

        //UPDATED CREATE (GET)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            PopulateUserDropdown();
            return View();
        }

        // UPDATED CREATE (POST)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(EmployeeModel model)
        {
            // We are manually providing these, so remove from automatic validation
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                // Requirement 2.2: Duplicate Check
                bool exists = await _db.Employees.AnyAsync(e => e.Email == model.Email || e.CNIC == model.CNIC);
                if (exists)
                {
                    ModelState.AddModelError("", "CNIC or Email already exists.");
                    PopulateUserDropdown();
                    return View(model);
                }

                model.IsActive = true;
                _db.Employees.Add(model);
                await _db.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Employee '{model.Name}' linked and added successfully!";
                return RedirectToAction(nameof(Index));
            }

            PopulateUserDropdown();
            return View(model);
        }

        //Helper to find users without profiles
        private void PopulateUserDropdown()
        {
            var assignedUserIds = _db.Employees.Select(e => e.IdentityUserId).ToList();
            var availableUsers = _db.Users
                .Where(u => !assignedUserIds.Contains(u.Id))
                .ToList();

            ViewBag.UserList = new SelectList(availableUsers, "Id", "UserName");
        }

        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> MyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var profile = await _db.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == userId);

            if (profile == null) return NotFound("Profile not found.");
            return View(profile);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> MyProfile(EmployeeModel model)
        {
            var existing = await _db.Employees.FindAsync(model.EmployeeId);
            if (existing != null)
            {
                existing.Department = model.Department;
                existing.Designation = model.Designation;
                _db.Update(existing);
                await _db.SaveChangesAsync();
                ViewBag.Message = "Profile updated!";
            }
            return View(existing);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _db.Employees.FindAsync(id);
            return View(emp);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(EmployeeModel model)
        {
            if (ModelState.IsValid)
            {
                _db.Update(model);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}