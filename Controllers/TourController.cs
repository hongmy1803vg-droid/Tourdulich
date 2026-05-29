using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QUANLYDULICH.Data;
using QUANLYDULICH.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QUANLYDULICH.Controllers
{
    public class TourController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TourController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            var tours = _context.Tours
                .Include(t => t.TourImages)
                .ToList();

            return View(tours);
        }

        // ================= DETAILS =================
        public IActionResult Details(int id)
        {
            var tour = _context.Tours
                .Include(t => t.TourImages)
                .Include(t => t.TourSchedule)
                .FirstOrDefault(t => t.TourId == id);

            if (tour == null)
                return NotFound();

            return View(tour);
        }

    

        // ================= CREATE (GET) =================
        public IActionResult Create()
        {
            return View();
        }

        // ================= CREATE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tour tour, List<string> imageUrls)
        {
            if (ModelState.IsValid)
            {
                _context.Tours.Add(tour);
                await _context.SaveChangesAsync();

                // thêm nhiều ảnh
                if (imageUrls != null && imageUrls.Count > 0)
                {
                    foreach (var url in imageUrls)
                    {
                        if (!string.IsNullOrEmpty(url))
                        {
                            _context.TourImages.Add(new TourImage
                            {
                                TourId = tour.TourId,
                                ImageUrl = url
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            return View(tour);
        }

        // ================= EDIT (GET) =================
        public IActionResult Edit(int id)
        {
            var tour = _context.Tours.Find(id);

            if (tour == null)
                return NotFound();

            return View(tour);
        }

        // ================= EDIT (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Tour tour)
        {
            if (ModelState.IsValid)
            {
                var existingTour = _context.Tours
                    .FirstOrDefault(t => t.TourId == tour.TourId);

                if (existingTour == null)
                    return NotFound();

                // update từng field an toàn
                existingTour.TenTour = tour.TenTour;
                existingTour.MoTa = tour.MoTa;
                existingTour.Gia = tour.Gia;
                existingTour.DiaDiem = tour.DiaDiem;
                existingTour.LoaiTour = tour.LoaiTour;
                existingTour.YeuCauVisa = tour.YeuCauVisa;
                existingTour.ThongTinVisa = tour.ThongTinVisa;
                existingTour.HinhAnh = tour.HinhAnh;
                existingTour.LichTrinh = tour.LichTrinh;
                existingTour.ThongTinChiTiet = tour.ThongTinChiTiet;

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(tour);
        }

        // ================= DELETE (GET) =================
        public IActionResult Delete(int id)
        {
            var tour = _context.Tours
                .FirstOrDefault(t => t.TourId == id);

            if (tour == null)
                return NotFound();

            return View(tour);
        }

        // ================= DELETE (POST) =================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var tour = _context.Tours
                .Include(t => t.TourImages)
                .Include(t => t.TourSchedule)
                .FirstOrDefault(t => t.TourId == id);

            if (tour != null)
            {
                // xóa ảnh trước (tránh lỗi FK)
                if (tour.TourImages != null)
                {
                    _context.TourImages.RemoveRange(tour.TourImages);
                }

                _context.Tours.Remove(tour);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}