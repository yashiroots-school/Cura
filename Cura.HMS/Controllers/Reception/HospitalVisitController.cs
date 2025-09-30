using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.WebPages;
using static Dapper.SqlMapper;

namespace Cura.HMS.Controllers.Reception
{
    public class HospitalVisitController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _uow;
        public HospitalVisitController(CuraDbContext context,
            UserManager<ApplicationUser> userManager, IConfiguration configuration, IUnitOfWork uow)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _uow = uow;
        }
        public IActionResult Index()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
                GetPermissionsForCurrentUser();
                var data = _context.Tb_PatientRegistration.ToList();
                //var data = _context.Tb_PatientRegistration.Where(x => x.AdmissionDate.Date == DateTime.Today);
                // Load Department
                int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();

                // Retrieve department items from the database based on the departmentID
                var departmentItems = (from dl in _context.Tb_DataListItem
                                       join cbd in _context.Tb_ConsultancyBillDataList
                                       on dl.DataListItemId equals cbd.DepartmentId
                                       where dl.DataListId == departmentID
                                       orderby dl.DataListItem
                                       select new Tb_DataListItem
                                       {
                                           DataListItemId = dl.DataListItemId,
                                           DataListItem = dl.DataListItem,

                                       }).Distinct().ToList();


                // Store the department items in the ViewBag.Department property
                ViewBag.Department = departmentItems;


                //Load category
                int categoryID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "category".ToLower()).Select(x => x.DataListId).FirstOrDefault();
                ViewBag.Category = _context.Tb_DataListItem.Where(x => x.DataListId == categoryID).OrderBy(x => x.DataListItem).ToList();

                //get Employee
                ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
                int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower() || x.DataListName.ToLower() == "Patient Type".ToLower()).Select(x => x.DataListId).FirstOrDefault();
                ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();
                var patientTyp = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() == "general").FirstOrDefault();

                ViewBag.PatientTypeId = patientTyp != null ? patientTyp.DataListItemId : 0;
                ViewBag.PatientTypeName = patientTyp != null ? patientTyp.DataListItem : ""; ;

                int reasonID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "reason".ToLower()).Select(x => x.DataListId).FirstOrDefault();
                ViewBag.Reason = _context.Tb_DataListItem.Where(x => x.DataListId == reasonID).OrderBy(x => x.DataListItem).ToList();


                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";

                return View(data);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }
        public void GetPermissionsForCurrentUser()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                var IsEdit = false;
                var IsPrint = false;
                var IsCreate = false;
                var IsDelete = false;
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    IsEdit = true;
                    IsPrint = true;
                    IsCreate = true;
                    IsDelete = true;
                }
                else
                {
                    var Permission = (from a in _context.Tb_RolePermissions
                                      join b in _context.Tb_Modules on a.ModuleId equals b.ModuleId
                                      join c in _context.Tb_ModuleItems on a.SubModuleId equals c.ModuleItemId
                                      where a.RoleId == loginUserRoles.RoleId
                                      select new MenuRolePermissionModel
                                      {
                                          RoleId = a.RoleId,
                                          ModuleName = b.ModuleName,
                                          SubModuleName = c.ItemName,
                                          Create = a.Create,
                                          Edit = a.Edit,
                                          Delete = a.Delete,
                                          View = a.View
                                      }).ToList();

                    var result = Permission.Where(x => x.ModuleName.Equals("Reception") && x.SubModuleName.Equals("PatientRegistration")).FirstOrDefault();
                    if (result != null)
                    {
                        IsEdit = result.Edit;
                        IsPrint = result.View;
                        IsCreate = result.Create;
                        IsDelete = result.Create;
                    }

                }
                ViewBag.IsEdit = IsEdit;
                ViewBag.IsPrint = IsPrint;
                ViewBag.IsCreate = IsCreate;
                ViewBag.IsDelete = IsDelete;
            }
            catch (Exception ex)
            {
            }
            //return Json("");
        }
        public JsonResult GetDataToPrintHospitalVisit(string Id)
        {
            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.PatientRegistrationId.ToString() == Id).Select(x => new HospitalVisit
                {
                    GenerateTokenDoctor = x.GenerateTokenDoctor,
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo,
                    FreeConsultation = x.FreeConsultation,
                    ReferedDoctor = x.ReferedDoctor,
                    Surname = x.Tb_PatientRegistration.Surname,
                    Address = x.Tb_PatientRegistration.Address,
                    CareOf = x.Tb_PatientRegistration.CareOf,
                    BloodGroup = x.Tb_PatientRegistration.BloodGroup,
                    Age = x.Tb_PatientRegistration.Age,
                    Sex = x.Tb_PatientRegistration.Sex,
                    AgeYMD = GetAgeinYMD(x.Tb_PatientRegistration.DOB, x.Date),
                    Religion = x.Tb_PatientRegistration.Religion,
                    ContactNo = x.Tb_PatientRegistration.ContactNumber,
                    TitleId = x.Tb_PatientRegistration.Title
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            if (hospitalVisit.TitleId != null)
            {
                hospitalVisit.Title = _context.Tb_DataListItem
                    .Where(x => x.DataListItemId == int.Parse(hospitalVisit.TitleId))
                    .Select(x => x.DataListItem).FirstOrDefault();
            }
            hospitalVisit.AgeYMD = hospitalVisit.AgeYMD.ToLower()
                                         .Replace("years", "Y").Replace("year", "Y")
                                         .Replace("months", "M").Replace("month", "M")
                                         .Replace("days", "D").Replace("day", "D");

            //----xrnik
            HospitalVisitReportData ReportData = new HospitalVisitReportData();

            ReportData.Id = hospitalVisit.Id.ToString();
            ReportData.CardNo = hospitalVisit.CardNo.ToString();
            ReportData.Date = hospitalVisit.Date.ToString();
            ReportData.GenerateTokenDoctor = hospitalVisit.GenerateTokenDoctor == string.Empty ? "Inpatient" : "Token No:" + hospitalVisit.GenerateTokenDoctor;
            ReportData.PatientName = hospitalVisit.PatientName.ToString();
            ReportData.Sex = hospitalVisit.Sex.ToString();
            ReportData.AgeYMD = hospitalVisit.AgeYMD.ToString();
            ReportData.Title_CareOf = hospitalVisit.Title + " " + hospitalVisit.CareOf;
            ReportData.Address = hospitalVisit.Address.ToString();
            ReportData.ContactNo = hospitalVisit.ContactNo.ToString();
            ReportData.Department = hospitalVisit.Department.ToString();
            ReportData.Doctor = hospitalVisit.Doctor.ToString();
            //-----
            // var pdf=new Rotativa.AspNetCore.ViewAsPdf("PrintReport", hospitalVisit);
            //return Json(hospitalVisit);

            //var sGenerateTokenDoctor = hospitalVisit.GenerateTokenDoctor == string.Empty ? "Inpatient" : "Token No:" + hospitalVisit.GenerateTokenDoctor;
            return Json(ReportData);
            //return Json(new { Id = hospitalVisit.Id, Date = hospitalVisit.Date, PatientName = hospitalVisit.PatientName , Sex= hospitalVisit.Sex , AgeYMD = hospitalVisit.AgeYMD , Title_CareOf = hospitalVisit.Title + " " + hospitalVisit.CareOf, Address= hospitalVisit.Address , ContactNo= hospitalVisit.ContactNo, Department= hospitalVisit.Department, Doctor= hospitalVisit.Doctor, GenerateTokenDoctor = sGenerateTokenDoctor });

        }
        public IActionResult PrintHospitalVisit(string Id)
        {
            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.PatientRegistrationId.ToString() == Id).Select(x => new HospitalVisit
                {
                    GenerateTokenDoctor = x.GenerateTokenDoctor,
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo,
                    FreeConsultation = x.FreeConsultation,
                    ReferedDoctor = x.ReferedDoctor,
                    Surname = x.Tb_PatientRegistration.Surname,
                    Address = x.Tb_PatientRegistration.Address,
                    CareOf = x.Tb_PatientRegistration.CareOf,
                    BloodGroup = x.Tb_PatientRegistration.BloodGroup,
                    Age = x.Tb_PatientRegistration.Age,
                    Sex = x.Tb_PatientRegistration.Sex,
                    AgeYMD = GetAgeinYMD(x.Tb_PatientRegistration.DOB, x.Date),
                    Religion = x.Tb_PatientRegistration.Religion,
                    ContactNo = x.Tb_PatientRegistration.ContactNumber,
                    TitleId = x.Tb_PatientRegistration.Title
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            if (hospitalVisit.TitleId != null)
            {
                hospitalVisit.Title = _context.Tb_DataListItem
                    .Where(x => x.DataListItemId == int.Parse(hospitalVisit.TitleId))
                    .Select(x => x.DataListItem).FirstOrDefault();
            }
            hospitalVisit.AgeYMD = hospitalVisit.AgeYMD.ToLower()
                                         .Replace("years", "Y").Replace("year", "Y")
                                         .Replace("months", "M").Replace("month", "M")
                                         .Replace("days", "D").Replace("day", "D");


            return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", hospitalVisit);
        }

            public ActionResult PatientDetails(string mode)
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                ViewBag.Mode = mode;
                var data = _context.Tb_PatientRegistration.ToList();

                Dictionary<int, string> titleLookup = new Dictionary<int, string>();
                foreach (Tb_DataListItem item in _context.Tb_DataListItem.Where(x => x.DataListId == 15))
                {
                    titleLookup.Add(item.DataListItemId, item.DataListItem);
                }

                foreach (Tb_PatientRegistration reg in data)
                {
                    if (!string.IsNullOrWhiteSpace(reg.Title))
                    {
                        if (titleLookup.ContainsKey(Convert.ToInt32(reg.Title)))
                            reg.Title = titleLookup[Convert.ToInt32(reg.Title)];
                    }
                }
            return View(data);
            }


        [HttpPost]
        public JsonResult PatientCardNo(string Prefix)
        {
            //var cardnos = (from r in _context.Tb_PatientRegistration.Where(x => x.CardNo.StartsWith(Prefix))
            //               select r.CardNo).ToList();

            var cardnos = (from r in _context.Tb_PatientRegistration.Where(x => x.CardNo.Contains(Prefix))
                           join hv in _context.Tb_HospitalVisit.Where(x => x.IsActive)
                           on r.PatientRegistrationId equals hv.PatientRegistrationId
                           select r.CardNo).Distinct().ToList();
            return Json(cardnos);
        }
        [HttpPost]
        [HttpPost]
        public async Task<JsonResult> PatientDetailsNew(string cardno)

        {


            //string mode = null;
            //var patientData = await GetPatientDataGridData(mode, cardno);
            //Dictionary<int, string> titleLookup = new Dictionary<int, string>();
            //foreach (Tb_DataListItem item in _context.Tb_DataListItem.Where(x => x.DataListId == 15))
            //{
            //    titleLookup.Add(item.DataListItemId, item.DataListItem);
            //}

            //foreach (PatientDataGrid reg in patientData)
            //{
            //    if (!string.IsNullOrWhiteSpace(reg.Title))
            //    {
            //        if (titleLookup.ContainsKey(Convert.ToInt32(reg.Title)))
            //            reg.Title = titleLookup[Convert.ToInt32(reg.Title)];
            //    }
            //}
            ////var patientdetails = (from r in patientData.Where(x => x.CardNo.StartsWith(cardno))
            ////                      select r).ToList();   ///-xrnik
            //var patientdetails = (from r in patientData.Where(x => x.CardNo==(cardno))
            //                      select r).ToList();
            //return Json(patientdetails);

            if (_configuration.GetValue<string>("Prefix-CardNo") == "MPM")
            {
                cardno = _configuration.GetValue<string>("Prefix-CardNo") + cardno;
            }
            else
            {
                cardno = _configuration.GetValue<string>("Prefix-CardNo") + "/" + cardno;
            }
            var patientData = await GetPatientDataGridData(null, cardno);

            //var result = patientData.Select(p => new
            //{
            //    patientRegistrationId = p.PatientRegistrationId,
            //    name = p.Name
            //}).ToList();

            return Json(patientData);
        }

        public async Task<int> GetConcession(string type, string module)

        {

            var ff = _context.Tb_DataListItem.Where(x => x.DataListItem== type).Select(x=>x.DataListItemId).FirstOrDefault();
            var dd = _context.Tb_StaffBillConcession.Where(x => x.PatientType == ff && x.Module== module).FirstOrDefault();

            return dd.Concession;

        }

        public async Task<IActionResult> PatientDetailsGrid([FromForm]DtParameters dtParameters, string mode)
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                var patientData = await GetPatientDataGridData(mode, string.Empty);

                Dictionary<int, string> titleLookup = _context.Tb_DataListItem
                    .Where(x => x.DataListId == 15)
                    .ToDictionary(item => item.DataListItemId, item => item.DataListItem);

                foreach (var reg in patientData)
                {
                    if (!string.IsNullOrWhiteSpace(reg.Title) && titleLookup.TryGetValue(Convert.ToInt32(reg.Title), out var title))
                    {
                        reg.Title = title;
                    }
                }

                var totalCount = patientData.Count();

                if (!string.IsNullOrEmpty(dtParameters.Search?.Value))
                {
                    var searchBy = dtParameters.Search.Value.ToUpper();
                    patientData = patientData.Where(r =>
                        (r.Name != null && r.Name.ToUpper().Contains(searchBy)) ||
                        (r.Surname != null && r.Surname.ToUpper().Contains(searchBy)) ||
                        (r.ContactNumber != null && r.ContactNumber.ToUpper().Contains(searchBy)) ||
                        (r.CareOf != null && r.CareOf.ToUpper().Contains(searchBy)) ||
                        (r.CardNo != null && r.CardNo.ToUpper().Contains(searchBy)) ||
                        (r.Address != null && r.Address.ToUpper().Contains(searchBy))
                    ).ToList();
                }

                var orderCriteria = dtParameters.Order != null && dtParameters.Order.Length > 0
                    ? dtParameters.Columns[dtParameters.Order[0].Column].Data
                    : "Name";
                var orderAscendingDirection = dtParameters.Order == null || dtParameters.Order.Length == 0 || dtParameters.Order[0].Dir.ToString().ToLower() == "asc";

                patientData = orderAscendingDirection
                    ? patientData.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList()
                    : patientData.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();

                var filteredResultsCount = patientData.Count();

                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalCount,
                    recordsFiltered = filteredResultsCount,
                    data = patientData
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                //_logger.LogError(ex, "An error occurred while processing the DataTable request.");

                return StatusCode(500, "An internal server error occurred.");
            }
        }

        public string GetPatientTypeAsync(long id)
        {
            try
            {
                var type = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == id).ToList();
                return _context.Tb_DataListItem.Where(x => x.DataListId == type.FirstOrDefault().PatientType).Select(x => x.DataListItem).FirstOrDefault();
            }
            catch (Exception ex)
            {
                return "";
            }

        }
        private async Task<List<PatientDataGrid>> GetPatientDataGridData(string mode, string cardNo)
        {
            List<PatientDataGrid> patientDataGrids = new List<PatientDataGrid>();
            var result = new List<PatientDataGrid>();
            if (!string.IsNullOrWhiteSpace(mode) && mode.Equals("bed"))
            {

                result = await (from pr in _context.Tb_PatientRegistration
                                join ap in _context.Tb_AdmitPatient on pr.PatientRegistrationId equals ap.PatientRegistrationId
                                where !string.IsNullOrWhiteSpace(ap.BedNo)
                                select new PatientDataGrid()
                                {
                                    DepartmentId = ap.DepartmentId,
                                    DoctorId = ap.DoctorId,
                                    PatientRegistrationId = pr.PatientRegistrationId,
                                    Title = pr.Title,
                                    CareOf = pr.CareOf,
                                    CardNo = pr.CardNo,
                                    Name = pr.Name,
                                    Surname = pr.Surname ?? string.Empty,
                                    Age = pr.Age,
                                    ContactNumber = pr.ContactNumber ?? string.Empty,
                                    Sex = pr.Sex,
                                    Address = pr.Address,
                                    PatientType = (_context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == pr.PatientRegistrationId).Select(x => x.isActive).FirstOrDefault()) == true ? "InPatient" : "OutPatient",
                                    PatientCategory = _context.Tb_DataListItem.Where(x => x.DataListItemId == pr.PatientType).Select(x => x.DataListItem).FirstOrDefault(),
                                    PatientTypeId=pr.PatientType,
                                    Company = pr.CompanyName,
                                    InsuranceProvider = pr.Institution,
                                    PolicyNumber = pr.PolicyNumber,
                                    AdvAmount = string.IsNullOrEmpty(pr.AdvanceAmountBalance.ToString()) ? "0" : pr.AdvanceAmountBalance.ToString(),
                                    IDBINumber = ap.IDBINumber??string.Empty,
                                }).Distinct().ToListAsync();
            }
            else
            {
                //result = await (from d in _context.Tb_PatientRegistration
                //                join ap in _context.Tb_HospitalVisit on d.PatientRegistrationId equals ap.PatientRegistrationId
                //                select new PatientDataGrid
                //                {
                //                    PatientRegistrationId = d.PatientRegistrationId,
                //                    Title = d.Title,
                //                    CareOf = d.CareOf,
                //                    CardNo = d.CardNo,
                //                    Name = d.Name,
                //                    Surname = d.Surname ?? string.Empty,
                //                    Age = d.Age,
                //                    ContactNumber = d.ContactNumber ?? string.Empty,
                //                    Sex = d.Sex,
                //                    Address = d.Address,
                //                    AadhaarNumber = d.AadhaarNumber,
                //                    PatientType = (_context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == d.PatientRegistrationId).Select(x => x.isActive).FirstOrDefault()) == true ? "InPatient" : "OutPatient",
                //                    PatientCategory = _context.Tb_DataListItem.Where(x => x.DataListItemId == d.PatientType).Select(x => x.DataListItem).FirstOrDefault(),
                //                    Company = d.CompanyName,
                //                    InsuranceProvider = d.Institution,
                //                    PolicyNumber = d.PolicyNumber,
                //                    AdvAmount = string.IsNullOrEmpty(d.AdvanceAmountBalance.ToString()) ? "0" : d.AdvanceAmountBalance.ToString(),
                //                    DoctorId = ap.DoctorId,
                //                    DepartmentId = ap.DepartmentId,
                //                }).Where(x => x.CardNo==(cardNo)).ToListAsync();

                ////}).Where(x => x.CardNo.StartsWith(cardNo)).ToListAsync();

                //---xrnik

                var PatientRegistrationRecord = _context.Tb_PatientRegistration.Where(x => x.CardNo.Contains(cardNo.Substring((cardNo.Length - 8)))).FirstOrDefault();

                var dHV = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == PatientRegistrationRecord.PatientRegistrationId);

                patientDataGrids = await (from d in dHV
                                          select new PatientDataGrid()
                                          {
                                              PatientRegistrationId = PatientRegistrationRecord.PatientRegistrationId,
                                              Title = "",
                                              CareOf = "",
                                              CardNo = "",
                                              Name = "",
                                              Surname = string.Empty,
                                              Age = "",
                                              ContactNumber = string.Empty,
                                              Sex = "",
                                              Address = "",
                                              AadhaarNumber = "",
                                              PatientType = "",
                                              PatientCategory = "",
                                              Company = "",
                                              InsuranceProvider = "",
                                              PolicyNumber = "",
                                              AdvAmount = "",
                                              DoctorId = d.DoctorId,
                                              DepartmentId = d.DepartmentId,
                                          }
                            ).Where(x => x.PatientRegistrationId == (PatientRegistrationRecord.PatientRegistrationId)).ToListAsync();


                var PatientType = (_context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == PatientRegistrationRecord.PatientRegistrationId).Select(x => x.isActive).FirstOrDefault()) == true ? "InPatient" : "OutPatient";
                string PatientCatagory = "";
                if (PatientRegistrationRecord.PatientType != null)
                {
                    PatientCatagory = _context.Tb_DataListItem.Where(x => x.DataListItemId == PatientRegistrationRecord.PatientType).Select(x => x.DataListItem).FirstOrDefault();
                }

                Dictionary<int, string> titleLookup = new Dictionary<int, string>();
                foreach (Tb_DataListItem item in _context.Tb_DataListItem.Where(x => x.DataListId == 15))
                {
                    titleLookup.Add(item.DataListItemId, item.DataListItem);
                }

                for (int i = 0; i < patientDataGrids.Count; i++)
                {

                    if (!string.IsNullOrWhiteSpace(patientDataGrids[i].Title))
                    {
                        if (titleLookup.ContainsKey(Convert.ToInt32(patientDataGrids[i].Title)))
                            patientDataGrids[i].Title = titleLookup[Convert.ToInt32(patientDataGrids[i].Title)];
                    }
                    //patientDataGrids[i].Title = PatientRegistrationRecord.Title;
                    patientDataGrids[i].CareOf = PatientRegistrationRecord.CareOf;

                    patientDataGrids[i].CardNo = PatientRegistrationRecord.CardNo;
                    patientDataGrids[i].Name = PatientRegistrationRecord.Name;
                    patientDataGrids[i].Surname = PatientRegistrationRecord.Surname ?? string.Empty;
                    patientDataGrids[i].Age = PatientRegistrationRecord.Age;
                    patientDataGrids[i].ContactNumber = PatientRegistrationRecord.ContactNumber ?? string.Empty;
                    patientDataGrids[i].Sex = PatientRegistrationRecord.Sex;
                    patientDataGrids[i].Address = PatientRegistrationRecord.Address;
                    patientDataGrids[i].AadhaarNumber = PatientRegistrationRecord.AadhaarNumber;
                    patientDataGrids[i].PatientType = PatientType;
                    patientDataGrids[i].PatientCategory = PatientCatagory;
                    patientDataGrids[i].Company = PatientRegistrationRecord.CompanyName;
                    patientDataGrids[i].InsuranceProvider = PatientRegistrationRecord.Institution;
                    patientDataGrids[i].PolicyNumber = PatientRegistrationRecord.PolicyNumber;
                    patientDataGrids[i].AdvAmount = string.IsNullOrEmpty(PatientRegistrationRecord.AdvanceAmountBalance.ToString()) ? "0" : PatientRegistrationRecord.AdvanceAmountBalance.ToString();
                }

                //---

            }
            return patientDataGrids;
            //return result;
        }



        [HttpPost]
        public async Task<JsonResult> GetPatientDetailsForDischarge(string cardNo)
        {
            //List<PatientDataGrid> patientDataGrids = new List<PatientDataGrid>();

            // var patientData = await GetPatientDataGridData("bed",cardNo);
            var patientData = await (from pr in _context.Tb_PatientRegistration
                                join ap in _context.Tb_AdmitPatient
                                on pr.PatientRegistrationId equals ap.PatientRegistrationId
                                where !string.IsNullOrWhiteSpace(ap.BedNo) && pr.CardNo == cardNo
                                select new PatientDataGrid()
                                {
                                    DepartmentId = ap.DepartmentId,
                                    DoctorId = ap.DoctorId,
                                    PatientRegistrationId = pr.PatientRegistrationId,
                                    Title = pr.Title,
                                    CareOf = pr.CareOf,
                                    CardNo = pr.CardNo,
                                    Name = pr.Name,
                                    Surname = pr.Surname ?? string.Empty,
                                    Age = pr.Age,
                                    ContactNumber = pr.ContactNumber ?? string.Empty,
                                    Sex = pr.Sex,
                                    Address = pr.Address,
                                    PatientType = _context.Tb_AdmitPatient
                                        .Where(x => x.PatientRegistrationId == pr.PatientRegistrationId)
                                        .Select(x => x.isActive)
                                        .FirstOrDefault() == true ? "InPatient" : "OutPatient",
                                    PatientCategory = _context.Tb_DataListItem
                                        .Where(x => x.DataListItemId == pr.PatientType)
                                        .Select(x => x.DataListItem)
                                        .FirstOrDefault(),
                                    PatientTypeId = pr.PatientType,
                                    Company = pr.CompanyName,
                                    InsuranceProvider = pr.Institution,
                                    PolicyNumber = pr.PolicyNumber,
                                    AdvAmount = pr.AdvanceAmountBalance != null ? pr.AdvanceAmountBalance.ToString() : "0",
                                    IDBINumber = ap.IDBINumber ?? string.Empty
                                })
                     .Distinct()
                     .ToListAsync();

            return Json(patientData);


        }

        public ActionResult GetLastVisit(string id, string name, string RegId)
        {
            try
            {
                //var patientRegistrationLastVisit = _context.Tb_PatientRegistration.Where(x => x.CardNo == RegId).LastOrDefault().AdmissionDate;

                var patientRegistrationLastVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.Tb_PatientRegistration.CardNo == RegId).OrderByDescending(x => x.Id).FirstOrDefault();
                var department = patientRegistrationLastVisit.Department;
                var totalDays = (int)Math.Ceiling((DateTime.Now.Date - patientRegistrationLastVisit.Date).TotalDays);
                var consultancyBill = _context.Tb_ConsultancyBill.Where(x => x.PatientRegistrationId == Convert.ToInt64(id)).ToList();
                //var totalDue = consultancyBill.Sum(x => x.Tb_ConsultancyTotalBill.TotalDue);
                var lastVisit = patientRegistrationLastVisit.Date.ToString("dd-MM-yyyy");
                var doctorId = patientRegistrationLastVisit.DoctorId;
                var DepartmentId = patientRegistrationLastVisit.DepartmentId;


                var lastReturnAmt = consultancyBill
                    .OrderByDescending(x => x.ConsultancyBillId)
                    .Select(x => x.ReturnAmount).FirstOrDefault();

                return Json(new { lastVisit, totalDays, department, lastReturnAmt, doctorId, DepartmentId });
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        //public ActionResult AddHospitalVisit(Tb_HospitalVisit data)
        //{
        //    try
        //    {

        //        var loginUserId = GetCurrentUserId(_userManager);
        //        var loginUserRoll = GetCurrentUserRole(User);

        //        if (loginUserId == 0)
        //        {
        //            return RedirectToAction("LogIn", "Account");
        //        }

        //        DateTime startDateTime = DateTime.Today; //Today at 00:00:00
        //        DateTime endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59
        //        var obj = new Tb_HospitalVisit();
        //        var tokenNo = _context.Tb_HospitalVisit.Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Count();
        //        obj.TokenNo = (Convert.ToInt32(tokenNo) + 1).ToString();
        //        obj.Doctor = data.Doctor;
        //        obj.Department = data.Department;
        //        obj.FreeConsultation = data.FreeConsultation;
        //        obj.ReferedDoctor = data.ReferedDoctor;
        //        obj.UserId = (int)loginUserId;
        //        obj.Date = DateTime.Now;
        //        obj.DoctorId = data.DoctorId;
        //        obj.DepartmentId = data.DepartmentId;
        //        obj.ReferedDoctorId = data.ReferedDoctorId;
        //        obj.PatientRegistrationId = data.PatientRegistrationId;
        //        obj.PaymentMode = data.PaymentMode;
        //        obj.IsWithoutFile = data.IsWithoutFile;

        //        if (obj.FreeConsultation)
        //        {
        //            obj.IsActive = true;
        //        }

        //        var generateToken = new List<int>();
        //        generateToken = _context.Tb_HospitalVisit.Where(x => x.Date.Date == Convert.ToDateTime(data.Date) && x.Doctor.ToLower() == data.Doctor.ToLower() && x.GenerateTokenDoctor != null).Select(x => int.Parse(x.GenerateTokenDoctor)).ToList();

        //        var availableToken = Enumerable.Range(1, 5000).Except(generateToken);

        //        obj.GenerateTokenDoctor = availableToken.Min().ToString();

        //        _context.Tb_HospitalVisit.Add(obj);
        //        _context.SaveChanges();
        //        return Json(new { Id = obj.Id, Message = "Data Saved Successfully!!" });

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }

        //}
        public ActionResult AddHospitalVisit(Tb_HospitalVisit data, Tb_ConsultancyBill tb_ConsultancyBill)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var loginUserId = GetCurrentUserId(_userManager);
                    var loginUserRoll = GetCurrentUserRole(User);

                    if (loginUserId == 0)
                    {
                        return RedirectToAction("LogIn", "Account");
                    }

                    DateTime startDateTime = DateTime.Today;
                    DateTime endDateTime = DateTime.Today.AddDays(1).AddTicks(-1);

                    var tokenNo = _context.Tb_HospitalVisit
                        .Where(x => x.Date >= startDateTime && x.Date <= endDateTime)
                        .Count();

                    var obj = new Tb_HospitalVisit
                    {
                        TokenNo = (tokenNo + 1).ToString(),
                        Doctor = data.Doctor,
                        Department = data.Department,
                        FreeConsultation = data.FreeConsultation,
                        ReferedDoctor = data.ReferedDoctor,
                        UserId = (int)loginUserId,
                        Date = DateTime.Now,
                        DoctorId = data.DoctorId,
                        DepartmentId = data.DepartmentId,
                        ReferedDoctorId = data.ReferedDoctorId,
                        PatientRegistrationId = data.PatientRegistrationId,
                        PaymentMode = data.PaymentMode,
                        IsWithoutFile = data.IsWithoutFile,
                        IsActive = data.FreeConsultation ? true : false
                    };

                    var generateToken = _context.Tb_HospitalVisit
                        .Where(x => x.Date.Date == data.Date.Date &&
                                    x.Doctor.ToLower() == data.Doctor.ToLower() &&
                                    x.GenerateTokenDoctor != null)
                        .Select(x => int.Parse(x.GenerateTokenDoctor))
                        .ToList();

                    var availableToken = Enumerable.Range(1, 5000).Except(generateToken);
                    obj.GenerateTokenDoctor = availableToken.Min().ToString();

                    _context.Tb_HospitalVisit.Add(obj);
                    _context.SaveChanges();

                    // Insert into Tb_ConsultancyBill
                    var bill = new Tb_ConsultancyBill
                    {
                        UserId = (int)loginUserId,
                        HospitalVisitId = obj.Id,
                        BillDate = DateTime.Now,
                        PatientRegistrationId = data.PatientRegistrationId??0,
                        TotalAmount = tb_ConsultancyBill.TotalAmount ,
                        ReceivedAmount = tb_ConsultancyBill.ReceivedAmount,
                        DueAmount = (tb_ConsultancyBill.TotalAmount - tb_ConsultancyBill.ReceivedAmount) ,
                        ConsultancyBillDataId = tb_ConsultancyBill.ConsultancyBillDataId ?? 0
                    };

                    _context.Tb_ConsultancyBill.Add(bill);
                    _context.SaveChanges();

                    // COMMIT TRANSACTION
                    transaction.Commit();

                    return Json(new { Id = obj.Id, Message = "Data Saved Successfully!!" });
                }
                catch (Exception ex)
                {
                    // ROLLBACK TRANSACTION
                    transaction.Rollback();
                    return Json(new { Message = "Error occurred", Error = ex.Message });
                }
            }
        }

        //public JsonResult SaveRefundConsultancyBill(int hospitalVisitId)
        //{
        //    try
        //    {
        //        var loginUserId = GetCurrentUserId(_userManager);

        //        var patientRegId = _context.Tb_HospitalVisit
        //                                   .Where(x => x.Id == hospitalVisitId)
        //                                   .Select(x => x.PatientRegistrationId)
        //                                   .FirstOrDefault();

        //        if (patientRegId <= 0)
        //        {
        //            return Json(new { success = false, message = "Invalid hospital visit." });
        //        }

        //        var consultancyBills = _context.Tb_ConsultancyBill
        //            .Where(b => b.HospitalVisitId == hospitalVisitId)
        //            .ToList();

        //        if (consultancyBills == null || consultancyBills.Count == 0)
        //        {
        //            return Json(new { success = false, message = "No consultancy bill found." });
        //        }

        //        decimal totalAmount = consultancyBills.Sum(x => x.TotalAmount ?? 0.0);
        //        decimal receivedAmount = consultancyBills.Sum(x => x.ReceivedAmount ?? 0);
        //        decimal refundAmount = receivedAmount; // Refund full received
        //       var 
        //        var refundBill = new Tb_RefundBill
        //        {
        //            PatientRegistrationId = patientRegId??0,
        //            HospitalVisitId = hospitalVisitId,
        //            BillDate = DateTime.Now,
        //            BillNo = hospitalVisitId,//consultancyBills. //GenerateBillNo(), // Implement this if not already
        //            TotalAmount = totalAmount,
        //            RefundAmount = refundAmount,
        //            RefundBy = loginUserId,
        //            SettledBy = loginUserId.ToString(),
        //            PaymentMode = null, // Set if available
        //            CardNo = null,      // Set if available
        //            BillCode = "CN",    // CN for Consultancy
        //            Tb_RefundBill_Items = consultancyBills.Select(x => new Tb_RefundBill_Items
        //            {
        //                DataId = x.ConsultancyId ?? 0,
        //                Amount = x.Amount ?? 0,
        //                ReceivedAmount = x.ReceivedAmount ?? 0,
        //                RefundAmount = x.ReceivedAmount ?? 0,
        //                Quantity = 1,
        //                CreatedDate = DateTime.Now
        //            }).ToList()
        //        };

        //        _context.Tb_RefundBill.Add(refundBill);
        //        _context.SaveChanges();

        //        refundBill.RefundBillNo = "Refund-" + refundBill.RefundBillId;
        //        _context.SaveChanges();

        //        // Mark hospital visit inactive
        //        var visit = _context.Tb_HospitalVisit.FirstOrDefault(x => x.Id == hospitalVisitId);
        //        if (visit != null)
        //        {
        //            visit.IsActive = false;
        //            _context.SaveChanges();
        //        }

        //        return Json(new { success = true, message = "Refund processed successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Error occurred: " + ex.Message });
        //    }
        //}
        public async Task<JsonResult> SaveRefundConsultancyBill(string hospitalVisitId)
        {
            try
            {
                //var searchBy = dtParameters.Search?.Value ?? "";
                var loginUserId = GetCurrentUserId(_userManager);

                //var frmDate = Convert.ToDateTime(fromDates);
               // var toDate = Convert.ToDateTime(todates).AddDays(1);

                var userParam = new Dictionary<string, string>
                {
                     { "@HospitalVisitId", hospitalVisitId.ToString() },
                     { "@UserId",  loginUserId.ToString()},
                       
                };

                var _xrayBill = _uow.GetSpRepository<RefundMsg>();
                List<RefundMsg> result = new List<RefundMsg>();

                await _xrayBill.GetMultiResultSetDataAsync("SP_GetXrayBill", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<RefundMsg>().ToList();
                    }
                });

                return Json(new
                {
                    data = result.OrderByDescending(x => x.RefundBillNo)
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }
        public class RefundMsg
        {
           public string Status { get; set; }
            public string RefundBillId { get; set; }
            public string RefundBillNo { get; set; }    
        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters, string fromdate, string todate)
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
                //if (dtParameters.Order != null)
                //{
                //    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                //    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                //}
                //else
                //{
                orderCriteria = "Id";
                orderAscendingDirection = false;
                //}
                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                List<HospitalVisit> result = new List<HospitalVisit>();
                if (loginUserRoll.Equals("Admin"))
                {
                    result = await (from h in _context.Tb_HospitalVisit
                                    join p in _context.Tb_PatientRegistration on h.PatientRegistrationId equals p.PatientRegistrationId
                                    where h.Date >= fromDate && h.Date <= toDate && h.IsActive == true
                                    select new HospitalVisit()
                                    {
                                        PatientName = p.Name,
                                        TokenNo = int.Parse(h.TokenNo),
                                        Date = h.Date,
                                        Department = h.Department,
                                        Address = p.Address,
                                        CareOf = p.CareOf,
                                        Doctor = h.Doctor,
                                        GenerateTokenDoctor = h.GenerateTokenDoctor,
                                        Id = h.Id,
                                        ContactNo = p.ContactNumber

                                    }).ToListAsync();
                }
                else
                {
                    result = await (from h in _context.Tb_HospitalVisit
                                    join p in _context.Tb_PatientRegistration on h.PatientRegistrationId equals p.PatientRegistrationId
                                    //where h.Date.Date == DateTime.Now.Date && h.IsActive == true
                                    select new HospitalVisit()
                                    {
                                        PatientName = p.Name,
                                        TokenNo = int.Parse(h.TokenNo),
                                        Date = h.Date,
                                        Department = h.Department,
                                        Address = p.Address,
                                        CareOf = p.CareOf,
                                        Doctor = h.Doctor,
                                        GenerateTokenDoctor = h.GenerateTokenDoctor,
                                        Id = h.Id,
                                        ContactNo = p.ContactNumber
                                    }).ToListAsync();
                }

                //var result = await _context.Tb_HospitalVisit
                //    .Where(x => x.Date >= fromDate && x.Date <= toDate && (x.UserId == loginUserId || loginUserRoll.ToLower() == "admin")).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => r.PatientName != null && r.PatientName.ToUpper().Contains(searchBy.ToUpper()) ||
                                r.CareOf != null && r.CareOf.ToUpper().Contains(searchBy.ToUpper()) ||
                                r.Doctor != null && r.Doctor.ToUpper().Contains(searchBy.ToUpper()) ||
                                r.Department != null && r.Department.ToUpper().Contains(searchBy.ToUpper()) ||
                                r.Address != null && r.Address.ToUpper().Contains(searchBy.ToUpper()) ||
                                r.ContactNo != null && r.ContactNo.ToUpper().Contains(searchBy.ToUpper()) ||
                                r.Category != null && r.Category.ToUpper().Contains(searchBy.ToUpper()))
                            .ToList();
                }
                result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();
                var filteredResultsCount = result.Count();
                var totalResultsCount = await _context.Tb_HospitalVisit.CountAsync();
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
                //throw;
            }

        }
        public IActionResult ModalPatientName()
        {
            try
            {
                var data = _context.Tb_PatientRegistration.Where(x => x.AdmissionDate.Date == DateTime.Today);
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                return View(data);
            }
            catch (Exception ex)
            {

                return null;
            }

        }
        public JsonResult GetPatientDetails(string name)
        {
            try
            {
                var data = _context.Tb_PatientRegistration.Where(x => x.AdmissionDate.Date == DateTime.Today);
                if (name != null && name != "")
                {
                    data = data.Where(x => x.Name.ToLower() == name.ToLower());
                }
                return Json(data);
            }
            catch (Exception ex)
            {

                return null;
            }

        }
        public ActionResult GetToken()
        {
            try
            {
                var data = _context.Tb_HospitalVisit.Where(x => x.Date.Date == DateTime.Today && x.IsActive == true);

                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                return View(data);
            }
            catch (Exception ex)
            {

                return null;
            }

        }
        public JsonResult GetTokenByName(string Name)
        {
            try
            {
                var data = _context.Tb_HospitalVisit
                    .Where(x => x.Date.Date == DateTime.Today && x.GenerateTokenDoctor != null && x.Doctor.ToLower().Trim() == Name.ToLower().Trim());


                var result = new
                {
                    active = data.Where(x => x.IsActive == true).Count(),
                    inActive = data.Where(x => x.IsActive == false).Count()
                };

                return Json(result);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        //public JsonResult GetConsultancyBillData(int DepartmentId, long DoctorId, long PatientRegistrationId)
        //{
        //    try
        //    {
        //        var pat = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == PatientRegistrationId).FirstOrDefault();
        //        var data = _context.Tb_ConsultancyBillDataList.FirstOrDefault(x => x.DepartmentId == DepartmentId && x.DoctorId == DoctorId && x.PatiebtType == pat.PatientType);
        //        if (data != null)
        //        {
        //            var objBil = _context.Tb_ConsultancyBill.Where(x => x.PatientRegistrationId == PatientRegistrationId && x.ConsultancyBillDataId == data.ConsultancyDataId);
        //            var objPatientType = _context.Tb_DataListItem.Where(x => x.DataListItemId == data.PatiebtType);
        //            var result = new
        //            {
        //                data.NoofDays,
        //                PatientType = objPatientType.Any() ? objPatientType.FirstOrDefault().DataListItem : "",
        //                data.ConsultancyListName,
        //                DueAmount = objBil.Any() ? objBil.FirstOrDefault().DueAmount : 0,
        //                ReceivedAmount = objBil.Any() ? objBil.FirstOrDefault().ReceivedAmount : 0,

        //            };
        //            return Json(result);

        //        }

        //        return Json("");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("");
        //    }
        //}
        public JsonResult GetConsultancyBillData(int DepartmentId, long DoctorId, long PatientRegistrationId)
        {
            try
            {
                var pat = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == PatientRegistrationId).FirstOrDefault();
                var data = _context.Tb_ConsultancyBillDataList.FirstOrDefault(x => x.DepartmentId == DepartmentId && x.DoctorId == DoctorId && x.PatiebtType == pat.PatientType);
                var token = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == PatientRegistrationId && x.DoctorId == DoctorId && x.DepartmentId == DepartmentId).OrderByDescending(x => x.Date).FirstOrDefault();
                if (data != null)
                {
                    var objBil = _context.Tb_ConsultancyBill.Where(x => x.PatientRegistrationId == PatientRegistrationId && x.ConsultancyBillDataId == data.ConsultancyDataId);
                    var objPatientType = _context.Tb_DataListItem.Where(x => x.DataListItemId == data.PatiebtType);
                    //else
                    //{
                    var result = new
                    {
                        data.NoofDays,
                        PatientType = objPatientType.Any() ? objPatientType.FirstOrDefault().DataListItem : "",
                        data.ConsultancyListName,
                        DueAmount = objBil.Any() ? objBil.FirstOrDefault().DueAmount : 0,
                        ReceivedAmount = objBil.Any() ? objBil.FirstOrDefault().ReceivedAmount : 0,
                        ConsultancyDataId=data.ConsultancyDataId,
                    };
                    //}
                    if (token != null)
                    {
                        var CurrentDate = DateTime.Now.Date;
                        var TakenDate = token.Date;
                        var Gap = (CurrentDate - TakenDate).Days + 1;
                        if (data.NoofDays >= Gap)
                        {
                            result = new
                            {
                                data.NoofDays,
                                PatientType = objPatientType.Any() ? objPatientType.FirstOrDefault().DataListItem : "",
                                ConsultancyListName=0.ToString(),
                                DueAmount = objBil.Any() ? objBil.FirstOrDefault().DueAmount : 0,
                                ReceivedAmount = (double)0,
                                ConsultancyDataId = data.ConsultancyDataId
                            };
                        }
                        if (data.NoofDays <= Gap)
                        {
                            result = new
                            {
                                data.NoofDays,
                                PatientType = objPatientType.Any() ? objPatientType.FirstOrDefault().DataListItem : "",
                                data.ConsultancyListName,
                                DueAmount = objBil.Any() ? objBil.FirstOrDefault().DueAmount : 0,
                                ReceivedAmount = (double)(data.AfterDaysValue ?? 0),
                                ConsultancyDataId = data.ConsultancyDataId
                            };
                        }


                    }
                    return Json(result);
                }
                return Json("");
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


        public JsonResult GetConsultancyBill(int departmentId, long doctorId, long patientType)
        {
            try
            {
                var data = _context.Tb_ConsultancyBillDataList.Where(x => x.DepartmentId == departmentId && x.PatiebtType == patientType).Sum(x => Convert.ToInt64(x.ConsultancyListName));
                var data1 = _context.Tb_ConsultancyBillDataList.FirstOrDefault(x => x.DepartmentId == departmentId && x.PatiebtType == patientType);
                var ConsultancyDataId = (data1 != null) ? data1.ConsultancyDataId : 0;
                return Json(data + "$" + ConsultancyDataId);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        public JsonResult GetConsultancyAmount(int departmentId, long doctorId, long patientType)
        {
            try
            {
                var ConsultancyData = _context.Tb_ConsultancyBillDataList.Where(x => x.DepartmentId == departmentId && x.DoctorId == doctorId && x.PatiebtType == patientType).FirstOrDefault();
                //var data1 = _context.Tb_ConsultancyBillDataList.FirstOrDefault(x => x.DepartmentId == departmentId && x.PatiebtType == patientType);
                if (ConsultancyData != null)
                    return Json(new { Success = true, Message = "Success", Data = ConsultancyData.ConsultancyListName + "$" + ConsultancyData.ConsultancyDataId });
                else
                    return Json(new { Success = true, Message = "Consulatancy amount not updated.", Data = 0 + "$" + 0 });
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message, Data = "" });
            }
        }


        public IActionResult PrintReport(string id)
        {
            try
            {
                var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.Id.ToString() == id).Select(x => new HospitalVisit
                    {
                        GenerateTokenDoctor = x.GenerateTokenDoctor,
                        Department = x.Department,
                        Id = x.Id,
                        Doctor = x.Doctor,
                        PatientName = x.Tb_PatientRegistration.Name,
                        Date = x.Date,
                        CardNo = x.Tb_PatientRegistration.CardNo,
                        FreeConsultation = x.FreeConsultation,
                        ReferedDoctor = x.ReferedDoctor,
                        Surname = x.Tb_PatientRegistration.Surname,
                        Address = x.Tb_PatientRegistration.Address,
                        CareOf = x.Tb_PatientRegistration.CareOf,
                        BloodGroup = x.Tb_PatientRegistration.BloodGroup,
                        Age = x.Tb_PatientRegistration.Age,
                        Sex = x.Tb_PatientRegistration.Sex,
                        AgeYMD = GetAgeinYMD(x.Tb_PatientRegistration.DOB, x.Date),
                        Religion = x.Tb_PatientRegistration.Religion,
                        ContactNo = x.Tb_PatientRegistration.ContactNumber,
                        TitleId = x.Tb_PatientRegistration.Title,
                        PatientType=x.Tb_PatientRegistration.PatientType.ToString(),
                    }).OrderByDescending(x => x.Id).FirstOrDefault();


                if (hospitalVisit.TitleId != null)
                {
                    hospitalVisit.Title = _context.Tb_DataListItem
                        .Where(x => x.DataListItemId == int.Parse(hospitalVisit.TitleId))
                        .Select(x => x.DataListItem).FirstOrDefault();
                    hospitalVisit.PatientType = _context.Tb_DataListItem
                       .Where(x => x.DataListItemId == int.Parse(hospitalVisit.PatientType))
                       .Select(x => x.DataListItem).FirstOrDefault();
                }

                return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", hospitalVisit);
            }
            catch (Exception ex)
            {

                return null;
            }

        }
        public JsonResult GetHospitalVisitDetails(string fromDate, string toDate, string batch, string cardNo)
        {
            try
            {
                var startDate = DateTime.ParseExact(fromDate, "yyyy-MM-dd", null);
                var endDate = DateTime.ParseExact(toDate, "yyyy-MM-dd", null);

                var data = from h in _context.Tb_HospitalVisit
                           join p in _context.Tb_PatientRegistration on h.PatientRegistrationId equals p.PatientRegistrationId
                           where h.Date >= startDate.Date && h.Date <= endDate.Date
                           select new
                           {
                               PatientName = p.Name,
                               h.TokenNo,
                               h.Date,
                               h.Department,
                               p.Address,
                               p.CareOf,
                               h.Doctor,
                               h.GenerateTokenDoctor,
                               h.Id
                           };


                return Json(data);
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<IActionResult> GetPatientHospitalVisits([FromBody]DtParameters dtParameters)
        {
            try
            {
                var cardNo =  dtParameters.Value;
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
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }


                var result = await _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.Tb_PatientRegistration.CardNo == cardNo).Select(x => x).OrderByDescending(x=>x.Id).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => r.Tb_PatientRegistration.Name != null && r.Tb_PatientRegistration.Name.ToUpper().Contains(searchBy.ToUpper()))
                            .ToList();
                }

                result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();

                var filteredResultsCount = result.Count();
                var totalResultsCount = await _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.Tb_PatientRegistration.CardNo == cardNo).CountAsync();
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

        public JsonResult GetDoctorlist()
        {
            var result = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

            var deptResult = _context.Tb_DataListItem.Where(x => x.DataListId == 11).OrderBy(x => x.DataListItem).ToList();

            return Json(new
            {
                doctorList = result,
                deptList = deptResult
            });
        }

        public JsonResult SaveEditDoctor(long id, string editDoctor, long editDoctorId, string editDept, long editDeptId)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var oldVisit = _context.Tb_HospitalVisit
                    .Where(x => x.Id == id)
                    .Select(x => x).FirstOrDefault();

                var oldBill = _context.Tb_ConsultancyBill
                    .Where(x => x.HospitalVisitId == id)
                    .Select(x => x).FirstOrDefault();

                oldVisit.IsActive = false;



                DateTime startDateTime = DateTime.Today; //Today at 00:00:00
                DateTime endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59
                var newVisit = new Tb_HospitalVisit();

                var tokenNo = _context.Tb_HospitalVisit.Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Count();

                newVisit.Doctor = editDoctor;
                newVisit.DoctorId = editDoctorId;
                newVisit.Date = DateTime.Now;
                newVisit.IsActive = true;
                newVisit.TokenNo = (Convert.ToInt32(tokenNo) + 1).ToString();
                newVisit.Department = editDept;
                newVisit.FreeConsultation = oldVisit.FreeConsultation;
                newVisit.ReferedDoctor = oldVisit.ReferedDoctor;
                newVisit.UserId = (int)loginUserId;
                newVisit.DepartmentId = editDeptId;
                newVisit.ReferedDoctorId = oldVisit.ReferedDoctorId;
                newVisit.PatientRegistrationId = oldVisit.PatientRegistrationId;

                var generateToken = new List<int>();
                generateToken = _context.Tb_HospitalVisit.Where(x => x.Date.Date == Convert.ToDateTime(newVisit.Date.Date) && x.Doctor.ToLower() == newVisit.Doctor.ToLower() && x.GenerateTokenDoctor != null).Select(x => int.Parse(x.GenerateTokenDoctor)).ToList();

                var availableToken = Enumerable.Range(1, 5000).Except(generateToken);

                newVisit.GenerateTokenDoctor = availableToken.Min().ToString();

                _context.Tb_HospitalVisit.Add(newVisit);
                oldBill.HospitalVisitId = newVisit.Id;
                oldBill.BillDate = DateTime.Now.Date;
                oldBill.EditedUserId = loginUserId;
                _context.SaveChanges();

                return Json("Data Saved Successfully");
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult DoctorStatistics()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";

                //Load Department
                int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
                ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

                //Get Employee
                ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }

        public async Task<IActionResult> LoadDoctorStatistics([FromBody]DtParameters dtParameters, string fromdate, string todate, string doctor, string department)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                doctor = doctor == null ? "" : doctor;
                department = department == null ? "" : department;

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
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }
                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);


                var result = await (from h in _context.Tb_HospitalVisit
                                    join b in _context.Tb_ConsultancyBill.Include(x => x.Tb_PatientRegistration) on h.Id equals b.HospitalVisitId
                                    where h.Date >= fromDate && h.Date <= toDate && h.IsActive == true
                                    && ((doctor == "" && department == "")
                                    || (doctor == "" && department.ToLower() == h.Department.ToLower())
                                    || (department == "" && doctor.ToLower() == h.Doctor.ToLower())
                                    || (department.ToLower() == h.Department.ToLower() && doctor.ToLower() == h.Doctor.ToLower()))
                                    select new HospitalVisit()
                                    {
                                        PatientName = b.Tb_PatientRegistration.Name,
                                        TokenNo = int.Parse(h.TokenNo),
                                        Date = h.Date,
                                        Department = h.Department,
                                        Address = b.Tb_PatientRegistration.Address,
                                        CareOf = b.Tb_PatientRegistration.CareOf,
                                        Doctor = h.Doctor,
                                        GenerateTokenDoctor = h.GenerateTokenDoctor,
                                        Id = h.Id,
                                        ContactNo = b.Tb_PatientRegistration.ContactNumber,
                                        TotalAmount = b.TotalAmount
                                    }).GroupBy(n => n.Doctor)
                                    .Select(n => new
                                    {
                                        Doctor = n.Key,
                                        Count = n.Count(),
                                        TotalAmount = n.Sum(x => x.TotalAmount)
                                    }).ToListAsync();


                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => r.Doctor != null && r.Doctor.ToUpper().Contains(searchBy.ToUpper()))
                            .ToList();
                }

                //if (result !=null && result.Count() > 0 )
                //{
                //    result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();
                //}

                var filteredResultsCount = result.Count();

                var totalResultsCount = await _context.Tb_HospitalVisit
                    .Where(h => h.Date >= fromDate && h.Date <= toDate && h.IsActive == true
                                    && ((doctor == "" && department == "")
                                    || (doctor == "" && department.ToLower() == h.Department.ToLower())
                                    || (department == "" && doctor.ToLower() == h.Doctor.ToLower())
                                    || (department.ToLower() == h.Department.ToLower() && doctor.ToLower() == h.Doctor.ToLower())))
                    .GroupBy(n => n.Doctor)
                    .CountAsync();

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
                //throw;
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
        public string Surname { get; set; }
        public string CareOf { get; set; }
        public string BloodGroup { get; set; }
        public string Sex { get; set; }
        public string Title { get; set; }
        public string TitleId { get; set; }
        public string Address { get; set; }
        public bool FreeConsultation { get; set; }
        public string ReferedDoctor { get; set; }
        public DateTime FirstAdmissionDate { get; set; }
        public string AgeYMD { get; set; }
        public string Religion { get; set; }
        public string ContactNo { get; set; }
        public double TotalAmount { get; set; }
        public string PatientType { get; set; }
    }
}