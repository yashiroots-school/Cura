using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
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
            ViewBag.Datalist = _context.DichargeSummeryDataList.Where(x => x.IsActive == true).ToList();
            ViewBag.Page = "HospitalSetup";
            return View();
        }

        public IActionResult DischargeSummeryList()
        {
            // ViewBag.Datalist = _context.DichargeSummeryDataList.Where(x => x.IsActive == true).ToList();
            ViewBag.Page = "HospitalSetup";
            ViewBag.IsTopMenu = "false";
            return View();
        }
        [HttpGet]
        public JsonResult GetDischargeSummaries(DateTime? fromDate, DateTime? toDate)
        {
            DateTime endDate = toDate ?? DateTime.Now;
            DateTime startDate = fromDate ?? DateTime.Now.AddDays(-2);

            var summaries = _context.Tb_DischargeSummary
                .Where(d => d.DischargeDate >= startDate && d.DischargeDate <= endDate)
                .Select(d => new
                {
                    d.DischargeId,
                    d.PatientName,
                    d.AgeAndSex,
                    d.DischargeTime,
                    d.DischargeDate,
                    d.Diagnosis,
                    d.Treatement
                })
                .OrderByDescending(d => d.DischargeDate)
                .ToList();

            return Json(summaries);
        }



        public ActionResult SaveOrUpdate(int dataListItemId, int dataListId, string dataListItemName, bool isActive)
        {
            var obj = _context.DichargeSummeryDataItemList
                              .FirstOrDefault(x => x.DataListItemId == dataListItemId);

            if (obj != null)
            {
                // Update existing record
                obj.DataListId = dataListId;
                obj.DataListItemName = dataListItemName;
                obj.IsActive = isActive;
            }
            else
            {
                // Insert new record
                obj = new DichargeSummeryDataItemList
                {
                    DataListId = dataListId,
                    DataListItemName = dataListItemName,
                    IsActive = isActive
                };
                _context.DichargeSummeryDataItemList.Add(obj);
            }

            _context.SaveChanges();
            return Json("Data Saved Successfully");
        }
        [HttpPost]
        public ActionResult DeleteItem(int dataListItemId)
        {
            var obj = _context.DichargeSummeryDataItemList
                              .FirstOrDefault(x => x.DataListItemId == dataListItemId);

            if (obj != null)
            {
                obj.IsActive = false; // Mark as inactive instead of deleting
                _context.SaveChanges();
                return Json(new { success = true, message = "Record deleted successfully!" });
            }

            return Json(new { success = false, message = "Record not found!" });
        }

        public IActionResult Create()
        {
            var Timingid = _context.DichargeSummeryDataList.Where(x => x.DataListName == "timing").Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Timing = _context.DichargeSummeryDataItemList.Where(x => x.DataListId == Timingid).ToList();
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            return View();
        }
        public IActionResult GetDischargeSummary(int id)
        {
            // Fetch Discharge Summary along with Advice on Discharge
            var dischargeSummary = _context.Tb_DischargeSummary
                .Include(d => d.Tb_AdviceOnDischarge)
                .Where(d => d.DischargeId == id)
                .Select(d => new
                {
                    d.DischargeId,
                    d.PatientId,
                    d.VisitNo,
                    d.AgeAndSex,
                    d.PatientName,
                    d.AttenderName,
                    d.Address,
                    d.ClinicalType,
                    d.DischargeDate,
                    d.DischargeTime,
                    d.PhysicalFindings,
                    d.PreparedBy,
                    d.Treatement,
                    d.FollowedUp,
                    d.Discussion,
                    d.CaseHistory,
                    d.Died,
                    d.Diagnosis,
                    d.VerifiedBy,
                    d.Restriction,
                    d.otherMedicine,
                    d.cardNo,
                    d.Remarks,
                    AdviceOnDischarges = d.Tb_AdviceOnDischarge.Select(a => new
                    {
                        a.MedicineName,
                        a.Timing,
                        a.NoOfDays,
                        a.Does,
                        a.Route
                    }).ToList()
                })
                .FirstOrDefault();

            if (dischargeSummary == null)
            {
                return Json(new { success = false, message = "Summary not found" });
            }

            return Json(new { success = true, DischargeDetail = dischargeSummary, dischargeSummary.AdviceOnDischarges });
        }



        public IActionResult AddDischargeSummary(string dischargeDetails, string AdviceMedicine, string CardNo)
        {
            var dischargeSummary = JsonConvert.DeserializeObject<DischargeSummary>(dischargeDetails);
            var adviceMedicine = JsonConvert.DeserializeObject<List<AdviceOnDischarge>>(AdviceMedicine);
            var discharge = new Tb_DischargeSummary();
            if (dischargeSummary.DischargeId <= 0 || dischargeSummary.DischargeId == null)
            {
                discharge.Address = dischargeSummary.Address;
                discharge.AgeAndSex = dischargeSummary.AgeAndSex;
                discharge.AttenderName = dischargeSummary.AttenderName;
                discharge.CaseHistory = dischargeSummary.CaseHistory;
                discharge.ClinicalType = dischargeSummary.ClinicalType;
                discharge.Diagnosis = dischargeSummary.Diagnosis;
                discharge.Died = dischargeSummary.Died;
                discharge.DischargeDate = Convert.ToDateTime(dischargeSummary.DischargeDate);
                discharge.DischargeTime = dischargeSummary.DischargeTime;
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
                discharge.PatientId = dischargeSummary.PatientId;
                discharge.FollowedUp = dischargeSummary.FollowedUp;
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
                var bedNo = _context.Tb_AdmitPatient.Include(x => x.Tb_PatientRegistration).Where(x => x.Tb_PatientRegistration.Name == discharge.PatientName && x.Tb_PatientRegistration.CardNo == CardNo).Select(x => x.BedNo).FirstOrDefault();
                if (bedNo != null)
                {
                    var bed = _context.Tb_HospitalBed.Where(x => x.BedNo == bedNo).FirstOrDefault();
                    bed.Active = false;
                    _context.Entry(bed).Property("Active").IsModified = true;
                    _context.SaveChanges();
                }
            }
            else 
            {
                 discharge = _context.Tb_DischargeSummary.Where(x => x.DischargeId == dischargeSummary.DischargeId).FirstOrDefault();
                
                discharge.Address = dischargeSummary.Address;
                discharge.AgeAndSex = dischargeSummary.AgeAndSex;
                discharge.AttenderName = dischargeSummary.AttenderName;
                discharge.CaseHistory = dischargeSummary.CaseHistory;
                discharge.ClinicalType = dischargeSummary.ClinicalType;
                discharge.Diagnosis = dischargeSummary.Diagnosis;
                discharge.Died = dischargeSummary.Died;
                discharge.DischargeDate = Convert.ToDateTime(dischargeSummary.DischargeDate);
                discharge.DischargeTime = dischargeSummary.DischargeTime;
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
                discharge.PatientId = dischargeSummary.PatientId;
                discharge.FollowedUp = dischargeSummary.FollowedUp;
                var allMedicine = new List<Tb_AdviceOnDischarge>();
                var existingMedicines = _context.Tb_AdviceOnDischarge.Where(x => x.DischargeId == dischargeSummary.DischargeId).ToList();
                _context.Tb_AdviceOnDischarge.RemoveRange(existingMedicines);
                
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
                //discharge.Tb_AdviceOnDischarge.AddRange(item);
                 discharge.Tb_AdviceOnDischarge = allMedicine;
                _context.Tb_DischargeSummary.Update(discharge);
                //_context.Tb_DischargeSummary.Add(discharge);
            }
            _context.SaveChanges();

           
            return Json("Data Updated Successfully");
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] DtParameters dtParameters)
        {

            try
            {
                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;
                if (dtParameters.Order != null)
                {
                    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                }
                else
                {
                    orderCriteria = "DataListItemId";
                    orderAscendingDirection = true;
                }
                var buildingType = await _context.DichargeSummeryDataItemList.Where(x => x.IsActive == true).ToListAsync(); ;

                var result = (from m in buildingType

                              select new
                              {
                                  DataListItemName = m.DataListItemName,
                                  DataListId = m.DataListId,
                                  DataListName = _context.DichargeSummeryDataList.Where(x => x.DataListId == m.DataListId).Select(x => x.DataListName).FirstOrDefault(),
                                  DataListItemId = m.DataListItemId
                              });


                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  DataListItemName = m.DataListItemName,
                                  DataListId = m.DataListId,
                                  DataListName = _context.DichargeSummeryDataList.Where(x => x.DataListId == m.DataListId).Select(x => x.DataListName).FirstOrDefault(),
                                  DataListItemId = m.DataListItemId
                              });
                var totalResultsCount = buildingType.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = output
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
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
        public TimeSpan DischargeTime { get; set; }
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