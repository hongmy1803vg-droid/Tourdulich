using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QUANLYDULICH.Data;
using QUANLYDULICH.Models;
using Microsoft.EntityFrameworkCore;

namespace QUANLYDULICH.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string diaDiem, string loaiTour)
        {
            var tours = from t in _context.Tours select t;

            if (!string.IsNullOrEmpty(searchString))
            {
                tours = tours.Where(s => s.TenTour.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(diaDiem))
            {
                tours = tours.Where(x => x.DiaDiem!.Contains(diaDiem));
            }

            if (!string.IsNullOrEmpty(loaiTour))
            {
                tours = tours.Where(x => x.LoaiTour == loaiTour);
            }

            return View(await tours.ToListAsync());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}