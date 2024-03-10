using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CuraHMS.Data.Models.Tables;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Mvc;
using CuraHMS.Data.Models;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Cura.HMS.Controllers
{
    public class HospitalVisitController : Controller
    {
        private readonly CuraDbContext _context;

        public HospitalVisitController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult HospitalVisit()
        {
            ViewBag.HospitalVisit = _context.Tb_HospitalVisit.ToList();
            ViewBag.Name = _context.Tb_Staff.ToList();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == 11).ToList();
            ViewBag.Category = _context.Tb_DataListItem.Where(x => x.DataListId == 12).ToList();
            ViewBag.Doctor = _context.Tb_Staff.ToList();
            return View();
        }

        public JsonResult SaveData(Tb_HospitalVisit tb_HospitalVisit)
        {
            try
            {
                var obj = new Tb_HospitalVisit();

                obj.Date = DateTime.Now;
                obj.PatientRegistrationId = tb_HospitalVisit.PatientRegistrationId;
                obj.Department = tb_HospitalVisit.Department;
                obj.Doctor = tb_HospitalVisit.Doctor;
                obj.TokenNo = tb_HospitalVisit.TokenNo;
                _context.Tb_HospitalVisit.Add(obj);
                
                _context.SaveChanges();
                return Json("Created Successfully!");

            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

    }
    public class HospitalVisit
    {
        public string Department { get; set; }
        public string TokenNo { get; set; }
        public string PatientName { get; set; }
        //public string CardNo { get; set; }

    }
}






