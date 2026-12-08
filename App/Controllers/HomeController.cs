using App.Data;
using App.Models;
using App.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace App.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeVm
            {
                Slider = await _context.Sliders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(),
                WhyUs = await _context.WhyUs
                    .AsNoTracking()
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
