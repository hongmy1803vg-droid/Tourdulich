using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QUANLYDULICH.Models
{
    public class DatTour
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // =========================
        // MÃ ĐẶT TOUR
        // =========================

        [StringLength(20)]
        public string MaDatTour { get; set; } = string.Empty;

        // =========================
        // KHÓA NGOẠI TOUR
        // =========================

        [Required]
        public int TourId { get; set; }

        [ForeignKey("TourId")]
        public Tour? Tour { get; set; }

        // =========================
        // THÔNG TIN KHÁCH HÀNG
        // =========================

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15)]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        // =========================
        // THÔNG TIN ĐẶT TOUR
        // =========================

        [Required(ErrorMessage = "Vui lòng chọn ngày khởi hành")]
        [DataType(DataType.Date)]
        public DateTime NgayKhoiHanh { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số người")]
        [Range(1, 100, ErrorMessage = "Số người phải lớn hơn 0")]
        public int SoNguoi { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        // =========================
        // THANH TOÁN
        // =========================

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        [StringLength(50)]
        public string PhuongThucThanhToan { get; set; } = string.Empty;

        [StringLength(50)]
        public string TrangThaiThanhToan { get; set; }
            = "Chưa thanh toán";

        // =========================
        // GIÁ TOUR
        // =========================

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        // =========================
        // TRẠNG THÁI ĐƠN
        // =========================

        [StringLength(50)]
        public string TrangThai { get; set; }
            = "Chờ xác nhận";

        // =========================
        // THỜI GIAN
        // =========================

        public DateTime NgayDat { get; set; }
            = DateTime.Now;
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }
    }
}