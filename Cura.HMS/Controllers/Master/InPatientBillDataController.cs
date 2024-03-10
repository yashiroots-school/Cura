using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class InPatientBillDataController : Controller
    {
        private readonly CuraDbContext _context;

        public InPatientBillDataController(CuraDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tb_InPatientBillData.ToListAsync());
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
        public async Task<IActionResult> Create([Bind("PatientBillDataId,PatientBillDataName")] Tb_InPatientBillData tbInPatientBillData)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tbInPatientBillData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tbInPatientBillData);
        }

        // GET: DataList/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbInPatientBillData = await _context.Tb_InPatientBillData.FindAsync(id);
            if (tbInPatientBillData == null)
            {
                return NotFound();
            }
            return View(tbInPatientBillData);
        }

        // POST: DataList/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientBillDataId,PatientBillDataName")] Tb_InPatientBillData tb_InPatientBillData)
        {
            if (id != tb_InPatientBillData.PatientBillDataId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tb_InPatientBillData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tb_InPatientBillDataExists(tb_InPatientBillData.PatientBillDataId))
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
            return View(tb_InPatientBillData);
        }

        // GET: DataList/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_InPatientBillData = await _context.Tb_InPatientBillData
                .FirstOrDefaultAsync(m => m.PatientBillDataId == id);
            if (tb_InPatientBillData == null)
            {
                return NotFound();
            }

            return View(tb_InPatientBillData);
        }

        // POST: DataList/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tb_InPatientBillData = await _context.Tb_InPatientBillData.FindAsync(id);
            _context.Tb_InPatientBillData.Remove(tb_InPatientBillData);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Tb_InPatientBillDataExists(int id)
        {
            return _context.Tb_InPatientBillData.Any(e => e.PatientBillDataId == id);
        }
    }
}