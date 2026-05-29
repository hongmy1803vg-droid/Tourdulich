using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QUANLYDULICH.Data;
using QUANLYDULICH.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;


namespace QUANLYDULICH.Controllers
{
    [Authorize]
    public class DatTourController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DatTourController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // HIỂN THỊ FORM ĐẶT TOUR
        // =========================

        public async Task<IActionResult> Create(int id)
        {
            var tour = await _context.Tours
                .FirstOrDefaultAsync(x => x.TourId == id);

            if (tour == null)
            {
                return NotFound();
            }

            // truyền tour qua view

            ViewBag.Tour = tour;

            // tạo model mặc định

            var datTour = new DatTour
            {
                TourId = tour.TourId,
                DonGia = tour.Gia,
                SoNguoi = 1,
                TongTien = tour.Gia
            };

            return View(datTour);
        }

        // =========================
        // XỬ LÝ ĐẶT TOUR
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DatTour datTour)
        {
            // lấy tour từ database

            var tour = await _context.Tours
                .FirstOrDefaultAsync(x => x.TourId == datTour.TourId);

            if (tour == null)
            {
                return NotFound();
            }

            // truyền lại ViewBag nếu lỗi

            ViewBag.Tour = tour;

            // kiểm tra dữ liệu

            if (!ModelState.IsValid)
            {
                return View(datTour);
            }

            // =========================
            // TÍNH TOÁN
            // =========================

            datTour.DonGia = tour.Gia;

            datTour.TongTien =
                datTour.DonGia * datTour.SoNguoi;

            // =========================
            // MÃ ĐẶT TOUR
            // =========================

            datTour.MaDatTour =
                "DT" + DateTime.Now.Ticks.ToString().Substring(10);

            // =========================
            // TRẠNG THÁI
            // =========================

            datTour.TrangThai =
                "Chờ xác nhận";

            datTour.TrangThaiThanhToan =
                "Chưa thanh toán";

            // =========================
            // NGÀY ĐẶT
            // =========================

            datTour.NgayDat =
                DateTime.Now;

            // =========================
            // KHÔNG GÁN datTour.Id

            // SQL TỰ TĂNG
            // =========================
             datTour.Id = 0;
            datTour.UserId =
                    User.FindFirstValue(ClaimTypes.NameIdentifier);
            _context.DatTour.Add(datTour);

            await _context.SaveChangesAsync();

            TempData["success"] =
                "Đặt tour thành công!";

            return RedirectToAction("Payment", new
            {
                id = datTour.Id
            });

        }

        public async Task<IActionResult> Payment(int id)
        {
            var datTour = await _context.DatTour
                .Include(x => x.Tour)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (datTour == null)
            {
                return NotFound();
            }

            return View(datTour);
        }
        public async Task<IActionResult> Success(int id)
        {
            var datTour = await _context.DatTour
                .Include(x => x.Tour)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (datTour == null)
            {
                return NotFound();
            }

            return View(datTour);
        }
        [Authorize]
        public async Task<IActionResult> MyBookings()
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            var bookings =
                await _context.DatTour
                .Include(x => x.Tour)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.NgayDat)
                .ToListAsync();

            return View(bookings);
        }
    }
}