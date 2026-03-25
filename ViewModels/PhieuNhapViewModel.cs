namespace KhoXayDung.ViewModels
{
    public class ChiTietNhapItem
    {
        public int VatTuId { get; set; }
        public int SoLuong { get; set; }
    }

    public class PhieuNhapViewModel
    {
        public DateTime NgayNhap { get; set; }
        public List<ChiTietNhapItem> ChiTietNhaps { get; set; }
    }
}
