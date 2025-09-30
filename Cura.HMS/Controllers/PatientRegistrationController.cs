using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
//using Cura.HMS.Models.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore.Storage;

namespace Cura.HMS.Controllers
{
    public class PatientRegistrationController : BaseHMSController
    {
        private readonly DateTime startDateTime;
        private readonly DateTime endDateTime;
        private static string FinYear;
        private readonly CuraDbContext _context;
        private readonly IConfiguration _configuration;

        public readonly UserManager<ApplicationUser> _userManager;

        public PatientRegistrationController(CuraDbContext context,
            UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            startDateTime = DateTime.Today; //Today at 00:00:00
            endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59
            _configuration = configuration;
        }

        public IActionResult PatientRegistration()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            var loginUserRole = GetCurrentUserRole(User);
            var loginUserId = GetCurrentUserId(_userManager);
            if (loginUserId == 0)
            {
                return RedirectToAction("LogIn", "Account");
            }
            ViewBag.loginUserId = loginUserId;
            ViewBag.loginUserRole = loginUserRole;

            //Session["IsTopMenu"] = "TopMenuHide";
            var patientRegisteration = new Tb_PatientRegistration();
            patientRegisteration.AdmissionDate = DateTime.Now;
            int year = DateTime.Now.Year;

            //---x-rnik---start

            DateTime curDate = DateTime.Now;
            var diffOfDates = endDateTime - curDate;
            if (diffOfDates.Ticks == 0 || diffOfDates.Ticks == 1)
            {
                FinYear = string.Empty;
            }
            if (FinYear == null || FinYear.Equals(string.Empty))
            {
                int CurrentYear = curDate.Year;
                int PreviousYear = (curDate.Year - 1);
                int NextYear = (curDate.Year + 1);
                string PreYear = PreviousYear.ToString();
                string NexYear = NextYear.ToString();
                string CurYear = CurrentYear.ToString();
                FinYear = string.Empty;
                if (curDate.Month > 3)
                {
                    FinYear = CurYear + "-" + NexYear;
                }
                else
                {
                    FinYear = PreYear + "-" + CurYear;
                }
            }
            var data = _context.Tb_PatientRegistration.ToList();
            ViewBag.Count = _context.Tb_PatientRegistration.Count();
            //var BatchNoList = _context.Tb_DataListItem.Where(x => x.DataListId == 1).OrderBy(x => x.DataListItem).ToList();
            //ViewBag.BatchNo = BatchNoList.Where(x => x.DataListItem == FinYear).ToList();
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
            //get Employee
            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();
            var patientTyp = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() == "general").FirstOrDefault();

            ViewBag.PatientTypeId = patientTyp != null ? patientTyp.DataListItemId : 0;
            ViewBag.PatientTypeName = patientTyp != null ? patientTyp.DataListItem : "";


            int reasonID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "reason".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Reason = _context.Tb_DataListItem.Where(x => x.DataListId == reasonID).OrderBy(x => x.DataListItem).ToList();


            //var patientTyp = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() == "general").FirstOrDefault();

            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            //---x-rnik---end

            patientRegisteration.DOB = DateTime.Now;
            ViewBag.Institution = _context.Tb_Institution.ToList();
            ViewBag.Insurance = _context.Tb_Insurance.ToList();
            //ViewBag.BatchNo = _context.Tb_DataListItem.Where(x => x.DataListId == 1).OrderBy(x => x.DataListItem).ToList();
            var BatchNoList = _context.Tb_DataListItem.Where(x => x.DataListId == 1).OrderBy(x => x.DataListItem).ToList();
            ViewBag.BatchNo = BatchNoList.Where(x => x.DataListItem == FinYear).ToList();

            ViewBag.District = _context.Tb_DataListItem.Where(x => x.DataListId == 2).OrderBy(x => x.DataListItem).ToList();
            ViewBag.Country = _context.Tb_DataListItem.Where(x => x.DataListId == 3).OrderBy(x => x.DataListItem).ToList();
            ViewBag.State = _context.Tb_DataListItem.Where(x => x.DataListId == 4).OrderBy(x => x.DataListItem).ToList();
            ViewBag.Tehsil = _context.Tb_DataListItem.Where(x => x.DataListId == 5).OrderBy(x => x.DataListItem).ToList();
            ViewBag.City = _context.Tb_DataListItem.Where(x => x.DataListId == 6).OrderBy(x => x.DataListItem).ToList();
            ViewBag.Village = _context.Tb_DataListItem.Where(x => x.DataListId == 7).OrderBy(x => x.DataListItem).ToList();
            ViewBag.PatientRegistration = _context.Tb_PatientRegistration.ToList();
            ViewBag.DataListDistrict = _context.Tb_DataList.Where(x => x.DataListName == "District").ToList();
            ViewBag.DataListState = _context.Tb_DataList.Where(x => x.DataListName == "State").ToList();
            ViewBag.DataListVillage = _context.Tb_DataList.Where(x => x.DataListName == "Village").ToList();
            ViewBag.DataListCity = _context.Tb_DataList.Where(x => x.DataListName == "City").ToList();
            ViewBag.DataListCountry = _context.Tb_DataList.Where(x => x.DataListName == "Country").ToList();
            ViewBag.DataListTehsil = _context.Tb_DataList.Where(x => x.DataListName == "Tehsil").ToList();
            var Careof = _context.Tb_DataList.Where(x => x.DataListName == "careoftitle").Select(x=>x.DataListId).FirstOrDefault();
            var Title = _context.Tb_DataList.Where(x => x.DataListName == "Title").Select(x => x.DataListId).FirstOrDefault();
            ViewBag.CareOf = _context.Tb_DataListItem.Where(x => x.DataListId == Careof).OrderBy(x => x.DataListItem).ToList();
            ViewBag.DataListTitle = _context.Tb_DataListItem.Where(x => x.DataListId == Title).OrderBy(x => x.DataListItem).ToList();
            ViewBag.DataListItem = _context.Tb_DataListItem.ToList();
            ViewBag.Count = _context.Tb_PatientRegistration.Count();
            //-------------comment x-rnik
            ////01-27
            //var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
            //    .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
            //    {
            //        TokenNo = Convert.ToInt32(x.TokenNo),
            //        Department = x.Department,
            //        Id = x.Id,
            //        Doctor = x.Doctor,
            //        PatientName = x.Tb_PatientRegistration.Name,
            //        PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
            //        Date = x.Date,
            //        CardNo = x.Tb_PatientRegistration.CardNo
            //    }).OrderByDescending(x => x.Id).FirstOrDefault();

            //if (hospitalVisit != null)
            //{
            //    patientRegisteration.Name = hospitalVisit.PatientName;
            //    patientRegisteration.CardNo = hospitalVisit.CardNo;
            //    patientRegisteration.PatientRegistrationId = Convert.ToInt64(hospitalVisit.PatientRegistrationId);
            //}


            return View(patientRegisteration);

        }
        public IActionResult PrintHospitalVisit()
        {
            var loginUserRole = GetCurrentUserRole(User);
            var loginUserId = GetCurrentUserId(_userManager);
            if (loginUserId == 0)
            {
                return RedirectToAction("LogIn", "Account");
            }
            ViewBag.loginUserId = loginUserId;
            ViewBag.loginUserRole = loginUserRole;

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId).Select(x => new HospitalVisitModel
                {
                    GenerateTokenDoctor = x.GenerateTokenDoctor,
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patData = _context.Tb_PatientRegistration.Where(x => x.CardNo == hospitalVisit.CardNo).Select(x => x).FirstOrDefault();

            if (patData != null)
            {
                hospitalVisit.Surname = patData.Surname;
                hospitalVisit.Address = patData.Address;
                hospitalVisit.CareOf = patData.CareOf;
                hospitalVisit.BloodGroup = patData.BloodGroup;
                hospitalVisit.Age = patData.Age;
                hospitalVisit.Sex = patData.Sex;
                hospitalVisit.FirstAdmissionDate = patData.AdmissionDate;
                hospitalVisit.AgeYMD = GetAgeinYMD(patData.DOB, patData.AdmissionDate);
                hospitalVisit.Religion = patData.Religion;
                hospitalVisit.ContactNo = patData.ContactNumber;

                if (patData.Title != null)
                {
                    hospitalVisit.Title = _context.Tb_DataListItem.Where(x => x.DataListItemId == int.Parse(patData.Title)).Select(x => x.DataListItem).FirstOrDefault();
                }
            }


            return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", hospitalVisit);
        }
        public IActionResult Billing()
        {
            try
            {
                var loginUserRole = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(_userManager);
                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }
                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;

                var data = Convert.ToInt32(HttpContext.Session.GetInt32("userid"));
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                ViewBag.ConsultancyType = _context.Tb_ConsultancyBillData.ToList();
                ViewBag.PatientRegistration = _context.Tb_PatientRegistration.ToList();
                ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
                ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == 11).ToList();

                var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                    {
                        TokenNo = Convert.ToInt32(x.TokenNo),
                        Department = x.Department,
                        Id = x.Id,
                        Doctor = x.Doctor,
                        PatientName = x.Tb_PatientRegistration.Name,
                        Date = x.Date,
                        CardNo = x.Tb_PatientRegistration.CardNo,
                        DepartmentId = x.DepartmentId,
                        DoctorId = x.DoctorId
                    }).OrderByDescending(x => x.Id).FirstOrDefault();

                if (hospitalVisit != null)
                {
                    ViewBag.DepartmentId = _context.Tb_DataListItem.Where(x => x.DataListItem == hospitalVisit.Department).Select(x => x.DataListItemId).LastOrDefault();
                    ViewBag.PatientRegistrationId = _context.Tb_PatientRegistration.Where(x => x.CardNo == hospitalVisit.CardNo).Select(x => x.PatientRegistrationId).LastOrDefault();

                    return View(hospitalVisit);
                }
                else
                    return BadRequest("request is incorrect");

            }
            catch (Exception ex)
            {
                //throw;
                return BadRequest("request is incorrect");
            }
        }


        public IActionResult PrintReport(string id)
        {
            try
            {
                var loginUserRole = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(_userManager);
                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }
                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;
                var data = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.Tb_PatientRegistration.CardNo == id).FirstOrDefault();
                ViewBag.CardNo = id;//_context.Tb_PatientRegistration.Where(x => x.Name == data.PatientName).Select(x => x.CardNo).FirstOrDefault();
                return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", data);
            }
            catch (Exception ex)
            {
                return BadRequest("request is incorrect");
            }

        }
        public IActionResult HospitalVisit()
        {
            try
            {
                var loginUserRole = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(_userManager);
                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }
                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;

                DateTime curDate = DateTime.Now;
                var diffOfDates = endDateTime - curDate;
                if (diffOfDates.Ticks == 0 || diffOfDates.Ticks == 1)
                {
                    FinYear = string.Empty;
                }
                if (FinYear == null || FinYear.Equals(string.Empty))
                {
                    int CurrentYear = curDate.Year;
                    int PreviousYear = (curDate.Year - 1);
                    int NextYear = (curDate.Year + 1);
                    string PreYear = PreviousYear.ToString();
                    string NexYear = NextYear.ToString();
                    string CurYear = CurrentYear.ToString();
                    FinYear = string.Empty;
                    if (curDate.Month > 3)
                    {
                        FinYear = CurYear + "-" + NexYear;
                    }
                    else
                    {
                        FinYear = PreYear + "-" + CurYear;
                    }
                }
                var data = _context.Tb_PatientRegistration.ToList();
                ViewBag.Count = _context.Tb_PatientRegistration.Count();
                var BatchNoList = _context.Tb_DataListItem.Where(x => x.DataListId == 1).OrderBy(x => x.DataListItem).ToList();
                ViewBag.BatchNo = BatchNoList.Where(x => x.DataListItem == FinYear).ToList();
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
                //get Employee
                int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
                ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();
                var patientTyp = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() == "general").FirstOrDefault();

                ViewBag.PatientTypeId = patientTyp != null ? patientTyp.DataListItemId : 0;
                ViewBag.PatientTypeName = patientTyp != null ? patientTyp.DataListItem : ""; ;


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

        public JsonResult GetDoctorsByDepartment(string DepartmentName)
        {
            try
            {
                var Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower() && x.Department.ToLower() == DepartmentName.ToLower()).OrderBy(x => x.Name).ToList();
                return Json(new { Success = true, Message = "Success", Data = Employee });
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message, Data = "" });
            }


        }

        public JsonResult SaveData(Tb_PatientRegistration tb_PatientRegistration)
        {
            try
            {
                var isPatientExist = _context.Tb_PatientRegistration.FirstOrDefault(x => x.CardNo == tb_PatientRegistration.CardNo);

                if (isPatientExist != null)
                {
                    var obj = new Tb_PatientRegistration();

                    // BatchNo & CardNo are already saved in AddHospistalVist flow
                    //isPatientExist.BatchNo = tb_PatientRegistration.BatchNo;
                    //isPatientExist.CardNo = tb_PatientRegistration.CardNo;

                    //isPatientExist.AdmissionDate = DateTime.Now;
                    isPatientExist.Title = tb_PatientRegistration.Title;
                    isPatientExist.Name = string.IsNullOrEmpty(tb_PatientRegistration.Name) ? tb_PatientRegistration.Name
                                                : tb_PatientRegistration.Name.ToUpper();
                    isPatientExist.Surname = string.IsNullOrEmpty(tb_PatientRegistration.Surname) ? tb_PatientRegistration.Surname
                                                : tb_PatientRegistration.Surname.ToUpper();
                    isPatientExist.Age = tb_PatientRegistration.Age;
                    isPatientExist.BloodGroup = string.IsNullOrEmpty(tb_PatientRegistration.BloodGroup) ? tb_PatientRegistration.BloodGroup
                                                : tb_PatientRegistration.BloodGroup.ToUpper();
                    isPatientExist.EmailId = string.IsNullOrEmpty(tb_PatientRegistration.EmailId) ? tb_PatientRegistration.EmailId
                                                : tb_PatientRegistration.EmailId.ToUpper();
                    isPatientExist.ContactPerson = string.IsNullOrEmpty(tb_PatientRegistration.ContactPerson) ? tb_PatientRegistration.ContactPerson
                                                : tb_PatientRegistration.ContactPerson.ToUpper();
                    isPatientExist.ContactNumber = tb_PatientRegistration.ContactNumber;
                    isPatientExist.MaritalStatus = string.IsNullOrEmpty(tb_PatientRegistration.MaritalStatus) ? tb_PatientRegistration.MaritalStatus
                                                : tb_PatientRegistration.MaritalStatus.ToUpper();
                    isPatientExist.Profession = string.IsNullOrEmpty(tb_PatientRegistration.Profession) ? tb_PatientRegistration.Profession
                                                : tb_PatientRegistration.Profession.ToUpper();
                    isPatientExist.PolicyNumber = tb_PatientRegistration.PolicyNumber;
                    isPatientExist.Sex = string.IsNullOrEmpty(tb_PatientRegistration.Sex) ? tb_PatientRegistration.Sex
                                                : tb_PatientRegistration.Sex.ToUpper();
                    isPatientExist.State = tb_PatientRegistration.State;
                    isPatientExist.Tehsil = tb_PatientRegistration.Tehsil;
                    isPatientExist.Village = tb_PatientRegistration.Village;
                    isPatientExist.PancardNumber = tb_PatientRegistration.PancardNumber;
                    isPatientExist.PancardDocumentUpload = tb_PatientRegistration.PancardDocumentUpload;
                    isPatientExist.District = tb_PatientRegistration.District;
                    isPatientExist.Country = tb_PatientRegistration.Country;
                    isPatientExist.City = tb_PatientRegistration.City;
                    isPatientExist.AlternativeNumber = tb_PatientRegistration.AlternativeNumber;
                    isPatientExist.Address = string.IsNullOrEmpty(tb_PatientRegistration.Address) ? tb_PatientRegistration.Address
                                                : tb_PatientRegistration.Address.ToUpper();
                    isPatientExist.AadhaarNumber = tb_PatientRegistration.AadhaarNumber;
                    isPatientExist.AadhaarDocumentUpload = tb_PatientRegistration.AadhaarDocumentUpload;
                    isPatientExist.CompanyName = string.IsNullOrEmpty(tb_PatientRegistration.CompanyName) ? tb_PatientRegistration.CompanyName
                                                : tb_PatientRegistration.CompanyName.ToUpper();
                    isPatientExist.Institution = string.IsNullOrEmpty(tb_PatientRegistration.Institution) ? tb_PatientRegistration.Institution
                                                : tb_PatientRegistration.Institution.ToUpper();
                    isPatientExist.ThumbImpression = tb_PatientRegistration.ThumbImpression;
                    isPatientExist.DOB = tb_PatientRegistration.DOB;
                    isPatientExist.CareOf = string.IsNullOrEmpty(tb_PatientRegistration.CareOf) ? tb_PatientRegistration.CareOf
                                                : tb_PatientRegistration.CareOf.ToUpper();
                    isPatientExist.Religion = string.IsNullOrEmpty(tb_PatientRegistration.Religion) ? tb_PatientRegistration.Religion
                                                : tb_PatientRegistration.Religion.ToUpper();
                    //isPatientExist.RegisteredBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                    isPatientExist.EditedBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                    isPatientExist.EditedOn = DateTime.Now;
                    isPatientExist.Remarks = tb_PatientRegistration.Remarks;
                    _context.SaveChanges();
                    return Json("updated successfully");
                }
                else
                {
                    return Json("Error");
                }

            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        private string GetNewCardNumber(string hospitalCode, IDbContextTransaction transaction)
        {
            string newCardNo = "";

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.CommandText = "GenerateNewCardNumber";

                // Attach the active transaction
                command.Transaction = transaction.GetDbTransaction();

                var hospitalParam = command.CreateParameter();
                hospitalParam.ParameterName = "@HospitalCode";
                hospitalParam.Value = hospitalCode;
                command.Parameters.Add(hospitalParam);

                var newCardParam = command.CreateParameter();
                newCardParam.ParameterName = "@NewCardNo";
                newCardParam.Direction = System.Data.ParameterDirection.Output;
                newCardParam.Size = 100;
                command.Parameters.Add(newCardParam);

                _context.Database.OpenConnection(); // Ensure connection is open
                command.ExecuteNonQuery();

                newCardNo = newCardParam.Value.ToString();
            }

            return newCardNo;
        }



        public ActionResult SaveALLData(Tb_PatientRegistration tb_PatientRegistration, HospitalVisitpatientRegistration data)
        {
            try
            {
                var loginUserRole = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(_userManager);
                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }
                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;

                var dbContextTransaction = _context.Database.BeginTransaction();
                try
                {

                    var obj1 = new Tb_PatientRegistration();
                    obj1.BatchNo = data.BatchNo;
                    //var lastSavedCardNo = _context.Tb_PatientRegistration.Where(x => x.BatchNo == data.BatchNo).OrderByDescending(x => x.PatientRegistrationId).Select(x => x.CardNo).FirstOrDefault();

                    //long cardId = 0;
                    //if (lastSavedCardNo != null && lastSavedCardNo != "")
                    //{
                    //    try
                    //    {
                    //        string[] cardNos = lastSavedCardNo.Trim().Split('/');
                    //        long number;
                    //        bool isParsable;
                    //        if (_configuration.GetValue<string>("Prefix-CardNo") == "MPM")
                    //            isParsable = Int64.TryParse(cardNos[1], out number);
                    //        else
                    //            isParsable = Int64.TryParse(cardNos[2], out number);


                    //        if (isParsable)
                    //            cardId = number;
                    //        else
                    //            throw new Exception();
                    //    }
                    //    catch
                    //    {
                    //        dbContextTransaction.Rollback();
                    //    }
                    //}

                    //cardId = cardId + 1;

                    //if (_configuration.GetValue<string>("Prefix-CardNo") == "MPM")
                    //{
                    //    obj1.CardNo = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"), obj1.BatchNo.Split("-")[0].Substring(data.BatchNo.Split("-")[0].Length - 2), DateTime.Now.Month.ToString("D2"), "/", Convert.ToString(cardId));
                    //}
                    //else
                    //{
                    //    obj1.CardNo = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"),"/", obj1.BatchNo, "/", Convert.ToString(cardId));
                    //}

                    var hospitalCode = _configuration.GetValue<string>("Prefix-CardNo");
                    string newCardNo = GetNewCardNumber(hospitalCode, dbContextTransaction);
                    obj1.CardNo = newCardNo;
                    obj1.AdmissionDate = DateTime.Now;
                    obj1.Name = string.IsNullOrEmpty(data.PatientName) ? data.PatientName : data.PatientName.ToUpper();
                    //obj1.AdmissionDate = data.Date;
                    obj1.InPatient = data.InPatient;
                    obj1.isCancelled = false;
                    obj1.RegisteredBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                    obj1.PatientType = data.PatientType;

                    //----combine---x-rnik
                    obj1.Title = tb_PatientRegistration.Title;
                    obj1.Name = string.IsNullOrEmpty(data.PatientName) ? data.PatientName : data.PatientName.ToUpper();
                    obj1.Surname = string.IsNullOrEmpty(tb_PatientRegistration.Surname) ? tb_PatientRegistration.Surname
                                                : tb_PatientRegistration.Surname.ToUpper();
                    obj1.Age = tb_PatientRegistration.Age;
                    obj1.BloodGroup = string.IsNullOrEmpty(tb_PatientRegistration.BloodGroup) ? tb_PatientRegistration.BloodGroup
                                                : tb_PatientRegistration.BloodGroup.ToUpper();
                    obj1.EmailId = string.IsNullOrEmpty(tb_PatientRegistration.EmailId) ? tb_PatientRegistration.EmailId
                                                : tb_PatientRegistration.EmailId.ToUpper();
                    obj1.ContactPerson = string.IsNullOrEmpty(tb_PatientRegistration.ContactPerson) ? tb_PatientRegistration.ContactPerson
                                                : tb_PatientRegistration.ContactPerson.ToUpper();
                    obj1.ContactNumber = tb_PatientRegistration.ContactNumber;
                    obj1.MaritalStatus = string.IsNullOrEmpty(tb_PatientRegistration.MaritalStatus) ? tb_PatientRegistration.MaritalStatus
                                                : tb_PatientRegistration.MaritalStatus.ToUpper();
                    obj1.Profession = string.IsNullOrEmpty(tb_PatientRegistration.Profession) ? tb_PatientRegistration.Profession
                                                : tb_PatientRegistration.Profession.ToUpper();
                    obj1.PolicyNumber = tb_PatientRegistration.PolicyNumber;
                    obj1.Sex = string.IsNullOrEmpty(tb_PatientRegistration.Sex) ? tb_PatientRegistration.Sex
                                                : tb_PatientRegistration.Sex.ToUpper();
                    obj1.State = tb_PatientRegistration.State;
                    obj1.Tehsil = tb_PatientRegistration.Tehsil;
                    obj1.Village = tb_PatientRegistration.Village;
                    obj1.PancardNumber = tb_PatientRegistration.PancardNumber;
                    obj1.PancardDocumentUpload = tb_PatientRegistration.PancardDocumentUpload;
                    obj1.District = tb_PatientRegistration.District;
                    obj1.Country = tb_PatientRegistration.Country;
                    obj1.City = tb_PatientRegistration.City;
                    obj1.AlternativeNumber = tb_PatientRegistration.AlternativeNumber;
                    obj1.Address = string.IsNullOrEmpty(tb_PatientRegistration.Address) ? tb_PatientRegistration.Address
                                                : tb_PatientRegistration.Address.ToUpper();
                    obj1.AadhaarNumber = tb_PatientRegistration.AadhaarNumber;
                    obj1.AadhaarDocumentUpload = tb_PatientRegistration.AadhaarDocumentUpload;
                    obj1.CompanyName = string.IsNullOrEmpty(tb_PatientRegistration.CompanyName) ? tb_PatientRegistration.CompanyName
                                                : tb_PatientRegistration.CompanyName.ToUpper();
                    obj1.Institution = string.IsNullOrEmpty(tb_PatientRegistration.Institution) ? tb_PatientRegistration.Institution
                                                : tb_PatientRegistration.Institution.ToUpper();
                    obj1.ThumbImpression = tb_PatientRegistration.ThumbImpression;
                    obj1.DOB = tb_PatientRegistration.DOB;
                    obj1.CareOf = string.IsNullOrEmpty(tb_PatientRegistration.CareOf) ? tb_PatientRegistration.CareOf
                                                : tb_PatientRegistration.CareOf.ToUpper();
                    obj1.Religion = string.IsNullOrEmpty(tb_PatientRegistration.Religion) ? tb_PatientRegistration.Religion
                                                : tb_PatientRegistration.Religion.ToUpper();
                    //obj1.RegisteredBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                    obj1.EditedBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                    obj1.EditedOn = DateTime.Now;
                    obj1.Remarks = tb_PatientRegistration.Remarks;
                    //----

                    _context.Tb_PatientRegistration.Add(obj1);
                    _context.SaveChanges();



                    var obj = new Tb_HospitalVisit();
                    var tokenNo = _context.Tb_HospitalVisit.Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Count();
                    obj.TokenNo = (Convert.ToInt32(tokenNo) + 1).ToString();
                    obj.Doctor = data.Doctor;
                    obj.Department = data.Department;
                    obj.UserId = (int)loginUserId;
                    obj.DoctorId = data.DoctorId;
                    obj.DepartmentId = data.DepartmentId; //_context.Tb_DepartmentConfigure.Where(x=>x.StaffId==data.DoctorId).FirstOrDefault().IdNumber;
                    obj.PatientRegistrationId = _context.Tb_PatientRegistration.Where(x => x.CardNo == obj1.CardNo).FirstOrDefault().PatientRegistrationId;// obj1.PatientRegistrationId;

                    obj.Date = DateTime.Now;
                    obj.IsActive = true;
                    obj.PatientType = data.PatientType;
                    obj.PaymentMode = data.PaymentMode;

                    var generateToken = new List<int>();
                    if (data.PatientName != null && data.PatientName != string.Empty)
                    {
                        generateToken = _context.Tb_HospitalVisit.Where(x => x.Date.Date == Convert.ToDateTime(data.Date) && x.Doctor.ToLower() == data.Doctor.ToLower() && x.GenerateTokenDoctor != null).Select(x => int.Parse(x.GenerateTokenDoctor)).ToList();

                    }
                    else
                    {
                        generateToken = _context.Tb_HospitalVisit.Where(x => x.Date == Convert.ToDateTime(data.Date) && x.Doctor.ToLower() == data.Doctor.ToLower() && x.GenerateTokenDoctor != null).Select(x => int.Parse(x.GenerateTokenDoctor)).ToList();

                    }

                    var availableToken = Enumerable.Range(1, 5000).Except(generateToken);


                    obj.GenerateTokenDoctor = obj1.InPatient ? null : availableToken.Min().ToString();

                    _context.Tb_HospitalVisit.Add(obj);
                    _context.SaveChanges();
                    dbContextTransaction.Commit();
                    dbContextTransaction = null;
                    var consultancyBill = new Tb_ConsultancyBill();

                    consultancyBill.UserId = loginUserId;
                    consultancyBill.HospitalVisitId = obj.Id;
                    consultancyBill.BillDate = obj.Date;
                    if (obj.PatientRegistrationId.HasValue)
                        consultancyBill.PatientRegistrationId = obj.PatientRegistrationId.Value;
                    var totalAmount = data.Amount != null ? data.Amount.Value : 0;
                    consultancyBill.TotalAmount = totalAmount;
                    var receivedAmountValue = data.ReceivedAmount != null ? data.ReceivedAmount.Value : 0;
                    consultancyBill.ReceivedAmount = receivedAmountValue;
                    var dueAmount = data.DueAmt != null ? data.DueAmt.Value : 0;
                    consultancyBill.DueAmount = dueAmount;
                    consultancyBill.ConsultancyBillDataId = data?.ConsultancyDataId.Value ?? 0;
                    _context.Tb_ConsultancyBill.Add(consultancyBill);
                    _context.SaveChanges();

                    //-----
                    var patientRegisteration = new Tb_PatientRegistration();
                    //return Json("Data Inserted for UHID : " + Environment.NewLine + "Redirecting to home!!!");//obj
                    return Json(obj1.CardNo + "," + obj.PatientRegistrationId+","+obj.Id);

                    //-

                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    dbContextTransaction = null;
                }
                return Json("Data Not Saved" + Environment.NewLine + "Please try again!!!");
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public ActionResult AddHospitalVisit(HospitalVisitpatientRegistration data)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                var loginUserRole = GetCurrentUserRole(User);
                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;

                string message = "";

                using (var connection = _context.Database.GetDbConnection())
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "AddHospitalVisit";
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add(new SqlParameter("@HospitalCode", _configuration.GetValue<string>("Prefix-CardNo") ?? ""));
                        command.Parameters.Add(new SqlParameter("@PatientName", data.PatientName ?? ""));
                        command.Parameters.Add(new SqlParameter("@InPatient", data.InPatient));
                        command.Parameters.Add(new SqlParameter("@PatientType", data.PatientType));
                        command.Parameters.Add(new SqlParameter("@Doctor", data.Doctor ?? ""));
                        command.Parameters.Add(new SqlParameter("@DoctorId", data.DoctorId));
                        command.Parameters.Add(new SqlParameter("@Department", data.Department ?? ""));
                        command.Parameters.Add(new SqlParameter("@DepartmentId", data.DepartmentId));
                        command.Parameters.Add(new SqlParameter("@PaymentMode", data.PaymentMode ?? ""));
                        command.Parameters.Add(new SqlParameter("@Amount", data.Amount ?? 0));
                        command.Parameters.Add(new SqlParameter("@ReceivedAmount", data.ReceivedAmount ?? 0));
                        command.Parameters.Add(new SqlParameter("@DueAmount", data.DueAmt ?? 0));
                        command.Parameters.Add(new SqlParameter("@ConsultancyDataId", data.ConsultancyDataId ?? 0));
                        command.Parameters.Add(new SqlParameter("@UserId", loginUserId));

                        var messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 500)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(messageParam);

                        command.ExecuteNonQuery();
                        message = messageParam.Value.ToString();
                    }
                }

                return Json(message);
            }
            catch (Exception ex)
            {
                return Json("An error occurred. Please try again.");
            }
        }

        //public ActionResult AddHospitalVisit(HospitalVisitpatientRegistration data)
        //{
        //    try
        //    {
        //        var loginUserRole = GetCurrentUserRole(User);
        //        var loginUserId = GetCurrentUserId(_userManager);
        //        if (loginUserId == 0)
        //        {
        //            return RedirectToAction("LogIn", "Account");
        //        }
        //        ViewBag.loginUserId = loginUserId;
        //        ViewBag.loginUserRole = loginUserRole;

        //        var dbContextTransaction = _context.Database.BeginTransaction();
        //        try
        //        {
        //            //DateTime startDateTime = DateTime.Today; //Today at 00:00:00
        //            //DateTime endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59

        //            var obj1 = new Tb_PatientRegistration();
        //            obj1.BatchNo = data.BatchNo;
        //            //var totalPatientCount = _context.Tb_PatientRegistration.Count();
        //            var lastSavedCardNo = _context.Tb_PatientRegistration.Where(x => x.BatchNo == data.BatchNo).OrderByDescending(x => x.PatientRegistrationId).Select(x => x.CardNo).FirstOrDefault();
        //            // var tokenNo = _context.Tb_HospitalVisit.Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Count();
        //            long cardId = 0;
        //            if (lastSavedCardNo != null && lastSavedCardNo != "")
        //            {
        //                try
        //                {
        //                    string[] cardNos = lastSavedCardNo.Trim().Split('/');
        //                    long number;

        //                    bool isParsable = Int64.TryParse(cardNos[1], out number);

        //                    if (isParsable)
        //                        cardId = number;
        //                    else
        //                        throw new Exception();
        //                }
        //                catch
        //                {
        //                    dbContextTransaction.Rollback();
        //                }
        //            }

        //            cardId = cardId + 1;
        //            /*  obj1.CardNo = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"), obj1.BatchNo.Substring(data.BatchNo.Length - 2), DateTime.Now.Month.ToString("D2"), "/", Convert.ToString(cardId)); */


        //            //obj1.CardNo = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"), obj1.BatchNo.Split("-")[0].Substring(data.BatchNo.Split("-")[0].Length - 2), DateTime.Now.Month.ToString("D2"), "/", Convert.ToString(cardId));

        //            if (_configuration.GetValue<string>("Prefix-CardNo") == "MPM")
        //            {
        //                obj1.CardNo = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"), obj1.BatchNo.Split("-")[0].Substring(data.BatchNo.Split("-")[0].Length - 2), DateTime.Now.Month.ToString("D2"), "/", Convert.ToString(cardId));
        //            }
        //            else
        //            {
        //                obj1.CardNo = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"), "/", obj1.BatchNo, "/", Convert.ToString(cardId));
        //            }






        //            obj1.AdmissionDate = DateTime.Now;
        //            obj1.Name = string.IsNullOrEmpty(data.PatientName) ? data.PatientName : data.PatientName.ToUpper();
        //            //obj1.AdmissionDate = data.Date;
        //            obj1.InPatient = data.InPatient;
        //            obj1.isCancelled = false;
        //            obj1.RegisteredBy = User.Identities.Select(x => x.Name).FirstOrDefault();
        //            obj1.PatientType = data.PatientType;
        //            _context.Tb_PatientRegistration.Add(obj1);
        //            _context.SaveChanges();



        //            var obj = new Tb_HospitalVisit();
        //            var tokenNo = _context.Tb_HospitalVisit.Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Count();
        //            obj.TokenNo = (Convert.ToInt32(tokenNo) + 1).ToString();
        //            obj.Doctor = data.Doctor;
        //            obj.Department = data.Department;
        //            obj.UserId = (int)loginUserId;
        //            obj.DoctorId = data.DoctorId;
        //            obj.DepartmentId = data.DepartmentId;
        //            obj.PatientRegistrationId = obj1.PatientRegistrationId;
        //            obj.Date = DateTime.Now;
        //            obj.IsActive = true;
        //            obj.PatientType = data.PatientType;
        //            obj.PaymentMode = data.PaymentMode;

        //            var generateToken = new List<int>();
        //            if (data.PatientName != null && data.PatientName != string.Empty)
        //            {
        //                generateToken = _context.Tb_HospitalVisit.Where(x => x.Date.Date == Convert.ToDateTime(data.Date) && x.Doctor.ToLower() == data.Doctor.ToLower() && x.GenerateTokenDoctor != null).Select(x => int.Parse(x.GenerateTokenDoctor)).ToList();

        //            }
        //            else
        //            {
        //                generateToken = _context.Tb_HospitalVisit.Where(x => x.Date == Convert.ToDateTime(data.Date) && x.Doctor.ToLower() == data.Doctor.ToLower() && x.GenerateTokenDoctor != null).Select(x => int.Parse(x.GenerateTokenDoctor)).ToList();

        //            }

        //            var availableToken = Enumerable.Range(1, 5000).Except(generateToken);


        //            obj.GenerateTokenDoctor = obj1.InPatient ? null : availableToken.Min().ToString();

        //            _context.Tb_HospitalVisit.Add(obj);
        //            _context.SaveChanges();
        //            dbContextTransaction.Commit();
        //            dbContextTransaction = null;

        //            //
        //            var consultancyBill = new Tb_ConsultancyBill();

        //            //consultancyBill.ReturnUserId = loginUserId;
        //            consultancyBill.UserId = loginUserId;
        //            consultancyBill.HospitalVisitId = obj.Id;
        //            consultancyBill.BillDate = obj.Date;
        //            if (obj.PatientRegistrationId.HasValue)
        //                consultancyBill.PatientRegistrationId = obj.PatientRegistrationId.Value;
        //            //consultancyBill.ReturnDatetime = DateTime.Now;
        //            //consultancyBill.ReturnAmount = 0;
        //            var totalAmount = data.Amount != null ? data.Amount.Value : 0;
        //            consultancyBill.TotalAmount = totalAmount;
        //            var receivedAmountValue = data.ReceivedAmount != null ? data.ReceivedAmount.Value : 0;
        //            consultancyBill.ReceivedAmount = receivedAmountValue;
        //            var dueAmount = data.DueAmt != null ? data.DueAmt.Value : 0;
        //            consultancyBill.DueAmount = dueAmount;
        //            consultancyBill.ConsultancyBillDataId = data?.ConsultancyDataId.Value ?? 0;
        //            //getLastHospitalVisit.IsActive = false;
        //            _context.Tb_ConsultancyBill.Add(consultancyBill);
        //            _context.SaveChanges();


        //            ///

        //            //consultancyBill.UserId = (int)loginUserId;
        //            ////getLastHospitalVisit.IsActive = true;

        //            //_context.Tb_ConsultancyBill.Add(consultancyBill);


        //            return Json("Data Saved Successfully" + Environment.NewLine + "Patient UHID: " + obj1.CardNo);
        //        }
        //        catch (Exception ex)
        //        {
        //            dbContextTransaction.Rollback();
        //            dbContextTransaction = null;
        //        }
        //        return Json("Data Not Saved" + Environment.NewLine + "Please try again!!!");
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }

        //}

        //--xrnik
        public JsonResult GetDataToPrintHospitalVisit(string Id)
        {
            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.PatientRegistrationId.ToString() == Id).Select(x => new HospitalVisitReportData
                {
                    GenerateTokenDoctor = x.GenerateTokenDoctor,
                    Department = x.Department,
                    Id = x.Id.ToString(),
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    Date = x.Date.ToString(),
                    CardNo = x.Tb_PatientRegistration.CardNo,
                    Address = x.Tb_PatientRegistration.Address,
                    // Title_CareOf = x.Tb_PatientRegistration.Title + " " + x.Tb_PatientRegistration.CareOf,
                    Title_CareOf = x.Tb_PatientRegistration.CareOf,
                    Sex = x.Tb_PatientRegistration.Sex,
                    AgeYMD = GetAgeinYMD(x.Tb_PatientRegistration.DOB, x.Date),
                    ContactNo = x.Tb_PatientRegistration.ContactNumber
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            //if (hospitalVisit.TitleId != null)
            //{
            //    hospitalVisit.Title = _context.Tb_DataListItem
            //        .Where(x => x.DataListItemId == int.Parse(hospitalVisit.TitleId))
            //        .Select(x => x.DataListItem).FirstOrDefault();
            //}
            hospitalVisit.AgeYMD = hospitalVisit.AgeYMD.ToLower()
                                         .Replace("years", "Y").Replace("year", "Y")
                                         .Replace("months", "M").Replace("month", "M")
                                         .Replace("days", "D").Replace("day", "D");


            return Json(hospitalVisit);

        }
        public JsonResult GetDataListItemTest(string Id)
        {
            try
            {
                //return Json(new { Id = 1, PatientName = "rahuk"});
                // var data = _context.Tb_PatientRegistration.FirstOrDefault(); 
                //var data = "reaaaaaaaaaaaaaaaaaaaaaaaa";
                var data = new { Name = "Rahul" };
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
        //---xrnik

        public JsonResult GetDataListItem(string CardNo)
        {
            try
            {
                var obj = _context.Tb_PatientRegistration.FirstOrDefault(x => x.CardNo == CardNo); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }

        public void UpdateListItems()
        {
            try
            {
                ViewBag.BatchNo = _context.Tb_DataListItem.Where(x => x.DataListId == 1).OrderBy(x => x.DataListItem).ToList();
                ViewBag.District = _context.Tb_DataListItem.Where(x => x.DataListId == 2).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Country = _context.Tb_DataListItem.Where(x => x.DataListId == 3).OrderBy(x => x.DataListItem).ToList();
                ViewBag.State = _context.Tb_DataListItem.Where(x => x.DataListId == 4).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Tehsil = _context.Tb_DataListItem.Where(x => x.DataListId == 5).OrderBy(x => x.DataListItem).ToList();
                ViewBag.City = _context.Tb_DataListItem.Where(x => x.DataListId == 6).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Village = _context.Tb_DataListItem.Where(x => x.DataListId == 7).OrderBy(x => x.DataListItem).ToList();
            }
            catch (Exception ex)
            {

            }
        }
        public JsonResult SaveInstitute(string name)
        {
            try
            {
                if (name != null && name != string.Empty)
                {
                    var institute = new Tb_Institution();
                    institute.InstituteName = name;
                    _context.Tb_Institution.Add(institute);
                    _context.SaveChanges();
                    return Json("Created Successfully");
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public JsonResult SaveInsurance(string name)
        {
            try
            {
                if (name != null && name != string.Empty)
                {
                    var insurance = new Tb_Insurance();
                    insurance.InsuranceName = name;
                    _context.Tb_Insurance.Add(insurance);
                    _context.SaveChanges();
                    return Json("Created Successfully");
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public JsonResult GetStaffByContactNo(string ContactNo)
        {
            if (ContactNo != "" || ContactNo != null)
            {
                var result = _context.Tb_Staff.Where(x => x.PhoneNumber == ContactNo).FirstOrDefault();
                return Json(result);
            }

            return Json("");
        }

        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public ActionResult EditPatientRegistration(long id)
        {
            try
            {
                var patientRegistration = _context.Tb_PatientRegistration
                    .Where(x => x.PatientRegistrationId == id)
                    .Select(x => x)
                    .FirstOrDefault();

                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                ViewBag.Institution = _context.Tb_Institution.ToList();
                ViewBag.Insurance = _context.Tb_Insurance.ToList();
                ViewBag.BatchNo = _context.Tb_DataListItem.Where(x => x.DataListId == 1).OrderBy(x => x.DataListItem).ToList();
                ViewBag.District = _context.Tb_DataListItem.Where(x => x.DataListId == 2).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Country = _context.Tb_DataListItem.Where(x => x.DataListId == 3).OrderBy(x => x.DataListItem).ToList();
                ViewBag.State = _context.Tb_DataListItem.Where(x => x.DataListId == 4).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Tehsil = _context.Tb_DataListItem.Where(x => x.DataListId == 5).OrderBy(x => x.DataListItem).ToList();
                ViewBag.City = _context.Tb_DataListItem.Where(x => x.DataListId == 6).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Village = _context.Tb_DataListItem.Where(x => x.DataListId == 7).OrderBy(x => x.DataListItem).ToList();
                ViewBag.PatientRegistration = _context.Tb_PatientRegistration.ToList();
                ViewBag.DataListDistrict = _context.Tb_DataList.Where(x => x.DataListName == "District").ToList();
                ViewBag.DataListState = _context.Tb_DataList.Where(x => x.DataListName == "State").ToList();
                ViewBag.DataListVillage = _context.Tb_DataList.Where(x => x.DataListName == "Village").ToList();
                ViewBag.DataListCity = _context.Tb_DataList.Where(x => x.DataListName == "City").ToList();
                ViewBag.DataListCountry = _context.Tb_DataList.Where(x => x.DataListName == "Country").ToList();
                ViewBag.DataListTehsil = _context.Tb_DataList.Where(x => x.DataListName == "Tehsil").ToList();
                var Careof = _context.Tb_DataList.Where(x => x.DataListName == "careoftitle").Select(x => x.DataListId).FirstOrDefault();
                var Title = _context.Tb_DataList.Where(x => x.DataListName == "Title").Select(x => x.DataListId).FirstOrDefault();
                ViewBag.CareOf = _context.Tb_DataListItem.Where(x => x.DataListId == Careof).OrderBy(x => x.DataListItem).ToList();
                ViewBag.DataListTitle = _context.Tb_DataListItem.Where(x => x.DataListId == Title).OrderBy(x => x.DataListItem).ToList();
               // ViewBag.DataListTitle = _context.Tb_DataListItem.Where(x => x.DataListId == 15).OrderBy(x => x.DataListItem).ToList();
                ViewBag.DataListItem = _context.Tb_DataListItem.ToList();

                return View(patientRegistration);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        private string ExtractCareOfNameFromPrefixList(string rawValue, List<string> prefixes)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
                return "";

            foreach (var prefix in prefixes)
            {
                if (rawValue.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return rawValue.Substring(prefix.Length).Trim();
                }
            }

            return rawValue.Trim(); // no matching prefix found
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public bool DeletePatient(long id)
        {
            try
            {
                var patientRegistration = _context.Tb_PatientRegistration
                    .Where(x => x.PatientRegistrationId == id)
                    .Select(x => x)
                    .FirstOrDefault();
                patientRegistration.isCancelled = true;
                patientRegistration.CancelledBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                patientRegistration.CancelledOn = DateTime.Now;
                _context.Entry(patientRegistration).State = EntityState.Modified;
                //_context.Tb_PatientRegistration.Remove(patientRegistration);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public class HospitalVisitpatientRegistration
        {
            public string BatchNo { get; set; }
            public string CardNo { get; set; }
            public string TokenNo { get; set; }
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
            public bool InPatient { get; set; }
            public long DepartmentId { get; set; }
            public long DoctorId { get; set; }
            public int? PatientType { get; set; }
            public double? Amount { get; set; }
            public double? ReceivedAmount { get; set; }
            public double? DueAmt { get; set; }
            public int? ConsultancyDataId { get; set; }
            public string PaymentMode { get; set; }
        }
    }

    public class HospitalVisitModel
    {
        //public int OPD { get; set; }
        public string CardNo { get; set; }
        public long TokenNo { get; set; }
        public long Id { get; set; }
        public long? PatientRegistrationId { get; set; }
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
        public string Address { get; set; }
        public DateTime FirstAdmissionDate { get; set; }
        public string AgeYMD { get; set; }
        public string Religion { get; set; }
        public string ContactNo { get; set; }
        public long? DepartmentId { get; set; }
        public long? DoctorId { get; set; }
        public List<Departments> department { get; set; }
        public List<Departments> doctors { get; set; }
    }
}