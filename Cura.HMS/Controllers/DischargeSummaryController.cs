using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers
{
    public class DischargeSummaryController : Controller
    {
        private readonly CuraDbContext _context;

        public DischargeSummaryController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            return View();
        }
        public IActionResult AddDischargeSummary(string dischargeDetails, string AdviceMedicine, string CardNo)
        {
            var dischargeSummary = JsonConvert.DeserializeObject<DischargeSummary>(dischargeDetails);
            var adviceMedicine = JsonConvert.DeserializeObject<List<AdviceOnDischarge>>(AdviceMedicine);

            var discharge = new Tb_DischargeSummary();
            discharge.Address = dischargeSummary.Address;
            discharge.AgeAndSex = dischargeSummary.AgeAndSex;
            discharge.AttenderName = dischargeSummary.AttenderName;
            discharge.CaseHistory = dischargeSummary.CaseHistory;
            discharge.ClinicalType = dischargeSummary.ClinicalType;
            discharge.Diagnosis = dischargeSummary.Diagnosis;
            discharge.Died = dischargeSummary.Died;
            discharge.DischargeDate = Convert.ToDateTime(dischargeSummary.DischargeDate);
            discharge.DischargeDate1 = Convert.ToDateTime(dischargeSummary.DischargeDate1);
            discharge.DischargeId = dischargeSummary.DischargeId;
            discharge.Discussion = dischargeSummary.Discussion;
            discharge.otherMedicine = dischargeSummary.otherMedicine;
            discharge.PatientName = dischargeSummary.PatientName;
            discharge.PhysicalFindings = dischargeSummary.PhysicalFindings;
            discharge.PreparedBy = dischargeSummary.PreparedBy;
            discharge.Restriction = dischargeSummary.Restriction;
            discharge.Treatement = dischargeSummary.Treatement;
            discharge.VerifiedBy = dischargeSummary.VerifiedBy;
            discharge.VisitNo = dischargeSummary.VisitNo;

            var allMedicine = new List<Tb_AdviceOnDischarge>();
            foreach (var data in adviceMedicine)
            {
                var medicine = new Tb_AdviceOnDischarge();
                medicine.MedicineName = data.MedicineName;
                medicine.NoOfDays = data.NoOfDays;
                medicine.Route = data.Route;
                medicine.Timing = data.Timing;
                medicine.Does = data.Does;
                //medicine.Tb_DischargeSummary = discharge;
                allMedicine.Add(medicine);
            }
            discharge.Tb_AdviceOnDischarge = allMedicine;
            _context.Tb_DischargeSummary.Add(discharge);
            _context.SaveChanges();

            var bedNo = _context.Tb_AdmitPatient.Include(x=>x.Tb_PatientRegistration).Where(x => x.Tb_PatientRegistration.Name == discharge.PatientName && x.Tb_PatientRegistration.CardNo == CardNo).Select(x => x.BedNo).FirstOrDefault();
            if (bedNo != null)
            {
                var bed = _context.Tb_HospitalBed.Where(x => x.BedNo == bedNo).FirstOrDefault();
                bed.Active = false;
                _context.Entry(bed).Property("Active").IsModified = true;
                _context.SaveChanges();
            }
            return Json("Data Updated Successfully");
        }
    }
    public class DischargeSummary
    {

        public long DischargeId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string VisitNo { get; set; }
        public string AgeAndSex { get; set; }
        public string AttenderName { get; set; }
        public string Address { get; set; }
        public string ClinicalType { get; set; }
        public DateTime DischargeDate { get; set; }
        public DateTime DischargeDate1 { get; set; }
        public string PhysicalFindings { get; set; }
        public string Treatement { get; set; }
        public string Discussion { get; set; }
        public string VerifiedBy { get; set; }
        public string PreparedBy { get; set; }
        public string FollowedUp { get; set; }
        public string CaseHistory { get; set; }
        public string Restriction { get; set; }
        public string Died { get; set; }
        public string Diagnosis { get; set; }
        public string otherMedicine { get; set; }

    }
    public class AdviceOnDischarge
    {

        public int Id { get; set; }
        public long DischargeId { get; set; }
        public string MedicineName { get; set; }
        public string Timing { get; set; }
        public string Does { get; set; }
        public string Route { get; set; }
        public string NoOfDays { get; set; }


    }
}