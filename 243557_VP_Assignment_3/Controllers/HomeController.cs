using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _243557_VP_Assignment_3.Models;
using _243557_VP_Assignment_3.Data;

namespace _243557_VP_Assignment_3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return View();
            }

            //DASHBOARD LOGIC
            if (User.IsInRole("Admin"))
            {
                //Admin Stats for Dashboard cards
                ViewBag.TotalEmployees = await _db.Employees.CountAsync();
                ViewBag.PendingLeaves = await _db.LeaveRequests.CountAsync(l => l.Status == "Pending");
                ViewBag.ApprovedToday = await _db.LeaveRequests.CountAsync(l => l.Status == "Approved");
            }
            else if (User.IsInRole("Employee"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var emp = await _db.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == userId);

                if (emp != null)
                {
                    //Stats for the Employee Welcome card
                    ViewBag.MyPending = await _db.LeaveRequests.CountAsync(l => l.EmployeeId == emp.EmployeeId && l.Status == "Pending");
                    ViewBag.EmployeeName = emp.Name;
                }
                else
                {
                    ViewBag.EmployeeName = "Valued Employee";
                    ViewBag.MyPending = 0;
                }
            }

            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}