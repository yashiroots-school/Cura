using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;

namespace Cura.HMS.Controllers.Master
{
    public class DataListController : Controller
    {
        private readonly CuraDbContext _context;

        public DataListController(CuraDbContext context)
        {
            _context = context;
        }

        // GET: DataList
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tb_DataList.ToListAsync());
        }

        // GET: DataList/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_DataList = await _context.Tb_DataList
                .FirstOrDefaultAsync(m => m.DataListId == id);
            if (tb_DataList == null)
            {
                return NotFound();
            }

            return View(tb_DataList);
        }

        // GET: DataList/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DataList/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DataListId,DataListName")] Tb_DataList tb_DataList)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tb_DataList);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tb_DataList);
        }

        // GET: DataList/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_DataList = await _context.Tb_DataList.FindAsync(id);
            if (tb_DataList == null)
            {
                return NotFound();
            }
            return View(tb_DataList);
        }

        // POST: DataList/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DataListId,DataListName")] Tb_DataList tb_DataList)
        {
            if (id != tb_DataList.DataListId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tb_DataList);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tb_DataListExists(tb_DataList.DataListId))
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
            return View(tb_DataList);
        }

        // GET: DataList/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_DataList = await _context.Tb_DataList
                .FirstOrDefaultAsync(m => m.DataListId == id);
            if (tb_DataList == null)
            {
                return NotFound();
            }

            return View(tb_DataList);
        }

        // POST: DataList/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tb_DataList = await _context.Tb_DataList.FindAsync(id);
            _context.Tb_DataList.Remove(tb_DataList);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Tb_DataListExists(int id)
        {
            return _context.Tb_DataList.Any(e => e.DataListId == id);
        }
    }
}
