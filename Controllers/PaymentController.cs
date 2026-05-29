using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QUANLYDULICH.Data;
using QUANLYDULICH.Models;

namespace QUANLYDULICH.Controllers
{
    [Route("api/payment")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            Console.WriteLine("WEBHOOK ĐÃ CHẠY");
            using var reader =
                new StreamReader(Request.Body);

            var body =
                await reader.ReadToEndAsync();

            Console.WriteLine(body);

            var data =
                JsonConvert.DeserializeObject<CassoWebhook>(body);

            if (data == null)
            {
                return BadRequest();
            }

            // nội dung chuyển khoản

            string maDatTour =
                data.description.Trim();

            // tìm đơn

            var datTour =
                _context.DatTour
                .FirstOrDefault(x =>
                    x.MaDatTour == maDatTour);

            if (datTour == null)
            {
                return NotFound();
            }

            // cập nhật trạng thái

            datTour.TrangThaiThanhToan =
                "Đã thanh toán";

            datTour.TrangThai =
                "Đã xác nhận";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true
            });
        }
    }
}