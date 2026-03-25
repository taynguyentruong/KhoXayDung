using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace KhoXayDung.Models
{
    public class VatTu
    {
        public VatTu()
        {
            ChiTietNhaps = new HashSet<ChiTietNhap>();
            ChiTietXuats = new HashSet<ChiTietXuat>();
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "Tên vật tư là bắt buộc")]
        [StringLength(255, ErrorMessage = "Tên vật tư không quá 255 ký tự")]
        public string TenVatTu { get; set; }

        [StringLength(50, ErrorMessage = "Đơn vị tính không quá 50 ký tự")]
        public string DonViTinh { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn phải là số dương")]
        public int SoLuongTon { get; set; }

        public int? DanhMucId { get; set; }

        [ForeignKey("DanhMucId")]
        public virtual DanhMucVatTu DanhMuc { get; set; }

        public virtual ICollection<ChiTietNhap> ChiTietNhaps { get; set; }
        public virtual ICollection<ChiTietXuat> ChiTietXuats { get; set; }
    }
}