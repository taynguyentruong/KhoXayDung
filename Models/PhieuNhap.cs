using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace KhoXayDung.Models
{
    public class PhieuNhap
    {
        public int Id { get; set; }

        [Required]
        public DateTime NgayNhap { get; set; }

        // Thêm các trường sau
        public string NguoiTaoId { get; set; }

        [ForeignKey("NguoiTaoId")]
        public virtual ApplicationUser NguoiTao { get; set; }

        public ICollection<ChiTietNhap> ChiTietNhaps { get; set; }
    }
}