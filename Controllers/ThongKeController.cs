using KhoXayDung.Models;
using KhoXayDung.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KhoXayDung.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ThongKeController : Controller
    {
        private readonly AppDbContext _context;

        public ThongKeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var thongKe = _context.VatTus
                .Select(v => new ThongKeViewModel
                {
                    TenVatTu = v.TenVatTu,
                    SoLuongNhap = v.ChiTietNhaps!.Sum(c => c.SoLuong),
                    SoLuongXuat = v.ChiTietXuats!.Sum(c => c.SoLuong),
                    TonKho = v.ChiTietNhaps!.Sum(c => c.SoLuong) - v.ChiTietXuats!.Sum(c => c.SoLuong)
                }).ToList();

            return View(thongKe);
        }
    }
}