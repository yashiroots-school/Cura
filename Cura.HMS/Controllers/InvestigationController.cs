using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers
{
    [Authorize(Roles = "Admin,Laboratory,SuperAdmin")]
    public class InvestigationController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public InvestigationController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult AddList()
        {
            ViewBag.Page = "Investigation";
            return View();
        }
        public JsonResult SaveCharges(ChargeModel Chares)
        {
            try
            {
                foreach (var item in Chares.TestCharges)
                {

                    var Isexist = _context.Tb_TestCharges.Where(x => x.InvestigationListId == Convert.ToInt16(item.InvestigationListId)).FirstOrDefault();
                    if (Isexist == null)
                    {
                        var temp = new Tb_TestCharges();
                        temp.InvestigationListId = Convert.ToInt16(item.InvestigationListId);
                        temp.Charges = Convert.ToDecimal(item.Charges);
                        _context.Tb_TestCharges.Add(temp);
                        _context.SaveChanges();
                    }
                    else
                    {
                        Isexist.InvestigationListId = item.InvestigationListId;
                        Isexist.Charges = item.Charges;
                        _context.Tb_TestCharges.Update(Isexist);
                        _context.SaveChanges();
                    }
                }


            }
            catch (Exception)
            {
                return Json("Something went wrong...");
            }
            return Json("Recored Updated Successfully...");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddList([Bind("InvestigationListId,InvestigationListName")] Tb_InvestigationData tb_InvestigationData)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tb_InvestigationData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(AddList));
            }

            ViewBag.Page = "Investigation";
            return View(tb_InvestigationData);
        }

        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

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
                    orderCriteria = "investigationListId";
                    orderAscendingDirection = true;
                }


                var result = await _context.Tb_InvestigationData.Select(x => x).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => r.InvestigationListName != null && r.InvestigationListName.ToUpper().Contains(searchBy.ToUpper()))
                            .ToList();
                }

                result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();

                var filteredResultsCount = result.Count();
                var totalResultsCount = await _context.Tb_InvestigationData.CountAsync();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = result
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }

            catch (Exception ex)
            {
                return null;
            }

        }

        [HttpGet]
        public IActionResult AddNormalValue()
        {
            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();
            ViewBag.InvestigationCategory = _context.Tb_InvestigationCategory.ToList();
            ViewBag.Page = "Investigation";

            return View();

        }

        [HttpGet]
        public IActionResult AllocatePosition()
        {
            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();
            ViewBag.InvestigationDataList = _context.Tb_InvestigationDataList.ToList();
            //ViewBag.InvestigationCategory = _context.Tb_InvestigationCategory.ToList();
            ViewBag.Page = "Investigation";
            return View();
        }

        public JsonResult GetTestParameter(int TestNameId)
        {
            try
            {
                var data = _context.Tb_InvestigationDataList.Where(x => x.InvestigationListId == TestNameId).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AllocatePosition([Bind("InvestigationListId,InvestigationDataId,NegativeValue,Disease")] InvestigationDiseaseModel invDiseaseModel)
        {
            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();
            ViewBag.Page = "Investigation";
            var loginUserId = GetCurrentUserId(_userManager);
            if (ModelState.IsValid)
            {
                Tb_InvestigationDisease invDisease = new Tb_InvestigationDisease();

                invDisease.TestNameId = invDiseaseModel.InvestigationListId;
                invDisease.InvestigationDataId = invDiseaseModel.InvestigationDataId;
                invDisease.NegativeValue = invDiseaseModel.NegativeValue;
                invDisease.Disease = invDiseaseModel.Disease;
                invDisease.CreatedBy = _context.Users.Where(x => x.Id == loginUserId).Select(x => x.UserName).FirstOrDefault();
                invDisease.CreatedDate = DateTime.Now;
                invDisease.isActive = true;
                _context.Add(invDisease);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(AllocatePosition));
            }
            return View(invDiseaseModel);
        }

        public async Task<IActionResult> GetDiseaseDetails([FromBody]DtParameters dtParameters)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;
                if (dtParameters.Order != null)
                {
                    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                }
                //else
                //{
                //    orderCriteria = "labInvestigationId";
                //    orderAscendingDirection = true;
                //}


                var result = await _context.Tb_InvestigationDisease.Include(x => x.Tb_InvestigationData)
                    .Include(x => x.Tb_InvestigationDataList)
                    .Where(x => x.isActive == true)
                    .Select(x => x).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.Tb_InvestigationData.InvestigationListName != null && r.Tb_InvestigationData.InvestigationListName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Tb_InvestigationDataList.InvestigationListItem != null && r.Tb_InvestigationDataList.InvestigationListItem.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Disease != null && r.Disease.ToUpper().Contains(searchBy.ToUpper()))
                    ).ToList();
                }

                var filteredResultsCount = result.Count();
                var totalResultsCount = await _context.Tb_InvestigationDisease.Include(x => x.Tb_InvestigationData).Include(x => x.Tb_InvestigationDataList).Where(x => x.isActive == true).CountAsync();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = result
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }

            catch (Exception ex)
            {
                return null;
            }

        }

        [HttpPost]
        public bool SaveInvDiseaseDetails(int diseaseId, int testId, int parameterId, string negativeValue, string disease)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var data = _context.Tb_InvestigationDisease.Where(x => x.Id == diseaseId)
                    .Select(x => x).FirstOrDefault();

                data.TestNameId = testId;
                data.InvestigationDataId = parameterId;
                data.NegativeValue = negativeValue;
                data.Disease = disease;
                data.EditedBy = _context.Users.Where(x => x.Id == loginUserId).Select(x => x.UserName).FirstOrDefault();
                data.EditedDate = DateTime.Now;
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        [HttpPost]
        public bool DeleteDisease(int diseaseId)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var data = _context.Tb_InvestigationDisease.Where(x => x.Id == diseaseId)
                    .Select(x => x).FirstOrDefault();
                if (data != null)
                {
                    data.EditedBy = _context.Users.Where(x => x.Id == loginUserId).Select(x => x.UserName).FirstOrDefault();
                    data.EditedDate = DateTime.Now;
                    data.isActive = false;
                    _context.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        [HttpGet]
        public IActionResult DiseaseStatistic()
        {
            ViewBag.DiseaseList = _context.Tb_InvestigationDisease.Where(x => x.isActive == true).Select(x => x.Disease.ToUpper()).Distinct().ToList();
            ViewBag.Page = "Investigation";
            return View();
        }

        [HttpPost]
        public JsonResult GetDiseaseCount(string DiseaseName, string fromDate, string toDate)
        {
            try
            {
                var startDate = Convert.ToDateTime(fromDate);
                var endDate = Convert.ToDateTime(toDate).AddHours(23).AddMinutes(59).AddSeconds(59);
                var data = (from d in _context.Tb_InvestigationDisease
                            join lid in _context.Tb_LabInvestigationDetails on
                            new { InvestigationDataId = d.InvestigationDataId, NegativeValue = d.NegativeValue } equals
                            new { InvestigationDataId = lid.InvestigationDataId, NegativeValue = lid.Result }
                            join li in _context.Tb_LabInvestigation on lid.LabInvestigationId equals li.LabInvestigationId
                            where d.Disease.ToUpper() == DiseaseName && (li.Date >= startDate && li.Date <= endDate)
                            select new
                            {
                                patientId = li.PatientRegistrationId,
                            }).Distinct().ToList();
                return Json(new { diseaseName = DiseaseName.ToUpper(), diseaseCount = data.Count });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetDiseasedPatientDetail([FromBody]DtParameters dtParameters, string DiseaseName, string fromDate, string toDate)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;
                if (dtParameters.Order != null)
                {
                    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                }
                //else
                //{
                //    orderCriteria = "labInvestigationId";
                //    orderAscendingDirection = true;
                //}

                var startDate = Convert.ToDateTime(fromDate);
                var endDate = Convert.ToDateTime(toDate).AddHours(23).AddMinutes(59).AddSeconds(59);

                var result = await (from d in _context.Tb_InvestigationDisease
                                    join lid in _context.Tb_LabInvestigationDetails on
                                    new { InvestigationDataId = d.InvestigationDataId, NegativeValue = d.NegativeValue } equals
                                    new { InvestigationDataId = lid.InvestigationDataId, NegativeValue = lid.Result }
                                    join li in _context.Tb_LabInvestigation on lid.LabInvestigationId equals li.LabInvestigationId
                                    join p in _context.Tb_PatientRegistration on li.PatientRegistrationId equals p.PatientRegistrationId
                                    where d.Disease.ToUpper() == DiseaseName && (li.Date >= startDate && li.Date <= endDate)
                                    select new
                                    {
                                        patientId = li.PatientRegistrationId,
                                        patientName = p.Name,
                                        cardNo = p.CardNo,
                                        contactNumber = p.ContactNumber
                                    }).Distinct().ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.patientName != null && r.patientName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.cardNo != null && r.cardNo.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.contactNumber != null && r.contactNumber.ToUpper().Contains(searchBy.ToUpper()))
                    ).ToList();
                }

                //result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();

                var filteredResultsCount = result.Count();
                var totalResultsCount = await (from d in _context.Tb_InvestigationDisease
                                               join lid in _context.Tb_LabInvestigationDetails on
                                               new { InvestigationDataId = d.InvestigationDataId, NegativeValue = d.NegativeValue } equals
                                               new { InvestigationDataId = lid.InvestigationDataId, NegativeValue = lid.Result }
                                               join li in _context.Tb_LabInvestigation on lid.LabInvestigationId equals li.LabInvestigationId
                                               join p in _context.Tb_PatientRegistration on li.PatientRegistrationId equals p.PatientRegistrationId
                                               where d.Disease.ToUpper() == DiseaseName && (li.Date >= startDate && li.Date <= endDate)
                                               select new
                                               {
                                                   patientId = li.PatientRegistrationId,
                                                   patientName = p.Name,
                                                   cardNo = p.CardNo,
                                                   contactNumber = p.ContactNumber
                                               }).Distinct().CountAsync();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = result
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }

            catch (Exception ex)
            {
                return null;
            }
        }

        public FileResult GetDiseasedPatientExcelReport(string DiseaseName, string fromDate, string toDate)
        {
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    var workbook = new XLWorkbook();

                    var startDate = Convert.ToDateTime(fromDate);
                    var endDate = Convert.ToDateTime(toDate).AddHours(23).AddMinutes(59).AddSeconds(59);

                    var patientresult = (from d in _context.Tb_InvestigationDisease
                                         join lid in _context.Tb_LabInvestigationDetails on
                                         new { InvestigationDataId = d.InvestigationDataId, NegativeValue = d.NegativeValue } equals
                                         new { InvestigationDataId = lid.InvestigationDataId, NegativeValue = lid.Result }
                                         join li in _context.Tb_LabInvestigation on lid.LabInvestigationId equals li.LabInvestigationId
                                         join p in _context.Tb_PatientRegistration on li.PatientRegistrationId equals p.PatientRegistrationId
                                         where d.Disease.ToUpper() == DiseaseName && (li.Date >= startDate && li.Date <= endDate)
                                         select new PatientDetails()
                                         {
                                             patientId = p.PatientRegistrationId,
                                             InvestigationDate = li.Date.ToString("dd-MM-yyyy"),
                                             PatientName = p.Name,
                                             CardNo = p.CardNo,
                                             Address = p.Address,
                                             ContactNumber = p.ContactNumber
                                         }).Distinct().ToList();

                    var result = patientresult.GroupBy(p => new { p.patientId, p.InvestigationDate, p.PatientName, p.CardNo, p.Address, p.ContactNumber })
                                      .Select(g => g.First())
                                      .ToList();

                    var worksheet = workbook.Worksheets.Add(DiseaseName + "_Patients");

                    worksheet.Cell(1, 1).Value = DiseaseName;
                    worksheet.Cell(2, 1).Value = "FromDate: ";
                    worksheet.Cell(2, 2).Value = fromDate;
                    worksheet.Cell(3, 1).Value = "ToDate: ";
                    worksheet.Cell(3, 2).Value = toDate;
                    worksheet.Row(3).AdjustToContents();
                    worksheet.Cell(4, 1).Value = string.Empty;
                    var columnNames = GetFieldNames(result.FirstOrDefault());

                    for (int i = 0; i < columnNames.Count(); i++)
                    {
                        worksheet.Cell(5, i + 1).Value = columnNames[i];
                    }

                    worksheet.Cell(6, 1).InsertData(result);

                    workbook.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    return this.File(
                        fileContents: stream.ToArray(),
                        contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileDownloadName: DiseaseName + "_Patients_" + fromDate.Replace("\"", "") + "_" + toDate.Replace("\"", "") + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public IActionResult PrintDiseasedPatient(string DiseaseName, string fromDate, string toDate)
        {
            try
            {
                var startDate = Convert.ToDateTime(fromDate);
                var endDate = Convert.ToDateTime(toDate).AddHours(23).AddMinutes(59).AddSeconds(59);
                DiseasedReport result = new DiseasedReport();
                result.Disease = DiseaseName;
                result.FromDate = startDate.ToString("dd-MM-yyyy");
                result.ToDate = endDate.ToString("dd-MM-yyyy");
                var patientresult = (from d in _context.Tb_InvestigationDisease
                                     join lid in _context.Tb_LabInvestigationDetails on
                                     new { InvestigationDataId = d.InvestigationDataId, NegativeValue = d.NegativeValue } equals
                                     new { InvestigationDataId = lid.InvestigationDataId, NegativeValue = lid.Result }
                                     join li in _context.Tb_LabInvestigation on lid.LabInvestigationId equals li.LabInvestigationId
                                     join p in _context.Tb_PatientRegistration on li.PatientRegistrationId equals p.PatientRegistrationId
                                     where d.Disease.ToUpper() == DiseaseName && (li.Date >= startDate && li.Date <= endDate)
                                     select new PatientDetails()
                                     {
                                         patientId = p.PatientRegistrationId,
                                         InvestigationDate = li.Date.ToString("dd-MM-yyyy"),
                                         PatientName = p.Name,
                                         CardNo = p.CardNo,
                                         Address = p.Address,
                                         ContactNumber = p.ContactNumber
                                     }).Distinct().ToList();
                result.patients = patientresult.GroupBy(p => new { p.patientId, p.InvestigationDate, p.PatientName, p.CardNo, p.Address, p.ContactNumber })
                                  .Select(g => g.First())
                                  .ToList();
                return new Rotativa.AspNetCore.ViewAsPdf("PrintPatientReport", result);
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        [HttpPost]
        public async Task<IActionResult> AddNormalValue([Bind("InvestigationDataId,InvestigationListItem,NormalValue,InvestigationListId,Unit,InvestigationCategoryId,NegativeValue")] Tb_InvestigationDataList tb_InvestigationDataList)
        {
            if (string.IsNullOrEmpty(tb_InvestigationDataList.NormalValue))
            {
                tb_InvestigationDataList.NormalValue = "";
            }
            _context.Add(tb_InvestigationDataList);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(AddNormalValue));

            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();
            ViewBag.Page = "Investigation";

            return View(tb_InvestigationDataList);
        }
        public JsonResult SaveMultiNormalValue(Tb_InvestigationDataList tb_InvestigationDataList)
        {
            try
            {
                tb_InvestigationDataList.IsMultiNormalValue = true;
                _context.Add(tb_InvestigationDataList);
                _context.SaveChanges();
                return Json(new { Success = true, Message = "Record saved successfully.", Data = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Success = true, Message = ex.Message, Data = "" });
            }
        }

        public async Task<IActionResult> LoadTblInvestigationListItem([FromBody]DtParameters dtParameters)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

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
                    orderCriteria = "investigationDataId";
                    orderAscendingDirection = true;
                }


                var result = await _context.Tb_InvestigationDataList
                    .Include(x => x.Tb_InvestigationData)
                    .Include(x => x.Tb_InvestigationCategory)
                    .Select(x => x).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.InvestigationListItem != null && r.InvestigationListItem.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Tb_InvestigationData.InvestigationListName != null && r.Tb_InvestigationData.InvestigationListName.ToUpper().Contains(searchBy.ToUpper()))
                      || (r.Tb_InvestigationCategory.InvestigationCategoryName != null && r.Tb_InvestigationCategory.InvestigationCategoryName.ToUpper().Contains(searchBy.ToUpper()))
                      || (r.NegativeValue != null && r.NegativeValue.ToUpper().Contains(searchBy.ToUpper())) || (r.NormalValue != null && r.NormalValue.ToUpper().Contains(searchBy.ToUpper()))).ToList();
                }

                result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();

                var filteredResultsCount = result.Count();
                var totalResultsCount = await _context.Tb_InvestigationDataList.CountAsync();
                //string test = "a";
                //int b = Convert.ToInt32(test);
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = result
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList(),
                    Suceess = true,
                    Message = "Sucess"

                });

            }

            catch (Exception ex)
            {
                Tb_InvestigationDataList result = new Tb_InvestigationDataList();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = 0,
                    recordsFiltered = 0,
                    data = result,
                    Suceess = true,
                    Message = ex.Message

                });
            }

        }

        public IActionResult LabInvestigation()
        {
            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();

            //Load Department
            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

            //Get Employee
            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            return View();
        }

        public JsonResult GetInvestigationDataList(int[] InvestigationListId)
        {
            try
            {
                var investigationList = _context.Tb_InvestigationData
                    .Where(x => InvestigationListId.ToList().Contains(x.InvestigationListId)).ToList();

                var result = new List<InvestigationList>();

                foreach (var item in investigationList)
                {
                    var obj = new InvestigationList();
                    obj.InvestigationListId = item.InvestigationListId;
                    obj.InvestigationListName = item.InvestigationListName;

                    obj.InvestigationSubLists = _context.Tb_InvestigationDataList
                        .Where(x => x.InvestigationListId == item.InvestigationListId)
                        .Select(x => new InvestigationSubList()
                        {
                            InvestigationSubListId = x.InvestigationDataId,
                            InvestigationSubListName = x.InvestigationListItem,
                            NormalValue = x.NormalValue,
                            NegativeValue = x.NegativeValue

                        }).ToList();

                    result.Add(obj);
                }

                return Json(new
                {
                    data = result
                });
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public JsonResult SaveLabDetails(string strLabInvestigation, string strLabInvestigationDetails, string strNonPmhPatient, bool isNonPmhPatient)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
                var currentDate = DateTime.Now;

                var labInvestigation = new Tb_LabInvestigation();
                var labInvestigationDetails = new List<Tb_LabInvestigationDetails>();
                var nonPmhPatient = new Tb_NonHospitalPatient();

                labInvestigationDetails = JsonConvert.DeserializeObject<List<Tb_LabInvestigationDetails>>(strLabInvestigationDetails);

                if (isNonPmhPatient)
                {
                    nonPmhPatient = JsonConvert.DeserializeObject<Tb_NonHospitalPatient>(strNonPmhPatient);
                    nonPmhPatient.Date = currentDate;
                    _context.Tb_NonHospitalPatient.Add(nonPmhPatient);
                    _context.SaveChanges();

                    labInvestigation.Date = currentDate;
                    labInvestigation.UserId = loginUserId;
                    labInvestigation.Doctor = nonPmhPatient.Doctor;
                    labInvestigation.IsActive = true;
                    labInvestigation.NonPMHPatientId = nonPmhPatient.NonPatientId;

                    _context.Tb_LabInvestigation.Add(labInvestigation);
                    _context.SaveChanges();

                    labInvestigationDetails.ForEach(x => x.LabInvestigationId = labInvestigation.LabInvestigationId);
                    _context.Tb_LabInvestigationDetails.AddRange(labInvestigationDetails);
                    _context.SaveChanges();
                }
                else
                {
                    labInvestigation = JsonConvert.DeserializeObject<Tb_LabInvestigation>(strLabInvestigation);

                    labInvestigation.Date = currentDate;
                    labInvestigation.UserId = loginUserId;
                    labInvestigation.IsActive = true;

                    _context.Tb_LabInvestigation.Add(labInvestigation);
                    _context.SaveChanges();

                    labInvestigationDetails.ForEach(x => x.LabInvestigationId = labInvestigation.LabInvestigationId);
                    _context.Tb_LabInvestigationDetails.AddRange(labInvestigationDetails);
                    _context.SaveChanges();
                }

                return Json(new
                {
                    message = "Saved Successfully",
                    id = labInvestigation.LabInvestigationId
                });

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public IActionResult PrintLabReport(long Id)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                var data = _context.Tb_LabInvestigation
                    .Include(x => x.Tb_LabInvestigationDetails)
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_NonPMHPatient)
                    .Where(x => x.LabInvestigationId == Id)
                    .Select(x => x).FirstOrDefault();

                var result = new PatientLabDetails();
                result.Tb_PatientRegistration = data.Tb_PatientRegistration;
                result.Tb_NonPMHPatient = data.Tb_NonPMHPatient;
                result.Doctor = data.Doctor;
                result.Department = data.Department;
                result.Date = data.Date.ToString("dd/MM/yyyy");


                var labResult = (from l in data.Tb_LabInvestigationDetails
                                 join d in _context.Tb_InvestigationDataList.Include(x => x.Tb_InvestigationCategory) on l.InvestigationDataId equals d.InvestigationDataId
                                 select new InvestigationSubList()
                                 {
                                     InvestigationSubListId = d.InvestigationDataId,
                                     InvestigationSubListName = d.InvestigationListItem,
                                     NormalValue = d.NormalValue,
                                     Result = l.Result,
                                     Unit = d.Unit,
                                     InvestigationListId = d.InvestigationListId,
                                     CategoryName = d.Tb_InvestigationCategory.InvestigationCategoryName
                                 }).GroupBy(x => x.InvestigationListId).ToList();

                var investigationList = new List<InvestigationList>();
                string remark = "";
                foreach (var item in labResult)
                {
                    var obj = new InvestigationList();
                    obj.InvestigationListName = _context.Tb_InvestigationData
                        .Where(x => x.InvestigationListId == item.Key)
                        .Select(x => x.InvestigationListName).FirstOrDefault();
                    obj.InvestigationListId = item.Key;
                    if (!string.IsNullOrEmpty(remark))
                    {
                        remark = _context.Tb_InvestigationDataRemark.Where(x => x.InvestigationListId == item.Key)
                            .Select(x => x.InvestigationTestRemark).FirstOrDefault();
                    }
                    obj.InvestigationSubLists = item
                       .Select(x => new InvestigationSubList()
                       {
                           InvestigationSubListId = x.InvestigationSubListId,
                           InvestigationSubListName = x.InvestigationSubListName,
                           NormalValue = x.NormalValue,
                           Result = x.Result,
                           Unit = x.Unit,
                           CategoryName = x.CategoryName
                       }).OrderBy(x => x.CategoryName).OrderBy(x => x.InvestigationSubListId).ToList();

                    investigationList.Add(obj);
                }

                result.InvestigationLists = investigationList;
                string patientName = result.Tb_PatientRegistration != null ? "\"" + result.Tb_PatientRegistration.Name + "\"" : "\"" + result.Tb_NonPMHPatient.Name + "\"";
                string patientId = result.Tb_PatientRegistration != null ? "\"" + result.Tb_PatientRegistration.CardNo + "\"" : "";
                string header = "Uhid:" + patientId;
                var CustomSwitches = $" --header-spacing 10 --header-html \"{Url.Action("PrintHeader", "Investigation", new { Id = Id }, "https")}\" --footer-html \"{Url.Action("PrintFooter", "Investigation", new { area = "" }, "https")}\"" + " --footer-line --footer-font-size \"12\" --footer-spacing 7 --footer-font-name \"Segoe UI\"";
                //var CustomSwitches = $" --header-spacing 10 --header-html \"{Url.Action("PrintHeader", "Investigation", new { Id = Id }, "http")}\" --footer-html \"{Url.Action("PrintFooter", "Investigation", new { area = "" }, "http")}\""+" --footer-center \"Page: [page]/[toPage]\""+" --footer-line --footer-font-size \"12\" --footer-spacing 7 --footer-font-name \"Segoe UI\"";
                result.Remark = remark;
                //string footer = $"  --footer-right \"Pathology\"";
                //CustomSwitches = CustomSwitches + footer;
                return new Rotativa.AspNetCore.ViewAsPdf("PrintLabReport", result)
                {
                    CustomSwitches = CustomSwitches
                    //PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
                    //PageMargins = {Left=10, Bottom=10,Right=10,Top=5 }
                    // PageSize= Rotativa.AspNetCore.Options.Size.A4
                };


            }
            catch (Exception ex)
            {
                return null;
            }

        }

        [AllowAnonymous]
        public ActionResult PrintHeader(long Id)
        {
            var data = _context.Tb_LabInvestigation
                   .Include(x => x.Tb_LabInvestigationDetails)
                   .Include(x => x.Tb_PatientRegistration)
                   .Include(x => x.Tb_NonPMHPatient)
                   .Where(x => x.LabInvestigationId == Id)
                   .Select(x => x).FirstOrDefault();

            var result = new PatientLabDetails();
            result.Tb_PatientRegistration = data.Tb_PatientRegistration;
            result.Tb_NonPMHPatient = data.Tb_NonPMHPatient;
            result.Doctor = data.Doctor;
            result.Department = data.Department;
            result.Date = data.Date.ToString("dd/MM/yyyy");

            return View(result);
        }

        [AllowAnonymous]
        public ActionResult PrintFooter()
        {
            return View();
        }

        public bool SaveInvestigationList(long listId, string listName)
        {
            try
            {
                var data = _context.Tb_InvestigationData.Where(x => x.InvestigationListId == listId)
                    .Select(x => x).FirstOrDefault();

                data.InvestigationListName = listName;
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public ActionResult EditNormalValue(int investigationListId, string investigationListName, int investigationDataId, string investigationListItem)
        {
            ViewBag.IsTopMenu = "false";
            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();
            ViewBag.InvestigationCategory = _context.Tb_InvestigationCategory.ToList();

            var resultt = _context.Tb_InvestigationDataList.Where(x => x.InvestigationDataId == investigationDataId).FirstOrDefault();

            //ViewBag.Testid = resultt.InvestigationListId;
            ViewBag.Testid = _context.Tb_InvestigationData.Where(x => x.InvestigationListId == resultt.InvestigationListId).Select(s => s.InvestigationListName).FirstOrDefault();
            ViewBag.NormalValue = resultt.NormalValue;
            ViewBag.NegativeValue = resultt.NegativeValue;
            ViewBag.InvestigationListItem = resultt.InvestigationListItem;
            ViewBag.InvestigationDataId = resultt.InvestigationDataId;
            ViewBag.InvestigationCategoryId = resultt.InvestigationCategoryId;
            //ViewBag.InvestigationCategoryId = _context.Tb_InvestigationCategory.Where(x => x.InvestigationCategoryId == resultt.InvestigationCategoryId).Select(s=>s.InvestigationCategoryName).FirstOrDefault();
            ViewBag.Unit = resultt.Unit;
            ViewBag.IsMultiValu = !string.IsNullOrEmpty(resultt.IsMultiNormalValue.ToString()) ? resultt.IsMultiNormalValue : false;
            return View();
        }

        public JsonResult SaveEditedRecored(int dataid, string Normalvalue, bool IsMuti)
        {
            try
            {
                var result = _context.Tb_InvestigationDataList.Where(x => x.InvestigationDataId == dataid).FirstOrDefault();
                result.NormalValue = Normalvalue;
                result.IsMultiNormalValue = IsMuti;
                _context.Tb_InvestigationDataList.Update(result);
                _context.SaveChanges();
            }
            catch (Exception)
            {
                return Json("Something went wrong.");
            }
            return Json("Normal value updated.");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public bool DeleteInvestigationList(long listId)
        {
            try
            {
                var data = _context.Tb_InvestigationData
                    .Where(x => x.InvestigationListId == listId)
                    .Select(x => x)
                    .FirstOrDefault();

                _context.Tb_InvestigationData.Remove(data);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool SaveInvestigationDataList(long dataListId, int listId, string dataListName, string normalValue, string unit, int categoryId, string negativeValue)
        {
            try
            {
                var data = _context.Tb_InvestigationDataList.Where(x => x.InvestigationDataId == dataListId)
                    .Select(x => x).FirstOrDefault();

                data.InvestigationListId = listId;
                data.InvestigationListItem = dataListName;
                data.NormalValue = normalValue;
                data.NegativeValue = negativeValue;
                data.Unit = unit;
                data.InvestigationCategoryId = categoryId;

                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public bool DeleteInvestigationDataList(long dataListId)
        {
            try
            {
                var data = _context.Tb_InvestigationDataList
                    .Where(x => x.InvestigationDataId == dataListId)
                    .Select(x => x).ToList();
                //.FirstOrDefault();

                var Labdatadetails = _context.Tb_LabInvestigationDetails
                    .Where(x => x.InvestigationDataId == dataListId)
                    .Select(x => x)
                    .ToList();

                var Labdata = _context.Tb_LabInvestigationDetails
                    .Where(x => x.InvestigationDataId == dataListId)
                    .Select(x => x)
                    .ToList();

                foreach (var child in Labdatadetails.ToList())
                {
                    _context.Tb_LabInvestigationDetails.Remove(child);
                }
                foreach (var child in data.ToList())
                {
                    _context.Tb_InvestigationDataList.Remove(child);
                }
                //_context.Tb_InvestigationDataList.Remove(data);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public IActionResult TestCharges()
        {
            ViewBag.DiseaseList = _context.Tb_InvestigationDisease.Where(x => x.isActive == true).Select(x => x.Disease.ToUpper()).Distinct().ToList();
            ViewBag.Page = "Investigation";
            List<TestChargesModel> result = GetTest();

            return View(result);
        }

        private List<TestChargesModel> GetTest()
        {
            var result = new List<TestChargesModel>();
            result = (from a in _context.Tb_InvestigationData
                      join b in _context.Tb_TestCharges on a.InvestigationListId equals b.InvestigationListId
                      where a.InvestigationListName != "General"
                      select new TestChargesModel()
                      {
                          InvestigationListId = b.InvestigationListId,
                          Charges = b.Charges,
                          TestName = a.InvestigationListName
                      }).ToList();
            if (result.Count() != 0)
            {
                var generatl = (from a in _context.Tb_InvestigationData
                                join b in _context.Tb_InvestigationDataList on a.InvestigationListId equals b.InvestigationListId
                                where a.InvestigationListName == "General"
                                select new TestChargesModel
                                {
                                    InvestigationListId = b.InvestigationDataId,
                                    TestName = b.InvestigationListItem
                                }).ToList();

                foreach (var item in generatl)
                {
                    var temp = new TestChargesModel();
                    var res = _context.Tb_TestCharges.Where(x => x.InvestigationListId == item.InvestigationListId).SingleOrDefault();
                    temp.InvestigationListId = item.InvestigationListId;
                    temp.TestName = item.TestName;
                    temp.Charges = res != null ? res.Charges : 0;
                    result.Add(temp);
                }
            }

            if (result.Count() == 0)
            {
                var result1 = (from a in _context.Tb_InvestigationData
                               where a.InvestigationListName != "General"
                               select new TestChargesModel()
                               {
                                   InvestigationListId = a.InvestigationListId,
                                   TestName = a.InvestigationListName
                               }).ToList();

                var generatl = (from a in _context.Tb_InvestigationData
                                join b in _context.Tb_InvestigationDataList on a.InvestigationListId equals b.InvestigationListId
                                where a.InvestigationListName == "General"
                                select new TestChargesModel
                                {
                                    InvestigationListId = b.InvestigationDataId,
                                    TestName = b.InvestigationListItem
                                }).ToList();
                result = generatl.Concat(result1).ToList();
            }

            return result;
        }

        public JsonResult SearchTest(string search)
        {
            var result = new List<TestChargesModel>();


            try
            {
                if (string.IsNullOrEmpty(search))
                {
                    result = GetTest();
                }
                else
                {
                    result = (from a in _context.Tb_InvestigationData
                              join b in _context.Tb_TestCharges on a.InvestigationListId equals b.InvestigationListId
                              where a.InvestigationListName != "General" && a.InvestigationListName.ToUpper().StartsWith(search.ToUpper())
                              select new TestChargesModel()
                              {
                                  InvestigationListId = b.InvestigationListId,
                                  Charges = b.Charges,
                                  TestName = a.InvestigationListName
                              }).ToList();
                    if (result.Count() != 0)
                    {
                        var generatl = (from a in _context.Tb_InvestigationData
                                        join b in _context.Tb_InvestigationDataList on a.InvestigationListId equals b.InvestigationListId
                                        where a.InvestigationListName == "General" && a.InvestigationListName.ToUpper().StartsWith(search.ToUpper())
                                        select new TestChargesModel
                                        {
                                            InvestigationListId = b.InvestigationDataId,
                                            TestName = b.InvestigationListItem
                                        }).ToList();

                        foreach (var item in generatl)
                        {
                            var temp = new TestChargesModel();
                            var res = _context.Tb_TestCharges.Where(x => x.InvestigationListId == item.InvestigationListId).SingleOrDefault();
                            temp.InvestigationListId = item.InvestigationListId;
                            temp.TestName = item.TestName;
                            temp.Charges = res != null ? res.Charges : 0;
                            result.Add(temp);
                        }
                    }

                    if (result.Count() == 0)
                    {
                        var result1 = (from a in _context.Tb_InvestigationData
                                       where a.InvestigationListName != "General" && a.InvestigationListName.ToUpper().StartsWith(search.ToUpper())
                                       select new TestChargesModel()
                                       {
                                           InvestigationListId = a.InvestigationListId,
                                           TestName = a.InvestigationListName
                                       }).ToList();

                        var generatl = (from a in _context.Tb_InvestigationData
                                        join b in _context.Tb_InvestigationDataList on a.InvestigationListId equals b.InvestigationListId
                                        where a.InvestigationListName == "General" && a.InvestigationListName.ToUpper().StartsWith(search.ToUpper())
                                        select new TestChargesModel
                                        {
                                            InvestigationListId = b.InvestigationDataId,
                                            TestName = b.InvestigationListItem
                                        }).ToList();
                        result = generatl.Concat(result1).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                return Json("Something went wrong!");
            }
            return Json(result);
        }

        public ActionResult ManageInvestigation()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            return View();
        }

        public async Task<IActionResult> GetInvestigationDetails([FromBody]DtParameters dtParameters, string fromDate, string toDate)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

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
                    orderCriteria = "labInvestigationId";
                    orderAscendingDirection = true;
                }

                var startDate = Convert.ToDateTime(fromDate);
                var endDate = Convert.ToDateTime(toDate);

                var result = await _context.Tb_LabInvestigation
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_NonPMHPatient)
                    .Where(x => x.Date.Date >= startDate && x.Date.Date <= endDate)
                    .Select(x => x).OrderByDescending(x => x.Date).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result
                        .Where(r => (r.Tb_PatientRegistration != null
                        && ((r.Tb_PatientRegistration.Name != null
                        && r.Tb_PatientRegistration.Name.ToUpper().Contains(searchBy.ToUpper())) || (r.Tb_PatientRegistration.CardNo != null
                        && r.Tb_PatientRegistration.CardNo.Substring(r.Tb_PatientRegistration.CardNo.LastIndexOf("/")).ToUpper().Contains(searchBy.ToUpper()))))
                        || (r.Tb_NonPMHPatient != null
                        && r.Tb_NonPMHPatient.Name != null
                        && r.Tb_NonPMHPatient.Name.ToUpper().Contains(searchBy.ToUpper()))
                        || (r.Doctor != null && r.Doctor.ToUpper().Contains(searchBy.ToUpper()))
                        || (r.Department != null && r.Department.ToUpper().Contains(searchBy.ToUpper())))
                            .ToList();
                }

                //result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();

                var filteredResultsCount = result.Count();
                var totalResultsCount = await _context.Tb_LabInvestigation.Where(x => x.Date >= startDate && x.Date <= endDate).CountAsync();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = result
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }

            catch (Exception ex)
            {
                return null;
            }

        }

        [HttpGet]
        public IActionResult EditLabInvestigation(long id)
        {
            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();

            //Load Department
            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

            //Get Employee
            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            var result = _context.Tb_LabInvestigation
                .Include(x => x.Tb_LabInvestigationDetails)
                .Include(x => x.Tb_PatientRegistration)
                .Include(x => x.Tb_NonPMHPatient)
                .Where(x => x.LabInvestigationId == id)
                .Select(x => x).FirstOrDefault();


            var labInvestigationDetails = new List<Tb_LabInvestigationDetails>();
            labInvestigationDetails.AddRange(result.Tb_LabInvestigationDetails);
            labInvestigationDetails.ForEach(x => x.Tb_LabInvestigation = null);

            var investigationDataId = result.Tb_LabInvestigationDetails.Select(x => x.InvestigationDataId).Distinct().ToList();

            var investigationListId = _context.Tb_InvestigationDataList
                .Where(x => investigationDataId.Contains(x.InvestigationDataId))
                .Select(x => x.InvestigationListId).Distinct().ToList();

            var investigationListIdArray = investigationListId.ToArray();

            ViewBag.investigationDataList = GetInvestigationDataList(investigationListIdArray);
            ViewBag.labInvestigationDetails = labInvestigationDetails;
            ViewBag.investigationListId = investigationListId;

            return View(result);
        }

        public JsonResult SaveEditedLabDetails(long labInvestigationId, string strLabInvestigation, string strLabInvestigationDetails, string strNonPmhPatient, bool isNonPmhPatient)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
                var currentDate = DateTime.Now;

                var labInvestigation = new Tb_LabInvestigation();
                var labInvestigationDetails = new List<Tb_LabInvestigationDetails>();
                var nonPmhPatient = new Tb_NonHospitalPatient();

                var result = _context.Tb_LabInvestigation
                .Include(x => x.Tb_LabInvestigationDetails)
                .Include(x => x.Tb_PatientRegistration)
                .Include(x => x.Tb_NonPMHPatient)
                .Where(x => x.LabInvestigationId == labInvestigationId)
                .Select(x => x).FirstOrDefault();

                if (result != null)
                {
                    labInvestigationDetails = JsonConvert.DeserializeObject<List<Tb_LabInvestigationDetails>>(strLabInvestigationDetails);

                    if (isNonPmhPatient)
                    {
                        nonPmhPatient = JsonConvert.DeserializeObject<Tb_NonHospitalPatient>(strNonPmhPatient);

                        if (result.Tb_NonPMHPatient != null)
                        {
                            result.Tb_NonPMHPatient.Date = currentDate;
                            result.Tb_NonPMHPatient.Name = nonPmhPatient.Name;
                            result.Tb_NonPMHPatient.Age = nonPmhPatient.Age;
                            result.Tb_NonPMHPatient.Sex = nonPmhPatient.Sex;
                            result.Tb_NonPMHPatient.ContactNumber = nonPmhPatient.ContactNumber;
                            result.Tb_NonPMHPatient.Doctor = nonPmhPatient.Doctor;
                        }
                        else
                        {
                            nonPmhPatient.Date = currentDate;
                            _context.Tb_NonHospitalPatient.Add(nonPmhPatient);
                            _context.SaveChanges();
                            result.NonPMHPatientId = nonPmhPatient.NonPatientId;
                        }

                        result.Date = currentDate;
                        result.PatientRegistrationId = null;
                        result.Doctor = nonPmhPatient.Doctor;
                        result.Department = null;
                        result.UserId = loginUserId;
                        result.IsActive = true;

                        _context.SaveChanges();
                    }
                    else
                    {
                        labInvestigation = JsonConvert.DeserializeObject<Tb_LabInvestigation>(strLabInvestigation);
                        result.Date = currentDate;
                        result.Doctor = labInvestigation.Doctor;
                        result.Department = labInvestigation.Department;
                        result.UserId = loginUserId;
                        result.PatientRegistrationId = labInvestigation.PatientRegistrationId;
                    }

                    labInvestigationDetails.ForEach(x => x.LabInvestigationId = labInvestigationId);

                    var existingILabDetails = labInvestigationDetails
                        .Where(x => result.Tb_LabInvestigationDetails.Select(y => y.InvestigationDataId).ToList().Contains(x.InvestigationDataId)).ToList();

                    var newlyAddedLabDetails = labInvestigationDetails
                        .Where(x => !result.Tb_LabInvestigationDetails.Select(y => y.InvestigationDataId).ToList().Contains(x.InvestigationDataId)).ToList();

                    var deletedLabDetails = result.Tb_LabInvestigationDetails
                       .Where(x => !labInvestigationDetails.Select(y => y.InvestigationDataId).ToList().Contains(x.InvestigationDataId)).ToList();

                    if (newlyAddedLabDetails != null)
                    {
                        _context.Tb_LabInvestigationDetails.AddRange(newlyAddedLabDetails);
                    }

                    if (deletedLabDetails != null)
                    {
                        _context.Tb_LabInvestigationDetails.RemoveRange(deletedLabDetails);
                    }
                    // _context.Tb_LabInvestigationDetails.Remove();
                    foreach (var item in labInvestigationDetails)
                    {
                        var data = result.Tb_LabInvestigationDetails
                            .Where(x => x.InvestigationDataId == item.InvestigationDataId)
                            .Select(x => x).FirstOrDefault();

                        data.Result = item.Result;
                    }

                    _context.SaveChanges();
                }
                else
                {
                    return null;
                }

                return Json(new
                {
                    message = "Saved Successfully",
                    id = labInvestigationId
                });

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet]
        public IActionResult AddRemark()
        {
            var loginUserId = GetCurrentUserId(_userManager);

            var loginUserRoll = GetCurrentUserRole(User);

            if (loginUserId == 0)
            {
                return RedirectToAction("LogIn", "Account");
            }
            ViewBag.Page = "Investigation";
            ViewBag.Test = _context.Tb_InvestigationData.ToList();
            return View();
        }

        [HttpPost]
        public JsonResult AddRemark(int listId, string remark, string desc)
        {
            try
            {
                ViewBag.Page = "Investigation";
                ViewBag.Test = _context.Tb_InvestigationData.ToList();
                var testRemark = new Tb_InvestigationDataRemark
                {
                    InvestigationListId = listId,
                    InvestigationTestRemark = remark,
                    Description = desc
                };
                var result = _context.Tb_InvestigationDataRemark.Where(i => i.InvestigationListId == listId).FirstOrDefault();
                if (result != null)
                {
                    result.InvestigationTestRemark = remark;
                    result.Description = desc;
                }
                else
                {
                    _context.Tb_InvestigationDataRemark.AddRange(testRemark);
                }


                _context.SaveChanges();
                return Json(new
                {
                    message = "Saved Successfully",
                    status = true
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    status = false
                });
            }
        }



        [HttpGet]
        public IActionResult AddConcession()
        {
            ViewBag.Page = "Investigation";
            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();
            ViewBag.StaffConcessionList = _context.Tb_StaffBillConcession.ToList();

            List<string> moduleNames = new List<string> { "Sonography", "Xray", "Ecg", "Opd", "Bloodbank", "Physiotherapy", "Dental", "Moturity", "Echo", "Investigation", "Ambulance" };
            ViewBag.ModuleList = moduleNames;

            return View();
        }
        [HttpPost]
        public IActionResult AddConcession(Tb_StaffBillConcession billConcession)
        {
            try
            {
                ViewBag.Page = "Investigation";
                _context.Tb_StaffBillConcession.Add(billConcession);
                _context.SaveChanges();


                return RedirectToAction("AddConcession");
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public bool SaveConcession(int Id, int PatientType, string Module, int concession)
        {
            try
            {
                var data = _context.Tb_StaffBillConcession.Where(x => x.Id == Id)
                    .Select(x => x).FirstOrDefault();

                data.PatientType = PatientType;
                data.Module = Module;
                data.Concession = concession;
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DeleteConcession(int Id)
        {
            try
            {
                var data = _context.Tb_StaffBillConcession.Where(x => x.Id == Id)
                    .Select(x => x).FirstOrDefault();

                _context.Tb_StaffBillConcession.Remove(data);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public class InvestigationList
        {
            public int InvestigationListId { get; set; }
            public string InvestigationListName { get; set; }
            public string InvestigationCategoryName { get; set; }
            public List<InvestigationSubList> InvestigationSubLists { get; set; }

        }
        public class GeneralTest
        {
            public int InvestigationListId { get; set; }
            public string InvestigationListName { get; set; }

        }
        public class InvestigationSubList
        {
            public int InvestigationSubListId { get; set; }
            public string InvestigationSubListName { get; set; }
            public string NormalValue { get; set; }
            public string Result { get; set; }
            public string Unit { get; set; }
            public string CategoryName { get; set; }
            public int InvestigationListId { get; set; }
            public string NegativeValue { get; set; }
            public bool? IsMultiValue { get; set; }
            public string EditedNormalValue { get; set; }
            public List<GeneralTest> SubTest { get; set; }
        }

        public class PatientLabDetails
        {
            public Tb_PatientRegistration Tb_PatientRegistration { get; set; }
            public Tb_NonHospitalPatient Tb_NonPMHPatient { get; set; }
            public List<InvestigationList> InvestigationLists { get; set; }
            public string Doctor { get; set; }
            public string Department { get; set; }
            public string Date { get; set; }
            public string Remark { get; set; }
            public string Desc { get; set; }
            public PatientLabDetails PatientLabDetail { get; set; }
        }

        public class DiseasedReport
        {
            public string FromDate { get; set; }
            public string ToDate { get; set; }
            public string Disease { get; set; }
            public List<PatientDetails> patients { get; set; }

        }
        public class PatientDetails
        {
            public long patientId { get; set; }
            public string InvestigationDate { get; set; }
            public string PatientName { get; set; }
            public string CardNo { get; set; }
            public string ContactNumber { get; set; }
            public string Address { get; set; }
        }

    }
}