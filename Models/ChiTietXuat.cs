using System.ComponentModel.DataAnnotations.Schema;

namespace KhoXayDung.Models
{
    public class ChiTietXuat
    {
        public int Id { get; set; }

        public int PhieuXuatId { get; set; }
        public int VatTuId { get; set; }
        public int SoLuong { get; set; }

        [ForeignKey("PhieuXuatId")]
        public PhieuXuat PhieuXuat { get; set; }

        [ForeignKey("VatTuId")]
        public VatTu VatTu { get; set; }
    }
}