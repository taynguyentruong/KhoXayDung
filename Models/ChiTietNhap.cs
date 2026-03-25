using System.ComponentModel.DataAnnotations.Schema;

namespace KhoXayDung.Models
{
    public class ChiTietNhap
    {
        public int Id { get; set; }

        public int PhieuNhapId { get; set; }
        public int VatTuId { get; set; }
        public int SoLuong { get; set; }

        [ForeignKey("PhieuNhapId")]
        public PhieuNhap PhieuNhap { get; set; }

        [ForeignKey("VatTuId")]
        public VatTu VatTu { get; set; }
    }
}