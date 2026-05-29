using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QUANLYDULICH.Models
{
    public class Tour
    {
        public int TourId { get; set; }

        public string TenTour { get; set; } = string.Empty;

        public string? MoTa { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        public string? DiaDiem { get; set; }

        public string? LoaiTour { get; set; }

        public bool YeuCauVisa { get; set; }

        public string? ThongTinVisa { get; set; }

        public string? HinhAnh { get; set; }
        public string? LichTrinh { get; set; }

        public string? ThongTinChiTiet { get; set; }
        public ICollection<TourImage>? TourImages { get; set; }
        public ICollection<TourSchedule>? TourSchedule { get; set; }
    }
}
