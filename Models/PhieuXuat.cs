using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KhoXayDung.Models
{
    public class PhieuXuat
    {
        public int Id { get; set; }

        [Display(Name = "Ngày xuất")]
        [DataType(DataType.Date)]
        public DateTime NgayXuat { get; set; }

        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        // Thêm các trường sau
        public string NguoiTaoId { get; set; }

        [ForeignKey("NguoiTaoId")]
        public virtual ApplicationUser NguoiTao { get; set; }

        public ICollection<ChiTietXuat>? ChiTietPhieuXuats { get; set; }
    }
}