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
    public class DanhMucVatTusController : Controller
    {
        private readonly AppDbContext _context;

        public DanhMucVatTusController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DanhMucVatTus
        public async Task<IActionResult> Index()
        {
            return View(await _context.DanhMucVatTus.ToListAsync());
        }

        // GET: DanhMucVatTus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var danhMucVatTu = await _context.DanhMucVatTus
                .FirstOrDefaultAsync(m => m.Id == id);
            if (danhMucVatTu == null)
            {
                return NotFound();
            }

            return View(danhMucVatTu);
        }

        // GET: DanhMucVatTus/Create
        [Authorize(Roles = "Manager")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: DanhMucVatTus/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TenDanhMuc")] DanhMucVatTu danhMucVatTu)
        {
            // Bỏ qua validation cho navigation property
            ModelState.Remove("VatTus");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(danhMucVatTu);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi thêm danh mục: " + ex.Message);
                    // Log lỗi
                    Console.WriteLine($"Error creating category: {ex.Message}");
                }
            }
            else
            {
                // Log các lỗi validation
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
            }

            return View(danhMucVatTu);
        }

        // GET: DanhMucVatTus/Edit/5
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var danhMucVatTu = await _context.DanhMucVatTus.FindAsync(id);
            if (danhMucVatTu == null)
            {
                return NotFound();
            }
            return View(danhMucVatTu);
        }

        // POST: DanhMucVatTus/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenDanhMuc")] DanhMucVatTu danhMucVatTu)
        {
            if (id != danhMucVatTu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(danhMucVatTu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DanhMucVatTuExists(danhMucVatTu.Id))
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
            return View(danhMucVatTu);
        }

        // GET: DanhMucVatTus/Delete/5
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var danhMucVatTu = await _context.DanhMucVatTus
                .FirstOrDefaultAsync(m => m.Id == id);
            if (danhMucVatTu == null)
            {
                return NotFound();
            }

            return View(danhMucVatTu);
        }

        // POST: DanhMucVatTus/Delete/5
        [Authorize(Roles = "Manager")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhMucVatTu = await _context.DanhMucVatTus.FindAsync(id);
            if (danhMucVatTu != null)
            {
                _context.DanhMucVatTus.Remove(danhMucVatTu);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DanhMucVatTuExists(int id)
        {
            return _context.DanhMucVatTus.Any(e => e.Id == id);
        }
    }
}