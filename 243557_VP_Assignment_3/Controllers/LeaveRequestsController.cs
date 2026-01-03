using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using _243557_VP_Assignment_3.Data;
using _243557_VP_Assignment_3.Models;

namespace _243557_VP_Assignment_3.Controllers
{
    [Authorize]
    public class LeaveRequestsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public LeaveRequestsController(ApplicationDbContext db) => _db = db;

        //GET: Index - View Leaves (Logic changes based on Role)
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                //Admin sees everything with Employee details
                return View(await _db.LeaveRequests.Include(l => l.Employee).ToListAsync());
            }

            //Employee sees only their own leaves
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var emp = await _db.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == userId);

            if (emp == null)
            {
                return View(new List<LeaveModel>());
            }

            return View(await _db.LeaveRequests
                .Where(l => l.EmployeeId == emp.EmployeeId)
                .OrderByDescending(l => l.CreatedDate)
                .ToListAsync());
        }

        //GET: Apply for leave
        [Authorize(Roles = "Employee")]
        public IActionResult Create() => View();

        //POST: Apply for leave
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create(LeaveModel leave)
        {
            //SERVER-SIDE DATE VALIDATION (Security Fail-safe)
            if (leave.EndDate < leave.StartDate)
            {
                ModelState.AddModelError("EndDate", "End Date cannot be earlier than the Start Date.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var emp = await _db.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == userId);

            if (emp == null)
            {
                ModelState.AddModelError("", "Employee profile not found.");
                return View(leave);
            }

            if (ModelState.IsValid)
            {
                leave.EmployeeId = emp.EmployeeId;
                leave.Status = "Pending";
                leave.CreatedDate = DateTime.Now;

                _db.LeaveRequests.Add(leave);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Leave application submitted successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(leave);
        }

        //GET: Edit Leave (Requirement 3.4 Implementation)
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Edit(int id)
        {
            var leave = await _db.LeaveRequests.FindAsync(id);

            if (leave == null) return NotFound();

            //REQUIREMENT 3.4: Only "Pending" leaves can be edited
            if (leave.Status != "Pending")
            {
                TempData["Error"] = "You cannot edit a leave request that has already been processed (Approved/Rejected).";
                return RedirectToAction(nameof(Index));
            }

            return View(leave);
        }

        //POST: Edit Leave
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Edit(LeaveModel model)
        {
            var existingLeave = await _db.LeaveRequests.AsNoTracking().FirstOrDefaultAsync(l => l.LeaveId == model.LeaveId);

            if (existingLeave == null) return NotFound();

            //Re-verify status before saving (Safety check)
            if (existingLeave.Status != "Pending")
            {
                return BadRequest("Action Prohibited: Only Pending requests can be modified.");
            }

            if (ModelState.IsValid)
            {
                model.Status = "Pending"; //Ensure it stays pending
                model.CreatedDate = existingLeave.CreatedDate;
                model.EmployeeId = existingLeave.EmployeeId;

                _db.Update(model);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        //POST: Cancel/Delete Leave (Requirement 3.4 Implementation)
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Delete(int id)
        {
            var leave = await _db.LeaveRequests.FindAsync(id);
            if (leave == null) return NotFound();

            // REQUIREMENT 3.4: Only "Pending" leaves can be canceled
            if (leave.Status != "Pending")
            {
                TempData["Error"] = "Processed leaves cannot be canceled.";
                return RedirectToAction(nameof(Index));
            }

            _db.LeaveRequests.Remove(leave);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //ADMIN ONLY: Approve or Reject Leave
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Process(int id, string status)
        {
            var leave = await _db.LeaveRequests.FindAsync(id);
            if (leave != null)
            {
                //Only allow valid statuses
                if (status == "Approved" || status == "Rejected")
                {
                    leave.Status = status;
                    await _db.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}