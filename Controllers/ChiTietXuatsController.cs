using KhoXayDung.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KhoXayDung.Controllers
{
    [Authorize]
    public class ChiTietXuatsController : Controller
    {
        private readonly AppDbContext _context;

        public ChiTietXuatsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: ChiTietXuats
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.ChiTietXuats.Include(c => c.PhieuXuat).Include(c => c.VatTu);
            return View(await appDbContext.ToListAsync());
        }

        // GET: ChiTietXuats/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietXuat = await _context.ChiTietXuats
                .Include(c => c.PhieuXuat)
                .Include(c => c.VatTu)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chiTietXuat == null)
            {
                return NotFound();
            }

            return View(chiTietXuat);
        }

        // GET: ChiTietXuats/Create
        public IActionResult Create()
        {
            ViewData["PhieuXuatId"] = new SelectList(_context.PhieuXuats, "Id", "Id");
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
            return View();
        }

        // POST: ChiTietXuats/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PhieuXuatId,VatTuId,SoLuong")] ChiTietXuat chiTietXuat)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chiTietXuat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PhieuXuatId"] = new SelectList(_context.PhieuXuats, "Id", "Id", chiTietXuat.PhieuXuatId);
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu", chiTietXuat.VatTuId);
            return View(chiTietXuat);
        }

        // GET: ChiTietXuats/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietXuat = await _context.ChiTietXuats.FindAsync(id);
            if (chiTietXuat == null)
            {
                return NotFound();
            }
            ViewData["PhieuXuatId"] = new SelectList(_context.PhieuXuats, "Id", "Id", chiTietXuat.PhieuXuatId);
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu", chiTietXuat.VatTuId);
            return View(chiTietXuat);
        }

        // POST: ChiTietXuats/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PhieuXuatId,VatTuId,SoLuong")] ChiTietXuat chiTietXuat)
        {
            if (id != chiTietXuat.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chiTietXuat);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChiTietXuatExists(chiTietXuat.Id))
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
            ViewData["PhieuXuatId"] = new SelectList(_context.PhieuXuats, "Id", "Id", chiTietXuat.PhieuXuatId);
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu", chiTietXuat.VatTuId);
            return View(chiTietXuat);
        }

        // GET: ChiTietXuats/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietXuat = await _context.ChiTietXuats
                .Include(c => c.PhieuXuat)
                .Include(c => c.VatTu)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chiTietXuat == null)
            {
                return NotFound();
            }

            return View(chiTietXuat);
        }

        // POST: ChiTietXuats/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chiTietXuat = await _context.ChiTietXuats.FindAsync(id);
            if (chiTietXuat != null)
            {
                _context.ChiTietXuats.Remove(chiTietXuat);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChiTietXuatExists(int id)
        {
            return _context.ChiTietXuats.Any(e => e.Id == id);
        }
    }
}