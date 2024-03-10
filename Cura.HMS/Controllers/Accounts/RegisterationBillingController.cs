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

namespace Cura.HMS.Controllers.Accounts
{
    public class RegisterationBillingController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public RegisterationBillingController(CuraDbContext context,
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
        public JsonResult AddConsultancyBill(string consultancyBillData, long doctorId, long departmentId)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                var getLastHospitalVisit = new Tb_HospitalVisit();
                var consultancyBill = JsonConvert.DeserializeObject<Tb_ConsultancyBill>(consultancyBillData);

                if (consultancyBill.HospitalVisitId == 0)
                {
                    getLastHospitalVisit = (from h in _context.Tb_HospitalVisit
                                            join p in _context.Tb_PatientRegistration on h.PatientRegistrationId equals p.PatientRegistrationId
                                            where p.PatientRegistrationId == consultancyBill.PatientRegistrationId
                                            && h.DoctorId == doctorId && h.DepartmentId == departmentId
                                            orderby h.Id descending
                                            select h).FirstOrDefault();
                }
                else
                {
                    getLastHospitalVisit = (from h in _context.Tb_HospitalVisit
                                            .Include(x=>x.Tb_PatientRegistration)
                                            where h.Id == consultancyBill.HospitalVisitId
                                            select h).FirstOrDefault();
                }

                if (getLastHospitalVisit == null)
                {
                    return Json("Hospital visit not found for the given data/doctor/department");
                }

                consultancyBill.HospitalVisitId = getLastHospitalVisit.Id;

                if (consultancyBill.ReturnAmount != 0)
                {
                    var getlastbill = _context.Tb_ConsultancyBill.Where(x => x.PatientRegistrationId == consultancyBill.PatientRegistrationId && x.BillDate.Date == DateTime.Now.Date)
                        .OrderByDescending(x => x.ConsultancyBillId).Select(x => x).FirstOrDefault();

                    if (getlastbill!=null)
                    {                        
                        if (getlastbill.TotalAmount >= consultancyBill.ReturnAmount)
                        {
                            getlastbill.ReturnUserId = loginUserId;
                            getlastbill.ReturnDatetime = DateTime.Now;
                            getlastbill.ReturnAmount = getlastbill.ReturnAmount + Convert.ToDouble(consultancyBill.ReturnAmount);
                            getlastbill.TotalAmount = getlastbill.TotalAmount - Convert.ToDouble(consultancyBill.ReturnAmount);
                            getlastbill.ReceivedAmount = getlastbill.ReceivedAmount - Convert.ToDouble(consultancyBill.ReturnAmount);
                            getLastHospitalVisit.IsActive = false;

                            _context.SaveChanges();
                            return Json("Amount returned Successfully");
                        }
                        else
                        {
                            return Json("Return amount greater than last bill amount Rs." + getlastbill.TotalAmount);
                        }
                    }
                    else
                    {
                        return Json("Bill not found for today");
                    }
                }
                else
                {                    
                    consultancyBill.UserId = (int)loginUserId;
                    getLastHospitalVisit.IsActive = true;

                    _context.Tb_ConsultancyBill.Add(consultancyBill);
                    _context.SaveChanges();
                    return Json("Saved Successfully");
                }
               
            }
            catch (Exception ex)
            {
                return Json("Internal Error");

            }

        }
        public IActionResult PrintReport(string id)
        {
            try
            {
                var data = _context.Tb_HospitalVisit.Include(x=>x.Tb_PatientRegistration).Where(x => x.Tb_PatientRegistration.CardNo == id).FirstOrDefault();
                ViewBag.CardNo = id;
                return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", data);               
            }
            catch (Exception ex)
            {

                return null;
            }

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
    }
}