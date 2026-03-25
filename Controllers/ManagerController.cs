using KhoXayDung.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KhoXayDung.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly AppDbContext _context;

        public ManagerController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Thống kê tổng quan cho quản lý
            var tongVatTu = _context.VatTus.Count();
            var tongNhap = _context.PhieuNhaps.Count();
            var tongXuat = _context.PhieuXuats.Count();

            ViewBag.TongVatTu = tongVatTu;
            ViewBag.TongNhap = tongNhap;
            ViewBag.TongXuat = tongXuat;

            return View();
        }

        // Các action quản lý khác
    }
}
