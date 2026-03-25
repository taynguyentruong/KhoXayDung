using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace KhoXayDung.ViewModels
{
    public class PhieuXuatViewModel
    {
        [Display(Name = "Ngày xuất")]
        [DataType(DataType.Date)]
        public DateTime NgayXuat { get; set; } = DateTime.Now;

        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Required]
        [Display(Name = "Vật tư")]
        public int VatTuId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        [Display(Name = "Số lượng xuất")]
        public int SoLuong { get; set; }

        // Dùng cho dropdown danh sách vật tư
        public List<SelectListItem>? VatTus { get; set; }
    }
}
