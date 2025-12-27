using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        [AllowAnonymous]
        public IActionResult NonSecureMethod()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        public IActionResult SecureMethod()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var totalPatients = await _context.Patients
                                    .CountAsync(p => p.IsActive);

            var availableBeds = await _context.Beds
                                    .CountAsync(b => !b.IsOccupied);

            // Optional: Add logic for cleaning status later
            var cleaningStatus = "In Progress";

            ViewBag.TotalPatients = totalPatients;
            ViewBag.AvailableBeds = availableBeds;
            ViewBag.CleaningStatus = cleaningStatus;

            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            // Admin-specific statistics
            var totalUsers = await _context.Users.CountAsync();
            var totalRoles = await _context.Roles.CountAsync();
            var totalPatients = await _context.Patients.CountAsync(p => p.IsActive);
            var totalWards = await _context.Ward.CountAsync();
            var availableBeds = await _context.Beds.CountAsync(b => !b.IsOccupied);
            var todayAdmissions = await _context.Patients
                                    .CountAsync(p => p.AdmissionDate.Date == DateTime.Today);

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalRoles = totalRoles;
            ViewBag.TotalPatients = totalPatients;
            ViewBag.TotalWards = totalWards;
            ViewBag.AvailableBeds = availableBeds;
            ViewBag.TodayAdmissions = todayAdmissions;

            return View();
        }
    }
}
