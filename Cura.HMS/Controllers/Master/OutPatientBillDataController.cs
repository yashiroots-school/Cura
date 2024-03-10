using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using Microsoft.EntityFrameworkCore;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class OutPatientBillDataController : Controller
    {
        private readonly CuraDbContext _context;

        public OutPatientBillDataController(CuraDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tb_OutPatientBillData.ToListAsync());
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
        public async Task<IActionResult> Create([Bind("OutPatientDataId,OutPatientDataName")] Tb_OutPatientBillData tb_OutPatientBillData)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tb_OutPatientBillData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tb_OutPatientBillData);
        }

        // GET: DataList/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_OutPatientBillData = await _context.Tb_OutPatientBillData.FindAsync(id);
            if (tb_OutPatientBillData == null)
            {
                return NotFound();
            }
            return View(tb_OutPatientBillData);
        }

        // POST: DataList/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OutPatientDataId,OutPatientDataName")] Tb_OutPatientBillData tb_OutPatientBillData)
        {
            if (id != tb_OutPatientBillData.OutPatientDataId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tb_OutPatientBillData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tb_OutPatientBillDataExists(tb_OutPatientBillData.OutPatientDataId))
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
            return View(tb_OutPatientBillData);
        }

        // GET: DataList/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_OutPatientBillData = await _context.Tb_OutPatientBillData
                .FirstOrDefaultAsync(m => m.OutPatientDataId == id);
            if (tb_OutPatientBillData == null)
            {
                return NotFound();
            }

            return View(tb_OutPatientBillData);
        }

        // POST: DataList/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tb_OutPatientBillData = await _context.Tb_OutPatientBillData.FindAsync(id);
            _context.Tb_OutPatientBillData.Remove(tb_OutPatientBillData);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Tb_OutPatientBillDataExists(int id)
        {
            return _context.Tb_OutPatientBillData.Any(e => e.OutPatientDataId == id);
        }

    }
}