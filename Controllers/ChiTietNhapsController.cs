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
    public class ChiTietNhapsController : Controller
    {
        private readonly AppDbContext _context;


        public ChiTietNhapsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: ChiTietNhaps
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.ChiTietNhaps.Include(c => c.PhieuNhap).Include(c => c.VatTu);
            return View(await appDbContext.ToListAsync());
        }

        // GET: ChiTietNhaps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietNhap = await _context.ChiTietNhaps
                .Include(c => c.PhieuNhap)
                .Include(c => c.VatTu)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chiTietNhap == null)
            {
                return NotFound();
            }

            return View(chiTietNhap);
        }

        // GET: ChiTietNhaps/Create
        public IActionResult Create()
        {
            ViewData["PhieuNhapId"] = new SelectList(_context.PhieuNhaps, "Id", "Id");
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
            return View();
        }

        // POST: ChiTietNhaps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PhieuNhapId,VatTuId,SoLuong")] ChiTietNhap chiTietNhap)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chiTietNhap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PhieuNhapId"] = new SelectList(_context.PhieuNhaps, "Id", "Id", chiTietNhap.PhieuNhapId);
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu", chiTietNhap.VatTuId);
            return View(chiTietNhap);
        }

        // GET: ChiTietNhaps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietNhap = await _context.ChiTietNhaps.FindAsync(id);
            if (chiTietNhap == null)
            {
                return NotFound();
            }
            ViewData["PhieuNhapId"] = new SelectList(_context.PhieuNhaps, "Id", "Id", chiTietNhap.PhieuNhapId);
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu", chiTietNhap.VatTuId);
            return View(chiTietNhap);
        }

        // POST: ChiTietNhaps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PhieuNhapId,VatTuId,SoLuong")] ChiTietNhap chiTietNhap)
        {
            if (id != chiTietNhap.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chiTietNhap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChiTietNhapExists(chiTietNhap.Id))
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
            ViewData["PhieuNhapId"] = new SelectList(_context.PhieuNhaps, "Id", "Id", chiTietNhap.PhieuNhapId);
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu", chiTietNhap.VatTuId);
            return View(chiTietNhap);
        }

        // GET: ChiTietNhaps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietNhap = await _context.ChiTietNhaps
                .Include(c => c.PhieuNhap)
                .Include(c => c.VatTu)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chiTietNhap == null)
            {
                return NotFound();
            }

            return View(chiTietNhap);
        }

        // POST: ChiTietNhaps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chiTietNhap = await _context.ChiTietNhaps.FindAsync(id);
            if (chiTietNhap != null)
            {
                _context.ChiTietNhaps.Remove(chiTietNhap);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChiTietNhapExists(int id)
        {
            return _context.ChiTietNhaps.Any(e => e.Id == id);
        }
    }
}