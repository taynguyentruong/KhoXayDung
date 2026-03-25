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
    public class PhieuNhapsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PhieuNhapsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: PhieuNhaps
        public async Task<IActionResult> Index()
        {
            var phieuNhaps = await _context.PhieuNhaps
                .Include(p => p.NguoiTao)
                .ToListAsync();
            return View(phieuNhaps);
        }

        // GET: PhieuNhaps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuNhap = await _context.PhieuNhaps
                .FirstOrDefaultAsync(m => m.Id == id);
            if (phieuNhap == null)
            {
                return NotFound();
            }

            return View(phieuNhap);
        }

        // GET: PhieuNhaps/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PhieuNhaps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NgayNhap")] PhieuNhap phieuNhap)
        {
            if (ModelState.IsValid)
            {
                phieuNhap.NguoiTaoId = _userManager.GetUserId(User);
                _context.Add(phieuNhap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(phieuNhap);
        }
        // GET: PhieuNhaps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuNhap = await _context.PhieuNhaps.FindAsync(id);
            if (phieuNhap == null)
            {
                return NotFound();
            }
            return View(phieuNhap);
        }

        // POST: PhieuNhaps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NgayNhap")] PhieuNhap phieuNhap)
        {
            if (id != phieuNhap.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phieuNhap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhieuNhapExists(phieuNhap.Id))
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
            return View(phieuNhap);
        }

        // GET: PhieuNhaps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuNhap = await _context.PhieuNhaps
                .FirstOrDefaultAsync(m => m.Id == id);
            if (phieuNhap == null)
            {
                return NotFound();
            }

            return View(phieuNhap);
        }

        // POST: PhieuNhaps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var phieuNhap = await _context.PhieuNhaps.FindAsync(id);
            if (phieuNhap != null)
            {
                _context.PhieuNhaps.Remove(phieuNhap);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PhieuNhapExists(int id)
        {
            return _context.PhieuNhaps.Any(e => e.Id == id);
        }

        public IActionResult NhapKho()
        {
            ViewBag.VatTus = new SelectList(_context.VatTus, "Id", "TenVatTu");
            return View(new PhieuNhapViewModel { ChiTietNhaps = new List<ChiTietNhapItem> { new ChiTietNhapItem() } });
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NhapKho(PhieuNhapViewModel model)
        {
            if (ModelState.IsValid)
            {
                var phieu = new PhieuNhap
                {
                    NgayNhap = model.NgayNhap,
                    NguoiTaoId = _userManager.GetUserId(User)
                };

                foreach (var item in model.ChiTietNhaps)
                {
                    if (item.SoLuong > 0)
                    {
                        var ct = new ChiTietNhap
                        {
                            PhieuNhapId = phieu.Id,
                            VatTuId = item.VatTuId,
                            SoLuong = item.SoLuong
                        };
                        _context.ChiTietNhaps.Add(ct);

                        // Cập nhật tồn kho
                        var vatTu = await _context.VatTus.FindAsync(item.VatTuId);
                        if (vatTu != null)
                        {
                            vatTu.SoLuongTon += item.SoLuong;
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.VatTus = new SelectList(_context.VatTus, "Id", "TenVatTu");
            return View(model);
        }
    }
}