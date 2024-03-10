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
    public class ConsultancyBillDataController : Controller
    {

        private readonly CuraDbContext _context;

        public ConsultancyBillDataController(CuraDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tb_ConsultancyBillData.ToListAsync());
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
        public async Task<IActionResult> Create([Bind("ConsultancyDataId,ConsultancyDataName")] Tb_ConsultancyBillData tb_ConsultancyBillData)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tb_ConsultancyBillData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tb_ConsultancyBillData);
        }

        // GET: DataList/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_ConsultancyBillData = await _context.Tb_ConsultancyBillData.FindAsync(id);
            if (tb_ConsultancyBillData == null)
            {
                return NotFound();
            }
            return View(tb_ConsultancyBillData);
        }

        // POST: DataList/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ConsultancyDataId,ConsultancyDataName")] Tb_ConsultancyBillData tb_ConsultancyBillData)
        {
            if (id != tb_ConsultancyBillData.ConsultancyDataId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tb_ConsultancyBillData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tb_ConsultancyBillDataExists(tb_ConsultancyBillData.ConsultancyDataId))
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
            return View(tb_ConsultancyBillData);
        }

        // GET: DataList/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_ConsultancyBillData = await _context.Tb_ConsultancyBillData
                .FirstOrDefaultAsync(m => m.ConsultancyDataId == id);
            if (tb_ConsultancyBillData == null)
            {
                return NotFound();
            }

            return View(tb_ConsultancyBillData);
        }

        // POST: DataList/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tb_ConsultancyBillData = await _context.Tb_ConsultancyBillData.FindAsync(id);
            _context.Tb_ConsultancyBillData.Remove(tb_ConsultancyBillData);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Tb_ConsultancyBillDataExists(int id)
        {
            return _context.Tb_ConsultancyBillData.Any(e => e.ConsultancyDataId == id);
        }
    }
}