using KhoXayDung.Models;
using KhoXayDung.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KhoXayDung.Controllers
{
    public class PhieuXuatsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public PhieuXuatsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        // GET: PhieuXuats
        public async Task<IActionResult> Index()
        {
            return View(await _context.PhieuXuats.ToListAsync());
        }

        // GET: PhieuXuats/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuXuat = await _context.PhieuXuats
                .FirstOrDefaultAsync(m => m.Id == id);
            if (phieuXuat == null)
            {
                return NotFound();
            }

            return View(phieuXuat);
        }

        // GET: PhieuXuats/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PhieuXuats/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Employee,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NgayXuat,GhiChu")] PhieuXuat phieuXuat)
        {
            if (ModelState.IsValid)
            {
                phieuXuat.NguoiTaoId = _userManager.GetUserId(User);
                _context.Add(phieuXuat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(phieuXuat);
        }

        // GET: PhieuXuats/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuXuat = await _context.PhieuXuats.FindAsync(id);
            if (phieuXuat == null)
            {
                return NotFound();
            }
            return View(phieuXuat);
        }

        // POST: PhieuXuats/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NgayXuat")] PhieuXuat phieuXuat)
        {
            if (id != phieuXuat.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phieuXuat);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhieuXuatExists(phieuXuat.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(phieuXuat);
        }

        // GET: PhieuXuats/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuXuat = await _context.PhieuXuats
                .FirstOrDefaultAsync(m => m.Id == id);
            if (phieuXuat == null)
            {
                return NotFound();
            }

            return View(phieuXuat);
        }

        // POST: PhieuXuats/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var phieuXuat = await _context.PhieuXuats.FindAsync(id);
            if (phieuXuat != null)
            {
                _context.PhieuXuats.Remove(phieuXuat);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PhieuXuatExists(int id)
        {
            return _context.PhieuXuats.Any(e => e.Id == id);
        }
        public IActionResult XuatKho()
        {
            var viewModel = new PhieuXuatViewModel
            {
                VatTus = _context.VatTus.Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.TenVatTu
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: PhieuXuats/XuatKho
        [Authorize(Roles = "Employee,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XuatKho(PhieuXuatViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.VatTus = _context.VatTus.Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.TenVatTu
                }).ToList();
                return View(model);
            }

            // Kiểm tra tồn kho
            var vatTu = await _context.VatTus.FindAsync(model.VatTuId);
            if (vatTu == null || vatTu.SoLuongTon < model.SoLuong)
            {
                ModelState.AddModelError("", "Không đủ số lượng tồn kho.");
                model.VatTus = _context.VatTus.Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.TenVatTu
                }).ToList();
                return View(model);
            }

            // Tạo phiếu xuất
            var phieuXuat = new PhieuXuat
            {
                NgayXuat = model.NgayXuat,
                GhiChu = model.GhiChu
            };
            _context.PhieuXuats.Add(phieuXuat);
            await _context.SaveChangesAsync();

            // Tạo chi tiết phiếu xuất
            var chiTiet = new ChiTietXuat
            {
                PhieuXuatId = phieuXuat.Id,
                VatTuId = model.VatTuId,
                SoLuong = model.SoLuong
            };
            _context.ChiTietXuats.Add(chiTiet);

            // Cập nhật tồn kho
            vatTu.SoLuongTon -= model.SoLuong;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}