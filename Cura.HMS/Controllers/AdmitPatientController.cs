using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using Cura.HMS.Viewmodels;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using Microsoft.EntityFrameworkCore.Storage;


namespace Cura.HMS.Controllers
{
    public class AdmitPatientController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _configuration;

        public AdmitPatientController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _uow = uow;
            _configuration = configuration;
        }
        private void SetLoginUserDashboard()
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoles = (from u in _context.Users
                                  join ur in _context.UserRoles on u.Id equals ur.UserId
                                  join r in _context.Roles on ur.RoleId equals r.Id
                                  where u.Id == loginUserId
                                  select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

            string DashboardPage = "";
            if (loginUserRoles.role.Equals("SuperAdmin") || loginUserRoles.role.Equals("Admin"))
            {
                DashboardPage = "~/Dashboard/index";
            }
            else if (loginUserRoles.role.Equals("Account") || loginUserRoles.role.Equals("officestaff"))
            {
                DashboardPage = "~/Accounts/index";
            }
            else
            {
                DashboardPage = "~/DashboardReception/index";
            }
            ViewBag.DashboardPage = DashboardPage;
        }
        public IActionResult Index()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.RoomType = _context.Tb_BuildingRoonDetails.ToList();
            ViewBag.IsActive = _context.Tb_HospitalBed.Where(x => x.Active == true).Count();
            ViewBag.DeActive = _context.Tb_HospitalBed.Where(x => x.Active == false).Count();

            // Load Department
            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

            //get Employee
            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

            ViewBag.IsTopMenu = "false";
            return View();
        }
        public IActionResult Edit(int id)
        {
            HttpContext.Session.SetString("IsTopMenu", "false");

            var data = _context.Tb_AdmitPatient.Include(x => x.Tb_PatientRegistration).Where(x => x.Id == id).Select(x => x).FirstOrDefault();
            
            ViewBag.RoomType = _context.Tb_BuildingRoonDetails.ToList();
            ViewBag.IsActive = _context.Tb_HospitalBed.Where(x => x.Active == true).Count();
            ViewBag.DeActive = _context.Tb_HospitalBed.Where(x => x.Active == false).Count();

            // Load Department
            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

            //get Employee
            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
            
            ViewBag.IsTopMenu = "false";
            return View(data);
        }
        public JsonResult editInPatient(string inPatient)
        {
            try
            {
                var inPatientDetail = JsonConvert.DeserializeObject<AdmintPatient>(inPatient);

                var admitPatient = _context.Tb_AdmitPatient.Where(x => x.Id == inPatientDetail.Id).Select(x => x).FirstOrDefault();

                var patientReg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == inPatientDetail.PatientRegistrationId).Select(x => x).FirstOrDefault();

                if (admitPatient != null)
                {
                    //admitPatient.Date = inPatientDetail.AdmitDate;
                    admitPatient.BedNo = inPatientDetail.BedNo;
                    admitPatient.RoomNo = inPatientDetail.RoomNo;
                    admitPatient.SelectBed = inPatientDetail.SelectBed;
                    admitPatient.RoomType = inPatientDetail.RoomType;
                    admitPatient.Language = inPatientDetail.Language;
                    admitPatient.DepartmentId = inPatientDetail.DepartmentId;
                    admitPatient.DoctorId = inPatientDetail.DoctorId;
                    _context.Entry(admitPatient).State = EntityState.Modified;
                }

                if (patientReg != null)
                {
                    patientReg.Name = inPatientDetail.PatientName;
                    patientReg.ContactNumber = inPatientDetail.ContactNum;
                    patientReg.Sex = inPatientDetail.Gender;
                    patientReg.CareOf = inPatientDetail.CareOf;
                    patientReg.Age = inPatientDetail.Age;
                    patientReg.AadhaarNumber = inPatientDetail.Aadhaar;
                    patientReg.Address = inPatientDetail.Address;
                    _context.Entry(patientReg).State = EntityState.Modified;
                }

                _context.SaveChanges();

            }
            catch (Exception ex)
            {

                throw;
            }
            return Json("Data Updated Successfully");
        }
        [HttpPost]
        public JsonResult SaveUpdateSurgery(string inPatient)
        {
            try
            {
                var inPatientDetail = JsonConvert.DeserializeObject<Tb_SurgeryUpdate>(inPatient);

                var surgery = _context.Tb_SurgeryUpdate.Where(x => x.SurgeryId == inPatientDetail.SurgeryId).Select(x => x).FirstOrDefault();

                var patientReg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == inPatientDetail.PatientRegistrationId).Select(x => x).FirstOrDefault();
                var loginUserId = GetCurrentUserId(_userManager);
                if (surgery != null)
                {
                    //admitPatient.Date = inPatientDetail.AdmitDate;
                    surgery.SurgeryDate = inPatientDetail.SurgeryDate;
                    surgery.SurgeryTime = inPatientDetail.SurgeryTime;
                    surgery.Delivery = inPatientDetail.Delivery;
                    surgery.PostOperationDiagnosis = inPatientDetail.PostOperationDiagnosis;
                    surgery.Para = inPatientDetail.Para;
                    surgery.DepartmentId = inPatientDetail.DepartmentId;
                    surgery.DoctorId = inPatientDetail.DoctorId;

                    surgery.PeriodOfGestation = inPatientDetail.PeriodOfGestation;
                    surgery.Presentation = inPatientDetail.Presentation;
                    surgery.PresentationTime = inPatientDetail.PresentationTime;
                    surgery.Sex = inPatientDetail.Sex;
                    surgery.Weight = inPatientDetail.Weight;
                    surgery.ConductedBy = inPatientDetail.ConductedBy;
                    surgery.Remarks = inPatientDetail.Remarks;
                    surgery.PatientRegistrationId = inPatientDetail.PatientRegistrationId;
                    surgery.Surgery = inPatientDetail.Surgery;
                    surgery.PostofSurgery = inPatientDetail.PostofSurgery;
                    surgery.NameofAnesthetist = inPatientDetail.NameofAnesthetist;
                    surgery.FirstAssistant = inPatientDetail.FirstAssistant;
                    surgery.SecondAssistant = inPatientDetail.SecondAssistant;
                    surgery.OperationNotes = inPatientDetail.OperationNotes;
                    surgery.PostofRecovery = inPatientDetail.PostofRecovery;
                    surgery.EditedBy = loginUserId.ToString();
                    surgery.EditedDate= DateTime.Now;

                    _context.Entry(surgery).State = EntityState.Modified;
                }

                else { 
                Tb_SurgeryUpdate newSurgery = new Tb_SurgeryUpdate
                {
                    IpNo = inPatientDetail.IpNo,
                    DepartmentId = inPatientDetail.DepartmentId,
                    DoctorId = inPatientDetail.DoctorId,
                    SurgeryDate = inPatientDetail.SurgeryDate,
                    SurgeryTime = inPatientDetail.SurgeryTime,
                    Delivery = inPatientDetail.Delivery,
                    PostOperationDiagnosis = inPatientDetail.PostOperationDiagnosis,
                    Para = inPatientDetail.Para,
                    PeriodOfGestation = inPatientDetail.PeriodOfGestation,
                    Presentation = inPatientDetail.Presentation,
                    PresentationTime = inPatientDetail.PresentationTime,
                    Sex = inPatientDetail.Sex,
                    ConductedBy = inPatientDetail.ConductedBy,
                    Remarks = inPatientDetail.Remarks,
                    Surgery = inPatientDetail.Surgery,
                    PostofSurgery = inPatientDetail.PostofSurgery,
                    NameofAnesthetist = inPatientDetail.NameofAnesthetist,
                    FirstAssistant = inPatientDetail.FirstAssistant,
                    SecondAssistant = inPatientDetail.SecondAssistant,
                    OperationNotes = inPatientDetail.OperationNotes,
                    PostofRecovery = inPatientDetail.PostofRecovery,
                    CreatedBy = loginUserId.ToString(),
                    CreatedDate = DateTime.Now,
                    Weight = inPatientDetail.Weight,
                    //EditedDate = DateTime.Now,
                    PatientRegistrationId= inPatientDetail.PatientRegistrationId
                };

                _context.Tb_SurgeryUpdate.Add(newSurgery);
            }
                //if (patientReg != null)
                //{
                //    patientReg.Name = inPatientDetail.PatientName;
                //    patientReg.ContactNumber = inPatientDetail.ContactNum;
                //    patientReg.Sex = inPatientDetail.Gender;
                //    patientReg.CareOf = inPatientDetail.CareOf;
                //    patientReg.Age = inPatientDetail.Age;
                //    patientReg.AadhaarNumber = inPatientDetail.Aadhaar;
                //    patientReg.Address = inPatientDetail.Address;
                //    _context.Entry(patientReg).State = EntityState.Modified;
                //}

                _context.SaveChanges();

            }
            catch (Exception ex)
            {

                throw;
            }
            return Json("Data Updated Successfully");
        }
        public JsonResult DeleteInPatient(int id, string reason)
        {

            try
            {
                var admitPatient = _context.Tb_AdmitPatient.Where(x => x.Id == id).Select(x => x).FirstOrDefault();

                if (admitPatient != null)
                {
                    admitPatient.isActive = false;
                    admitPatient.DeleteReason = reason;
                    _context.Entry(admitPatient).State = EntityState.Modified;
                }
                var bed = _context.Tb_HospitalBed.Where(x => x.BedNo == admitPatient.BedNo && x.RoomNo == admitPatient.RoomNo).FirstOrDefault();
                if (bed != null)
                {
                    bed.Active = true;
                    _context.Entry(bed).Property("Active").IsModified = true;

                }
                _context.SaveChanges();

            }
            catch (Exception ex)
            {

                throw;
            }
            return Json("Data Updated Successfully");
        }
        [HttpPost]
        public JsonResult PatientCardNo(string Prefix)
        {
            //var cardnos = (from r in _context.Tb_PatientRegistration.Where(x => x.CardNo.StartsWith(Prefix))
            //               select r.CardNo).ToList();

            var cardnos = (from r in _context.Tb_PatientRegistration
                           join hv in _context.Tb_HospitalVisit on r.PatientRegistrationId equals hv.PatientRegistrationId
                           where r.CardNo.StartsWith(Prefix) && hv.IsActive &&
                                !_context.Tb_AdmitPatient.Select(e => e.PatientRegistrationId).Contains(r.PatientRegistrationId)
                           select r.CardNo).ToList();

            return Json(cardnos);
        }
        [HttpPost]
        public JsonResult PatientCardNoIP(string Prefix)
        {
            //var cardnos = (from r in _context.Tb_PatientRegistration.Where(x => x.CardNo.StartsWith(Prefix))
            //               select r.CardNo).ToList();

            var cardnos = (from r in _context.Tb_PatientRegistration
                           join hv in _context.Tb_HospitalVisit on r.PatientRegistrationId equals hv.PatientRegistrationId
                           where r.CardNo.StartsWith(Prefix)
                           select r.CardNo).ToList();

            return Json(cardnos);
        }
        public IActionResult CreateInPatient()
        {
            ViewBag.role = User.FindFirst(ClaimTypes.Role).Value; ;
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            InPatientBillingViewModel viewModel = new InPatientBillingViewModel();
            viewModel.Advances = new List<AdvanceAmountDTO>();
            viewModel.DataList = _context.Tb_InPatientDataListItem.Select(x => new InPatient_DataListDTO()
            {
                InPatientDataListItemID = x.InPatientDataListItemID,
                InPatientDataListID = x.InPatientDataListID,
                DataListItemValue = x.DataListItemValue,
                DataListName = x.DataList.DataListName,
                IsDayBased = x.IsDayBased
            }).ToList();

            viewModel.PatientBed = new List<PatientBedMovementTrackingDTO>();
            var _userDepartmentsRepo = _uow.GetSpRepository<Departments>();
            viewModel.Department = _userDepartmentsRepo.ExecuteProcedure("SP_GetDepartmentByUser", new Dictionary<string, string> { }).ToList();

            return View(viewModel);
        }
        
        public IActionResult Create()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");

            //Load Department
            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

            //Get Employee
            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
            ViewBag.Institution = _context.Tb_Institution.ToList();
            ViewBag.Insurance = _context.Tb_Insurance.ToList();
            ViewBag.DataListTitle = _context.Tb_DataListItem.Where(x => x.DataListId == 15).OrderBy(x => x.DataListItem).ToList();

            ViewBag.IsTopMenu = "false";
            return View();
        }
        private string GetNewIPDNumber(string hospitalCode, IDbContextTransaction transaction)
        {
            string newCardNo = "";

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.CommandText = "GenerateNewIPDNumber";

                // Attach the active transaction
                command.Transaction = transaction.GetDbTransaction();

                var hospitalParam = command.CreateParameter();
                hospitalParam.ParameterName = "@HospitalCode";
                hospitalParam.Value = hospitalCode;
                command.Parameters.Add(hospitalParam);

                var newCardParam = command.CreateParameter();
                newCardParam.ParameterName = "@NewIPDNo";
                newCardParam.Direction = System.Data.ParameterDirection.Output;
                newCardParam.Size = 100;
                command.Parameters.Add(newCardParam);

                _context.Database.OpenConnection(); // Ensure connection is open
                command.ExecuteNonQuery();

                newCardNo = newCardParam.Value.ToString();
            }

            return newCardNo;
        }
        //public IActionResult AddAdmitPatient(string Name, string CardNo, string Age, int DepartmentId,
        //      long DoctorId, string Date, string IDBINumber, string BedNo, string SelectBed,
        //      string RoomType, int PatientRegistrationId, string language, string RoomNo, string Gender,
        //      string ContactNum, string Title, string CareOf, string Aadhaar, string Address, string institution, string insurance, string policyNumber)
        //{

        //    //var lastSavedCardNo = _context.Tb_AdmitPatient.OrderByDescending(x => x.Id).Select(x => x.IDBINumber).FirstOrDefault();

        //    //long cardId = 0;
        //    //if (lastSavedCardNo != null && lastSavedCardNo != "")
        //    //{

        //    //    string[] cardNos = lastSavedCardNo.Trim().Split('/');
        //    //    long number;

        //    //    bool isParsable = Int64.TryParse(cardNos[1], out number);

        //    //    if (isParsable)
        //    //        cardId = number;
        //    //    else
        //    //        throw new Exception();
        //    //}

        //    //cardId = cardId + 1;
        //    // IDBINumber = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"), "IP", (DateTime.Now.Year % 100).ToString("D2"), DateTime.Now.Month.ToString("D2"), "/", Convert.ToString(cardId));
        //    var hospitalCode = _configuration.GetValue<string>("Prefix-CardNo");
        //    //string newCardNo = GetNewCardNumber(hospitalCode, dbContextTransaction);
        //    IDBINumber = GetNewIPDNumber(hospitalCode, dbContextTransaction);
        //     var model = new Tb_AdmitPatient();
        //    model.DepartmentId = DepartmentId;
        //    model.Date = DateTime.Now;
        //    model.IDBINumber = IDBINumber;
        //    model.BedNo = BedNo;
        //    model.RoomType = RoomType;
        //    model.SelectBed = SelectBed;
        //    model.PatientRegistrationId = PatientRegistrationId;
        //    model.DoctorId = DoctorId;
        //    model.Language = string.IsNullOrEmpty(language) ? null : language.ToUpper();
        //    model.RoomNo = RoomNo;
        //    model.isActive = true;
        //    _context.Tb_AdmitPatient.Add(model);
        //    _context.SaveChanges();

        //    Tb_DataListItem item = null;
        //    if (!string.IsNullOrWhiteSpace(Title))
        //        item = _context.Tb_DataListItem.Where(x => x.DataListId == 15 && x.DataListItem.Equals(Title, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

        //    var bed = _context.Tb_HospitalBed.Where(x => x.BedCode == SelectBed && x.RoomNo == RoomNo).FirstOrDefault();
        //    if (bed != null)
        //    {
        //        var model2 = new Tb_PatientBedMovementTracking();
        //        model2.BedID = bed.Id;
        //        model2.AdmittedOn = DateTime.Now;
        //        model2.DischargedOn = null;
        //        model2.Cost = null;
        //        model2.PatientRegistrationId = PatientRegistrationId;
        //        _context.Tb_PatientBedMovementTracking.Add(model2);
        //        _context.SaveChanges();
        //        bed.Active = false;
        //        _context.Entry(bed).Property("Active").IsModified = true;

        //    }

        //    var patientReg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == PatientRegistrationId).Select(x => x).FirstOrDefault();

        //    if (patientReg != null)
        //    {
        //        patientReg.ContactNumber = ContactNum;
        //        patientReg.Sex = Gender;
        //        patientReg.CareOf = CareOf;
        //        patientReg.Title = item != null ? item.DataListItemId.ToString() : null;
        //        patientReg.Age = Age;
        //        patientReg.AadhaarNumber = Aadhaar;
        //        patientReg.Address = Address;
        //        patientReg.Institution = institution;
        //        patientReg.CompanyName = insurance;
        //        patientReg.PolicyNumber = policyNumber;
        //        _context.Entry(patientReg).State = EntityState.Modified;
        //    }

        //    _context.SaveChanges();

        //    return Json("Data Saved Successfully, PatientNo - " + IDBINumber);
        //}
        public IActionResult AddAdmitPatient(string Name, string CardNo, string Age, int DepartmentId,
      long DoctorId, string Date, string IDBINumber, string BedNo, string SelectBed,
      string RoomType, int PatientRegistrationId, string language, string RoomNo, string Gender,
      string ContactNum, string Title, string CareOf, string Aadhaar, string Address,
      string institution, string insurance, string policyNumber)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var hospitalCode = _configuration.GetValue<string>("Prefix-CardNo");

                    // Generate IPD Number using the current transaction
                    IDBINumber = GetNewIPDNumber(hospitalCode, transaction);

                    var model = new Tb_AdmitPatient
                    {
                        DepartmentId = DepartmentId,
                        Date = DateTime.Now,
                        IDBINumber = IDBINumber,
                        BedNo = BedNo,
                        RoomType = RoomType,
                        SelectBed = SelectBed,
                        PatientRegistrationId = PatientRegistrationId,
                        DoctorId = DoctorId,
                        Language = string.IsNullOrEmpty(language) ? null : language.ToUpper(),
                        RoomNo = RoomNo,
                        isActive = true
                    };

                    _context.Tb_AdmitPatient.Add(model);

                    // Get title if provided
                    Tb_DataListItem item = null;
                    if (!string.IsNullOrWhiteSpace(Title))
                    {
                        item = _context.Tb_DataListItem
                            .FirstOrDefault(x => x.DataListId == 15 && x.DataListItem.Equals(Title, StringComparison.OrdinalIgnoreCase));
                    }

                    // Update bed movement
                    var bed = _context.Tb_HospitalBed
                        .FirstOrDefault(x => x.BedCode == SelectBed && x.RoomNo == RoomNo);
                    if (bed != null)
                    {
                        var movement = new Tb_PatientBedMovementTracking
                        {
                            BedID = bed.Id,
                            AdmittedOn = DateTime.Now,
                            DischargedOn = null,
                            Cost = null,
                            PatientRegistrationId = PatientRegistrationId
                        };
                        _context.Tb_PatientBedMovementTracking.Add(movement);

                        bed.Active = false;
                        _context.Entry(bed).Property("Active").IsModified = true;
                    }

                    // Update patient registration
                    var patientReg = _context.Tb_PatientRegistration
                        .FirstOrDefault(x => x.PatientRegistrationId == PatientRegistrationId);

                    if (patientReg != null)
                    {
                        patientReg.ContactNumber = ContactNum;
                        patientReg.Sex = Gender;
                        patientReg.CareOf = CareOf;
                        patientReg.Title = item?.DataListItemId.ToString();
                        patientReg.Age = Age;
                        patientReg.AadhaarNumber = Aadhaar;
                        patientReg.Address = Address;
                        patientReg.Institution = institution;
                        patientReg.CompanyName = insurance;
                        patientReg.PolicyNumber = policyNumber;

                        _context.Entry(patientReg).State = EntityState.Modified;
                    }

                    _context.SaveChanges();
                    transaction.Commit();

                    return Json("Data Saved Successfully, PatientNo - " + IDBINumber);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return Json("Error occurred: " + ex.Message);
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters, string fromdate, string todate, long doctorId, int departmentId)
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
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }

                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);

                var admitPatient = await _context.Tb_AdmitPatient
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_DataListItem)
                    .Include(x => x.Tb_Staff)
                    .Where(x => x.Date >= fromDate && x.Date <= toDate
                     && (doctorId == 0 || x.DoctorId == doctorId)
                     && (departmentId == 0 || x.DepartmentId == departmentId)
                     ).ToListAsync();

                var result = (from m in admitPatient
                              where m.isActive == true
                              select new
                              {
                                  Id = m.Id,
                                  Name = m.Tb_PatientRegistration.Name,
                                  SurName = m.Tb_PatientRegistration.Surname,
                                  CardNo = m.Tb_PatientRegistration.CardNo,
                                  CareOf = m.Tb_PatientRegistration.CareOf,
                                  Gender = m.Tb_PatientRegistration.Sex,
                                  Age = GetAgeinYMD(m.Tb_PatientRegistration.DOB, m.Tb_PatientRegistration.AdmissionDate),
                                  Department = m.Tb_DataListItem != null ? m.Tb_DataListItem.DataListItem : "",
                                  Doctor = m.Tb_Staff != null ? m.Tb_Staff.StaffName : "",
                                  Date = m.Date.ToString(),
                                  Address = m.Tb_PatientRegistration.Address,
                                  ContactNumber = m.Tb_PatientRegistration.ContactNumber,
                                  IDBINumber = m.IDBINumber,
                                  //BedNo = m.BedNo,
                                  //SelectBed = m.SelectBed,
                                  //RoomType = m.RoomType
                              });

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.Name != null && r.Name.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Id != 0 && r.Id.ToString().Contains(searchBy.ToUpper()))
                    || (r.SurName != null && r.SurName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.ContactNumber != null && r.ContactNumber.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.CareOf != null && r.CareOf.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.CardNo != null && r.CardNo.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Address != null && r.Address.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Department != null && r.Department.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Doctor != null && r.Doctor.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Date != null && r.Date.ToString().Contains(searchBy.ToUpper()))
                    ).ToList();
                }
                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  Id = m.Id,
                                  Name = m.Name,
                                  CardNo = m.CardNo,
                                  Gender = m.Gender,
                                  Age = m.Age,
                                  Department = m.Department,
                                  Doctor = m.Doctor,
                                  Date = m.Date,
                                  SurName = m.SurName,
                                  Address = m.Address,
                                  ContactNumber = m.ContactNumber,
                                  CareOf = m.CareOf,
                                  IDBINumber = m.IDBINumber,
                                  //BedNo = m.BedNo,
                                  //SelectBed = m.SelectBed,
                                  //RoomType = m.RoomType
                              });

                var totalResultsCount = admitPatient.Count();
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
            }
        }
        public IActionResult SurgeryUpdates( int PatientRegId,string CardNo, long IPNO=0)
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            var data = _context.Tb_AdmitPatient.Include(x => x.Tb_PatientRegistration).Where(x => x.PatientRegistrationId == PatientRegId).Select(x => x).FirstOrDefault();
            var surgeryData = _context.Tb_SurgeryUpdate
    .Include(x => x.Tb_PatientRegistration)
    .FirstOrDefault(x => x.PatientRegistrationId == PatientRegId);

            if (surgeryData == null && data != null)
            {
                var patientData = _context.Tb_PatientRegistration
                    .FirstOrDefault(x => x.PatientRegistrationId == PatientRegId); // Adjust condition based on actual relation

                surgeryData = new Tb_SurgeryUpdate
                {
                    SurgeryId = 0, // Default value
                    IpNo = IPNO,
                    SurgeryDate = DateTime.Now, // Default today's date
                    SurgeryTime = DateTime.Now.TimeOfDay, // Default current time
                    Delivery = 0,
                    PostOperationDiagnosis = string.Empty,
                    Para = string.Empty,
                    PeriodOfGestation = string.Empty,
                    NameofAnesthetist = string.Empty,
                    FirstAssistant = string.Empty,
                    SecondAssistant = string.Empty,
                    Presentation = string.Empty,
                    PresentationTime = null,
                    Sex = string.Empty,
                    ConductedBy = string.Empty,
                    Remarks = string.Empty,
                    OperationNotes = string.Empty,
                    Surgery = string.Empty,
                    PostofRecovery = string.Empty,
                    PostofSurgery = 0,
                    CreatedBy = string.Empty,
                    CreatedDate = DateTime.Now, // Default today's date
                    EditedBy = string.Empty,
                    EditedDate = DateTime.Now,  // Default today's date
                    DepartmentId = data.DepartmentId,
                    DoctorId = data.DoctorId,
                };
                surgeryData.Tb_PatientRegistration = patientData;
            }
            else {
                surgeryData = new Tb_SurgeryUpdate();
                surgeryData.Tb_PatientRegistration=new Tb_PatientRegistration();
            }

            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();
            //get Employee
            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
           
            int SurgeryId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "surgery".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Surgery = _context.Tb_DataListItem.Where(x => x.DataListId == SurgeryId).OrderBy(x => x.DataListItem).ToList();
            int deliveryId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "delivery".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Delivery = _context.Tb_DataListItem.Where(x => x.DataListId == deliveryId).OrderBy(x => x.DataListItem).ToList();
            int postofsurgery = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "postofsurgery".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Postofsurgery = _context.Tb_DataListItem.Where(x => x.DataListId == postofsurgery).OrderBy(x => x.DataListItem).ToList();
            ViewBag.IsTopMenu = "false";
            return View(surgeryData);
        }
        public IActionResult DischargeSummary()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> GetReport([FromBody]DtParameters dtParameters, string RoomType, string TotalEmpty, string TotalOccupied)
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
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }
                var admitPatient = await _context.Tb_AdmitPatient
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_Staff)
                    .Include(x => x.Tb_DataListItem)
                    .ToListAsync();
                if (RoomType.ToLower() != "All".ToLower())
                {
                    admitPatient = admitPatient.Where(x => x.RoomType == RoomType).ToList();
                }


                var result = (from m in admitPatient

                              select new
                              {
                                  Id = m.Id,
                                  Name = m.Tb_PatientRegistration.Name,
                                  CardNo = m.Tb_PatientRegistration.CardNo,
                                  Gender = m.Tb_PatientRegistration.Sex,
                                  Age = GetAgeinYMD(m.Tb_PatientRegistration.DOB, m.Tb_PatientRegistration.AdmissionDate),
                                  Department = m.Tb_DataListItem != null ? m.Tb_DataListItem.DataListItem : "",
                                  Doctor = m.Tb_Staff != null ? m.Tb_Staff.StaffName : "",
                                  Date = m.Date,
                                  IDBINumber = m.IDBINumber,
                                  BedNo = m.BedNo,
                                  SelectBed = m.SelectBed,
                                  RoomType = m.RoomType
                              });


                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  Id = m.Id,
                                  Name = m.Name,
                                  CardNo = m.CardNo,
                                  Gender = m.Gender,
                                  Age = m.Age,
                                  Department = m.Department,
                                  Doctor = m.Doctor,
                                  Date = m.Date,
                                  IDBINumber = m.IDBINumber,
                                  BedNo = m.BedNo,
                                  SelectBed = m.SelectBed,
                                  RoomType = m.RoomType
                              });
                var totalResultsCount = admitPatient.Count();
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
        public IActionResult PrintReport(int Id = 0)
        {
            var patData = new Tb_PatientRegistration();
            var admitPatientDetails = new Tb_AdmitPatient();
            if (Id > 0)
            {
                admitPatientDetails = _context.Tb_AdmitPatient
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_DataListItem)
                    .Include(x => x.Tb_Staff)
                    .Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
            }
            else
            {
                admitPatientDetails = _context.Tb_AdmitPatient
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_DataListItem)
                    .Include(x => x.Tb_Staff)
                    .OrderByDescending(x => x.Id).Select(x => x).FirstOrDefault();
            }
            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.Tb_PatientRegistration.CardNo == admitPatientDetails.Tb_PatientRegistration.CardNo && x.IsActive).Select(x => new HospitalVisit
                {
                    GenerateTokenDoctor = x.GenerateTokenDoctor,
                    //Department = x.Department,
                    Id = x.Id,
                    //Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    Date = x.Date,
                    //IPDRegDate = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo,
                    FreeConsultation = x.FreeConsultation,
                    //ReferedDoctor = x.ReferedDoctor,
                    OPDNo = x.Id
                }).OrderByDescending(x => x.Id).FirstOrDefault();
            patData = _context.Tb_PatientRegistration.Where(x => x.CardNo == admitPatientDetails.Tb_PatientRegistration.CardNo).Select(x => x).FirstOrDefault();
            if (patData != null)
            {
                hospitalVisit.Surname = patData.Surname;
                hospitalVisit.Address = patData.Address;
                hospitalVisit.CareOf = patData.CareOf;
                hospitalVisit.BloodGroup = patData.BloodGroup;
                hospitalVisit.Age = patData.Age;
                hospitalVisit.Sex = patData.Sex;
                hospitalVisit.AgeYMD = GetAgeinYMD(patData.DOB, patData.AdmissionDate);
                hospitalVisit.Religion = patData.Religion;
                hospitalVisit.ContactNo = patData.ContactNumber;
                hospitalVisit.Aadhaar = patData.AadhaarNumber;
                hospitalVisit.Title = patData.Title;

                int title = 0;
                if (!string.IsNullOrWhiteSpace(patData.Title) && Int32.TryParse(patData.Title, out title))
                {
                    hospitalVisit.Title = _context.Tb_DataListItem.Where(x => x.DataListItemId == title).Select(x => x.DataListItem).FirstOrDefault();
                }
            }
            if (admitPatientDetails != null)
            {
                hospitalVisit.BedNo = admitPatientDetails.BedNo;
                hospitalVisit.RoomNo = admitPatientDetails.RoomNo;
                hospitalVisit.RoomType = admitPatientDetails.RoomType;
                hospitalVisit.Department = admitPatientDetails.Tb_DataListItem != null ? admitPatientDetails.Tb_DataListItem.DataListItem : "";
                hospitalVisit.Doctor = admitPatientDetails.Tb_Staff != null ? admitPatientDetails.Tb_Staff.StaffName : "";
                hospitalVisit.IPDNo = admitPatientDetails.Id;
                hospitalVisit.Language = string.IsNullOrEmpty(admitPatientDetails.Language) ? "" : admitPatientDetails.Language;
                hospitalVisit.IPDRegDate = admitPatientDetails.Date;
            }

            return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", hospitalVisit);
        }
        public IActionResult PrintLabel(int Id = 0)
        {
            var patData = new Tb_PatientRegistration();
            var admitPatientDetails = new Tb_AdmitPatient();

            if (Id > 0)
            {
                admitPatientDetails = _context.Tb_AdmitPatient
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_DataListItem)
                    .Include(x => x.Tb_Staff)
                    .Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
            }
            else
            {
                admitPatientDetails = _context.Tb_AdmitPatient
                    .Include(x => x.Tb_PatientRegistration)
                    .Include(x => x.Tb_DataListItem)
                    .Include(x => x.Tb_Staff)
                    .OrderByDescending(x => x.Id).Select(x => x).FirstOrDefault();
            }


            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.Tb_PatientRegistration.CardNo == admitPatientDetails.Tb_PatientRegistration.CardNo).Select(x => new HospitalVisit
                {
                    GenerateTokenDoctor = x.GenerateTokenDoctor,
                    //Department = x.Department,
                    Id = x.Id,
                    //Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo,
                    FreeConsultation = x.FreeConsultation,
                    //ReferedDoctor = x.ReferedDoctor,
                    OPDNo = x.Id
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            patData = _context.Tb_PatientRegistration.Where(x => x.CardNo == admitPatientDetails.Tb_PatientRegistration.CardNo).Select(x => x).FirstOrDefault();

            if (patData != null)
            {
                hospitalVisit.Surname = patData.Surname;
                hospitalVisit.Address = patData.Address;
                hospitalVisit.CareOf = patData.CareOf;
                hospitalVisit.BloodGroup = patData.BloodGroup;
                hospitalVisit.Age = patData.Age;
                hospitalVisit.Sex = patData.Sex;
                hospitalVisit.AgeYMD = GetAgeinYMD(patData.DOB, patData.AdmissionDate);
                hospitalVisit.Religion = patData.Religion;
                hospitalVisit.ContactNo = patData.ContactNumber;
                hospitalVisit.Aadhaar = patData.AadhaarNumber;

                if (patData.Title != null)
                {
                    hospitalVisit.Title = _context.Tb_DataListItem.Where(x => x.DataListItemId == int.Parse(patData.Title)).Select(x => x.DataListItem).FirstOrDefault();
                }
            }


            if (admitPatientDetails != null)
            {
                hospitalVisit.BedNo = admitPatientDetails.BedNo;
                hospitalVisit.RoomNo = admitPatientDetails.RoomNo;
                hospitalVisit.RoomType = admitPatientDetails.RoomType;
                hospitalVisit.Department = admitPatientDetails.Tb_DataListItem != null ? admitPatientDetails.Tb_DataListItem.DataListItem : "";
                hospitalVisit.Doctor = admitPatientDetails.Tb_Staff != null ? admitPatientDetails.Tb_Staff.StaffName : "";
                hospitalVisit.IPDNo = admitPatientDetails.Id;
                hospitalVisit.Language = string.IsNullOrEmpty(admitPatientDetails.Language) ? "" : admitPatientDetails.Language;
                hospitalVisit.IPDRegDate = admitPatientDetails.Date;

            }

            return new Rotativa.AspNetCore.ViewAsPdf("PrintLabel", hospitalVisit)
            {
                PageHeight = 50,
                PageWidth = 75,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(2, 2, 2, 2)
            };
        }
        public FileResult GenerateExcelReport(string fromdate, string todate, long doctorId, int departmentId)
        {
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    var workbook = new XLWorkbook();
                    var fromDate = Convert.ToDateTime(fromdate.Replace("\"", ""));
                    var toDate = Convert.ToDateTime(todate.Replace("\"", "")).AddHours(23).AddMinutes(59).AddSeconds(59);

                    var admitPatient = (from x in _context.Tb_AdmitPatient
                                        .Include(x => x.Tb_PatientRegistration)
                                        .Include(x => x.Tb_DataListItem)
                                        .Include(x => x.Tb_Staff)
                                        let hosp = _context.Tb_HospitalVisit.Where(h => h.PatientRegistrationId == x.PatientRegistrationId)
                                        .OrderByDescending(h => h.Date).FirstOrDefault()
                                        where (x.Date >= fromDate && x.Date <= toDate
                                         && (doctorId == 0 || x.DoctorId == doctorId)
                                         && (departmentId == 0 || x.DepartmentId == departmentId))
                                         && hosp != null
                                        select new
                                        {
                                            CardNo = x.Tb_PatientRegistration.CardNo,
                                            IPDNo = x.Id,
                                            OPDNo = hosp.Id,
                                            //TokenNo = hosp.TokenNo,
                                            //Id = hosp.Id,
                                            PatientName = x.Tb_PatientRegistration.Name,
                                            Age = x.Tb_PatientRegistration.Age,
                                            Date = hosp.Date,
                                            Department = x.Tb_DataListItem != null ? x.Tb_DataListItem.DataListItem : "",
                                            Doctor = x.Tb_Staff != null ? x.Tb_Staff.StaffName : "",
                                            //Category = x.CardNo,
                                            //DueAmount = x.CardNo,
                                            //PurposeOfVisit = x.CardNo,
                                            //LastVisitDate = x.CardNo,
                                            //NumberOfDays = x.CardNo,
                                            //Remarks = x.CardNo,
                                            GenerateTokenDoctor = hosp.GenerateTokenDoctor,
                                            Surname = x.Tb_PatientRegistration.Surname,
                                            CareOf = x.Tb_PatientRegistration.CareOf,
                                            BloodGroup = x.Tb_PatientRegistration.BloodGroup,
                                            Sex = x.Tb_PatientRegistration.Sex,
                                            Title = x.Tb_PatientRegistration.Title != null ? _context.Tb_DataListItem.Where(d => d.DataListItemId == int.Parse(x.Tb_PatientRegistration.Title)).Select(x => x.DataListItem).FirstOrDefault() : "",
                                            Address = x.Tb_PatientRegistration.Address,
                                            FreeConsultation = hosp.FreeConsultation,
                                            //ReferedDoctor = x.CardNo,
                                            //FirstAdmissionDate = x.CardNo,
                                            AgeYMD = GetAgeinYMD(x.Tb_PatientRegistration.DOB, x.Tb_PatientRegistration.AdmissionDate),
                                            Religion = x.Tb_PatientRegistration.Religion,
                                            BedNo = x.BedNo,
                                            RoomType = x.RoomType,
                                            RoomNo = x.RoomNo,
                                            ContactNo = x.Tb_PatientRegistration.ContactNumber,
                                            Aadhaar = x.Tb_PatientRegistration.AadhaarNumber,
                                            IPDRegDate = x.Date,
                                            Language = x.Language,
                                        }).ToList();

                    var worksheet = workbook.Worksheets.Add("InPatient");

                    var columnNames = GetFieldNames(admitPatient.FirstOrDefault());

                    for (int i = 0; i < columnNames.Count(); i++)
                    {
                        worksheet.Cell(1, i + 1).Value = columnNames[i];
                    }

                    worksheet.Cell(2, 1).InsertData(admitPatient);

                    workbook.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    return this.File(
                        fileContents: stream.ToArray(),
                        contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileDownloadName: "InPatient_" + fromdate.Replace("\"", "") + "_" + todate.Replace("\"", "") + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                return null;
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

                var IsCreate = false;
                var IsView = false;
                var IsEdit = false;
                var IsDelete = false;
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    ViewBag.IsSuperAdmin = true;
                    IsCreate = true;
                    IsView = true;
                    IsDelete = true;
                    IsEdit = true;
                }
                else
                {
                    var Permission = (from a in _context.Tb_RolePermissions
                                      join b in _context.Tb_LeftMenus on a.MenuId equals b.LeftMenuId
                                      join c in _context.Tb_LeftSideMenusSubItems on a.SubMenuId equals c.LeftSideMenusSubItemsId
                                      where a.RoleId == loginUserRoles.RoleId
                                      select new MenuRolePermissionModel
                                      {
                                          RoleId = a.RoleId,
                                          ModuleName = b.Name,
                                          SubModuleName = c.SubItemName,
                                          Create = a.Create,
                                          Edit = a.Edit,
                                          Delete = a.Delete,
                                          View = a.View
                                      }).ToList();

                    var reslut = Permission.Where(x => x.ModuleName.Equals("Billing") && x.SubModuleName.Equals("ReceivedAdvance")).FirstOrDefault();
                    if (reslut != null)
                    {
                        IsCreate = reslut.Create;
                        IsView = reslut.View;
                    }
                }

                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
                ViewBag.IsDelete = IsDelete == null ? false : IsDelete; ;
                ViewBag.IsEdit = IsEdit == null ? false : IsEdit; ;
                ViewBag.IsView = IsView == null ? false : IsView;
            }
            catch (Exception ex)
            {
                //return Json("");
            }
        }
        public ActionResult ReceiveAdvance()
        {
            GetPermissionsForCurrentUser();
            HttpContext.Session.SetString("IsTopMenu", "false");
            AdvanceAmountViewModel viewModel = new AdvanceAmountViewModel();

            viewModel.AmountList = _context.Tb_AdvanceAmount.Select(x => new AdvanceAmountDTO()
            {
                AdvanceAmountID = x.AdvanceAmountID,
                Amount = x.Amount,
                PaidOn = x.PaidOn,
                PaitentCardNo = x.Registration.CardNo,
                PatientRegistrationId = x.PatientRegistrationId,
                PatientName = x.Registration.Name,
                Total = x.Registration.AdvanceAmountBalance.HasValue ? x.Registration.AdvanceAmountBalance.Value : 0.00m
            }).ToList();
            ViewBag.IsTopMenu = "false";
            return View(viewModel);
        }

          public ActionResult AdvanceRefund()  
        {
            GetPermissionsForCurrentUser();
            HttpContext.Session.SetString("IsTopMenu", "false");
            AdvanceRefundViewModel viewModel = new AdvanceRefundViewModel();

            viewModel.NewAmountList = _context.Tb_AdvanceAmount.Select(x => new AdvanceRefundDTO()
            {
                AdvanceAmountID = x.AdvanceAmountID,
                PatientRegistrationId = x.PatientRegistrationId,
                PaidOn = x.PaidOn,
                Amount = x.Amount,
                PaymentMode = x.PaymentMode
             
            }).ToList();
            ViewBag.IsTopMenu = "false";
            return View(viewModel);
        }
        public ActionResult Advance()
        {
            GetPermissionsForCurrentUser();
            SetLoginUserDashboard();
            HttpContext.Session.SetString("IsTopMenu", "false");
            AdvanceAmountViewModel viewModel = new AdvanceAmountViewModel();

            viewModel.AmountList = _context.Tb_AdvanceAmount.Select(x => new AdvanceAmountDTO()
            {
                AdvanceAmountID = x.AdvanceAmountID,
                Amount = x.Amount,
                PaidOn = x.PaidOn,
                PaitentCardNo = x.Registration.CardNo,
                PatientRegistrationId = x.PatientRegistrationId,
                PatientName = x.Registration.Name,
                Total = x.Registration.AdvanceAmountBalance.HasValue ? x.Registration.AdvanceAmountBalance.Value : 0.00m,
                createdBy = x.Registration.RegisteredBy
            }).ToList();
            ViewBag.IsTopMenu = "false";
            return View(viewModel);
        }
        public ActionResult AddAdvance(string patientRegId, string amount, string PaymentMode)
        {
            try
            {
                Tb_AdvanceAmount advance = new Tb_AdvanceAmount();
                advance.PatientRegistrationId = Convert.ToInt64(patientRegId);
                advance.Amount = Convert.ToDecimal(amount);
                advance.PaidOn = DateTime.Now;
                advance.PaymentMode = PaymentMode;

                Tb_PatientRegistration reg = _context.Tb_PatientRegistration
                    .FirstOrDefault(x => x.PatientRegistrationId == advance.PatientRegistrationId);

                if (reg != null)
                {
                    reg.AdvanceAmountBalance = reg.AdvanceAmountBalance.HasValue
                        ? reg.AdvanceAmountBalance.Value + advance.Amount
                        : advance.Amount;
                }
                else
                {
                    return Json("Patient registration not found.");
                }

                _context.Tb_AdvanceAmount.Add(advance);
                _context.SaveChanges();

                return Json("Data saved successfully!");
            }
            catch (Exception ex)
            {
                return Json($"Error: {ex.Message}");
            }
        }
        #region Data List
        public ActionResult DataListItem()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            AdmitPatientDataListViewModel viewModel = new AdmitPatientDataListViewModel();
            viewModel.DataList = _context.Tb_InPatientDataList.ToList();
            viewModel.ListItem = _context.Tb_InPatientDataListItem.Select(x => new Tb_InPatientDataListItem()
            {
                InPatientDataListItemID = x.InPatientDataListItemID,
                InPatientDataListID = x.InPatientDataListID,
                DataListItemValue = x.DataListItemValue,
                IsDayBased = x.IsDayBased,
                DataList = x.DataList
            }).ToList();
            return View(viewModel);
        }

        [HttpPost]
        public JsonResult SaveDataList(string DataListName)
        {
            Tb_InPatientDataList list = new Tb_InPatientDataList();
            list.DataListName = DataListName;
            _context.Tb_InPatientDataList.Add(list);
            _context.SaveChanges();

            return Json(list);
        }

        [HttpPost]
        public JsonResult SaveDataListItem(string DataListId, string DataListItem, string isDayBased)
        {
            Tb_InPatientDataListItem listItem = new Tb_InPatientDataListItem();
            listItem.InPatientDataListID = Convert.ToInt32(DataListId);
            listItem.DataListItemValue = Convert.ToDecimal(DataListItem);
            listItem.IsDayBased = Convert.ToBoolean(isDayBased);
            _context.Tb_InPatientDataListItem.Add(listItem);
            _context.SaveChanges();

            return Json(listItem);
        }

        [HttpPost]
        public JsonResult UpdateDataListItem(string DataListItemId, string ItemValue, string isDayBased)
        {
            string msg = string.Empty;
            try
            {
                Tb_InPatientDataListItem item = _context.Tb_InPatientDataListItem.Where(x => x.InPatientDataListItemID == Convert.ToInt32(DataListItemId)).FirstOrDefault();
                if (item != null)
                {
                    item.DataListItemValue = Convert.ToDecimal(ItemValue);
                    item.IsDayBased = Convert.ToBoolean(isDayBased);
                    _context.SaveChanges();
                }
                else
                {
                    msg = "Unable to find the list item that is being edited.";
                }
            }
            catch (Exception e)
            {
                msg = e.Message;
            }

            return Json(msg);
        }

        [HttpPost]
        public ActionResult DeleteDataListItem(string id)
        {
            bool isSuccess = false;
            try
            {
                Tb_InPatientDataListItem setup = _context.Tb_InPatientDataListItem.Where(x => x.InPatientDataListItemID == Convert.ToInt32(id)).FirstOrDefault();
                if (setup != null)
                {
                    _context.Remove(setup);
                    _context.SaveChanges();
                    isSuccess = true;
                }
            }
            catch (Exception e)
            {

            }

            return Json(isSuccess);
        }

        #endregion
        public async Task<JsonResult> BedTransferNew([FromBody]DtParameters dtParameters)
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
                orderCriteria = "Id";
                orderAscendingDirection = true;
            }
            List<PatientBedMovementTrackingDTO> result = new List<PatientBedMovementTrackingDTO>();
            var count = 0;
            var userParam = new Dictionary<string, string>();
            userParam.Add("@pageindex", dtParameters.Start.ToString());
            userParam.Add("@pagesize", dtParameters.Length.ToString());
            userParam.Add("@search", dtParameters.Search.Value.ToString());
            try
            {
                var _bedtransferDTO = _uow.GetSpRepository<PatientBedMovementTrackingDTO>();
                await _bedtransferDTO.GetMultiResultSetDataAsync("SP_GetBedTransfer", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<PatientBedMovementTrackingDTO>().ToList();
                        count = multiResultReader.Read<ItemTotalRecord>().First().TotalRecord;
                    }
                });
                var filteredResultsCount = result.Count();
                var totalResultsCount = result.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = count,
                    recordsFiltered = count,
                    data = result
                });
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        public async Task<JsonResult> BedTransferByPatientID(int PatientRegistrationId)
        {

            var searchBy = string.Empty;
            var orderCriteria = string.Empty;
            var orderAscendingDirection = true;
            orderAscendingDirection = true;

            List<PatientBedMovementTrackingDTO> result = new List<PatientBedMovementTrackingDTO>();
            var count = 0;
            var userParam = new Dictionary<string, string>();
            userParam.Add("@PatientRegistrationId", PatientRegistrationId.ToString());
            userParam.Add("@pageindex", "0");
            userParam.Add("@pagesize", "100");
            userParam.Add("@search", "");
            try
            {
                var _bedtransferDTO = _uow.GetSpRepository<PatientBedMovementTrackingDTO>();
                await _bedtransferDTO.GetMultiResultSetDataAsync("SP_GetBedTransferByPatientId", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<PatientBedMovementTrackingDTO>().ToList();
                        count = multiResultReader.Read<ItemTotalRecord>().First().TotalRecord;
                    }
                });
                var filteredResultsCount = result.Count();
                var totalResultsCount = result.Count();
                return Json(new
                {
                    recordsTotal = count,
                    recordsFiltered = count,
                    data = result
                });
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        #region Bed Transfer
        public ActionResult BedTransfer()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            //BedTransferViewModel viewModel = new BedTransferViewModel();
            //viewModel.BedTransfers = _context.Tb_PatientBedMovementTracking
            //    .Select(x => new PatientBedMovementTrackingDTO()
            //    {
            //        Id = x.Id,
            //        AdmittedOn = x.AdmittedOn.HasValue ? x.AdmittedOn.Value : DateTime.Now,
            //        BedID = x.BedID,
            //        BedCode = x.Bed.BedCode,
            //        Building = x.Bed.BuildingBlockName,
            //        RoomCode = x.Bed.RoomCode,
            //        PatientRegistrationId = x.PatientRegistrationId,
            //        DischargedOn = x.DischargedOn,
            //        Cost = x.Cost.HasValue ? x.Cost.Value : 0.00m,
            //        PatientName = x.Registration.Name,
            //        CardNo = x.Registration.CardNo
            //    }).ToList();

            //if (viewModel.BedTransfers == null)
            //    viewModel.BedTransfers = new List<PatientBedMovementTrackingDTO>();
            return View();
        }
        public ActionResult AddBedTransfer(string cardNo, int id, int bedId)
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            if (_configuration.GetValue<string>("Prefix-CardNo") == "MPM")
            {
                cardNo = cardNo.Replace(_configuration.GetValue<string>("Prefix-CardNo"), "");
            }
            else
            {
                cardNo = cardNo.Replace(_configuration.GetValue<string>("Prefix-CardNo") + "/", "");
            }

            ViewBag.cardNo = cardNo;
            ViewBag.id = id;
            ViewBag.bedId = bedId;
            return View();
        }
        [HttpPost]
        public JsonResult GetCurrentBedByPatientRegistrationId(string patientRegistrationId)
        {
            CurrentBedDTO dto = new CurrentBedDTO();
            Tb_PatientBedMovementTracking pbmt = _context.Tb_PatientBedMovementTracking.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId) && !x.DischargedOn.HasValue).FirstOrDefault();
            if (pbmt == null || pbmt.PatientRegistrationId == 0)
            {
                Tb_AdmitPatient ap = _context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).FirstOrDefault();

                if (ap == null || ap.PatientRegistrationId == 0 || string.IsNullOrWhiteSpace(ap.BedNo))
                {
                    dto.isInvalidPatient = true;
                }
                else
                {
                    Tb_HospitalBed bed = _context.Tb_HospitalBed.Where(x => x.Id == Convert.ToInt64(ap.BedNo)).FirstOrDefault();
                    if (bed == null)
                        dto.isInvalidPatient = true;
                    else
                    {
                        dto.AdmitPatientBedId = bed.Id;
                        dto.isInvalidPatient = false;
                        dto.BedNo = bed.BedCode;
                        dto.Building = bed.BuildingBlockName;
                        dto.Room = bed.RoomCode;
                        dto.AdmittedOn = ap.Date.ToString();
                    }
                }
            }
            else
            {
                pbmt.Bed = _context.Tb_HospitalBed.Where(x => x.Id == Convert.ToInt64(pbmt.BedID)).FirstOrDefault();
                dto.isInvalidPatient = false;
                dto.BedNo = pbmt.Bed.BedCode;
                dto.Building = pbmt.Bed.BuildingBlockName;
                dto.Room = pbmt.Bed.RoomCode;
                dto.AdmittedOn = pbmt.AdmittedOn.Value.ToString();
                dto.PatientTrackingId = pbmt.Id;
            }

            return Json(dto);
        }
        [HttpPost]
        public JsonResult AddBedTransfer(long PatientRegId, long PatientTrackingId, long AdmitPatientId, string TransferDate, int InsertNewBed, string SelectBed, string RoomNo)
        {
            if (InsertNewBed == 1)
            {
                Tb_PatientBedMovementTracking oldTracking = _context.Tb_PatientBedMovementTracking.Where(x => x.Id == PatientTrackingId /*&& x.TransferOn == null*/).FirstOrDefault();
                oldTracking.TransferOn = Convert.ToDateTime(TransferDate);
                oldTracking.DischargedOn = null;
                oldTracking.Cost = CalculateBedCost(oldTracking.BedID, oldTracking.AdmittedOn.Value, oldTracking.TransferOn.Value);
                oldTracking.RoomDoctorCharges = CalculateWardDrCost(oldTracking.BedID, oldTracking.AdmittedOn.Value, oldTracking.TransferOn.Value);
                oldTracking.Nurshing = CalculateWardNurshingCost(oldTracking.BedID, oldTracking.AdmittedOn.Value, oldTracking.TransferOn.Value);
                _context.SaveChanges();


                Tb_PatientBedMovementTracking oldTracking2 = new Tb_PatientBedMovementTracking();
                var bed = _context.Tb_HospitalBed.Where(x => x.BedCode == SelectBed && x.RoomNo == RoomNo).FirstOrDefault();
                if (bed != null)
                {
                    oldTracking2.BedID = bed.Id;

                }
                oldTracking2.PatientRegistrationId = PatientRegId;
                oldTracking2.AdmittedOn = Convert.ToDateTime(TransferDate);
                oldTracking2.DischargedOn = null;

                _context.Add(oldTracking2);
                _context.SaveChanges();

                var oldbed = _context.Tb_HospitalBed.FirstOrDefault(e => e.Id == oldTracking.BedID);
                oldbed.Active = true;
                _context.SaveChanges();


                var Newbed = _context.Tb_HospitalBed.FirstOrDefault(e => e.Id == bed.Id);
                Newbed.Active = false;
                _context.SaveChanges();

            }

            //Tb_PatientBedMovementTracking newTracking = new Tb_PatientBedMovementTracking();
            //newTracking.BedID = NewBedId;
            //newTracking.PatientRegistrationId = PatientRegId;
            //newTracking.AdmittedOn = DateTime.Now;

            //_context.Add(newTracking);
            //_context.SaveChanges();

            return Json("Data saved successfully!");
        }
        [HttpPost]
        public ActionResult CalculateBedCostFE(long bedId, DateTime fromDate, DateTime toDate)
        {
            int cost = 0; // Change the type to integer
            Tb_HospitalBed bed = _context.Tb_HospitalBed.FirstOrDefault(x => x.Id == bedId);

            if (bed != null)
            {
                List<Tb_BuildingRoomDetails> configList = _context.Tb_BuildingRoonDetails.Where(e => e.RoomType == bed.RoomType).ToList();

                TimeSpan difference = toDate.Subtract(fromDate);

                // Ensure difference is positive
                if (difference.Ticks < 0)
                {
                    difference = TimeSpan.Zero;
                }

                // Get the total hours difference
                int totalHoursDifference = (int)Math.Round(difference.TotalHours); // Round off to integer

                // Calculate the number of days and remaining hours
                int days = totalHoursDifference / 24;
                int remainingHours = totalHoursDifference % 24; // No need for double

                if (days > 1)
                {
                    cost += days * Convert.ToInt32(configList[0].RoomCharges);
                }
                if (remainingHours > 12)
                {
                    cost += Convert.ToInt32(configList[0].RoomCharges);
                }
                else
                {
                    cost += Convert.ToInt32(configList[0].RoomCharges) / 2;
                }
                decimal DoctorCharges = CalculateWardDrCost(bedId, fromDate, toDate);
                decimal NurshingCharges = CalculateWardNurshingCost(bedId, fromDate, toDate);
                // Return the result
                return Json(new { cost = cost, totalHours = totalHoursDifference, totalDays = days, nurshingCharges= NurshingCharges, doctorCharges = DoctorCharges });
            }
            else
            {
                // Handle case where bed is not found
                return Json(new { error = "Bed not found" });
            }
        }
        private decimal CalculateBedCost(long bedId, DateTime fromDate, DateTime toDate)
        {
            decimal cost = 0.00m;
            try
            {
                Tb_HospitalBed bed = _context.Tb_HospitalBed.Where(x => x.Id == bedId).First();

                List<Tb_BuildingRoomDetails> configList = _context.Tb_BuildingRoonDetails.Where(e => e.RoomType == bed.RoomType).ToList();



                TimeSpan difference = toDate.Subtract(fromDate);

                // Get the total hours difference
                double totalHoursDifference = difference.TotalHours;

                // Calculate the number of days and remaining hours
                int days = (int)(totalHoursDifference / 24);
                double remainingHours = totalHoursDifference % 24;

                if (days > 1)
                {
                    cost += days * Convert.ToDecimal(configList[0].RoomCharges);
                }
                if (remainingHours > 12)
                {
                    cost += 1 * Convert.ToDecimal(configList[0].RoomCharges);
                }
                else
                {
                    cost += 1 * Convert.ToDecimal(configList[0].RoomCharges) / 2;

                }


            }
            catch (Exception e)
            {

            }

            return cost;
        }
        private decimal CalculateWardDrCost(long bedId, DateTime fromDate, DateTime toDate)
        {
            decimal cost = 0.00m;
            try
            {
                Tb_HospitalBed bed = _context.Tb_HospitalBed.Where(x => x.Id == bedId).First();

                List<Tb_BuildingRoomDetails> configList = _context.Tb_BuildingRoonDetails.Where(e => e.RoomType == bed.RoomType).ToList();



                TimeSpan difference = toDate.Subtract(fromDate);

                // Get the total hours difference
                double totalHoursDifference = difference.TotalHours;

                // Calculate the number of days and remaining hours
                int days = (int)(totalHoursDifference / 24);
                double remainingHours = totalHoursDifference % 24;

                if (days > 1)
                {
                    cost += days * Convert.ToDecimal(configList[0].RoomDoctorCharges);
                }
                if (remainingHours > 0)
                {
                    cost += 1 * Convert.ToDecimal(configList[0].RoomDoctorCharges);
                }
                else
                {
                    cost += 0;

                }


            }
            catch (Exception e)
            {

            }

            return cost;
        }
        private decimal CalculateWardNurshingCost(long bedId, DateTime fromDate, DateTime toDate)
        {
            decimal cost = 0.00m;
            try
            {
                Tb_HospitalBed bed = _context.Tb_HospitalBed.Where(x => x.Id == bedId).First();

                List<Tb_BuildingRoomDetails> configList = _context.Tb_BuildingRoonDetails.Where(e => e.RoomType == bed.RoomType).ToList();



                TimeSpan difference = toDate.Subtract(fromDate);

                // Get the total hours difference
                double totalHoursDifference = difference.TotalHours;

                // Calculate the number of days and remaining hours
                int days = (int)(totalHoursDifference / 24);
                double remainingHours = totalHoursDifference % 24;

                if (days > 1)
                {
                    cost += days * Convert.ToDecimal(configList[0].Nurshing);
                }
                if (remainingHours > 0)
                {
                    cost += 1 * Convert.ToDecimal(configList[0].Nurshing);
                }
                else
                {
                    cost += 0;

                }


            }
            catch (Exception e)
            {

            }

            return cost;
        }
        #endregion
        #region Billing
        public ActionResult Billing()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                var IsCreate = false;
                var IsView = false;
                var IsEdit = false;
                var IsDelete = false;
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    ViewBag.IsSuperAdmin = true;
                    IsCreate = true;
                    IsView = true;
                    IsDelete = true;
                    IsEdit = true;
                }
                else
                {
                    var Permission = (from a in _context.Tb_RolePermissions
                                      join b in _context.Tb_LeftMenus on a.MenuId equals b.LeftMenuId
                                      join c in _context.Tb_LeftSideMenusSubItems on a.SubMenuId equals c.LeftSideMenusSubItemsId
                                      where a.RoleId == loginUserRoles.RoleId
                                      select new MenuRolePermissionModel
                                      {
                                          RoleId = a.RoleId,
                                          ModuleName = b.Name,
                                          SubModuleName = c.SubItemName,
                                          Create = a.Create,
                                          Edit = a.Edit,
                                          Delete = a.Delete,
                                          View = a.View
                                      }).ToList();

                    var reslut = Permission.Where(x => x.ModuleName.Equals("Billing") && x.SubModuleName.Equals("ReceivedAdvance")).FirstOrDefault();
                    if (reslut != null)
                    {
                        IsCreate = reslut.Create;
                        IsView = reslut.View;
                    }
                }

                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
                ViewBag.IsDelete = IsDelete == null ? false : IsDelete; ;
                ViewBag.IsEdit = IsEdit == null ? false : IsEdit; ;
                ViewBag.IsView = IsView == null ? false : IsView;
                SetLoginUserDashboard();

            }
            catch (Exception ex)
            {
                //return Json("");
            }
            //HttpContext.Session.SetString("IsTopMenu", "false");
            //ViewBag.IsTopMenu = "false";
            //InPatientBillingViewModel viewModel = new InPatientBillingViewModel();
            //viewModel.Advances = new List<AdvanceAmountDTO>();
            //viewModel.DataList = _context.Tb_InPatientDataListItem.Select(x => new InPatient_DataListDTO()
            //{
            //    InPatientDataListItemID = x.InPatientDataListItemID,
            //    InPatientDataListID = x.InPatientDataListID,
            //    DataListItemValue = x.DataListItemValue,
            //    DataListName = x.DataList.DataListName,
            //    IsDayBased = x.IsDayBased
            //}).ToList();

            //viewModel.PatientBed = new List<PatientBedMovementTrackingDTO>();
            GetPermissionsForCurrentUser();
            ViewBag.IsTopMenu = "false";
            return View();
        }
        [HttpPost]
        public ActionResult GetAdvanceByPatientRegistrationId(string patientRegistrationId)
        {
            InPatientBillingViewModel viewModel = new InPatientBillingViewModel();
            viewModel.Advances = _context.Tb_AdvanceAmount.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Select(x => new AdvanceAmountDTO()
            {
                AdvanceAmountID = x.AdvanceAmountID,
                Amount = x.Amount,
                PaidOn = x.PaidOn,
                PaitentCardNo = x.Registration.CardNo,
                PatientRegistrationId = x.PatientRegistrationId,
                PatientName = x.Registration.Name,
                Total = x.Registration.AdvanceAmountBalance.HasValue ? x.Registration.AdvanceAmountBalance.Value : 0.00m
            }).ToList();

            if (viewModel.Advances == null)
                viewModel.Advances = new List<AdvanceAmountDTO>();

            return PartialView("Billing_Advance", viewModel);
        }
        [HttpPost]
        public ActionResult GetPatientBedDatByPatientRegistrationId(string patientRegistrationId)
        {
            InPatientBillingViewModel viewModel = new InPatientBillingViewModel();
            viewModel.PatientBed = _context.Tb_PatientBedMovementTracking.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId))
                .Select(x => new PatientBedMovementTrackingDTO()
                {
                    Id = x.Id,
                    AdmittedOn = x.AdmittedOn.HasValue ? x.AdmittedOn.Value : DateTime.Now,
                    BedID = x.BedID,
                    BedCode = x.Bed.BedCode,
                    Building = x.Bed.BuildingBlockName,
                    RoomCode = x.Bed.RoomCode,
                    PatientRegistrationId = x.PatientRegistrationId,
                    DischargedOn = x.DischargedOn.HasValue ? x.DischargedOn.Value : DateTime.Now,
                    Cost = x.Cost.HasValue ? x.Cost.Value : 0.00m
                }).ToList();

            if (viewModel.PatientBed == null)
                viewModel.PatientBed = new List<PatientBedMovementTrackingDTO>();

            foreach (PatientBedMovementTrackingDTO dto in viewModel.PatientBed)
            {
                if (dto.DischargedOn.HasValue && dto.Cost == 0)
                    dto.Cost = CalculateBedCost(dto.BedID, dto.AdmittedOn.Value, dto.DischargedOn.Value);
            }

            return PartialView("BedCharges", viewModel);
        }
        [HttpPost]
        public JsonResult GetPatientInfo(string patientRegistrationId)
        {
            PatientRegistration reg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Select(x => new PatientRegistration()
            {
                Name = x.Name,
                Age = x.Age,
                Sex = x.Sex,
                Address = x.Address,
                Institution = x.Institution,
                CompanyName = x.CompanyName,
                PolicyNumber = x.PolicyNumber,
                NoOfDays = Convert.ToInt32(Math.Round((DateTime.Now - x.AdmissionDate).TotalDays))
            }).FirstOrDefault();

            if (reg != null)
            {
                if (!string.IsNullOrWhiteSpace(reg.Institution))
                    reg.Institution = _context.Tb_Institution.Where(x => x.Id == reg.Institution).Select(x => x.InstituteName).FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(reg.CompanyName))
                    reg.CompanyName = _context.Tb_Insurance.Where(x => x.Id == reg.CompanyName).Select(x => x.InsuranceName).FirstOrDefault();
            }

            return Json(reg);
        }
        public JsonResult GetDoctorNameByDept(string deptid)
        {
      
            var doctors = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower() && x.Department.ToLower() == deptid.ToLower()).OrderBy(x => x.Name).Select(d => new { Id = d.StaffId, Name = d.Name }).ToList().FirstOrDefault();
            return Json(doctors);
        }
        public JsonResult GetDoctorNameById(long Id)
        {
          
            var doctors = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower() && x.StaffId == Id).OrderBy(x => x.Name).Select(d => new { Id = d.StaffId, Name = d.Name }).ToList().FirstOrDefault();
            return Json(doctors);
        }
        public ActionResult GetXrayEditBills(int id)
        {
            var InPatientBillData = _context.Tb_InPatientBilling
     .Where(a => a.InvoiceNo == id)
     .Select(i => new
     {
         i.InvoiceNo,
         i.PatientRegistrationId,
         i.PatientName,
         i.CardNo,
         i.Age,
         i.Sex,
         i.Address,
         i.Company,
         i.Insurance,
         i.PolicyNumber,
         i.DischargedOn,
         BedInfo = i.BedInfo,         // JSON string
         AdvanceInfo = i.AdvanceInfo, // JSON string
         DataList = i.DataList,       // JSON string
         i.TotalCharges,
         i.TotalAdvancePaid,
         i.TotalAmountDue,
         i.CreatedBy,
         i.CreatedById,
         i.BillDate,
         i.HospitalVisitId,
         i.paymentMode,
         i.DiscountAmount,
         i.ReturnAmount,
         i.IsAdvancedAmountAdjust,
         i.PatientType,
         i.TotalReceiveAmount,
         i.IsDischargedOn,
         i.IsCanceled,
         i.CanceledBy,
         i.CanceledDate,
         i.DepartmentId,
         i.DoctorId,
         i.SettledBy
       
     })
     .FirstOrDefault();
            object patientRegistration = null;
            patientRegistration = _context.Tb_PatientRegistration.Select(e =>
             new
             {
                 name = e.Name,
                 companyName = e.CompanyName,
                 cardNo = e.CardNo,
                 age = e.Age,
                 sex = e.Sex,
                 address = e.Address,
                 company = e.CompanyName,
                 policyNumber = e.PolicyNumber,
                 advanceAmount = e.AdvanceAmountBalance,
                 inPatient = e.InPatient,
                 patientType = _context.Tb_DataListItem.FirstOrDefault(a => a.DataListItemId == e.PatientType).DataListItem,
                 e.PatientRegistrationId,
                 contactNo = e.ContactNumber

             }
          ).FirstOrDefault(e => e.PatientRegistrationId == InPatientBillData.PatientRegistrationId);
            var hospitalvisit = _context.Tb_HospitalVisit.FirstOrDefault(e => e.Id == InPatientBillData.HospitalVisitId);
            //var bedData = JsonConvert.DeserializeObject<List<CurrentBedDTO>>(InPatientBillData.BedInfo);
            //var advance = JsonConvert.DeserializeObject<List<SimpleAdvanceDTO>>(InPatientBillData.AdvanceInfo);


            //var dataLists = JsonConvert.DeserializeObject<List<SimpleInPatient_DataListDTO>>(InPatientBillData.DataList);
            return Json(new { InPatientBillData,patientRegistration, hospitalvisit });
        }
        [HttpPost]
        public JsonResult SaveBilling(long PatientRegistrationId, string PatientName, string CardNo, string Age, string Sex,
            string Address, string Company, string Insurance, string PolicyNumber, string DischargedOn, string BedInfo,
            string AdvanceInfo, string DataList, decimal TotalCharges, decimal TotalAdvancePaid, decimal TotalAmountDue, string PatientType, decimal ReceiveAmount, string PaymentMode, decimal ReturnAmount, decimal DiscountAmount,
            bool IsAdvancedAmountAdjust, bool IsDischargedOn, int DepartmentId, int DoctorId)
        {
            dynamic result = new System.Dynamic.ExpandoObject();
            Tb_InPatientBilling billing = new Tb_InPatientBilling();
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
                billing.PatientRegistrationId = PatientRegistrationId;
                billing.PatientName = PatientName;
                billing.CardNo = CardNo;
                billing.Age = Age;
                billing.Sex = Sex;
                billing.Address = Address;
                billing.Company = Company;
                billing.Insurance = Insurance;
                billing.PolicyNumber = PolicyNumber;
                if (DischargedOn != "" && DischargedOn != null && IsDischargedOn)
                {
                    billing.DischargedOn = Convert.ToDateTime(DischargedOn);
                }
                else
                {
                    billing.DischargedOn = null;
                }
                billing.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == PatientRegistrationId).Select(x => x.Id).First();
                billing.BedInfo = BedInfo;
                billing.AdvanceInfo = AdvanceInfo;
                billing.DataList = DataList;
                billing.TotalCharges = TotalCharges;
                billing.TotalAdvancePaid = TotalAdvancePaid;
                billing.TotalAmountDue = TotalAmountDue;
                billing.CreatedBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                billing.CreatedById = loginUserId;
                billing.BillDate = DateTime.Now;
                billing.PatientType = PatientType;
                billing.TotalReceiveAmount = ReceiveAmount;
                billing.paymentMode = PaymentMode;
                billing.ReturnAmount = ReturnAmount;
                billing.DiscountAmount = DiscountAmount;
                billing.IsAdvancedAmountAdjust = IsAdvancedAmountAdjust;
                billing.IsDischargedOn = IsDischargedOn;
                billing.IsCanceled = false;
                billing.DepartmentId = DepartmentId;
                billing.DoctorId = DoctorId;
                if (ReceiveAmount > 0)
                {
                    billing.SettledBy = loginUserId;
                }
                _context.Tb_InPatientBilling.Add(billing);
                _context.SaveChanges();
                var oldTracking = _context.Tb_PatientBedMovementTracking.Where(x => x.PatientRegistrationId == PatientRegistrationId && x.TransferOn == null).FirstOrDefault();
                if (oldTracking != null)
                {
                    oldTracking.DischargedOn = IsDischargedOn ? Convert.ToDateTime(DischargedOn) : (DateTime?)null;
                    oldTracking.TransferOn = IsDischargedOn ? Convert.ToDateTime(DischargedOn) : (DateTime?)null;
                    if (IsDischargedOn)
                    {
                        oldTracking.Cost = CalculateBedCost(oldTracking.BedID, oldTracking.AdmittedOn.Value, oldTracking.TransferOn.Value);
                    }
                    _context.Entry(oldTracking).State = EntityState.Modified;
                    _context.SaveChanges();

                    var Oldbed = _context.Tb_HospitalBed.FirstOrDefault(e => e.Id == oldTracking.BedID);
                    Oldbed.Active = IsDischargedOn;
                    _context.Entry(Oldbed).State = EntityState.Modified;
                    _context.SaveChanges();
                }
                var visit = _context.Tb_HospitalVisit.FirstOrDefault(e => e.Id == billing.HospitalVisitId);
                visit.IsActive = !IsDischargedOn;
                _context.Entry(visit).State = EntityState.Modified;
                _context.SaveChanges();

            }
            catch (Exception e)
            {
                result.success = "false";
                result.reason = e.Message;
                return Json(result);
            }

            result.success = "true";
            result.invoice = billing.InvoiceNo.ToString();
            return Json(result);
        }
        [HttpPost]
        public JsonResult CancelBilling(int invoiceNo)
        {
            dynamic result = new System.Dynamic.ExpandoObject();

            try
            {
                Tb_InPatientBilling billing = _context.Tb_InPatientBilling.FirstOrDefault(x => x.InvoiceNo == invoiceNo);

                if (billing != null)
                {
                    billing.IsCanceled = true;
                    billing.CanceledBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                    billing.CanceledDate = DateTime.Now;
                    _context.Entry(billing).State = EntityState.Modified;
                    _context.SaveChanges();

                    Tb_PatientBedMovementTracking tracking = _context.Tb_PatientBedMovementTracking.FirstOrDefault(x => x.PatientRegistrationId == billing.PatientRegistrationId && x.DischargedOn != null);
                    if (tracking != null)
                    {
                        tracking.DischargedOn = null;
                        tracking.TransferOn = null;
                        tracking.Cost = 0;
                        _context.Entry(tracking).State = EntityState.Modified;
                        _context.SaveChanges();
                        var Oldbed = _context.Tb_HospitalBed.FirstOrDefault(e => e.Id == tracking.BedID);
                        Oldbed.Active = false;
                        _context.Entry(Oldbed).State = EntityState.Modified;
                        _context.SaveChanges();
                    }

                    var visit = _context.Tb_HospitalVisit.FirstOrDefault(e => e.Id == billing.HospitalVisitId);
                    visit.IsActive = true;
                    _context.Entry(visit).State = EntityState.Modified;
                    _context.SaveChanges();
                    result.success = "true";
                    result.message = "Billing canceled successfully.";
                }
                else
                {
                    result.success = "false";
                    result.message = "Billing record not found for the provided invoice number.";
                }
            }
            catch (Exception e)
            {
                result.success = "false";
                result.message = e.Message;
            }

            return Json(result);
        }
        public IActionResult PrintPatientBilling(int id)
        {
            try
            {
                InPatientPrintBillingViewModel viewModel = new InPatientPrintBillingViewModel();
                viewModel.Advances = _context.Tb_AdvanceAmount.Where(x => x.PatientRegistrationId == Convert.ToInt64(id)).Select(x => new AdvanceAmountDTO()
                {
                    AdvanceAmountID = x.AdvanceAmountID,
                    Amount = x.Amount,
                    PaidOn = x.PaidOn,
                    PaitentCardNo = x.Registration.CardNo,
                    PatientRegistrationId = x.PatientRegistrationId,
                    PatientName = x.Registration.Name,
                    Total = x.Registration.AdvanceAmountBalance.HasValue ? x.Registration.AdvanceAmountBalance.Value : 0.00m
                }).ToList();

                if (viewModel.Advances == null)
                    viewModel.Advances = new List<AdvanceAmountDTO>();

                viewModel.Registration = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == Convert.ToInt64(id)).Select(x => new PatientRegistration()
                {
                    Name = x.Name,
                    CardNo = x.CardNo,
                    Age = x.Age,
                    Sex = x.Sex,
                    Address = x.Address,
                    Institution = x.Institution,
                    CompanyName = x.CompanyName,
                    PolicyNumber = x.PolicyNumber
                }).FirstOrDefault();

                if (viewModel.Registration != null)
                {
                    if (!string.IsNullOrWhiteSpace(viewModel.Registration.Institution))
                        viewModel.Registration.Institution = _context.Tb_Institution.Where(x => x.Id == viewModel.Registration.Institution).Select(x => x.InstituteName).FirstOrDefault();

                    if (!string.IsNullOrWhiteSpace(viewModel.Registration.CompanyName))
                        viewModel.Registration.CompanyName = _context.Tb_Insurance.Where(x => x.Id == viewModel.Registration.CompanyName).Select(x => x.InsuranceName).FirstOrDefault();
                }

                viewModel.PatientBed = _context.Tb_PatientBedMovementTracking.Where(x => x.PatientRegistrationId == Convert.ToInt64(id))
                .Select(x => new PatientBedMovementTrackingDTO()
                {
                    Id = x.Id,
                    AdmittedOn = x.AdmittedOn.HasValue ? x.AdmittedOn.Value : DateTime.Now,
                    BedID = x.BedID,
                    BedCode = x.Bed.BedCode,
                    Building = x.Bed.BuildingBlockName,
                    RoomCode = x.Bed.RoomCode,
                    PatientRegistrationId = x.PatientRegistrationId,
                    DischargedOn = x.DischargedOn.HasValue ? x.DischargedOn.Value : DateTime.Now,
                    Cost = x.Cost.HasValue ? x.Cost.Value : 0.00m
                }).ToList();

                if (viewModel.PatientBed == null)
                    viewModel.PatientBed = new List<PatientBedMovementTrackingDTO>();

                foreach (PatientBedMovementTrackingDTO dto in viewModel.PatientBed)
                {
                    if (dto.DischargedOn.HasValue && dto.Cost == 0)
                        dto.Cost = CalculateBedCost(dto.BedID, dto.AdmittedOn.Value, dto.DischargedOn.Value);
                        dto.DoctorCharges = CalculateWardDrCost(dto.BedID, dto.AdmittedOn.Value, dto.DischargedOn.Value);
                        dto.NurshingCharges = CalculateWardNurshingCost(dto.BedID, dto.AdmittedOn.Value, dto.DischargedOn.Value);

                }

                return new Rotativa.AspNetCore.ViewAsPdf("PrintBilling", viewModel);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }
        public IActionResult PrintPatientBillingSummary(int id)
        {
            try
            {
                Tb_InPatientBilling billing = _context.Tb_InPatientBilling.Where(x => x.InvoiceNo == id).FirstOrDefault();
                InPatientPrintBillingViewModel viewModel = new InPatientPrintBillingViewModel();

                viewModel.Registration = new PatientRegistration();
                viewModel.Registration.Name = billing.PatientName;
                viewModel.Registration.CardNo = billing.CardNo;
                viewModel.Registration.Age = billing.Age;
                viewModel.Registration.Sex = billing.Sex;
                viewModel.Registration.Address = billing.Address;
                viewModel.Registration.Institution = billing.Company;
                viewModel.Registration.CompanyName = billing.Insurance;
                viewModel.Registration.PolicyNumber = billing.PolicyNumber;
                viewModel.TotalAdvancePaid = billing.TotalAdvancePaid.Value;
                viewModel.TotalCharges = billing.TotalCharges.Value;
                viewModel.TotalReceiveAmount = billing.TotalReceiveAmount;
                viewModel.AdvanceAdjusted = Math.Min(viewModel.TotalCharges, viewModel.TotalAdvancePaid);

                if (viewModel.TotalCharges < viewModel.TotalAdvancePaid)
                    viewModel.RefundDue = viewModel.TotalAdvancePaid - viewModel.TotalAdvancePaid;
                else
                    viewModel.AmountDue = billing.TotalAmountDue.Value;



                viewModel.PatientBed = new List<PatientBedMovementTrackingDTO>();
                string strBedCharges = billing.BedInfo;
                JArray bedArr = JsonConvert.DeserializeObject<JArray>(strBedCharges);
                if (bedArr != null)
                {
                    for (int i = 0; i < bedArr.Count; i++)
                    {
                        PatientBedMovementTrackingDTO bedItem = new PatientBedMovementTrackingDTO();
                        JToken token = bedArr[i];
                        bedItem.Building = Convert.ToString(token["building"]);
                        bedItem.RoomCode = Convert.ToString(token["room"]);
                        bedItem.BedCode = Convert.ToString(token["bed"]);
                        if (token["admittedOn"].ToString() != "")
                        {
                            bedItem.AdmittedOn = Convert.ToDateTime(((Newtonsoft.Json.Linq.JValue)token["admittedOn"]).Value);

                        }
                        else
                        {
                            bedItem.AdmittedOn = null;
                        }
                        if (token["dischargedOn"].ToString() != "")
                        {
                            bedItem.DischargedOn = Convert.ToDateTime(((Newtonsoft.Json.Linq.JValue)token["dischargedOn"]).Value);
                            //bedItem.DischargedOn = Convert.ToDateTime(token["dischargedOn"]);                            
                        }
                        else
                        {
                            bedItem.DischargedOn = null;
                        }
                        //bedItem.DischargedOn = Convert.ToDateTime(token["dischargedOn"]);
                        if (token["cost"].ToString() != "")
                        {
                            bedItem.Cost = Convert.ToDecimal(token["cost"]);
                        }
                        else
                        {
                            bedItem.Cost = Convert.ToDecimal("0.00");
                        }

                        viewModel.TotalBedCharges += bedItem.Cost;
                        viewModel.PatientBed.Add(bedItem);
                    }
                }

                viewModel.DataList = new List<InPatient_DataListDTO>();
                string strDataList = billing.DataList;
                JArray dataList = JsonConvert.DeserializeObject<JArray>(strDataList);
                if (dataList != null)
                {
                    for (int i = 0; i < dataList.Count; i++)
                    {
                        InPatient_DataListDTO dataListItem = new InPatient_DataListDTO();
                        JToken token = dataList[i];
                        dataListItem.DataListName = Convert.ToString(token["item"]);
                        dataListItem.DataListItemValue = Convert.ToDecimal(token["amount"]);
                        viewModel.DataList.Add(dataListItem);
                    }
                }

                return new Rotativa.AspNetCore.ViewAsPdf("PrintBillingSummary", viewModel);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }
        public IActionResult BillPrint()
        {
             var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
             ViewBag.HospitalNames = hospitalNames;
            return View();
        }
        public IActionResult BillPrintItems()
        {
             var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
             ViewBag.HospitalNames = hospitalNames;
            return View();
        }
        public async Task<IActionResult> DailyCollectionReport()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            PharmacySaleReportModel pharmacySaleReportModel = new PharmacySaleReportModel();

            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();

            var dept = (from dl in _context.Tb_DataListItem
                        join cbd in _context.Tb_ConsultancyBillDataList
                        on dl.DataListItemId equals cbd.DepartmentId
                        where dl.DataListId == departmentID
                        orderby dl.DataListItem
                        select new Departments
                        {
                            DeptId = dl.DataListItemId,
                            DeptName = dl.DataListItem,
                        }).Distinct().ToList();
            

            List<AspNetUser> result = new List<AspNetUser>();

            var _inpatienteData = _uow.GetSpRepository<AspNetUser>();
            await _inpatienteData.GetMultiResultSetDataAsync("GetActiveUsers", new Dictionary<string, string>(), (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<AspNetUser>().ToList();

                    }
                });


            pharmacySaleReportModel.Department = dept;
            pharmacySaleReportModel.DataUserList = result;
            return View(pharmacySaleReportModel);
        }
        public async Task<JsonResult> DailyCollectionReportData(int? userId, int? departmentId, int? doctorId, DateTime? fromDate, DateTime? toDate)
        {
            List<dynamic> result = new List<dynamic>();

            var userParams = new Dictionary<string, string>();
            if (userId != null)
                userParams.Add("@UserID", userId.ToString());
            if (departmentId != null)
                userParams.Add("@DepartmentID", departmentId.ToString());
            if (doctorId != null)
                userParams.Add("@DoctorId", doctorId.ToString());
            if (fromDate != null)
                userParams.Add("@FromDate", fromDate?.ToString("MM/dd/yyyy") + ' ' + fromDate?.ToShortTimeString());
            else
                userParams.Add("@FromDate", DateTime.Now.ToString("MM/dd/yyyy"));
            if (toDate != null)
                userParams.Add("@ToDate", toDate?.ToString("MM/dd/yyyy") + ' ' + toDate?.ToShortTimeString());
            else
                userParams.Add("@ToDate", DateTime.Now.AddDays(1).ToString("MM/dd/yyyy"));

            try
            {
                var repository = _uow.GetSpRepository<dynamic>();

                await repository.GetMultiResultSetDataAsync("GetPatientBillingSummaryByUserId", userParams, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        // Read the result dynamically
                        while (!multiResultReader.IsConsumed)
                        {
                            result.Add(multiResultReader.Read().ToList());
                        }
                    }
                });

                return Json(new
                {
                    data = result
                });
            }
            catch (Exception ex)
            {
                // Handle the exception
                throw;
            }
        }
        public async Task<JsonResult> GetPatientBillingSummaryPrint(int id)
        {

            List<dynamic> result = new List<dynamic>();
            var userParam = new Dictionary<string, string>();
            userParam.Add("@InvoiceNo", id.ToString());
            try
            {
                var _bedtransferDTO = _uow.GetSpRepository<Tb_InPatientBilling>();
                await _bedtransferDTO.GetMultiResultSetDataAsync("GetPatientBillingSummaryPrint", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        // Read the result dynamically
                        while (!multiResultReader.IsConsumed)
                        {
                            result.Add(multiResultReader.Read().ToList());
                        }
                    }
                });
                return Json(new
                {
                    data = result
                });
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<JsonResult> CommonDataNew([FromBody]DtParameters dtParameters, string fromDates, string todates)
        {

            if (fromDates == null && todates == null)
            {
                fromDates = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                todates = DateTime.Now.ToString("yyyy-MM-dd");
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
            var frmDate = (fromDates == string.Empty || fromDates == null) ? DateTime.Now : Convert.ToDateTime(fromDates);
            var toDate = (todates == string.Empty || todates == null) ? DateTime.Now : Convert.ToDateTime(todates);
            toDate = toDate.AddDays(1);
            List<InPatientBillingReport> result = new List<InPatientBillingReport>();
            var count = 0;
            var userParam = new Dictionary<string, string>();
            userParam.Add("@fromDates", frmDate.ToString("MM/dd/yyyy"));
            userParam.Add("@toDates", toDate.ToString("MM/dd/yyyy"));
            userParam.Add("@pageindex", dtParameters.Start.ToString());
            userParam.Add("@pagesize", dtParameters.Length.ToString());
            userParam.Add("@search", dtParameters.Search.Value.ToString());
            try
            {
                var _inpatienteData = _uow.GetSpRepository<InPatientBillingReport>();
                await _inpatienteData.GetMultiResultSetDataAsync("SP_GetInPatientBill", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<InPatientBillingReport>().ToList();
                        count = multiResultReader.Read<ItemTotalRecord>().First().TotalRecord;
                    }
                });
                var filteredResultsCount = result.Count();
                var totalResultsCount = result.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = count,
                    recordsFiltered = count,
                    data = result
                });
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        //private List<T> GetData<T>(string storedProcedure, Dictionary<string, string> parameters) where T : class
        //{
        //    var sqlParams = parameters.Select(p => new SqlParameter(p.Key, p.Value)).ToArray();

        //    string paramNames = string.Join(", ", sqlParams.Select(p => p.ParameterName));
        //    string sqlQuery = $"EXEC {storedProcedure} {paramNames}";

        //    return _context.Set<T>().FromSqlRaw(sqlQuery, sqlParams).ToList();
        //}


        public async Task<JsonResult> BindAdvanceAmountForRefund(string cardNo)
        {


            List<AdvanceRefundDTO> result = new List<AdvanceRefundDTO>();
            var count = 0;
            var userParam = new Dictionary<string, string>();
            userParam.Add("@CardNo", cardNo);
            try
            {
                var _advanceRefundDTO = _uow.GetSpRepository<AdvanceRefundDTO>();
                await _advanceRefundDTO.GetMultiResultSetDataAsync("SP_GetadvanceamountreceiveForRefun", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<AdvanceRefundDTO>().ToList();
                        //  count = multiResultReader.Read<ItemTotalRecord>().First().TotalRecord;
                    }
                });
                var filteredResultsCount = result.Count();
                var totalResultsCount = result.Count();
                return Json(new
                {
                    //draw = dtParameters.Draw,
                    //recordsTotal = count,
                    //recordsFiltered = count,
                    data = result
                });
            }
            catch (Exception ex)
            {
                throw;
            }
        }





        public async Task<JsonResult> BindAdvanceAmount([FromBody]DtParameters dtParameters)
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
                orderCriteria = "Id";
                orderAscendingDirection = true;
            }

            List<AdvanceAmountDTO> result = new List<AdvanceAmountDTO>();
            var count = 0;
            var userParam = new Dictionary<string, string>();
            userParam.Add("@pageindex", dtParameters.Start.ToString());
            userParam.Add("@pagesize", dtParameters.Length.ToString());
            userParam.Add("@search", dtParameters.Search.Value.ToString());
            try
            {
                var _advanceAmountDTO = _uow.GetSpRepository<AdvanceAmountDTO>();
                await _advanceAmountDTO.GetMultiResultSetDataAsync("SP_Getadvanceamountreceive", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<AdvanceAmountDTO>().ToList();
                        count = multiResultReader.Read<ItemTotalRecord>().First().TotalRecord;
                    }
                });
                var filteredResultsCount = result.Count();
                var totalResultsCount = result.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = count,
                    recordsFiltered = count,
                    data = result
                });
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion
        public class HospitalVisit
        {
            public string CardNo { get; set; }
            public long TokenNo { get; set; }
            public long Id { get; set; }
            public string PatientName { get; set; }
            public string Age { get; set; }
            public DateTime? Date { get; set; }
            public string Department { get; set; }
            public string Doctor { get; set; }
            public string Category { get; set; }
            public string DueAmount { get; set; }
            public DateTime? LastVisitDate { get; set; }
            public string PurposeOfVisit { get; set; }
            public string NumberOfDays { get; set; }
            public string Remarks { get; set; }
            public string GenerateTokenDoctor { get; set; }
            public string Surname { get; set; }
            public string CareOf { get; set; }
            public string BloodGroup { get; set; }
            public string Sex { get; set; }
            public string Title { get; set; }
            public string Address { get; set; }
            public bool FreeConsultation { get; set; }
            public string ReferedDoctor { get; set; }
            public DateTime? FirstAdmissionDate { get; set; }
            public string AgeYMD { get; set; }
            public string Religion { get; set; }

            public string BedNo { get; set; }
            public string RoomType { get; set; }
            public string RoomNo { get; set; }

            public long IPDNo { get; set; }
            public long OPDNo { get; set; }
            public string ContactNo { get; set; }
            public string Aadhaar { get; set; }
            public DateTime? IPDRegDate { get; set; }
            public string Language { get; set; }

        }
    }
}