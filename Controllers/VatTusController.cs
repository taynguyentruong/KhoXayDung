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
    public class VatTusController : Controller
    {
        private readonly AppDbContext _context;

        public VatTusController(AppDbContext context)
        {
            _context = context;
        }

        // GET: VatTus
        public async Task<IActionResult> Index()
        {
            var items = await _context.VatTus.Include(v => v.DanhMuc).ToListAsync();
            return View(items);
        }

        // GET: VatTus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vatTu = await _context.VatTus
                .Include(v => v.DanhMuc)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vatTu == null)
            {
                return NotFound();
            }

            return View(vatTu);
        }

        // GET: VatTus/Create
        [Authorize(Roles = "Manager")]
        public IActionResult Create()
        {
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucVatTus, "Id", "TenDanhMuc");
            return View();
        }

        // POST: VatTus/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VatTu vatTu)
        {
            // Bỏ qua validation cho các navigation properties
            ModelState.Remove("DanhMuc");
            ModelState.Remove("ChiTietNhaps");
            ModelState.Remove("ChiTietXuats");

            if (ModelState.IsValid)
            {
                try
                {
                    // Đảm bảo các collection được khởi tạo
                    vatTu.ChiTietNhaps ??= new List<ChiTietNhap>();
                    vatTu.ChiTietXuats ??= new List<ChiTietXuat>();

                    _context.Add(vatTu);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi thêm vật tư: " + ex.Message);

                    // Log lỗi chi tiết
                    Console.WriteLine($"Error: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                    }
                }
            }
            else
            {
                // Log các lỗi validation
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
            }

            ViewData["DanhMucId"] = new SelectList(_context.DanhMucVatTus, "Id", "TenDanhMuc", vatTu.DanhMucId);
            return View(vatTu);
        }

        // GET: VatTus/Edit/5
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vatTu = await _context.VatTus.FindAsync(id);
            if (vatTu == null)
            {
                return NotFound();
            }
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucVatTus, "Id", "TenDanhMuc", vatTu.DanhMucId);
            return View(vatTu);
        }

        // POST: VatTus/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenVatTu,DonViTinh,SoLuongTon,DanhMucId")] VatTu vatTu)
        {
            if (id != vatTu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vatTu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VatTuExists(vatTu.Id))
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
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucVatTus, "Id", "TenDanhMuc", vatTu.DanhMucId);
            return View(vatTu);
        }


        // GET: VatTus/Delete/5
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vatTu = await _context.VatTus
                .Include(v => v.DanhMuc)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vatTu == null)
            {
                return NotFound();
            }

            return View(vatTu);
        }

        // POST: VatTus/Delete/5
        [Authorize(Roles = "Manager")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vatTu = await _context.VatTus.FindAsync(id);
            if (vatTu != null)
            {
                _context.VatTus.Remove(vatTu);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VatTuExists(int id)
        {
            return _context.VatTus.Any(e => e.Id == id);
        }
    }
}