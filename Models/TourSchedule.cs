using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QUANLYDULICH.Models
{
    [Table("TourSchedule")]
    public class TourSchedule
    {
        [Key]
        public int ScheduleId { get; set; }

        [Required]
        public int TourId { get; set; }

        [ForeignKey("TourId")]
        public Tour? Tour { get; set; }

        // Ngày khởi hành của Tour
        public DateTime? NgayKhoiHanh { get; set; }

        // Số chỗ còn lại
        public int? SoChoConLai { get; set; }

        // ĐỔI TỪ int SANG DateTime? ĐỂ KHỚP VỚI SQL SERVER
        public DateTime? Ngay { get; set; }

        [StringLength(200)]
        public string TieuDe { get; set; } = string.Empty;

        public string NoiDung { get; set; } = string.Empty;
    }
}