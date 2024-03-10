using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Mvc;
using CuraHMS.Data.Models.Tables;

namespace Cura.HMS.Controllers.Master
{
    public class InvestigationDataController : Controller
    {
        private readonly CuraDbContext _context;

        public InvestigationDataController(CuraDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Tb_InvestigationData.ToListAsync());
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
        public async Task<IActionResult> Create([Bind("InvestigationListId,InvestigationListName")] Tb_InvestigationData tb_InvestigationData)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tb_InvestigationData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tb_InvestigationData);
        }

        // GET: DataList/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_InvestigationData = await _context.Tb_InvestigationData.FindAsync(id);
            if (tb_InvestigationData == null)
            {
                return NotFound();
            }
            return View(tb_InvestigationData);
        }

        // POST: DataList/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InvestigationListId,InvestigationListName")] Tb_InvestigationData tb_InvestigationData)
        {
            if (id != tb_InvestigationData.InvestigationListId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tb_InvestigationData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tb_InvestigationDataExists(tb_InvestigationData.InvestigationListId))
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
            return View(tb_InvestigationData);
        }

        // GET: DataList/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_InvestigationData = await _context.Tb_InvestigationData
                .FirstOrDefaultAsync(m => m.InvestigationListId == id);
            if (tb_InvestigationData == null)
            {
                return NotFound();
            }

            return View(tb_InvestigationData);
        }

        // POST: DataList/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tb_InvestigationData = await _context.Tb_InvestigationData.FindAsync(id);
            _context.Tb_InvestigationData.Remove(tb_InvestigationData);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Tb_InvestigationDataExists(int id)
        {
            return _context.Tb_InvestigationData.Any(e => e.InvestigationListId == id);
        }
    }
}