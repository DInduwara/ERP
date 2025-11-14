using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ERP.Web.Data;
using ERP.Web.Models;
using ERP.Web.Helpers;

namespace ERP.Web.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly AppDbContext _context;

        public SuppliersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Suppliers
        public async Task<IActionResult> Index(string? search, string? sortOrder, int pageNumber = 1)
        {
            ViewData["CurrentSearch"] = search;
            ViewData["CodeSortParm"] = String.IsNullOrEmpty(sortOrder) ? "code_desc" : "";
            ViewData["NameSortParm"] = sortOrder == "name" ? "name_desc" : "name";

            var query = _context.Suppliers.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(x => x.Codev.Contains(s) || x.Namev.Contains(s));
            }

            query = sortOrder switch
            {
                "code_desc" => query.OrderByDescending(x => x.Codev),
                "name"      => query.OrderBy(x => x.Namev),
                "name_desc" => query.OrderByDescending(x => x.Namev),
                _           => query.OrderBy(x => x.Codev)
            };

            const int pageSize = 10;
            var model = await PaginatedList<Supplier>.CreateAsync(query, pageNumber, pageSize);
            return View(model);
        }

        // GET: Suppliers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(m => m.Codev == id);
            if (supplier == null)
            {
                return NotFound();
            }

            return View(supplier);
        }

        // GET: Suppliers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Suppliers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codev,Namev,Add1v,Addv,Cityv,Statev,Countryv,Phonev,Mobilev,Faxv,Commentsv,CreatedAt,UpdatedAt,RowVersion")] Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _context.Add(supplier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        // GET: Suppliers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
            {
                return NotFound();
            }
            return View(supplier);
        }

        // POST: Suppliers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Codev,Namev,Add1v,Addv,Cityv,Statev,Countryv,Phonev,Mobilev,Faxv,Commentsv,CreatedAt,UpdatedAt,RowVersion")] Supplier supplier)
        {
            if (id != supplier.Codev) return NotFound();
            if (!ModelState.IsValid) return View(supplier);

            try
            {
                // Ensure concurrency check uses original rowversion
                _context.Entry(supplier).Property(x => x.RowVersion).OriginalValue = supplier.RowVersion;

                _context.Update(supplier);
                await _context.SaveChangesAsync();
                TempData["StatusMessage"] = "Supplier updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                var db = await _context.Suppliers.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Codev == supplier.Codev);

                if (db == null)
                {
                    ModelState.AddModelError(string.Empty, "Unable to save. The supplier was deleted by another user.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty,
                        "The record was modified by another user after you loaded it. "
                    + "The current database values are now loaded. Review and save again if desired.");

                    supplier.RowVersion = db.RowVersion; // refresh token
                    ModelState.Remove(nameof(Supplier.RowVersion));
                }
                return View(supplier);
            }
        }

        // GET: Suppliers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(m => m.Codev == id);
            if (supplier == null)
            {
                return NotFound();
            }

            return View(supplier);
        }

        // POST: Suppliers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SupplierExists(string id)
        {
            return _context.Suppliers.Any(e => e.Codev == id);
        }
    }
}
