using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QUANLYDULICH.Models
{
    [Table("TourImage")]
    public class TourImage
    {
        [Key]
        public int ImageId { get; set; }
        [ForeignKey("Tour")]
        public int TourId { get; set; }

        public string? ImageUrl { get; set; }

        public Tour? Tour { get; set; }
    }
}