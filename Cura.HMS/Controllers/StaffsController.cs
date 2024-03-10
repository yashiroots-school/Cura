using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;

namespace Cura.HMS.Controllers
{
    public class StaffsController : Controller
    {
        private readonly CuraDbContext _context;

        public StaffsController(CuraDbContext context)
        {
            _context = context;
        }

        // GET: Staffs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tb_Staff.ToListAsync());
        }

        // GET: Staffs/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_Staff = await _context.Tb_Staff
                .FirstOrDefaultAsync(m => m.StaffId == id);
            if (tb_Staff == null)
            {
                return NotFound();
            }

            return View(tb_Staff);
        }

        public IActionResult Edit()
        {
            try
            {
                return null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        // GET: Staffs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Staffs/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StaffId,StaffName,PhoneNumber,Address,SurName,DateOfJoining,DateOfBirth,Gender,BloodGroup,EmailId,Place,AdarCardNumber,DocumentAdarCard,PanCardNumber,DocumentPancard,PassportNumber,DocumentPassport,Department,Designation,Document")] Tb_Staff tb_Staff)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tb_Staff);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tb_Staff);
        }

        // GET: Staffs/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_Staff = await _context.Tb_Staff.FindAsync(id);
            if (tb_Staff == null)
            {
                return NotFound();
            }
            return View(tb_Staff);
        }

        // POST: Staffs/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("StaffId,StaffName,PhoneNumber,Address,SurName,DateOfJoining,DateOfBirth,Gender,BloodGroup,EmailId,Place,AdarCardNumber,DocumentAdarCard,PanCardNumber,DocumentPancard,PassportNumber,DocumentPassport,Department,Designation,Document")] Tb_Staff tb_Staff)
        {
            if (id != tb_Staff.StaffId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tb_Staff);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tb_StaffExists(tb_Staff.StaffId))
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
            return View(tb_Staff);
        }

        // GET: Staffs/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_Staff = await _context.Tb_Staff
                .FirstOrDefaultAsync(m => m.StaffId == id);
            if (tb_Staff == null)
            {
                return NotFound();
            }

            return View(tb_Staff);
        }

        // POST: Staffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var tb_Staff = await _context.Tb_Staff.FindAsync(id);
            _context.Tb_Staff.Remove(tb_Staff);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Tb_StaffExists(long id)
        {
            return _context.Tb_Staff.Any(e => e.StaffId == id);
        }
    }
}
