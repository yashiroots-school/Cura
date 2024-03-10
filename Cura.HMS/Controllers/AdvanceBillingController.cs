using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;


namespace Cura.HMS.Controllers
{
    public class AdvanceBillingController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public AdvanceBillingController(CuraDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
         public IActionResult Index()
        {
            try
            {
                var data = Convert.ToInt32(HttpContext.Session.GetInt32("userid"));
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                ViewBag.ConsultancyType = _context.Tb_ConsultancyBillData.ToList();
                ViewBag.PatientRegistration = _context.Tb_PatientRegistration.ToList();
                ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
                ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == 11).ToList();

                var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration).Where(x=>x.UserId==GetCurrentUserId(_userManager)).Select(x => new HospitalVisit
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo,
                    DoctorId = x.DoctorId,
                    DepartmentId = x.DepartmentId
                }).OrderByDescending(x => x.Id).FirstOrDefault();

                ViewBag.DepartmentId = _context.Tb_DataListItem.Where(x => x.DataListItem == hospitalVisit.Department).Select(x => x.DataListItemId).LastOrDefault();

                hospitalVisit.PatientRegistrationId = _context.Tb_PatientRegistration.Where(x => x.CardNo == hospitalVisit.CardNo).Select(x => x.PatientRegistrationId).LastOrDefault();

                ViewBag.PatientRegistrationId = hospitalVisit.PatientRegistrationId;

                return View(hospitalVisit);

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public IActionResult Report()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
        public IActionResult PrintReport(long id)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                var consultancyBill = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData)
                    .Include(x => x.Tb_HospitalVisit)
                    .Include(x => x.Tb_PatientRegistration).Where(x => x.ConsultancyBillId == id && (x.UserId == loginUserId || loginUserRoll.ToLower() == "admin")).FirstOrDefault();

                return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", consultancyBill);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }

        public class HospitalVisit
        {

            public string CardNo { get; set; }
            public long TokenNo { get; set; }
            public long Id { get; set; }
            public string PatientName { get; set; }
            public string Age { get; set; }
            public DateTime Date { get; set; }
            public string Department { get; set; }
            public string Doctor { get; set; }
            public string Category { get; set; }
            public string DueAmount { get; set; }
            public DateTime LastVisitDate { get; set; }
            public string PurposeOfVisit { get; set; }
            public string NumberOfDays { get; set; }
            public string Remarks { get; set; }
            public string GenerateTokenDoctor { get; set; }
            public long PatientRegistrationId { get; set; }
            public long? DoctorId { get; set; }
            public long? DepartmentId { get; set; }
            public string Sex { get; set; }
            public bool FreeConsultation { get; set; }
            public string ReferedDoctor { get; set; }
            public string Surname { get; set; }
        }
    }
}