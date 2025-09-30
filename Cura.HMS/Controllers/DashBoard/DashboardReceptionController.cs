using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using static Cura.HMS.Controllers.InvestigationController;

namespace Cura.HMS.Controllers.DashBoard
{
    public class DashboardReceptionController : BaseHMSController
    {
        public UserManager<ApplicationUser> Usermanager { get; }
        public SignInManager<ApplicationUser> SignInManager { get; }
        private readonly CuraDbContext _context;
        public IHostingEnvironment Environment { get; }
        public IConfiguration Configuration { get; }


        public DashboardReceptionController(UserManager<ApplicationUser> usermanager,
            SignInManager<ApplicationUser> signInManager, CuraDbContext context, IHostingEnvironment _environment, IConfiguration _configuration)
        {
            Usermanager = usermanager;
            SignInManager = signInManager;
            _context = context;
            Environment = _environment;
            Configuration = _configuration;
        }
        public JsonResult SaveLabDetails(string strLabInvestigation, string strLabInvestigationDetails, string strNonPmhPatient, bool isNonPmhPatient, string BillNo)
        {
            int? oldInvestigaation = 0;
            try
            {
                var loginUserRole = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(Usermanager);

                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;
                var currentDate = DateTime.Now;

                var labInvestigation = new Tb_LabInvestigation();
                var labInvestigationDetails = new List<Tb_LabInvestigationDetails>();
                var nonPmhPatient = new Tb_NonHospitalPatient();

                labInvestigationDetails = JsonConvert.DeserializeObject<List<Tb_LabInvestigationDetails>>(strLabInvestigationDetails);

                if (isNonPmhPatient)
                {
                    labInvestigation = JsonConvert.DeserializeObject<Tb_LabInvestigation>(strLabInvestigation);
                    //nonPmhPatient = _context.Tb_NonHospitalPatient.FirstOrDefault();
                    //nonPmhPatient = JsonConvert.DeserializeObject<Tb_NonHospitalPatient>(strNonPmhPatient);
                    //nonPmhPatient.Date = currentDate;
                    //_context.Tb_NonHospitalPatient.Add(nonPmhPatient);
                    //_context.SaveChanges();

                    labInvestigation.Date = currentDate;
                    labInvestigation.UserId = loginUserId;
                    labInvestigation.Doctor = labInvestigation.Doctor;
                    labInvestigation.IsActive = true;
                    labInvestigation.NonPMHPatientId = Convert.ToInt32(labInvestigation.NonPMHPatientId);

                    _context.Tb_LabInvestigation.Add(labInvestigation);
                    _context.SaveChanges();

                    labInvestigationDetails.ForEach(x => x.LabInvestigationId = labInvestigation.LabInvestigationId);
                    _context.Tb_LabInvestigationDetails.AddRange(labInvestigationDetails);
                    _context.SaveChanges();

                    var bill = _context.Tb_LabBills.Where(x => x.BillNumber == BillNo).First();
                    oldInvestigaation = bill.LabInvestigationId;
                    bill.LabInvestigationId = Convert.ToInt16(labInvestigation.LabInvestigationId);
                    bill.ReportStatus = "Completed";
                    bill.EditedUserId = loginUserId;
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
                    foreach (var x in labInvestigationDetails)
                    {
                        if (x.Result != "" && x.Result != null)
                        {
                            _context.Tb_LabInvestigationDetails.AddRange(x);
                        }
                    }
                    if (_context.Tb_LabInvestigationDetails != null)
                    {
                        _context.SaveChanges();
                        var bill = _context.Tb_LabBills.Where(x => x.BillNumber == BillNo).First();
                        oldInvestigaation = bill.LabInvestigationId;
                        bill.LabInvestigationId = (int)(labInvestigation.LabInvestigationId);
                        bill.ReportStatus = "Completed";
                        bill.EditedUserId = loginUserId;
                        _context.SaveChanges();
                    }
                    else
                    {
                        return Json(new
                        {
                            message = "Not saved, Please retry again"
                            //id = labInvestigation.LabInvestigationId
                        });
                    }
                }

                return Json(new
                {
                    message = "Saved Successfully",
                    id = labInvestigation.LabInvestigationId,
                    OldId = oldInvestigaation
                });

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetText(string index, string normalvalue)
        {
            if (index != "0" && normalvalue!=null)
            {
                var list = normalvalue.Split("|");
                if (list.Length > 1)
                {
                    foreach (var item in list)
                    {
                        var temp = item.Split("_");
                        if (temp[0].Trim() == index.Trim())
                        {
                            return temp[1].ToString();
                        }
                    }
                }
            }
            return normalvalue;
        }
        public IActionResult PrintLabReport(string Billno, int Id, int OldId)
        {
            try
            {
                if (Billno != "null")
                {
                    var id = _context.Tb_LabBills.Where(x => x.BillNumber == Billno).Select(x => x.LabInvestigationId).SingleOrDefault();
                    if (id == null)
                    {
                        return Json("Please edit the report first.");
                    }
                    Id = Convert.ToInt32(id);
                }
               
                    var data = _context.Tb_LabInvestigation
                        .Include(x => x.Tb_LabInvestigationDetails)
                        .Include(x => x.Tb_PatientRegistration)
                        .Include(x => x.Tb_NonPMHPatient)
                        .Where(x => x.LabInvestigationId == Id)
                        .Select(x => x).FirstOrDefault();
                    var abd = new List<Tb_LabInvestigationDetails>();
                    try
                    {

                        foreach (var item in data.Tb_LabInvestigationDetails)
                        {
                            var temp = _context.Tb_LabInvestigationDetails.Where(x => (x.InvestigationDataId == item.InvestigationDataId && x.LabInvestigationId == item.LabInvestigationId)
                            || x.LabInvestigationId == OldId).FirstOrDefault();
                            if (temp != null)
                            {
                                if (item.Result == temp.Result)
                                {
                                    abd.Add(item);
                                    continue;
                                }
                            }
                            else
                            {
                                var temp1 = _context.Tb_InvestigationDataList.Where(x => x.InvestigationDataId == item.InvestigationDataId && x.NegativeValue != item.Result).FirstOrDefault();
                                if (temp1 != null)
                                {
                                    abd.Add(item);
                                }

                            }

                        }
                    }
                    catch (Exception ex)
                    {

                        //throw;
                    }


                    var result = new PatientLabDetails();
                    result.Tb_PatientRegistration = data.Tb_PatientRegistration;
                    result.Tb_NonPMHPatient = data.Tb_NonPMHPatient;
                    result.Doctor = data.Doctor;
                    result.Department = data.Department;
                    result.Date = data.Date.ToString("dd/MM/yyyy");


                    var labResult = (from l in abd
                                     join d in _context.Tb_InvestigationDataList.Include(x => x.Tb_InvestigationCategory) on l.InvestigationDataId equals d.InvestigationDataId
                                     select new InvestigationSubList()
                                     {
                                         InvestigationSubListId = d.InvestigationDataId,
                                         InvestigationSubListName = d.InvestigationListItem,
                                         NormalValue = d.NormalValue ?? "",
                                         Result = l.Result,
                                         Unit = d.Unit,
                                         InvestigationListId = d.InvestigationListId,
                                         CategoryName = d.Tb_InvestigationCategory.InvestigationCategoryName,
                                         EditedNormalValue = GetText(l.NormalValue, d.NormalValue),
                                     }).GroupBy(x => x.InvestigationListId).ToList();

                    var investigationList = new List<InvestigationList>();
                    string remark = string.Empty;
                    string Desc = string.Empty;
                    foreach (var item in labResult)
                    {
                        var obj = new InvestigationList();
                        obj.InvestigationListName = _context.Tb_InvestigationData
                            .Where(x => x.InvestigationListId == item.Key)
                            .Select(x => x.InvestigationListName).FirstOrDefault();
                        obj.InvestigationListId = item.Key;
                    if (string.IsNullOrEmpty(remark))
                    {
                        var ret = (from a in _context.Tb_InvestigationDataRemark
                                   where a.InvestigationListId == item.Key
                                   select new
                                   {
                                       a.InvestigationTestRemark,
                                       a.Description
                                   }).FirstOrDefault();
                        if (ret != null)
                        {
                            remark = ret.InvestigationTestRemark;
                            Desc = ret.Description;
                        }
                    }
                        obj.InvestigationSubLists = item
                           .Select(x => new InvestigationSubList()
                           {
                               InvestigationSubListId = x.InvestigationSubListId,
                               InvestigationSubListName = x.InvestigationSubListName,
                               NormalValue = x.EditedNormalValue,
                               Result = x.Result,
                               Unit = x.Unit,
                               CategoryName = x.CategoryName
                           }).OrderBy(x => x.CategoryName).OrderBy(x => x.InvestigationSubListId).ToList();

                        investigationList.Add(obj);
                    }
                    result.InvestigationLists = investigationList;

                    var data1 = _context.Tb_LabInvestigation
                       .Include(x => x.Tb_LabInvestigationDetails)
                       .Include(x => x.Tb_PatientRegistration)
                       .Include(x => x.Tb_NonPMHPatient)
                       .Where(x => x.LabInvestigationId == Id)
                       .Select(x => x).FirstOrDefault();

                    var result1 = new PatientLabDetails();
                    result1.Tb_PatientRegistration = data1.Tb_PatientRegistration;
                    result1.Tb_NonPMHPatient = data1.Tb_NonPMHPatient;
                    result1.Doctor = data1.Doctor;
                    result1.Department = data1.Department;
                    result1.Date = data1.Date.ToString("dd/MM/yyyy");

                    result.PatientLabDetail = result1;

                    string patientName = result.Tb_PatientRegistration != null ? "\"" + result.Tb_PatientRegistration.Name + "\"" : "\"" + result.Tb_NonPMHPatient.Name + "\"";
                    string patientId = result.Tb_PatientRegistration != null ? "\"" + result.Tb_PatientRegistration.CardNo + "\"" : "\"" + result.Tb_NonPMHPatient.UHID + "\"";
                    string header = "Uhid:" + patientId;
                    //var CustomSwitches = $" --header-spacing 10 --header-html \"{Url.Action("PrintHeader", "DashboardReception", new { Id = Id }, "https")}\" --footer-html \"{Url.Action("PrintFooter", "DashboardReception", new { area = "" }, "https")}\"";
                    result.Remark = remark;
                    result.Desc = Desc;
                //string footer = $"  --footer-right \"Pathology\"";
                //CustomSwitches = CustomSwitches + footer;
                return new Rotativa.AspNetCore.ViewAsPdf("PrintLabReport", result)
                    {
                        //CustomSwitches = CustomSwitches
                    };


                }
           
            catch (Exception ex)
            {
                return Json(ex.InnerException);
            }

        }
        [AllowAnonymous]
        public ActionResult PrintFooter()
        {
            //var loginUserRole = GetCurrentUserRole(User);
            //var loginUserId = GetCurrentUserId(_userManager);
            //if (loginUserId == 0)
            //{
            //    return RedirectToAction("LogIn", "Account");
            //}
            //ViewBag.loginUserId = loginUserId;
            //ViewBag.loginUserRole = loginUserRole;
            return View();
        }
        [AllowAnonymous]
        public ActionResult PrintHeader(long Id)
        {
            //var loginUserRole = GetCurrentUserRole(User);
            //var loginUserId = GetCurrentUserId(_userManager);
            //if (loginUserId == 0)
            //{
            //    return RedirectToAction("LogIn", "Account");
            //}
            //ViewBag.loginUserId = loginUserId;
            //ViewBag.loginUserRole = loginUserRole;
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
        public IActionResult Index(string page)
        {
            var loginUserId = GetCurrentUserId(Usermanager);
            var loginUserRole = GetCurrentUserRole(User);

            var loginUserRoles = (from u in _context.Users
                                  join ur in _context.UserRoles on u.Id equals ur.UserId
                                  join r in _context.Roles on ur.RoleId equals r.Id
                                  where u.Id == loginUserId
                                  select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            ViewBag.DepartmentList = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Department".Trim().ToLower()).ToList();
            if ((loginUserRole.Equals("HR")) || (loginUserRole.Equals("Admin") && page == "HR"))
            {
                var deptCounts = _context.Tb_DepartmentConfigure
                            .GroupBy(n => n.Designation)
                            .Select(n => new
                            {
                                DepartmentName = n.Key,
                                DeptCount = n.Count()
                            }
                            ).OrderBy(n => n.DepartmentName).ToList();

                var joinByMonth = _context.Tb_Staff
                                .OrderBy(x => x.DateOfJoining.Month)
                                .GroupBy(x => x.DateOfJoining.ToString("MMM"))
                                .Select(x => new
                                {
                                    MonthName = x.Key,
                                    joinCount = x.Count()
                                }).ToList();
                ViewBag.DeptLabel = deptCounts.Select(x => x.DepartmentName.ToUpper()).ToArray();
                ViewBag.DeptCount = deptCounts.Select(x => x.DeptCount).ToArray();
                ViewBag.joinMonth = joinByMonth.Select(x => x.MonthName.ToUpper()).ToArray();
                ViewBag.joinedSaff = joinByMonth.Select(x => x.joinCount).ToArray();

            }
            if (page != null && (loginUserRole.Equals("Admin") || loginUserRoles.role.Equals("SuperAdmin")))
            {
                if (page == "Lab")
                {
                    ViewBag.Page = "Lab";
                }
                if (page == "HR")
                {
                    ViewBag.Page = "HR";
                }
                if (page == "Pharmacy")
                {
                    ViewBag.Page = "Pharmacy";
                }
                if (page == "Reception")
                {
                    ViewBag.Page = "Reception";
                }
            }

            if (!loginUserRoles.role.Equals("SuperAdmin") && !loginUserRoles.role.Equals("Admin"))
            {
                var Dashboard = (from a in _context.Tb_RolePermissions
                                 join b in _context.Tb_Modules on a.DashboardId equals b.ModuleId
                                 where a.RoleId == loginUserRoles.RoleId
                                 select b.ModuleName).FirstOrDefault();
                ViewBag.Page = Dashboard;
            }

            //Pharmacy
            //if (loginUserRoles.role.ToLower().Trim().Equals("MPM Pharmacists".Trim().ToLower()) || loginUserRoles.role.ToLower().Trim().Equals("MPM Hospital Pharmacists".Trim().ToLower())|| loginUserRoles.role.ToLower().Trim().Equals("SuperAdmin".Trim().ToLower()))
            //{
            //    var Dashboard = (from a in _context.Tb_RolePermissions
            //                     join b in _context.Tb_Modules on a.DashboardId equals b.ModuleId
            //                     where a.RoleId == loginUserRoles.RoleId
            //                     select b.ModuleName).FirstOrDefault();
            //    ViewBag.Page = Dashboard;
            //}

            var result = (from a in _context.Tb_Modules
                          join b in _context.Tb_ModuleItems on a.ModuleId equals b.ModuleId
                          join c in _context.Tb_RolePermissions on b.ModuleItemId equals c.SubModuleId
                          where c.RoleId == loginUserRoles.RoleId
                          select new RolePermissionModel
                          {
                              ModuleName = a.ModuleName,
                              ItemName = b.ItemName,
                              Create = c.Create,
                              Edit = c.Edit,
                              Delete = c.Delete,
                              View = c.View
                          }).ToList();

            //var siteBarPermission = (from a in _context.Tb_LeftSideMenusSubItems
            //                         join c in _context.Tb_RolePermissions on a.LeftMenuId equals c.MenuId
            //                         where c.RoleId == loginUserRoles.RoleId
            //                         select new MenuRolePermissionModel
            //                         {
            //                             SubMenuName = a.SubItemName,
            //                             Path = a.Path,
            //                             Create = c.Create,
            //                             Edit = c.Edit,
            //                             Delete = c.Delete,
            //                             View = c.View
            //                         }).ToList();

            //ViewBag.MenuPermission = siteBarPermission;

            return View(result);
        }


        public IActionResult PrintLabTestBill(string BillNo)
        {
            var pr = new PrintLabBillModel();
            var list = (from a1 in _context.Tb_LabBillItem
                        join b in _context.Tb_LabBills on a1.LabBillId equals b.LabBillId
                        join c in _context.Tb_InvestigationData on a1.TestId equals c.InvestigationListId
                        where b.BillNumber == BillNo
                        select new { c.InvestigationListName, c.InvestigationListId }).ToList();
            var listofids = list.Select(x => x.InvestigationListId).ToArray();

            var investigationList = _context.Tb_InvestigationData
                    .Where(x => listofids.ToList().Contains(x.InvestigationListId)).ToList();

            var result = new List<InvestigationLists>();

            foreach (var item in investigationList)
            {
                var obj = new InvestigationLists();
                obj.InvestigationListId = item.InvestigationListId;
                obj.InvestigationListName = item.InvestigationListName;

                obj.InvestigationSubLists = _context.Tb_InvestigationDataList
                    .Where(x => x.InvestigationListId == item.InvestigationListId)
                    .Select(x => new InvestigationSubLists()
                    {
                        InvestigationSubListId = x.InvestigationDataId,
                        InvestigationSubListName = x.InvestigationListItem,
                        NormalValue = x.NormalValue,
                        NegativeValue = x.NegativeValue,
                        CategoryName = (from a2 in _context.Tb_InvestigationCategory
                                        where (a2.InvestigationCategoryId == x.InvestigationCategoryId)
                                        select a2.InvestigationCategoryName).First()

                    }).ToList();

                result.Add(obj);
            }

            var objDate = (from m in _context.Tb_LabBills
                           where m.BillNumber == BillNo
                           select new PrintLabBillModel
                           {
                               Date = m.BillDate.ToShortDateString(),
                               BillNumber = m.BillNumber,
                               Name = m.Tb_PatientRegistration.Name,
                               Age = m.Tb_PatientRegistration.Age,
                               Sex = m.Tb_PatientRegistration.Sex,
                               CardNo = m.Tb_PatientRegistration.CardNo.ToString(),
                               Doctor = m.Tb_HospitalVisit.Doctor,
                               DoctorId = m.Tb_HospitalVisit.DoctorId.ToString(),
                               Department = m.Tb_HospitalVisit.Department,
                               DepartmentId = m.Tb_HospitalVisit.DepartmentId.ToString(),
                           }).FirstOrDefault();

            pr = objDate;
            pr.InvestigationList = result;
            return new Rotativa.AspNetCore.ViewAsPdf("PrintLabTestBill", pr);
        }
        public IActionResult LabBilling()
        {
            try
            {
                //var doctors = (from m in _context.Tb_DepartmentConfigure
                //               select new Departments
                //               {
                //                   DoctorName = m.Name,
                //                   DoctorId = m.StaffId
                //               }).ToList();

                //var dept = (from m in _context.Tb_DepartmentConfigure
                //            select new Departments
                //            {
                //                DeptId = m.IdNumber,
                //                DeptName = m.Department
                //            }).ToList();
                //ViewBag.Dept = dept;       //Commented By SantoshB

                var dept = (from m in _context.Tb_DataListItem
                            where m.DataListId == 11
                            select new Departments
                            {
                                DeptId = m.DataListItemId,
                                DeptName = m.DataListItem
                            }).ToList();
                ViewBag.Dept = dept;   //SantoshB 19/10/2024

                var loginUserRole = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(Usermanager);
                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }
                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;

                var data = Convert.ToInt32(HttpContext.Session.GetInt32("userid"));
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                ViewBag.LabListName = _context.Tb_LabBills.Include(x => x.Tb_HospitalVisit).Include(x => x.Tb_PatientRegistration).Include(x => x.Tb_InvestigationData).ToList();
                ViewBag.InvestigationData = _context.Tb_InvestigationData.OrderBy(x => x.InvestigationListName).ToList();
                int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();

                ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();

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
                        DoctorId = x.DoctorId,
                        PatientRegistrationId = x.PatientRegistrationId
                    }).OrderByDescending(x => x.Id).FirstOrDefault();

                if (hospitalVisit != null)
                {
                    ViewBag.DepartmentId = _context.Tb_DataListItem.Where(x => x.DataListItem == hospitalVisit.Department).Select(x => x.DataListItemId).LastOrDefault();
                    ViewBag.PatientRegistrationId = _context.Tb_PatientRegistration.Where(x => x.CardNo == hospitalVisit.CardNo).Select(x => x.PatientRegistrationId).LastOrDefault();



                    var generatl = (from a in _context.Tb_InvestigationData
                                    join b in _context.Tb_InvestigationDataList on a.InvestigationListId equals b.InvestigationListId
                                    where a.InvestigationListName == "General"
                                    select new Tb_InvestigationData
                                    {
                                        InvestigationListId = b.InvestigationDataId,
                                        InvestigationListName = b.InvestigationListItem
                                    }).ToList();
                    var test = _context.Tb_InvestigationData.ToList();
                    ViewBag.Tests = generatl.Concat(test);
                    //hospitalVisit.department = dept;

                    return View(hospitalVisit);
                }
                else
                {
                    ViewBag.DepartmentId = 0;
                    ViewBag.PatientRegistrationId = 0;



                    var generatl = (from a in _context.Tb_InvestigationData
                                    join b in _context.Tb_InvestigationDataList on a.InvestigationListId equals b.InvestigationListId
                                    where a.InvestigationListName == "General"
                                    select new Tb_InvestigationData
                                    {
                                        InvestigationListId = b.InvestigationDataId,
                                        InvestigationListName = b.InvestigationListItem
                                    }).ToList();
                    var test = _context.Tb_InvestigationData.ToList();
                    ViewBag.Tests = generatl.Concat(test);

                    return View(hospitalVisit);
                }

                //return BadRequest("request is incorrect");

            }
            catch (Exception ex)
            {
                //throw;
                return BadRequest("request is incorrect");
            }
        }
        public string GetDoctorNameByDept(string deptid)
        {
            var s = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == Convert.ToInt64(deptid)).Select(x => x.Name).SingleOrDefault();
            return s;
        }
        public JsonResult GetTestAmountByTestId(int id)
        {
            try
            {
                var amount = _context.Tb_TestCharges.Where(x => x.InvestigationListId == id).Select(x => x.Charges).FirstOrDefault();
                if (amount == null)
                {
                    amount = 0;
                }
                return Json(amount);
            }
            catch (Exception ex)
            {
                return Json("Something went wrong");
            }

        }
        public JsonResult PatientDetails(string id, string pageno, string name)
        {
            if (id == null && pageno == null && name == null)
            {
                pageno = "1";
            }
            List<Paginations> pages = new List<Paginations>();
            int pageno1 = Convert.ToInt16(pageno);

            if (!string.IsNullOrEmpty(id))
            {
                var count = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == Convert.ToInt64(id)).Count();
            }
            else
            {
                int count = 0;
                if (!string.IsNullOrEmpty(name))
                {
                    count = _context.Tb_PatientRegistration.Where(x => x.Name.StartsWith(name)).Count();
                }
                else
                {
                    count = _context.Tb_PatientRegistration.Count();
                }

                int com = count / 11;
                for (int i = 1; i <= 10; i++)
                {
                    if (i == 1)
                    {
                        Paginations pg = new Paginations();
                        pg.StartNumber = 1;
                        pg.EndNumber = com;
                        pages.Add(pg);
                    }
                    else
                    {
                        Paginations pg = new Paginations();
                        pg.StartNumber = (com * i) + 1;
                        pg.EndNumber = pg.StartNumber + com;
                        pages.Add(pg);
                    }
                }
            }
            var count1 = _context.Tb_PatientRegistration.Count();
            List<Tb_PatientRegistration> data = new List<Tb_PatientRegistration>();
            if (!string.IsNullOrEmpty(id))
            {
                data = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == Convert.ToInt64(id)).ToList();
            }
            else if (!string.IsNullOrEmpty(name))
            {
                data = _context.Tb_PatientRegistration.Where(x => x.Name.StartsWith(name)).ToList();
            }
            else if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(id) && count1 < 10)
            {
                data = _context.Tb_PatientRegistration.ToList();
            }
            else
            {
                int strindex = pages[pageno1 - 1].StartNumber;
                int endindex = pages[pageno1 - 1].EndNumber;
                data = _context.Tb_PatientRegistration
                   .Where(x => x.PatientRegistrationId >= strindex && x.PatientRegistrationId <= endindex)
                   .ToList();
            }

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

            return Json(data);
        }
        #region Edit Bill
        public IActionResult EditLabBill(int LabBillId)
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            var LabBills = _context.Tb_LabBills.Where(p => p.LabBillId == LabBillId).First();

            PatientInfo patientData = null;
            if (LabBills.cardNo.StartsWith("NHP"))
            {
                patientData = _context.Tb_NonHospitalPatient.Where(x => x.NonPatientId == LabBills.PatientRegistrationId).Select(pr =>
                    new PatientInfo
                    {
                        PatientRegistrationId = pr.NonPatientId,
                        Title = "",
                        CardNo = pr.UHID,
                        Name = pr.Name,
                        Surname = string.Empty,
                        Age =pr.Age,
                        ContactNumber = pr.ContactNumber ?? string.Empty,
                        Sex = pr.Sex,
                        Address = string.Empty,
                        PatientType = "",
                        PatientCategory = "",
                        CompanyName = "",
                        Institution = "",
                        PolicyNumber = "",
                        AdvanceAmount = 0
                    }
                ).FirstOrDefault();
            }
            else
            {
                patientData = (from pr in _context.Tb_PatientRegistration
                               where pr.PatientRegistrationId == LabBills.PatientRegistrationId
                               select new PatientInfo
                               {
                                   PatientRegistrationId = pr.PatientRegistrationId,
                                   Title = pr.Title,
                                   CardNo = pr.CardNo,
                                   Name = pr.Name,
                                   Surname = pr.Surname ?? string.Empty,
                                   Age = pr.Age,
                                   ContactNumber = pr.ContactNumber ?? string.Empty,
                                   Sex = pr.Sex,
                                   Address = pr.Address,
                                   PatientType = (_context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == pr.PatientRegistrationId).Select(x => x.isActive).FirstOrDefault()) == true ? "InPatient" : "OutPatient",
                                   PatientCategory = _context.Tb_DataListItem.Where(x => x.DataListItemId == pr.PatientType).Select(x => x.DataListItem).FirstOrDefault(),
                                   CompanyName = pr.CompanyName,
                                   Institution = pr.Institution,
                                   PolicyNumber = pr.PolicyNumber,
                                   AdvanceAmount = pr.AdvanceAmountBalance
                               }).FirstOrDefault();
            }

            List<LabBillingItemViewModel> LabBillItem = (from a in _context.Tb_LabBillItem
                                                         join b in _context.Tb_InvestigationData on a.TestId equals b.InvestigationListId
                                                         where a.LabBillId == LabBills.LabBillId
                                                         select new LabBillingItemViewModel
                                                         {
                                                             Id = b.InvestigationListId,
                                                             Name = b.InvestigationListName,
                                                             Amount = ((decimal)a.TestAmount).ToString("N"),
                                                             LabBillItemId = a.LabBillItemId,
                                                             LabBillId = a.LabBillId,
                                                             DueAmount = a.DueAmount,
                                                             ReceivedAmount = a.ReceivedAmount,
                                                             DiscountAmount = a.DiscountAmount
                                                         }).ToList();

            List<LabBillingItemViewModel> LabLabBillItem = (from a in _context.Tb_LabBillItem
                                                            join b in _context.Tb_InvestigationDataList on a.TestId equals b.InvestigationDataId
                                                            where a.LabBillId == LabBills.LabBillId
                                                            select new LabBillingItemViewModel
                                                            {
                                                                Id = b.InvestigationDataId,
                                                                Name = b.InvestigationListItem,
                                                                Amount = ((decimal)a.TestAmount).ToString("N"),
                                                                LabBillItemId = a.LabBillItemId,
                                                                LabBillId = a.LabBillId,
                                                                Quantity = a.Quantity,
                                                                DueAmount = a.DueAmount,
                                                                ReceivedAmount = a.ReceivedAmount,
                                                                DiscountAmount = a.DiscountAmount
                                                            }).ToList();
            var tb_LabBillItem = LabBillItem.Concat(LabLabBillItem).ToList();

            var advance = _context.Tb_AdvanceSummary.Where(x => x.PatientRegistrationId == LabBills.PatientRegistrationId).Select(x => x.AdvanceAmount).FirstOrDefault();

            var doctorName = (from m in _context.Tb_DepartmentConfigure
                              where m.IdNumber == LabBills.DepartmentId
                              select m.Name).FirstOrDefault();
            var deptName = (from m in _context.Tb_DepartmentConfigure
                            where m.IdNumber == LabBills.DepartmentId
                            select m.Department).FirstOrDefault();

            var Test1 = _context.Tb_InvestigationData.Where(x => x.InvestigationListName != "General").Select(x => new InvestigationTestViewModel { InvestigationListId = x.InvestigationListId, InvestigationListName = x.InvestigationListName }).ToList();
            var generatl = (from a in _context.Tb_InvestigationData
                            join b in _context.Tb_InvestigationDataList on a.InvestigationListId equals b.InvestigationListId
                            where a.InvestigationListName == "General"
                            select new InvestigationTestViewModel
                            {
                                InvestigationListId = b.InvestigationDataId,
                                InvestigationListName = b.InvestigationListItem
                            }).ToList();
            var Tests = Test1.Concat(generatl).ToList();

            var viewModel = new EditLabBillViewModel
            {
                LabBillData = LabBills,
                PatientData = patientData,
                LabItemsData = tb_LabBillItem,
                Advance = advance,
                DoctorName = doctorName,
                DeptName = deptName,
                Tests = Tests
            };

            // Ensure you are returning the viewModel here
            return View(viewModel);
        }

        #endregion













        //public JsonResult PaginationsLabBills(int pageno, string frmdate, string toDate, string Searchtext, string RowperPage)
        //{
        //    List<LabBillingModel> Listdata = new List<LabBillingModel>();
        //    List<BillSearchModel> billSearches = new List<BillSearchModel>();
        //    try
        //    {
        //        var add = 0;
        //        if (string.IsNullOrEmpty(RowperPage))
        //        {
        //            add = Convert.ToInt16(Configuration["Pagination:PageStartFrom"]);
        //        }
        //        else
        //        {
        //            add = Convert.ToInt16(RowperPage);
        //        }
        //        Listdata = GetAllBills();

        //        if (!string.IsNullOrEmpty(frmdate))
        //        {
        //            Listdata = Listdata.Where(x => x.Tb_LabBills.BillDate >= Convert.ToDateTime(frmdate)).ToList();
        //        }
        //        if (!string.IsNullOrEmpty(toDate))
        //        {
        //            Listdata = Listdata.Where(x => x.Tb_LabBills.BillDate <= Convert.ToDateTime(toDate)).ToList();
        //        }
        //        if (!string.IsNullOrEmpty(Searchtext))
        //        {
        //            Listdata = Listdata.Where(x => x.Tb_LabBills.BillNumber.ToLower().StartsWith(Searchtext) || x.Tb_PatientRegistration.Name.ToLower().StartsWith(Searchtext) || x.Tb_PatientRegistration.Surname.ToLower().StartsWith(Searchtext) || x.Tb_PatientRegistration.CardNo.ToLower().StartsWith(Searchtext)).ToList();
        //        }
        //        //if (!string.IsNullOrEmpty(name))
        //        //{
        //        //    Listdata = Listdata.Where(x => x.Tb_LabBills.Tb_PatientRegistration.Name.ToLower().StartsWith(name)).ToList();
        //        //}

        //        int j = 0;
        //        for (int i = 0; i < Listdata.Count(); i++)
        //        {
        //            j++;
        //            var temp = new BillSearchModel()
        //            {
        //                id = j,
        //                Name = Listdata[i].Tb_PatientRegistration.Name,
        //                Surname = Listdata[i].Tb_PatientRegistration.Surname,
        //                CardNo = Listdata[i].Tb_PatientRegistration.CardNo,
        //                BillNumber = Listdata[i].Tb_LabBills.BillNumber,
        //                BillDate = Listdata[i].Tb_LabBills.BillDate.ToShortDateString(),
        //                ReturnDatetime = Listdata[i].Tb_LabBills.ReturnDatetime != null ? Listdata[i].Tb_LabBills.ReturnDatetime?.ToShortDateString() : "",
        //                TotalAmount = Listdata[i].Tb_LabBills.TotalAmount,
        //                ReturnAmount = Listdata[i].Tb_LabBills.ReturnAmount,
        //                TestNames = Listdata[i].TestNames,
        //                LabBillId = Listdata[i].Tb_LabBills.LabBillId.ToString(),
        //                ReportStatus = Listdata[i].Tb_LabBills.ReportStatus
        //            };
        //            billSearches.Add(temp);
        //        }
        //        if(add == 0)
        //        {
        //            add = 20;
        //        }

        //        List<Paginations> pages = new List<Paginations>();
        //        var com = Listdata.Count() / add;

        //        for (int i = 1; i <= com + 1; i++)
        //        {
        //            if (i == 1)
        //            {
        //                Paginations pg = new Paginations();
        //                pg.StartNumber = 1;
        //                pg.EndNumber = add;
        //                pages.Add(pg);
        //            }
        //            else
        //            {
        //                Paginations pg = new Paginations();
        //                pg.StartNumber = pages[i - 2].EndNumber + 1;
        //                pg.EndNumber = pg.StartNumber + add;
        //                pages.Add(pg);
        //            }
        //        }
        //        int strindex = pages[add - 1].StartNumber;
        //        int endindex = pages[add - 1].EndNumber;
        //        billSearches = billSearches.Where(x => x.id >= strindex && x.id <= endindex).ToList();
        //    }
        //    catch (Exception)
        //    {
        //        return Json("Something went wrong...");
        //    }
        //    return Json(billSearches);
        //}
        public JsonResult PaginationsLabBills(int pageno = 1, string frmdate = null, string toDate = null, string Searchtext = null, string RowperPage = "10")
        {
            try
            {
                int recordsPerPage = string.IsNullOrEmpty(RowperPage) ? 20 : Convert.ToInt32(RowperPage);
                if (recordsPerPage == 0 || recordsPerPage == 1) recordsPerPage = 20;
                // Ensure RowperPage is a valid integer, default to 10 if invalid
               
                

                DateTime? fromDateParsed = null, toDateParsed = null;

                // Parse dates safely
                if (!string.IsNullOrEmpty(frmdate) && DateTime.TryParseExact(frmdate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempFrom))
                    fromDateParsed = tempFrom;

                if (!string.IsNullOrEmpty(toDate) && DateTime.TryParseExact(toDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempTo))
                    toDateParsed = tempTo;

                // Base query
                var query = _context.Tb_LabBills
                    .Where(x => x.ReportStatus != "Issued")
                    .Include(x => x.Tb_HospitalVisit)
                    .Include(x => x.Tb_PatientRegistration)
                    .AsQueryable();

                // Apply date filters
                if (fromDateParsed.HasValue)
                    query = query.Where(x => x.BillDate >= fromDateParsed.Value);

                if (toDateParsed.HasValue)
                    query = query.Where(x => x.BillDate <= toDateParsed.Value);

                // Apply sorting
                query = query.OrderByDescending(x => x.LabBillId)
                             .ThenByDescending(x => x.BillDate);

                var Listdata = query.ToList(); // Execute query once
                var labBillingModel = new List<LabBillingModel>();

                foreach (var item in Listdata)
                {
                    string cardNo = item.cardNo ?? "";
                    bool isNonHospitalPatient = cardNo.StartsWith("NHP");

                    string patientName = "", patientSurname = "";

                    if (isNonHospitalPatient)
                    {
                        patientName = _context.Tb_NonHospitalPatient
                                              .Where(nhp => nhp.UHID == cardNo)
                                              .Select(nhp => nhp.Name)
                                              .FirstOrDefault() ?? "";
                    }
                    else
                    {
                        var patientInfo = _context.Tb_PatientRegistration
                                                  .Where(pr => pr.CardNo == cardNo)
                                                  .Select(pr => new { pr.Name, pr.Surname })
                                                  .FirstOrDefault();
                        patientName = patientInfo?.Name ?? "";
                        patientSurname = patientInfo?.Surname ?? "";
                    }

                    var lab = new LabBillingModel()
                    {
                        Tb_LabBills = new Tb_LabBills()
                        {
                            BillNumber = item.BillNumber ?? "",
                            BillDate = item.BillDate,
                            LabBillId = item.LabBillId,
                            TotalAmount = item.TotalAmount,
                            ReceivedAmount = item.ReceivedAmount,
                            ReturnDatetime = item.ReturnDatetime,
                            ReturnAmount = item.ReturnAmount,
                            ReportStatus = item.ReportStatus
                        },
                        Tb_PatientRegistration = new Tb_PatientRegistration()
                        {
                            Name = patientName,
                            Surname = isNonHospitalPatient ? "" : patientSurname,
                            CardNo = cardNo
                        },
                        Tb_HospitalVisit = new Tb_HospitalVisit()
                        {
                            Doctor = item.Tb_HospitalVisit?.Doctor ?? ""
                        }
                    };

                    // Fetch Test Names from different tables
                    var testNamesList = _context.Tb_LabBillItem
                                                .Where(a => a.LabBillId == item.LabBillId)
                                                .Join(_context.Tb_InvestigationData,
                                                      a => a.TestId, c => c.InvestigationListId,
                                                      (a, c) => c.InvestigationListName)
                                                .ToList();

                    var generalTestNamesList = _context.Tb_LabBillItem
                                                       .Where(a => a.LabBillId == item.LabBillId)
                                                       .Join(_context.Tb_InvestigationDataList,
                                                             a => a.TestId, c => c.InvestigationDataId,
                                                             (a, c) => c.InvestigationListItem)
                                                       .ToList();

                    // Combine both test lists into a single string
                    lab.TestNames = string.Join(", ", testNamesList.Concat(generalTestNamesList));
                    labBillingModel.Add(lab);
                }

                // Apply search filter
                if (!string.IsNullOrEmpty(Searchtext))
                {
                    labBillingModel = labBillingModel
                                      .Where(x => x.Tb_PatientRegistration.Name.Contains(Searchtext))
                                      .ToList();
                }

                // Pagination
                int totalRecords = labBillingModel.Count();
                int totalPages = (int)Math.Ceiling((double)totalRecords / recordsPerPage);

                var paginatedList = labBillingModel.OrderByDescending(x => x.Tb_LabBills.BillDate)
                                                   .ThenByDescending(x => x.Tb_LabBills.BillNumber)
                                                   .Skip((pageno - 1) * recordsPerPage)
                                                   .Take(recordsPerPage)
                                                   .ToList();

                return Json(new { TotalPages = totalPages, Data = paginatedList });
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error: {ex.Message}");
                return Json(new { Error = "Something went wrong." });
            }
        }


        public JsonResult IssueReportS(string BillNo)
        {
            var pendingTests = 0;
            try
            {
                var list = _context.Tb_LabBills.Where(x => x.BillNumber == BillNo).SingleOrDefault();
                if (string.IsNullOrEmpty(list.LabInvestigationId.ToString()))
                {
                    return Json("Please enter the result in the test.");
                }
                var TestList = _context.Tb_LabBillItem.Where(x => x.LabBillId == list.LabBillId).Select(x => x.TestId).ToList();

                var Lists = new List<int>();
                foreach (var testid in TestList)
                {
                    var dataid = _context.Tb_InvestigationDataList.Where(x => x.InvestigationDataId == testid|| x.InvestigationListId == testid).Select(x => x.InvestigationDataId).ToList();
                    //var dataid = _context.Tb_InvestigationDataList.Where(x => x.InvestigationListId == testid).Select(x => x.InvestigationDataId).ToList();
                    foreach (var sublist in dataid)
                    {
                        var result = _context.Tb_LabInvestigationDetails.Where(x => x.InvestigationDataId == sublist && x.LabInvestigationId == list.LabInvestigationId).FirstOrDefault();
                        if (result == null)
                        {
                            continue;
                        }
                        if (!string.IsNullOrEmpty(result.Result))
                        {
                            Lists.Add(testid);
                            break;
                        }
                    }
                }
                pendingTests = TestList.Count() - Lists.Count();
                if (pendingTests == 0)
                {
                    var LabBill = _context.Tb_LabBills.Where(x => x.BillNumber == BillNo).SingleOrDefault();
                    LabBill.ReportStatus = "Issued";
                    _context.Tb_LabBills.Update(LabBill);
                    _context.SaveChanges();
                    return Json("AllTestResultDataEntered");
                }
            }
            catch (Exception ex)
            {
                return Json("Something went wrong...");
            }
            return Json(pendingTests + " Test Result Pending");
        }
        public IActionResult AllIssuedReports(bool IsLabIn, string RowPerPage)
        {
            var Listdata = new List<LabBillingModel>();
            try
            {
                int row = 0;
                if (string.IsNullOrEmpty(RowPerPage))
                {
                    row = Convert.ToInt16(Configuration["Pagination:PagesCount"]);
                }
                else
                {
                    row = Convert.ToInt16(RowPerPage);
                }

                ViewBag.PageStartFrom = Configuration["Pagination:PageStartFrom"];
                ViewBag.RowsAddition = Configuration["Pagination:RowsAddition"];
                ViewBag.PagesCount = Configuration["Pagination:PagesCount"];
                ViewBag.RowPerPage = string.IsNullOrEmpty(RowPerPage) ? Convert.ToInt16(Configuration["Pagination:PagesCount"]) : Convert.ToInt16(RowPerPage);
                ViewBag.IsLanIn = IsLabIn;

                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";

                var Listdata1 = _context.Tb_LabBills.Where(x => x.ReportStatus == "Issued").Include(x => x.Tb_HospitalVisit)
                                                .Include(x => x.Tb_PatientRegistration)
                                                .ToList();
                Listdata = IssueCommonCode(Listdata1);
                //            var listdata1 = _context.Tb_LabBills
                //.Where(lb => lb.ReportStatus == "Issued")
                //.Include(lb => lb.Tb_HospitalVisit)  // Assuming navigation property name matches
                //.Include(lb => lb.Tb_PatientRegistration) // Assuming navigation property name matches
                //.Include(lb => lb.Tb_NonHospitalPatient) // Assuming navigation property name matches
                //.ToList();
                if (Listdata.Count() < row)
                {
                    ViewBag.ListCount = 1;
                }
                else
                {
                    ViewBag.ListCount = (Listdata.Count() / row) + 1;
                }

            }
            catch (Exception)
            {

                throw;
            }

            return View(Listdata);
        }
        public List<LabBillingModel> IssueCommonCode(List<Tb_LabBills> Listdata1)
        {
            var Listdata = new List<LabBillingModel>();

            foreach (var item in Listdata1)
            {
                LabBillingModel lab = new LabBillingModel();
                lab.Tb_LabBills = new Tb_LabBills()
                {
                    BillNumber = item.BillNumber == null ? "" : item.BillNumber,
                    BillDate = item.BillDate,
                    LabBillId = item.LabBillId,
                    TotalAmount = item.TotalAmount,
                    ReceivedAmount = item.ReceivedAmount,
                    ReturnDatetime = item.ReturnDatetime,
                    ReturnAmount = item.ReturnAmount,
                    ReportStatus = item.ReportStatus,
                };
                if (item.cardNo.StartsWith("NHP"))
                {
                    var nonHospitalPatient = _context.Tb_NonHospitalPatient
                        .Where(nhp => nhp.UHID == item.cardNo)
                        .Select(nhp => new Tb_PatientRegistration
                        {
                            Name = nhp.Name,
                            Surname = "", // Non-hospital patients might not have a surname
                            CardNo = nhp.UHID
                        })
                        .FirstOrDefault();

                    if (nonHospitalPatient != null)
                    {
                        item.Tb_PatientRegistration = nonHospitalPatient;
                    }
                }

                lab.Tb_PatientRegistration = new Tb_PatientRegistration()
                {
                    Name = item.Tb_PatientRegistration.Name,
                    Surname = item.Tb_PatientRegistration.Surname,
                    CardNo = item.Tb_PatientRegistration.CardNo
                };
                //lab.Tb_NonHospitalPatient = new Tb_NonHospitalPatient()
                //{
                //    Name = item.Tb_NonHospitalPatient.Name,
                //   // Surname = item.Tb_PatientRegistration.Surname,
                //    UHID = item.Tb_NonHospitalPatient.UHID,
                //    Doctor=item.Tb_NonHospitalPatient.Doctor
                //};

                lab.Tb_HospitalVisit = new Tb_HospitalVisit()
                {
                    Doctor = item.Tb_HospitalVisit.Doctor
                };

                Listdata.Add(lab);

            }
            return Listdata;
        }
        public JsonResult SearchIussesBillData(string RowPerPage, string frmdate, string todate, string txtAllSearch,int pageno=1)
        {
            try
            {
                int row = 0;
                if (string.IsNullOrEmpty(RowPerPage)|| RowPerPage==1.ToString())
                {
                    row = Convert.ToInt16(Configuration["Pagination:PagesCount"]);
                }
                else
                {
                    row = Convert.ToInt16(RowPerPage);
                }

                var Listdata1 = _context.Tb_LabBills.Where(x => x.ReportStatus == "Issued").Include(x => x.Tb_HospitalVisit)
                                               .Include(x => x.Tb_PatientRegistration).ToList();
                foreach (var bill in Listdata1)
                {
                    if (bill.cardNo.StartsWith("NHP"))
                    {
                        var nonHospitalPatient = _context.Tb_NonHospitalPatient
                            .Where(nhp => nhp.UHID == bill.cardNo)
                            .Select(nhp => new Tb_PatientRegistration
                            {
                                Name = nhp.Name,
                                Surname = "", // Non-hospital patients might not have a surname
                                CardNo = nhp.UHID
                            })
                            .FirstOrDefault();

                        if (nonHospitalPatient != null)
                        {
                            bill.Tb_PatientRegistration = nonHospitalPatient;
                        }
                    }
                }


                if (frmdate != null)
                {
                    Listdata1 = Listdata1.Where(x => x.BillDate >= Convert.ToDateTime(frmdate)).ToList();
                }
                if (todate != null)
                {
                    Listdata1 = Listdata1.Where(x => x.BillDate <= Convert.ToDateTime(frmdate)).ToList();
                }
                if (txtAllSearch != null)
                {
                    Listdata1 = Listdata1.Where(
                       x => x.BillNumber.ToLower().StartsWith(txtAllSearch.ToLower())
                    || x.Tb_PatientRegistration.Name.ToLower().StartsWith(txtAllSearch.ToLower())
                    //|| x.Tb_PatientRegistration.Surname.ToLower().StartsWith(txtAllSearch.ToLower())
                    || x.Tb_PatientRegistration.CardNo.ToLower().StartsWith(txtAllSearch.ToLower())
                    ).ToList();
                }
                var Listdata = IssueCommonCode(Listdata1);

                ViewBag.ListCount = (Listdata.Count() / row) + 1;

                return Json(Listdata);
            }
            catch (Exception ex)
            {
                return Json("Something went wrong...");
            }

        }
        //public int  GetCurrentUserRoleId(int id)
        //{
        //    //return _context.AspNetUserRoles.Where(x =>x.UserId == id).Select(x=>x.RoleId).First();
        //}
        public void GetPermissionsForCurrentUser(bool IsLab)
        {
            try
            {
                var loginUserId = GetCurrentUserId(Usermanager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                var IsEdit = false;
                var IsPrint = false;
                var IsCreate = false;
                var IsPayReturn = false;
                var IsIssued = false;
                if (loginUserRoles.role.Equals("Laboratory"))
                {
                    IsIssued = true;
                }
                if (loginUserRoles.role.Equals("Admin"))
                {
                    IsPayReturn = true;
                }
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    IsEdit = true;
                    IsPrint = true;
                    IsCreate = true;
                    IsPayReturn = true;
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

                    if (IsLab)
                    {
                        var result = Permission.Where(x => x.ModuleName.Equals("Lab") && x.SubModuleName.Equals("LabInvestigation")).FirstOrDefault();
                        if (result != null)
                        {
                            IsEdit = result.Edit;
                            IsPrint = result.View;
                        }
                    }
                    else
                    {
                        var result = Permission.Where(x => x.ModuleName.Equals("Lab") && x.SubModuleName.Equals("Billing")).FirstOrDefault();
                        if (result != null)
                        {
                            IsEdit = result.Edit;
                            IsPrint = result.View;
                            IsCreate = result.Create;
                        }

                    }

                }
                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
                ViewBag.IsEdit = IsEdit == null ? false : IsEdit;
                ViewBag.IsPrint = IsPrint == null ? false : IsPrint;
                ViewBag.IsPayReturn = IsPayReturn;
                ViewBag.IsIssued = IsIssued;
            }
            catch (Exception ex)
            {
                //return Json("");
            }
        }

        private void SetLoginUserDashboard()
        {
            string loginUserRoles = GetCurrentUserRole(User);

            string DashboardPage = "";
            if (loginUserRoles.Equals("SuperAdmin") || loginUserRoles.Equals("Admin"))
            {
                DashboardPage = "~/Dashboard/index";
            }
            else if (loginUserRoles.Equals("Account") || loginUserRoles.Equals("officestaff"))
            {
                DashboardPage = "~/Accounts/index";
            }
            else
            {
                DashboardPage = "~/DashboardReception/index";
            }
            ViewBag.DashboardPage = DashboardPage;
        }

        public IActionResult LabBillingList(bool IsLabIn, string RowPerPage)
        {
            try
            {
                var loginUserRole = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(Usermanager);
                GetPermissionsForCurrentUser(IsLabIn);
                SetLoginUserDashboard();
                ViewBag.PageStartFrom = Configuration["Pagination:PageStartFrom"];
                ViewBag.RowsAddition = Configuration["Pagination:RowsAddition"];
                ViewBag.PagesCount = Configuration["Pagination:PagesCount"];

                ViewBag.RowPerPage = string.IsNullOrEmpty(RowPerPage) ? Convert.ToInt16(Configuration["Pagination:PageStartFrom"]) : Convert.ToInt16(RowPerPage);
                ViewBag.IsLanIn = IsLabIn;

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }
                ViewBag.loginUserId = loginUserId;
                ViewBag.loginUserRole = loginUserRole;

                var data = Convert.ToInt32(HttpContext.Session.GetInt32("userid"));
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";

                ViewBag.LabListName = commanSeach("", "", "", RowPerPage);
                //ViewBag.EchoList = _context.Tb_EchoBillData.OrderBy(x => x.EchoDataName).ToList();

                //ViewBag.PatientRegistration = _context.Tb_PatientRegistration.ToList();
                //ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
                //ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == 11).ToList();

                //var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                //    .Select(x => new HospitalVisitModel
                //    {
                //        TokenNo = Convert.ToInt32(x.TokenNo),
                //        Department = x.Department,
                //        Id = x.Id,
                //        Doctor = x.Doctor,
                //        PatientName = x.Tb_PatientRegistration.Name,
                //        Date = x.Date,
                //        CardNo = x.Tb_PatientRegistration.CardNo,
                //        DepartmentId = x.DepartmentId,
                //        DoctorId = x.DoctorId,
                //        Surname = x.Tb_PatientRegistration.Surname
                //    }).OrderByDescending(x => x.Id).FirstOrDefault();


                //if (hospitalVisit != null)
                //{
                //    ViewBag.DepartmentId = _context.Tb_DataListItem.Where(x => x.DataListItem == hospitalVisit.Department).Select(x => x.DataListItemId).LastOrDefault();
                //    ViewBag.PatientRegistrationId = _context.Tb_PatientRegistration.Where(x => x.CardNo == hospitalVisit.CardNo).Select(x => x.PatientRegistrationId).LastOrDefault();


                //    return View(hospitalVisit);
                //}
                //else
                //    return BadRequest("request is incorrect");
                return View();

            }
            catch (Exception ex)
            {
                //throw;
                return BadRequest("request is incorrect");
            }
        }



        public JsonResult SaveReturnData(int id, int TotalAmount, int ReturnAount)
        {
            try
            {
                var loginUserId = GetCurrentUserId(Usermanager);
                var result = _context.Tb_LabBills.Where(x => x.LabBillId == id).First();
                result.ReturnUserId = loginUserId;
                result.ReturnDatetime = DateTime.Now;
                result.ReturnAmount = result.ReturnAmount + Convert.ToDouble(ReturnAount);
                result.TotalAmount = result.TotalAmount - Convert.ToDouble(ReturnAount);
                result.ReceivedAmount = result.ReceivedAmount - Convert.ToDouble(ReturnAount);
                _context.SaveChanges();
            }
            catch (Exception)
            {
                return Json("Something went wrong...");
            }
            return Json("Amount returned Successfully!!!");
        }
        //public List<LabBillingModel> commanSeach(string fromdate, string todate, string searchName, string RowPerPage)
        //{
        //    int row = 0;
        //    if (string.IsNullOrEmpty(RowPerPage))
        //    {
        //        row = Convert.ToInt16(Configuration["Pagination:PageStartFrom"]);
        //    }
        //    else
        //    {
        //        row = Convert.ToInt16(RowPerPage);
        //    }

        //    List<LabBillingModel> labBillingModel = new List<LabBillingModel>();
        //    try
        //    {


        //        var Listdata = _context.Tb_LabBills.Where(x => x.ReportStatus != "Issued").Include(x => x.Tb_HospitalVisit).Include(x => x.Tb_PatientRegistration).OrderBy(x => x.LabBillId).ToList();
        //        if (!string.IsNullOrEmpty(fromdate))
        //        {
        //            Listdata = Listdata.Where(x => x.BillDate >= Convert.ToDateTime(fromdate)).ToList();
        //        }
        //        if (!string.IsNullOrEmpty(todate))
        //        {
        //            Listdata = Listdata.Where(x => x.BillDate <= Convert.ToDateTime(todate)).ToList();
        //        }



        //        foreach (var item in Listdata)
        //        {
        //            LabBillingModel lab = new LabBillingModel();
        //            lab.Tb_LabBills = new Tb_LabBills()
        //            {
        //                BillNumber = item.BillNumber == null ? "" : item.BillNumber,
        //                BillDate = item.BillDate,
        //                LabBillId = item.LabBillId,
        //                TotalAmount = item.TotalAmount,
        //                ReceivedAmount = item.ReceivedAmount,
        //                ReturnDatetime = item.ReturnDatetime,
        //                ReturnAmount = item.ReturnAmount,
        //                ReportStatus = item.ReportStatus
        //            };

        //            lab.Tb_PatientRegistration = new Tb_PatientRegistration()
        //            {
        //                Name = item.Tb_PatientRegistration.Name,
        //                Surname = item.Tb_PatientRegistration.Surname,
        //                CardNo = item.Tb_PatientRegistration.CardNo
        //            };

        //            lab.Tb_HospitalVisit = new Tb_HospitalVisit()
        //            {
        //                Doctor = item.Tb_HospitalVisit.Doctor
        //            };


        //            string testNames = "";

        //            var lists = (from a in _context.Tb_LabBillItem
        //                         join b in _context.Tb_LabBills on a.LabBillId equals b.LabBillId
        //                         join c in _context.Tb_InvestigationData on a.TestId equals c.InvestigationListId
        //                         where b.LabBillId == item.LabBillId
        //                         select c.InvestigationListName).ToList();

        //            var Generallist = (from a in _context.Tb_LabBillItem
        //                               join b in _context.Tb_LabBills on a.LabBillId equals b.LabBillId
        //                               join c in _context.Tb_InvestigationDataList on a.TestId equals c.InvestigationDataId
        //                               where b.LabBillId == item.LabBillId
        //                               select c.InvestigationListItem).ToList();
        //            foreach (var i in lists)
        //            {
        //                testNames += i + ", ";
        //            }
        //            foreach (var i in Generallist)
        //            {
        //                testNames += i + ", ";
        //            }
        //            if (!string.IsNullOrEmpty(testNames))
        //            {
        //                testNames = testNames.Remove(testNames.Length - 2);
        //            }
        //            lab.TestNames = testNames;
        //            labBillingModel.Add(lab);

        //            if (!string.IsNullOrEmpty(searchName))
        //            {
        //                labBillingModel = labBillingModel.Where(x => x.Tb_PatientRegistration.Name.Contains(searchName)).ToList();
        //            }

        //        }
        //        if (labBillingModel.Count() < row)
        //        {
        //            ViewBag.ListCount = 0;
        //        }
        //        else
        //        {
        //            ViewBag.ListCount = (labBillingModel.Count() / row) + 1;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return labBillingModel;
        //    }
        //   return labBillingModel.Take(row).ToList();
        //    //return labBillingModel;
        //}




        #region old
        //    public List<LabBillingModel> commanSeach(string fromdate, string todate, string searchName, string RowPerPage, int pageno=1)
        //{
        //        int recordsPerPage = 20; //string.IsNullOrEmpty(RowPerPage) ? 20 : Convert.ToInt32(RowPerPage);
        //        if (string.IsNullOrEmpty(RowPerPage) || RowPerPage == 1.ToString())
        //        {
        //            recordsPerPage = 20;

        //        }
        //        else {
        //            recordsPerPage = Convert.ToInt32(RowPerPage);
        //        }


        //        if (recordsPerPage == 0) recordsPerPage = 20;

        //        List<LabBillingModel> labBillingModel = new List<LabBillingModel>();
        //        try
        //        {
        //            var Listdata = _context.Tb_LabBills.Where(x => x.ReportStatus != "Issued")
        //                                              .Include(x => x.Tb_HospitalVisit)
        //                                              .Include(x => x.Tb_PatientRegistration)
        //                                              .OrderByDescending(x => x.LabBillId)
        //                                             .ThenByDescending (x => x.BillDate)
        //                                              .ToList();

        //            if (!string.IsNullOrEmpty(fromdate))
        //            {
        //                Listdata = Listdata.Where(x => x.BillDate >= Convert.ToDateTime(fromdate)).ToList();
        //            }
        //            if (!string.IsNullOrEmpty(todate))
        //            {
        //                Listdata = Listdata.Where(x => x.BillDate <= Convert.ToDateTime(todate)).ToList();
        //            }

        //            foreach (var item in Listdata)
        //            {
        //                LabBillingModel lab = new LabBillingModel()
        //                {
        //                    Tb_LabBills = new Tb_LabBills()
        //                    {
        //                        BillNumber = item.BillNumber ?? "",
        //                        BillDate = item.BillDate,
        //                        LabBillId = item.LabBillId,
        //                        TotalAmount = item.TotalAmount,
        //                        ReceivedAmount = item.ReceivedAmount,
        //                        ReturnDatetime = item.ReturnDatetime,
        //                        ReturnAmount = item.ReturnAmount,
        //                        ReportStatus = item.ReportStatus
        //                    },
        //                    Tb_PatientRegistration = new Tb_PatientRegistration()
        //                    {
        //                        Name = item.Tb_PatientRegistration.Name,
        //                        Surname = item.Tb_PatientRegistration.Surname,
        //                        CardNo = item.Tb_PatientRegistration.CardNo
        //                    },
        //                    Tb_HospitalVisit = new Tb_HospitalVisit()
        //                    {
        //                        Doctor = item.Tb_HospitalVisit.Doctor
        //                    }
        //                };

        //                var testNamesList = (from a in _context.Tb_LabBillItem
        //                                     join c in _context.Tb_InvestigationData on a.TestId equals c.InvestigationListId
        //                                     where a.LabBillId == item.LabBillId
        //                                     select c.InvestigationListName).ToList();

        //                var generalTestNamesList = (from a in _context.Tb_LabBillItem
        //                                            join c in _context.Tb_InvestigationDataList on a.TestId equals c.InvestigationDataId
        //                                            where a.LabBillId == item.LabBillId
        //                                            select c.InvestigationListItem).ToList();

        //                lab.TestNames = string.Join(", ", testNamesList.Concat(generalTestNamesList));

        //                labBillingModel.Add(lab);
        //            }

        //            if (!string.IsNullOrEmpty(searchName))
        //            {
        //                labBillingModel = labBillingModel.Where(x => x.Tb_PatientRegistration.Name.Contains(searchName)).OrderByDescending(x=>x.BillDate).ThenByDescending(x => x.BillNumber).ToList();
        //            }

        //            int totalRecords = labBillingModel.Count();
        //            int totalPages = (int)Math.Ceiling((double)totalRecords / recordsPerPage);
        //            ViewBag.ListCount = totalPages;
        //            int startIndex = (pageno - 1) * recordsPerPage;
        //            var paginatedData = labBillingModel.Skip(startIndex).Take(recordsPerPage).OrderByDescending(x => x.Tb_LabBills.BillDate).ThenByDescending(x => x.Tb_LabBills.BillNumber).ToList();

        //           return paginatedData;
        //        }
        //        catch (Exception)
        //        {
        //            return new List<LabBillingModel>();
        //        }
        //    }
        #endregion
        public List<LabBillingModel> commanSeach(string fromdate, string todate, string searchName, string RowPerPage, int pageno = 1)
        {
            int recordsPerPage = string.IsNullOrEmpty(RowPerPage) || RowPerPage == "1" ? 20 : Convert.ToInt32(RowPerPage);
            if (recordsPerPage == 0) recordsPerPage = 20;

            List<LabBillingModel> labBillingModel = new List<LabBillingModel>();

            try
            {
                DateTime? fromDateParsed = null, toDateParsed = null;

                // Parse dates safely
                if (!string.IsNullOrEmpty(fromdate) && DateTime.TryParseExact(fromdate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempFrom))
                    fromDateParsed = tempFrom;

                if (!string.IsNullOrEmpty(todate) && DateTime.TryParseExact(todate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempTo))
                    toDateParsed = tempTo;

                // Base query
                var query = _context.Tb_LabBills
                        .Where(x => x.ReportStatus != "Issued")
                        .Include(x => x.Tb_HospitalVisit)
                        .Include(x => x.Tb_PatientRegistration).AsQueryable();
                //.ThenInclude(pr => pr.SomeNestedProperty);
                // Apply date filters
                if (fromDateParsed.HasValue)
                    query = query.Where(x => x.BillDate >= fromDateParsed.Value);

                if (toDateParsed.HasValue)
                    query = query.Where(x => x.BillDate <= toDateParsed.Value);

                // Apply sorting
                query = query.OrderByDescending(x => x.LabBillId)
                             .ThenByDescending(x => x.BillDate);

                var Listdata = query.ToList(); // Execute query once

                foreach (var item in Listdata)
                {
                    string cardNo = item.cardNo ?? "";
                    bool isNonHospitalPatient = cardNo.StartsWith("NHP");

                    string patientName = "";
                    string patientSurname = "";

                    if (isNonHospitalPatient)
                    {
                        patientName = _context.Tb_NonHospitalPatient
                                              .Where(nhp => nhp.UHID == cardNo)
                                              .Select(nhp => nhp.Name)
                                              .FirstOrDefault() ?? "";
                    }
                    else
                    {
                        var patientInfo = _context.Tb_PatientRegistration
                                                  .Where(pr => pr.CardNo == cardNo)
                                                  .Select(pr => new { pr.Name, pr.Surname })
                                                  .FirstOrDefault();
                        patientName = patientInfo?.Name ?? "";
                        patientSurname = patientInfo?.Surname ?? "";
                    }

                    LabBillingModel lab = new LabBillingModel()
                    {
                        Tb_LabBills = new Tb_LabBills()
                        {
                            BillNumber = item.BillNumber ?? "",
                            BillDate = item.BillDate,
                            LabBillId = item.LabBillId,
                            TotalAmount = item.TotalAmount,
                            ReceivedAmount = item.ReceivedAmount,
                            ReturnDatetime = item.ReturnDatetime,
                            ReturnAmount = item.ReturnAmount,
                            ReportStatus = item.ReportStatus
                        },
                        Tb_PatientRegistration = new Tb_PatientRegistration()
                        {
                            Name = patientName,
                            Surname = isNonHospitalPatient ? "" : patientSurname,
                            CardNo = cardNo
                        },
                        Tb_HospitalVisit = new Tb_HospitalVisit()
                        {
                            Doctor = item.Tb_HospitalVisit?.Doctor ?? ""
                        }
                    };

                    var testNamesList = _context.Tb_LabBillItem
                                                .Where(a => a.LabBillId == item.LabBillId)
                                                .Join(_context.Tb_InvestigationData,
                                                      a => a.TestId, c => c.InvestigationListId,
                                                      (a, c) => c.InvestigationListName)
                                                .ToList();

                    var generalTestNamesList = _context.Tb_LabBillItem
                                                       .Where(a => a.LabBillId == item.LabBillId)
                                                       .Join(_context.Tb_InvestigationDataList,
                                                             a => a.TestId, c => c.InvestigationDataId,
                                                             (a, c) => c.InvestigationListItem)
                                                       .ToList();

                    lab.TestNames = string.Join(", ", testNamesList.Concat(generalTestNamesList));

                    labBillingModel.Add(lab);
                }

                // Apply search filter
                if (!string.IsNullOrEmpty(searchName))
                {
                    labBillingModel = labBillingModel
                                      .Where(x => x.Tb_PatientRegistration.Name.Contains(searchName))
                                      .ToList();
                }

                // Pagination
                int totalRecords = labBillingModel.Count();
                int totalPages = (int)Math.Ceiling((double)totalRecords / recordsPerPage);
                ViewBag.ListCount = totalPages;

                return labBillingModel.OrderByDescending(x => x.Tb_LabBills.BillDate)
                                      .ThenByDescending(x => x.Tb_LabBills.BillNumber)
                                      .Skip((pageno - 1) * recordsPerPage)
                                      .Take(recordsPerPage)
                                      .ToList();
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error: {ex.Message}");
                return new List<LabBillingModel>();
            }
        }



        public void GetCount(List<LabBillingModel> labBillingModels)
        {

        }

        public List<LabBillingModel> GetAllBills()
        {
            var Listdata = new List<LabBillingModel>();
            var Listdata1 = _context.Tb_LabBills.Where(x => x.ReportStatus != "Issued").Include(x => x.Tb_HospitalVisit)
                                                .Include(x => x.Tb_PatientRegistration).ToList();
            foreach (var item in Listdata1)
            {
                LabBillingModel lab = new LabBillingModel();
                lab.Tb_LabBills = new Tb_LabBills()
                {
                    BillNumber = item.BillNumber == null ? "" : item.BillNumber,
                    BillDate = item.BillDate,
                    LabBillId = item.LabBillId,
                    TotalAmount = item.TotalAmount,
                    ReceivedAmount = item.ReceivedAmount,
                    ReturnDatetime = item.ReturnDatetime,
                    ReturnAmount = item.ReturnAmount,
                    ReportStatus = item.ReportStatus,
                    cardNo=item.cardNo,
                };

                lab.Tb_PatientRegistration = new Tb_PatientRegistration()
                {
                    Name = item.Tb_PatientRegistration.Name,
                    Surname = item.Tb_PatientRegistration.Surname,
                    CardNo = item.Tb_PatientRegistration.CardNo
                };
                if (item.cardNo.StartsWith("NHP"))
                {
                    var nonHospitalPatient = _context.Tb_NonHospitalPatient
                        .Where(nhp => nhp.UHID == item.cardNo)
                        .Select(nhp => new Tb_PatientRegistration
                        {
                            Name = nhp.Name,
                            Surname = "", // Non-hospital patients might not have a surname
                            CardNo = nhp.UHID
                        })
                        .FirstOrDefault();

                    if (nonHospitalPatient != null)
                    {
                        item.Tb_PatientRegistration = nonHospitalPatient;
                    }
                }
                lab.Tb_HospitalVisit = new Tb_HospitalVisit()
                {
                    Doctor = item.Tb_HospitalVisit.Doctor
                };


                string testNames = "";

                var lists = (from a in _context.Tb_LabBillItem
                             join b in _context.Tb_LabBills on a.LabBillId equals b.LabBillId
                             join c in _context.Tb_InvestigationData on a.TestId equals c.InvestigationListId
                             where b.LabBillId == item.LabBillId
                             select c.InvestigationListName).ToList();
                foreach (var i in lists)
                {
                    testNames += i + ", ";
                }
                if (!string.IsNullOrEmpty(testNames))
                {
                    testNames = testNames.Remove(testNames.Length - 2);
                }
                lab.TestNames = testNames;
                Listdata.Add(lab);


            }
            return Listdata.OrderByDescending(x => x.Tb_LabBills.LabBillId).ThenByDescending(x => x.BillDate).ToList();

        }
        public JsonResult SearchLabBills(string frmDate, string todate, string searchName, string IsInvestigation, string Searchtext, string Rows)
        {
            List<BillSearchModel> result = new List<BillSearchModel>();
            try
            {
                //

                var Listdata = commanSeach(frmDate, todate, "", Rows);


                result = (from u in Listdata
                          select new BillSearchModel
                          {
                              Name = u.Tb_PatientRegistration.Name,
                              BillNumber = u.Tb_LabBills.BillNumber,
                              BillDate = u.Tb_LabBills.BillDate.ToShortDateString(),
                              ReturnDatetime = u.Tb_LabBills.ReturnDatetime != null ? u.Tb_LabBills.ReturnDatetime?.ToShortDateString() : "",
                              TotalAmount = u.Tb_LabBills.TotalAmount,
                              ReturnAmount = u.Tb_LabBills.ReturnAmount,
                              TestNames = u.TestNames,
                              LabBillId = u.Tb_LabBills.LabBillId.ToString(),
                              ReportStatus = u.Tb_LabBills.ReportStatus,
                              Surname = u.Tb_PatientRegistration.Surname,
                              CardNo = u.Tb_PatientRegistration.CardNo

                          }).ToList();

                //if (BillNo != null)
                //{
                //    if (frmDate == null && todate == null && searchName == null)
                //    {
                //        var list = GetAllBills();
                //        result = (from u in list
                //                  select new BillSearchModel
                //                  {
                //                      Name = u.Tb_PatientRegistration.Name,
                //                      BillNumber = u.Tb_LabBills.BillNumber,
                //                      BillDate = u.Tb_LabBills.BillDate.ToShortDateString(),
                //                      ReturnDatetime = u.Tb_LabBills.ReturnDatetime != null ? u.Tb_LabBills.ReturnDatetime?.ToShortDateString() : "",
                //                      TotalAmount = u.Tb_LabBills.TotalAmount,
                //                      ReturnAmount = u.Tb_LabBills.ReturnAmount,
                //                      TestNames = u.TestNames,
                //                      LabBillId = u.Tb_LabBills.LabBillId.ToString(),
                //                      ReportStatus = u.Tb_LabBills.ReportStatus
                //                  }).ToList();
                //    }

                //    result = (from u in result
                //              where u.BillNumber.ToLower().StartsWith(BillNo.ToLower())
                //              select new BillSearchModel
                //              {
                //                  Name = u.Name,
                //                  BillNumber = u.BillNumber,
                //                  BillDate = u.BillDate,
                //                  ReturnDatetime = u.ReturnDatetime,
                //                  TotalAmount = u.TotalAmount,
                //                  ReturnAmount = u.ReturnAmount,
                //                  TestNames = u.TestNames,
                //                  LabBillId = u.LabBillId.ToString(),
                //                  ReportStatus = u.ReportStatus
                //              }).ToList();

                //}
                if (Searchtext != null)
                {
                    if (frmDate == null && todate == null)
                    {
                        var list = GetAllBills();
                        result = (from u in list
                                  select new BillSearchModel
                                  {
                                      Name = u.Tb_PatientRegistration.Name,
                                      BillNumber = u.Tb_LabBills.BillNumber,
                                      BillDate = u.Tb_LabBills.BillDate.ToShortDateString(),
                                      ReturnDatetime = u.Tb_LabBills.ReturnDatetime != null ? u.Tb_LabBills.ReturnDatetime?.ToShortDateString() : "",
                                      TotalAmount = u.Tb_LabBills.TotalAmount,
                                      ReturnAmount = u.Tb_LabBills.ReturnAmount,
                                      TestNames = u.TestNames,
                                      LabBillId = u.Tb_LabBills.LabBillId.ToString(),
                                      ReportStatus = u.Tb_LabBills.ReportStatus,
                                      Surname = (u.Tb_PatientRegistration.Surname == null ? "" : u.Tb_PatientRegistration.Surname),
                                      CardNo = u.Tb_PatientRegistration.CardNo
                                  }).ToList();
                    }
                    result = (from u in result
                              where u.Name.ToLower().StartsWith(Searchtext.ToLower())
                              || u.Surname.ToLower().StartsWith(Searchtext.ToLower())
                              || u.CardNo.ToLower().StartsWith(Searchtext.ToLower())
                              || u.BillNumber.ToLower().StartsWith(Searchtext.ToLower())
                              select new BillSearchModel
                              {
                                  Name = u.Name,
                                  BillNumber = u.BillNumber,
                                  BillDate = u.BillDate,
                                  ReturnDatetime = u.ReturnDatetime,
                                  TotalAmount = u.TotalAmount,
                                  ReturnAmount = u.ReturnAmount,
                                  TestNames = u.TestNames,
                                  LabBillId = u.LabBillId.ToString(),
                                  ReportStatus = u.ReportStatus,
                                  Surname = u.Surname,
                                  CardNo = u.CardNo
                              }).ToList();
                }
                int rowCount = 0;
                var RowperPage = 0;
                if (string.IsNullOrEmpty(Rows) || Rows == 1.ToString())
                {
                    RowperPage = Convert.ToInt16(Configuration["Pagination:RowsAddition"]);
                }
                else
                {
                    RowperPage = Convert.ToInt16(Rows);
                }

                if (Searchtext != null)
                {
                    if (result.Count() < RowperPage)
                    {
                        rowCount = 0;
                    }
                    else if (ViewBag.ListCount > 1)
                    {
                        rowCount = ViewBag.ListCount;
                    }
                    else
                    {
                        rowCount = -1;
                    }

                }
                else
                {
                    if (result.Count() < RowperPage)
                    {
                        rowCount = 0;
                    }
                    else
                    {
                        rowCount = (result.Count() / RowperPage) + 1;
                        result = result.Take(RowperPage).ToList();

                    }
                }

                //if (result.Count()>15)
                //{
                //    rowCount = (result.Count() / 15) + 1;
                //}
                return Json(new
                {
                    rowCount = rowCount,
                    IsInve = IsInvestigation,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return Json("Something went wrong...");
            }
        }

        public IActionResult LabBillingList1()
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
            //try
            //{
            //    var loginUserRole = GetCurrentUserRole(User);
            //    var loginUserId = GetCurrentUserId(Usermanager);
            //    if (loginUserId == 0)
            //    {
            //        return RedirectToAction("LogIn", "Account");
            //    }
            //    ViewBag.loginUserId = loginUserId;
            //    ViewBag.loginUserRole = loginUserRole;

            //    var data = Convert.ToInt32(HttpContext.Session.GetInt32("userid"));
            //    HttpContext.Session.SetString("IsTopMenu", "false");
            //    ViewBag.IsTopMenu = "false";
            //    ViewBag.LabListName = _context.Tb_LabBills.Include(x => x.Tb_HospitalVisit).Include(x => x.Tb_PatientRegistration).Include(x => x.Tb_InvestigationData).ToList();
            //    ViewBag.EchoList = _context.Tb_EchoBillData.OrderBy(x => x.EchoDataName).ToList();

            //    //ViewBag.PatientRegistration = _context.Tb_PatientRegistration.ToList();
            //    //ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();
            //    //ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == 11).ToList();

            //    var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
            //        .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
            //        {
            //            TokenNo = Convert.ToInt32(x.TokenNo),
            //            Department = x.Department,
            //            Id = x.Id,
            //            Doctor = x.Doctor,
            //            PatientName = x.Tb_PatientRegistration.Name,
            //            Date = x.Date,
            //            CardNo = x.Tb_PatientRegistration.CardNo,
            //            DepartmentId = x.DepartmentId,
            //            DoctorId = x.DoctorId
            //        }).OrderByDescending(x => x.Id).FirstOrDefault();

            //    if (hospitalVisit != null)
            //    {
            //        ViewBag.DepartmentId = _context.Tb_DataListItem.Where(x => x.DataListItem == hospitalVisit.Department).Select(x => x.DataListItemId).LastOrDefault();
            //        ViewBag.PatientRegistrationId = _context.Tb_PatientRegistration.Where(x => x.CardNo == hospitalVisit.CardNo).Select(x => x.PatientRegistrationId).LastOrDefault();


            //        return View(hospitalVisit);
            //    }
            //    else
            //        return BadRequest("request is incorrect");

            //}
            //catch (Exception ex)
            //{
            //    //throw;
            //    return BadRequest("request is incorrect");
            //}
        }
        public bool GetExist(int id)
        {
            var genId = _context.Tb_InvestigationData.Where(x => x.InvestigationListName == "General").Select(x => x.InvestigationListId).FirstOrDefault();
            var res = _context.Tb_InvestigationDataList.Where(x => x.InvestigationListId == genId && x.InvestigationDataId == id).FirstOrDefault();
            if (res != null)
            {
                return true;
            }
            return false;
        }

        [HttpPost]
        public JsonResult AddLabBill(LabBillingModel model)
        {
            try
            {
                if (model.LabBillId == 0)
                {
                    if (model.NonHospiatalPatient)
                    {
                        Tb_NonHospitalPatient nonHospitalPatient = new Tb_NonHospitalPatient();
                        nonHospitalPatient.UHID = model.CardNo;
                        nonHospitalPatient.Name = model.PatientName;
                        nonHospitalPatient.Sex = model.Sex;
                        nonHospitalPatient.Age = model.Age;
                        nonHospitalPatient.Date = DateTime.Now;
                        nonHospitalPatient.Doctor = model.Doctor.ToString();
                        nonHospitalPatient.ContactNumber = model.PhoneNumber;
                        _context.Tb_NonHospitalPatient.Add(nonHospitalPatient);
                        _context.SaveChanges();
                        model.PatientRegistrationId = nonHospitalPatient.NonPatientId;

                    }

                    int billcount = _context.Tb_LabBills.Count();
                    var billno = "Lab" + (billcount + 1);
                    var obj = new Tb_LabBills();
                    obj.BillDate = DateTime.Now;
                    obj.IsAdvancePayment = model.IsAdvancePayment;
                    obj.BillNumber = billno;
                    obj.DepartmentId = model.DepartmentId;
                    obj.DoctorId = model.DoctorId;
                    obj.DueAmount = model.DueAmount;
                    obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == model.PatientRegistrationId).Select(x => x.Id).First();
                    obj.PatientRegistrationId = model.PatientRegistrationId;
                    obj.ReceivedAmount = model.ReceivedAmount;
                    obj.DiscountAmount = model.DiscountAmount;
                    obj.TotalAmount = model.TotalAmount;
                    obj.GrandTotal = model.GrandTotal;
                    obj.UserId = GetCurrentUserId(Usermanager);
                    obj.PaymentMode = model.PaymentMode;
                    obj.cardNo = model.CardNo;
                    if (model.ReceivedAmount > 0)
                    {
                        obj.SettledBy = GetCurrentUserId(Usermanager); ;
                    }
                    obj.Tb_LabBillItem = new List<Tb_LabBillItem>();
                    var item = (from m in model.LabBillItems
                                select new Tb_LabBillItem
                                {
                                    TestAmount = m.TestAmount,
                                    TestId = m.TestId,
                                    IsGeneralTest = GetExist(m.TestId),
                                    DiscountAmount = m.DiscountAmount,
                                    ReceivedAmount = m.ReceivedAmount,
                                    DueAmount = m.DueAmount,
                                    Quantity = m.Quantity,
                                    CreatedDate = DateTime.Now
                                }).ToList();
                    obj.Tb_LabBillItem.AddRange(item);
                    _context.Tb_LabBills.Add(obj);
                    _context.SaveChanges();
                    //return Json(billno);
                    //return Json("Bill Created Successfully.");
                    return Json(new { Id = obj.BillNumber, Message = "Bill Successfully saved!!" });
                }
                else
                {

                    //var obj = _context.Tb_LabBills.Where(x => x.LabBillId == model.LabBillId).First();
                    //obj.DueAmount = model.DueAmount;
                    //obj.ReceivedAmount = model.ReceivedAmount;
                    //obj.TotalAmount = model.TotalAmount;
                    //obj.DiscountAmount = model.DiscountAmount;
                    //obj.GrandTotal = model.GrandTotal;
                    //_context.Tb_LabBills.Update(obj);

                    //var objitems = _context.Tb_LabBillItem.Where(x => x.LabBillId == Convert.ToInt64(model.LabBillId)).ToList();
                    //var labBillItem = new List<Tb_LabBillItem>();
                    //foreach (var Litem in model.LabBillItems)
                    //{
                    //    var temp = _context.Tb_LabBillItem.Where(x => x.LabBillItemId == Litem.LabBillItemId).First();
                    //    temp.TestId = Litem.TestId;
                    //    temp.TestAmount = Litem.TestAmount;
                    //    temp.DiscountAmount = Litem.DiscountAmount;
                    //    temp.ReceivedAmount = Litem.ReceivedAmount;
                    //    temp.DueAmount = Litem.DueAmount;

                    //    temp.IsGeneralTest = GetExist(Litem.TestId);
                    //    _context.Tb_LabBillItem.Update(temp);
                    //    _context.SaveChanges();
                    //}

                    var existingBill = _context.Tb_LabBills
           .Include(b => b.Tb_LabBillItem) // Include related items
           .FirstOrDefault(b => b.LabBillId == model.LabBillId);
                    bool isRefundSuccess = true;
                    if (existingBill == null)
                    {
                        return Json(new { Message = "Bill not found!" });
                    }

                    if (model.LabBillItems.Any(x => x.refundItem == true))
                    {
                        isRefundSuccess = SaveRefundBill(model, Convert.ToDecimal(existingBill.ReceivedAmount), existingBill.BillNumber);
                    }

                    if (!isRefundSuccess)
                    {
                        return Json("Refund failed. Lab bill not Updated.");
                    }
                    // Update main bill details
                    existingBill.IsAdvancePayment = model.IsAdvancePayment;
                    existingBill.DepartmentId = model.DepartmentId;
                    existingBill.DoctorId = model.DoctorId;
                    existingBill.DueAmount = model.DueAmount;
                    existingBill.ReceivedAmount = model.ReceivedAmount;
                    existingBill.DiscountAmount = model.DiscountAmount;
                    existingBill.TotalAmount = model.TotalAmount;
                    existingBill.GrandTotal = model.GrandTotal;
                    existingBill.EditedUserId = GetCurrentUserId(Usermanager);
                    existingBill.PaymentMode = model.PaymentMode;
                    existingBill.cardNo = existingBill.cardNo;
                    existingBill.PatientRegistrationId = existingBill.PatientRegistrationId;
                    if (model.ReceivedAmount > 0)
                    {
                        existingBill.SettledBy = GetCurrentUserId(Usermanager); 
                    }
                    // Convert existing items to a dictionary for quick lookup
                    var existingItemsDict = existingBill.Tb_LabBillItem.ToDictionary(x => x.LabBillItemId);

                    // List to track updated items
                    var updatedItems = new List<Tb_LabBillItem>();

                    foreach (var newItem in model.LabBillItems.Where(x=>x.refundItem==false))
                    {
                        if (existingItemsDict.TryGetValue(newItem.LabBillItemId, out var existingItem))
                        {
                            // Update existing item
                            existingItem.TestAmount = newItem.TestAmount;
                            existingItem.TestId = newItem.TestId;
                            existingItem.IsGeneralTest = GetExist(newItem.TestId);
                            existingItem.DiscountAmount = newItem.DiscountAmount;
                            existingItem.ReceivedAmount = newItem.ReceivedAmount;
                            existingItem.DueAmount = newItem.DueAmount;
                            existingItem.Quantity = newItem.Quantity;

                            updatedItems.Add(existingItem);

                            // Remove processed item from dictionary
                            existingItemsDict.Remove(newItem.LabBillItemId);
                        }
                        else
                        {
                            // Add new item
                            existingBill.Tb_LabBillItem.Add(new Tb_LabBillItem
                            {
                                TestAmount = newItem.TestAmount,
                                TestId = newItem.TestId,
                                IsGeneralTest = GetExist(newItem.TestId),
                                DiscountAmount = newItem.DiscountAmount,
                                ReceivedAmount = newItem.ReceivedAmount,
                                DueAmount = newItem.DueAmount,
                                Quantity = newItem.Quantity,
                                CreatedDate = DateTime.Now
                            });
                        }
                    }

                    // Remove deleted items from database
                    foreach (var removedItem in existingItemsDict.Values)
                    {
                        _context.Tb_LabBillItem.Remove(removedItem);
                    }

                    // Save changes in a single transaction
                    _context.SaveChanges();
                    return Json("Bill Updated Successfully.");
                    //return Json(new { Id = existingBill.BillNumber, Message = "Bill Successfully updated!!" });
                }




            }

            catch (Exception ex)
            {
                return Json("Something went wrong...");
            }
            // return Json("Bill Created Successfully.");

        }
        public bool SaveRefundBill(LabBillingModel echoBillModel, decimal PreviousReceivedAmount, string BillCode)
        {
            try
            {
                var loginUserId = GetCurrentUserId(Usermanager);
                if (echoBillModel != null)
                {
                    var obj = new Tb_RefundBill();
                    // if (echoBillModel.XrayBillId <= 0 || echoBillModel.XrayBillId == null)
                    // {
                    obj.PatientRegistrationId = echoBillModel.PatientRegistrationId;
                    if (echoBillModel.NonHospiatalPatient)
                    {
                        obj.HospitalVisitId = echoBillModel.PatientRegistrationId;
                    }
                    else
                    {
                        obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).Select(x => x.Id).First();
                    }
                    obj.BillDate = DateTime.Now;
                    obj.BillNo = BillCode;
                    obj.TotalAmount = PreviousReceivedAmount;//Convert.ToDecimal(echoBillModel.TotalAmount);
                    obj.RefundAmount = Convert.ToDecimal(echoBillModel.GrandTotal);
                    obj.RefundBy = loginUserId;
                    obj.SettledBy = loginUserId.ToString();
                    obj.RefundAmount = PreviousReceivedAmount - Convert.ToDecimal(echoBillModel.ReceivedAmount);
                    obj.PaymentMode = echoBillModel.PaymentMode;
                    obj.BillCode = "Lab";
                    obj.CardNo = echoBillModel.CardNo;
                    obj.Tb_RefundBill_Items = new List<Tb_RefundBill_Items>();

                    var item = (from m in echoBillModel.LabBillItems.Where(x => x.refundItem == true)
                                select new Tb_RefundBill_Items
                                {
                                    DataId = m.TestId,
                                    Amount = Convert.ToDecimal(m.TestAmount),
                                    Quantity = m.Quantity??0,
                                    ReceivedAmount = Convert.ToDecimal(m.ReceivedAmount),
                                    RefundAmount = Convert.ToDecimal(m.ReceivedAmount),
                                    CreatedDate = DateTime.Now
                                }).ToList();

                    obj.Tb_RefundBill_Items.AddRange(item);
                    _context.Tb_RefundBill.Add(obj);
                    _context.SaveChanges();

                    obj.RefundBillNo = "Refund-" + obj.RefundBillId;
                    _context.SaveChanges();
                    return true;
                    //}
                }
            }
            catch (Exception ex)
            {
                return false;
                //return Json("Some thing went wrong...");
            }
            return false;
        }
        public IActionResult PrintBillReportPDF(string BillNo, bool NonHospiatalPatient=false)
        {
            var loginUserId = GetCurrentUserId(Usermanager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_LabBills.Where(x => x.BillNumber == BillNo).FirstOrDefault();

            var hospitalVisit = (from a in _context.Tb_HospitalVisit
                                 join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                                 where a.UserId == loginUserId && a.Id == patientDetails.HospitalVisitId
                                 select (new HospitalVisitModel
                                 {
                                     TokenNo = Convert.ToInt32(a.TokenNo),
                                     Department = a.Department,
                                     Id = a.Id,
                                     Doctor = a.Doctor,
                                     PatientName = b.Name,
                                     PatientRegistrationId = b.PatientRegistrationId,
                                     Date = a.Date,
                                     CardNo = b.CardNo
                                 })).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).FirstOrDefault();

            if (NonHospiatalPatient)
            {
                var nonPatient = _context.Tb_NonHospitalPatient.Where(x => x.NonPatientId == patientDetails.PatientRegistrationId).FirstOrDefault();
                summaryAll.CardNo = nonPatient?.UHID ?? string.Empty;
                summaryAll.BillNo = patientDetails?.BillNumber ?? string.Empty;
                summaryAll.PatientName = nonPatient?.Name ?? string.Empty;
                summaryAll.ContactNumber = nonPatient?.ContactNumber ?? string.Empty;
                summaryAll.DoctorName = nonPatient?.Doctor ?? string.Empty;
                summaryAll.PatientRegDate = nonPatient.Date;
                summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");
                summaryAll.DueAmount = ((decimal)patientDetails.DueAmount).ToString("N") ?? string.Empty;
            }

            else
            {

                summaryAll.ReturnAmount = patientDetails.ReturnAmount.ToString();
                summaryAll.CardNo = patientRegDetails?.CardNo ?? string.Empty;
                summaryAll.BillNo = patientDetails?.BillNumber;
                summaryAll.PatientName = patientRegDetails?.Name;
                summaryAll.ContactNumber = patientRegDetails?.ContactNumber;
                summaryAll.DoctorName = hospitalVisit?.Doctor ?? string.Empty;
                summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
                summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N") ?? string.Empty;
                summaryAll.ReceivedAmount = ((decimal)patientDetails.ReceivedAmount).ToString("N") ?? string.Empty;
                summaryAll.DueAmount = ((decimal)patientDetails.DueAmount).ToString("N") ?? string.Empty;
            }
            List<LabBillingModels> t_LabBillItem = (from a in _context.Tb_LabBillItem
                                                    join b in _context.Tb_InvestigationData on a.TestId equals b.InvestigationListId
                                                    where a.LabBillId == patientDetails.LabBillId
                                                    select new LabBillingModels
                                                    {
                                                        Id = b.InvestigationListId,
                                                        Name = b.InvestigationListName,
                                                        LabBillItemId = a.LabBillItemId,
                                                        LabBillId = a.LabBillId,
                                                        TestAmount = a.TestAmount,
                                                        ReceivedAmount = a.ReceivedAmount,
                                                        DiscountAmount = a.DiscountAmount,
                                                        DueAmount = a.DueAmount,
                                                        Quantity = a.Quantity
                                                    }).ToList();

            var generalTest = (from a in _context.Tb_LabBillItem
                               join b in _context.Tb_InvestigationDataList on a.TestId equals b.InvestigationDataId
                               where a.LabBillId == patientDetails.LabBillId
                               select new LabBillingModels
                               {
                                   Id = b.InvestigationListId,
                                   Name = b.InvestigationListItem,
                                   LabBillItemId = a.LabBillItemId,
                                   LabBillId = a.LabBillId,
                                   TestAmount = a.TestAmount,
                                   ReceivedAmount = a.ReceivedAmount,
                                   DiscountAmount = a.DiscountAmount,
                                   DueAmount = a.DueAmount,
                                   Quantity = a.Quantity
                               }).ToList();

            var tb_LabBillItem = t_LabBillItem.Concat(generalTest).ToList();

            var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNumber).ToList();

            decimal? totalamount = 0;

            for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            {
                totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            }

            //summaryAll.ReturnItemTotalAmount = "00.00";
            //summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");
            summaryAll.ReturnItemTotalAmount = "00.00";
            // summaryAll.CreatedBy = createdBy;
            summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount - (decimal)patientDetails.DiscountAmount).ToString("N");
            summaryAll.AmountInWords = MoneyConvFn(summaryAll.NetPayable);
            summaryAll.ReceivedAmount = ((decimal)patientDetails.ReceivedAmount).ToString("N");
            summaryAll.DiscountAmount = ((decimal)patientDetails.DiscountAmount).ToString("N");
            summaryAll.ReturnAmount = ((decimal)patientDetails.ReturnAmount).ToString("N");
            summaryAll.CreatedBy = (from u in _context.Users where u.Id == patientDetails.UserId select u.UserName).FirstOrDefault() ?? "";
            summaryAll.SettledBy = (from u in _context.Users where u.Id == patientDetails.SettledBy select u.UserName).FirstOrDefault() ?? "";
            summaryAll.LabItems = tb_LabBillItem;
             var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
             summaryAll.Tb_Hospital = hospitalNames.FirstOrDefault();
            return new Rotativa.AspNetCore.ViewAsPdf("PrintBillReportPDF", summaryAll);
            //return View(summaryAll);
        }
        public static string MoneyConvFn(string MVal)
        {
            string TxtMon = MVal;
            string iout = "";

            if (TxtMon.Trim().Length > 18)
            {
                iout = "Maximum 18 digits only Allowed";
            }
            else
            {
                iout = NToW(TxtMon.Trim());
            }

            return iout;
        }
        public static string NToW(string ParaNum)
        {

            if (ParaNum.Length > 18)
            {
                return "Maximum 18 digits only Allowed";
            }
            decimal a1 = Convert.ToDecimal(ParaNum);
            Int64 a2 = (Int64)decimal.Floor(a1);
            decimal a3 = a1 - a2;
            if (a2.ToString().Length > 18)
            {
                return "Maximum 18 digits only Allowed";
            }

            Int64 Part1 = default(Int64);
            Int64 Part2 = default(Int64);
            Int64 Part3 = default(Int64);
            Int64 TempV1 = default(Int64);
            Int64 TempV2 = default(Int64);
            TempV1 = TempV2 = Part1 = Part2 = Part3 = 0;
            Int64 Fr = (Int64)(a3 * 100);
            TempV1 = a2;

            TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
            Part1 = TempV1 - TempV2 * 10000000;
            TempV1 = TempV2;

            if (TempV1 >= 10000000)
            {
                TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
                Part2 = TempV1 - TempV2 * 10000000;
                TempV1 = TempV2;
            }
            else
            {
                Part2 = TempV1;
                TempV1 = 0;
            }

            if (TempV1 >= 10000000)
            {
                TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
                Part3 = TempV1 - TempV2 * 10000000;
                TempV1 = TempV2;
            }
            else
            {
                Part3 = TempV1;
                TempV1 = 0;
            }
            if (TempV1 >= 10000000)
            {
                return "Rupees Conversion Error: Number exceeds the Length 21 digits";
            }

            string NName = "";
            int ln = NName.Trim().Length;

            if (Part3 > 0)
            {
                NName = NName.Trim() + NToWConv(Part3.ToString()) + " Crore Crore ";
            }
            if (Part2 > 0)
            {
                if (Part2 == 1)
                {
                    NName = NName.Trim() + "" + NToWConv(Part2.ToString()) + " Crore ";
                }
                else
                {
                    NName = NName.Trim() + "" + NToWConv(Part2.ToString()) + " Crores ";
                }
            }
            if (Part1 > 0)
            {
                NName = NName.Trim() + "" + NToWConv(Part1.ToString());
            }
            if (NName.Trim().Length > 0)
            {
                NName = " " + NName;
                //NName = "Rupees " + NName;
            }
            if (Fr > 0)
            {
                if (NName.Trim().Length > 0)
                {
                    NName = NName.Trim() + " And " + NToWConv(Fr.ToString()) + " Paise";
                }
                else
                {
                    NName = NToWConv(Fr.ToString()) + " Paise";
                }
            }
            if (NName.Trim().Length > 0)
            {
                NName = NName + " Rupees Only";
            }
            return NName;
        }

        private static string NToWConv(String aaa)
        {
            Int64[] no = new Int64[10];
            int k = 0;
            string a = "";
            k = aaa.Length;
            for (int j = 0; j <= 6; j++)
            {
                if (k > 0)
                {
                    no[j] = Convert.ToInt64(aaa.Substring(k - 1, 1));
                }
                else
                {
                    no[j] = 0;
                }
                k = k - 1;
            }

            a = a + sxsn(no[6], no[5]);
            a = a + frfv(no[4], no[3]);
            a = a + three(no[2]);

            if (a.Trim().Length > 0)
            {
                if (no[1] != 0 || no[0] != 0)
                {
                    a = a + " And ";
                }
            }

            a = a + two(no[1], no[0]);
            if (no[1] != 1)
            {
                a = a + One(no[0]);
            }
            return a;
        }

        private static string sxsn(Int64 x, Int64 y)
        {
            if (x == 0 && y == 0)
            {
                return "";
            }
            else
            {
                if (x != 0)
                {
                    if (x != 1)
                    {
                        return two(x, y) + One(y) + " Lakhs ";
                    }
                    else
                    {
                        return two(x, y) + " Lakhs ";
                    }
                }
                else
                {
                    return One(y) + " Lakh ";
                }
            }
        }
        private static string frfv(Int64 x, Int64 y)
        {
            if (x == 0 && y == 0)
            {
                return "";
            }
            else
            {
                if (x != 0)
                {
                    if (x != 1)
                    {
                        return two(x, y) + One(y) + " Thousand ";
                    }
                    else
                    {
                        return two(x, y) + " Thousand ";
                    }
                }
                else
                {
                    return One(y) + " Thousand ";
                }
            }
        }


        private static string three(Int64 x)
        {
            if (x != 0)
            {
                //to avoid empty hundred for 1000
                string xx = One(x) + " Hundred ";
                return xx;
            }
            else
            {
                return "";
            }
        }


        private static string two(Int64 x, Int64 y)
        {
            switch (x)
            {
                case 1:
                    switch (y)
                    {
                        case 0:
                            return "Ten";
                        case 1:
                            return "Eleven";
                        case 2:
                            return "Twelve";
                        case 3:
                            return "Thirteen";
                        case 4:
                            return "Fourteen";
                        case 5:
                            return "Fifteen";
                        case 6:
                            return "Sixteen";
                        case 7:
                            return "Seventeen";
                        case 8:
                            return "Eighteen";
                        case 9:
                            return "Nineteen";
                        default:
                            return "";
                    }
                    break;
                case 2:
                    return "Twenty ";
                case 3:
                    return "Thirty ";
                case 4:
                    return "Forty ";
                case 5:
                    return "Fifty ";
                case 6:
                    return "Sixty ";
                case 7:
                    return "Seventy ";
                case 8:
                    return "Eighty ";
                case 9:
                    return "Ninety ";
                default:
                    return "";
            }
        }


        private static string One(Int64 x)
        {
            switch (x)
            {
                case 1:
                    return "One";
                case 2:
                    return "Two";
                case 3:
                    return "Three";
                case 4:
                    return "Four";
                case 5:
                    return "Five";
                case 6:
                    return "Six";
                case 7:
                    return "Seven";
                case 8:
                    return "Eight";
                case 9:
                    return "Nine";
                default:

                    return "";
            }
        }
        public IActionResult PrintBillReport(string BillNo)
        {
            var loginUserId = GetCurrentUserId(Usermanager);
            var loginUserRoll = GetCurrentUserRole(User);

            var LabBill = _context.Tb_LabBills.Where(a => a.BillNumber == BillNo).FirstOrDefault();

            var patient = _context.Tb_PatientRegistration.Where(b => b.PatientRegistrationId == LabBill.PatientRegistrationId).FirstOrDefault();

            var labitems = (from a in _context.Tb_LabBillItem
                            join b in _context.Tb_InvestigationData on a.TestId equals b.InvestigationListId
                            join c in _context.Tb_TestCharges on a.TestId equals c.InvestigationListId
                            where a.LabBillId == LabBill.LabBillId
                            select new
                            {
                                b.InvestigationListName,
                            }).ToList();

            string testNames = "";
            //var lists = (from a in _context.Tb_LabBillItem
            //             join b in _context.Tb_LabBills on a.LabBillId equals b.LabBillId
            //             join c in _context.Tb_InvestigationData on a.TestId equals c.InvestigationListId
            //             where b.LabBillId == a.LabBillId
            //             select c.InvestigationListName).ToList();
            foreach (var i in labitems)
            {
                testNames += i.InvestigationListName + ", ";
            }
            if (!string.IsNullOrEmpty(testNames))
            {
                testNames = testNames.Remove(testNames.Length - 2);
            }





            try
            {
                //var result = commonData(id);
                DataTable dt = new DataTable("Grid");

                List<DataColumn> col = new List<DataColumn>();
                col.Add(new DataColumn("Sr.No.", typeof(int)));
                col.Add(new DataColumn("Patient Name", typeof(string)));
                col.Add(new DataColumn("Bill No", typeof(string)));
                col.Add(new DataColumn("Test", typeof(string)));
                col.Add(new DataColumn("Bill Date", typeof(string)));
                col.Add(new DataColumn("Return Bill Date", typeof(string)));
                col.Add(new DataColumn("Amount", typeof(double)));
                col.Add(new DataColumn("Return Amount", typeof(double)));
                col.Add(new DataColumn("Due Amount", typeof(double)));

                dt.Columns.AddRange(col.ToArray());
                int i = 0;
                double? RA = 0;
                double? ReAmt = 0;
                double? D = 0;



                //foreach (var item in labitems)
                //{
                i = i + 1;
                dt.Rows.Add(i,
                            patient.Name,
                           LabBill.BillNumber,
                           testNames,
                           LabBill.BillDate.ToShortDateString(),
                           LabBill.ReturnDatetime,
                           LabBill.ReceivedAmount,
                           LabBill.ReturnAmount,
                           LabBill.DueAmount
                           );

                RA = RA + (LabBill.ReturnAmount != null ? LabBill.ReturnAmount : 0);
                ReAmt = ReAmt + (LabBill.ReceivedAmount != null ? LabBill.ReceivedAmount : 0);
                D = D + (LabBill.DueAmount != null ? LabBill.DueAmount : 0);
                //}
                DataRow dr = dt.NewRow();
                dr[5] = "Total";
                dr[6] = Convert.ToDecimal(ReAmt);
                dr[7] = Convert.ToDecimal(RA);
                dr[8] = Convert.ToDecimal(D);
                dt.Rows.Add(dr);

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Due Report");
                    wb.Worksheet(1).Columns().AdjustToContents();
                    wb.Worksheet(1).Rows().AdjustToContents();
                    wb.Worksheet(1).Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "lAB Bill Report.xlsx");
                    }
                }
            }
            catch (Exception e)
            {
                return Json("");
            }
        }
        public IActionResult DetailLabView(string billnumber)
        {
            try
            {


                ViewBag.BillNo = billnumber;
                var Noramllist = (from a in _context.Tb_LabBillItem
                                  join b in _context.Tb_LabBills on a.LabBillId equals b.LabBillId
                                  join c in _context.Tb_InvestigationData on a.TestId equals c.InvestigationListId
                                  where b.BillNumber == billnumber
                                  select new { c.InvestigationListName, c.InvestigationListId }).ToList();

                var generalList = (from a in _context.Tb_LabBillItem
                                   join b in _context.Tb_LabBills on a.LabBillId equals b.LabBillId
                                   join c in _context.Tb_InvestigationDataList on a.TestId equals c.InvestigationDataId
                                   where b.BillNumber == billnumber
                                   select new
                                   {
                                       InvestigationListName = c.InvestigationListItem,
                                       InvestigationListId = c.InvestigationDataId
                                   }).ToList();
                var list = Noramllist.Concat(generalList).ToList();

                //ViewBag.lists = list.Select(x=>x.InvestigationListName);

                ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();
                ViewBag.labdetail = _context.Tb_LabBills.Where(x => x.BillNumber == billnumber).ToList();
                //Load Department

                int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
                ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

                //Get Employee
                ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

                ViewBag.Billnumber = billnumber;


                //var objDate = (from m in _context.Tb_LabBills
                //               where m.BillNumber == billnumber
                //               select new
                //               {
                //                   BillNumber = m.BillNumber,
                //                   Name = m.Tb_PatientRegistration.Name,
                //                   Age = m.Tb_PatientRegistration.Age,
                //                   Sex = m.Tb_PatientRegistration.Sex,
                //                   CardNo = m.Tb_PatientRegistration.CardNo,
                //                   Doctor = m.Tb_HospitalVisit.Doctor,
                //                   DoctorId = m.Tb_HospitalVisit.DoctorId,
                //                   Department = m.Tb_HospitalVisit.Department,
                //                   DepartmentId = m.Tb_HospitalVisit.DepartmentId,
                //                   PaitentRegistraionId = m.Tb_PatientRegistration.PatientRegistrationId,
                //                   ReportStatus = m.ReportStatus,
                //                   LabInvestigationId = m.LabInvestigationId
                //               }).FirstOrDefault();
                //ViewBag.PatientRegistrationId = objDate.PaitentRegistraionId;
                //ViewBag.Doctor = objDate.Doctor;
                //ViewBag.Name = objDate.Name;
                //ViewBag.Age = objDate.Age;
                //ViewBag.Sex = objDate.Sex;
                //ViewBag.CardNo = objDate.CardNo;
                //ViewBag.DoctorId = objDate.DoctorId;
                //ViewBag.DepartmentId = objDate.DepartmentId;
                //ViewBag.Dept = objDate.Department;

                var objDate = (from m in _context.Tb_LabBills
                               where m.BillNumber == billnumber
                               select new
                               {
                                   BillNumber = m.BillNumber,
                                   CardNo = m.cardNo,
                                   ReportStatus = m.ReportStatus,
                                   LabInvestigationId = m.LabInvestigationId,
                                   Department=m.Tb_HospitalVisit.Department,
                                   DepartmentId=m.Tb_HospitalVisit.DepartmentId,
                                   // Check if the patient is Non-Hospital (NHP)
                                   IsNonHospitalPatient = m.cardNo.StartsWith("NHP"),

                                   // Fetch patient details (same for both Hospital & NHP patients)
                                   Name = m.cardNo.StartsWith("NHP")
                                           ? _context.Tb_NonHospitalPatient
                                                     .Where(nhp => nhp.UHID == m.cardNo)
                                                     .Select(nhp => nhp.Name)
                                                     .FirstOrDefault()
                                           : m.Tb_PatientRegistration.Name,

                                   Age = m.cardNo.StartsWith("NHP")
                                           ? _context.Tb_NonHospitalPatient
                                                     .Where(nhp => nhp.UHID == m.cardNo)
                                                     .Select(nhp => nhp.Age)
                                                     .FirstOrDefault()
                                           : m.Tb_PatientRegistration.Age,

                                   Sex = m.cardNo.StartsWith("NHP")
                                           ? _context.Tb_NonHospitalPatient
                                                     .Where(nhp => nhp.UHID == m.cardNo)
                                                     .Select(nhp => nhp.Sex)
                                                     .FirstOrDefault()
                                           : m.Tb_PatientRegistration.Sex,

                                   // Patient Registration ID (Different for NHP and Hospital Patients)
                                   PatientRegistrationId = m.cardNo.StartsWith("NHP")
                                           ? _context.Tb_NonHospitalPatient
                                                     .Where(nhp => nhp.UHID == m.cardNo)
                                                     .Select(nhp => nhp.NonPatientId) // Assuming correct field
                                                     .FirstOrDefault()
                                           : m.Tb_PatientRegistration.PatientRegistrationId,

                                   // Fetch Doctor Name for NHP or Hospital Patient
                                   DoctorId = m.cardNo.StartsWith("NHP")
                           ? _context.Tb_DepartmentConfigure
                                     .Where(dc => dc.Designation.ToLower() == "doctor")
                                     .OrderBy(dc => dc.Name)
                                     .Select(dc => dc.StaffId)
                                     .FirstOrDefault()
                           : m.Tb_HospitalVisit.DoctorId,

                                   Doctor = m.cardNo.StartsWith("NHP")
                                              ? _context.Tb_NonHospitalPatient
                                                     .Where(nhp => nhp.UHID == m.cardNo)
                                                     .Select(nhp => nhp.Doctor) // Assuming correct field
                                                     .FirstOrDefault()
                                              : m.Tb_HospitalVisit.Doctor,

                                   // Fetch Department based on Doctor for NHP
                                   //Department = m.Tb_PatientRegistration.CardNo.StartsWith("NHP")
                                   //            ? _context.Tb_Doctor
                                   //                      .Where(d => d.DoctorName == (_context.Tb_NonHospitalPatient
                                   //                                                   .Where(nhp => nhp.UHID == m.Tb_PatientRegistration.CardNo)
                                   //                                                   .Select(nhp => nhp.Doctor)
                                   //                                                   .FirstOrDefault()))
                                   //                      .Select(d => d.Department)
                                   //                      .FirstOrDefault()
                                   //            : m.Tb_HospitalVisit.Department,

                                   //DepartmentId = m.Tb_PatientRegistration.CardNo.StartsWith("NHP")
                                   //               ? _context.Tb_Doctor
                                   //                         .Where(d => d.DoctorName == (_context.Tb_NonHospitalPatient
                                   //                                                      .Where(nhp => nhp.UHID == m.Tb_PatientRegistration.CardNo)
                                   //                                                      .Select(nhp => nhp.Doctor)
                                   //                                                      .FirstOrDefault()))
                                   //                         .Select(d => d.DepartmentId)
                                   //                         .FirstOrDefault()
                                   //               : m.Tb_HospitalVisit.DepartmentId
                               }).FirstOrDefault();

                if (objDate != null)
                {
                    ViewBag.PatientRegistrationId = objDate.PatientRegistrationId;
                    ViewBag.Doctor = objDate.Doctor;
                    ViewBag.Name = objDate.Name;
                    ViewBag.Age = objDate.Age;
                    ViewBag.Sex = objDate.Sex;
                    ViewBag.CardNo = objDate.CardNo;
                    ViewBag.DoctorId = objDate.DoctorId;
                    ViewBag.DepartmentId = objDate.DepartmentId;
                    ViewBag.Dept = objDate.Department;
                }
                else
                {
                    // Handle null case to avoid runtime exceptions
                    ViewBag.PatientRegistrationId = "";
                    ViewBag.Doctor = "";
                    ViewBag.Name = "";
                    ViewBag.Age = "";
                    ViewBag.Sex = "";
                    ViewBag.CardNo = "";
                    ViewBag.DoctorId = "";
                    ViewBag.DepartmentId = "";
                    ViewBag.Dept = "";
                }




                var result = new List<InvestigationList>();
                var res = GetInvestigationDataList2(list.Select(x => x.InvestigationListId).ToArray());
                if (objDate.LabInvestigationId != null && objDate.LabInvestigationId != 0)
                {

                    foreach (var item in res)
                    {
                        var obj = new InvestigationList();

                        var tempList = new List<InvestigationSubList>();
                        var IsEdited = false;
                        foreach (var temp in item.InvestigationSubLists)
                        {
                            var isCheck = (from a in _context.Tb_LabInvestigationDetails
                                           where a.InvestigationDataId == temp.InvestigationSubListId &&
                                           a.LabInvestigationId == objDate.LabInvestigationId
                                           select a.NormalValue).SingleOrDefault();
                            if (isCheck != "0")
                            {
                                IsEdited = true;
                            }
                        }
                        ViewBag.IsEdited = IsEdited;
                        if (IsEdited)
                        {
                            foreach (var item1 in item.InvestigationSubLists)
                            {
                                var t = (from a in _context.Tb_LabInvestigationDetails
                                         where a.InvestigationDataId == item1.InvestigationSubListId &&
                                         a.LabInvestigationId == objDate.LabInvestigationId
                                         select new InvestigationSubList
                                         {
                                             InvestigationListId = item1.InvestigationListId,
                                             InvestigationSubListId = item1.InvestigationSubListId,
                                             CategoryName = item1.CategoryName,
                                             InvestigationSubListName = item1.InvestigationSubListName,
                                             NegativeValue = item1.NegativeValue,
                                             NormalValue = a.NormalValue,
                                             EditedNormalValue = item1.NormalValue,
                                             Result = a.Result,
                                             Unit = item1.Unit,
                                             IsMultiValue = item1.IsMultiValue

                                         }).SingleOrDefault();
                                if (t != null)
                                {
                                    tempList.Add(t);
                                }
                                else
                                {
                                    tempList.Add(item1);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item1 in item.InvestigationSubLists)
                            {
                                var t = (from a in _context.Tb_LabInvestigationDetails
                                         where a.InvestigationDataId == item1.InvestigationSubListId &&
                                         a.LabInvestigationId == objDate.LabInvestigationId
                                         select new InvestigationSubList
                                         {
                                             InvestigationListId = item1.InvestigationListId,
                                             InvestigationSubListId = item1.InvestigationSubListId,
                                             CategoryName = item1.CategoryName,
                                             InvestigationSubListName = item1.InvestigationSubListName,
                                             NegativeValue = item1.NegativeValue,
                                             NormalValue = item1.NormalValue,
                                             Result = a.Result,
                                             Unit = item1.Unit,
                                             IsMultiValue = item1.IsMultiValue

                                         }).SingleOrDefault();
                                if (t != null)
                                {
                                    tempList.Add(t);
                                }
                                else
                                {
                                    tempList.Add(item1);
                                }
                            }
                        }


                        obj.InvestigationListName = item.InvestigationListName; ;
                        obj.InvestigationListId = item.InvestigationListId;
                        obj.InvestigationSubLists = tempList;

                        result.Add(obj);
                    }
                    HttpContext.Session.SetString("IsTopMenu", "false");
                    ViewBag.IsTopMenu = "false";

                    return View(result);
                }
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";

                return View(res);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public JsonResult GetInvestigationDataList1(string billnumber)
        {
            try
            {
                var objLab = _context.Tb_LabBills.Where(x => x.BillNumber == billnumber).ToList();

                //var objLab = _context.Tb_InvestigationData.ToList();
                return Json(objLab);

            }
            catch (Exception ex)
            {
                return null;
            }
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
        public List<InvestigationList> GetInvestigationDataList2(int[] InvestigationListId)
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
                            NegativeValue = x.NegativeValue,
                            CategoryName = (from a in _context.Tb_InvestigationCategory
                                            where (a.InvestigationCategoryId == x.InvestigationCategoryId)
                                            select a.InvestigationCategoryName).First(),
                            IsMultiValue = x.IsMultiNormalValue

                        }).ToList();

                    result.Add(obj);
                }
                //General
                var investigationList1 = _context.Tb_InvestigationDataList
                    .Where(x => InvestigationListId.ToList().Contains(x.InvestigationDataId)).ToList();
                if (investigationList1.Count > 0)
                {
                    var generalNme = _context.Tb_InvestigationData.Where(x => x.InvestigationListName == "General").FirstOrDefault();

                    var obj1 = new InvestigationList();
                    obj1.InvestigationListId = generalNme.InvestigationListId;
                    obj1.InvestigationListName = generalNme.InvestigationListName;

                    obj1.InvestigationSubLists = new List<InvestigationSubList>();
                    var sub = new List<InvestigationSubList>();
                    foreach (var item in investigationList1)
                    {
                        var temp = _context.Tb_InvestigationDataList
                                .Where(x => x.InvestigationDataId == item.InvestigationDataId)
                                .Select(x => new InvestigationSubList()
                                {

                                    InvestigationSubListId = x.InvestigationDataId,
                                    InvestigationSubListName = x.InvestigationListItem,
                                    NormalValue = x.NormalValue,
                                    NegativeValue = x.NegativeValue,
                                    CategoryName = (from a in _context.Tb_InvestigationCategory
                                                    where (a.InvestigationCategoryId == x.InvestigationCategoryId)
                                                    select a.InvestigationCategoryName).First(),
                                    IsMultiValue = x.IsMultiNormalValue

                                }).FirstOrDefault();
                        sub.Add(temp);
                    }
                    obj1.InvestigationSubLists = sub;
                    result.Add(obj1);
                }

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public JsonResult LabInvestigation(string billnumber)
        {
            ViewBag.InvestigationData = _context.Tb_InvestigationData.ToList();
            var labdetail = _context.Tb_LabBills.Where(x => x.BillNumber == billnumber).FirstOrDefault();
            //Load Department
            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

            //Get Employee
            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            return Json("");
        }

        public IActionResult PrintReport(string id)
        {
            try
            {
                var data = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration).Where(x => x.Tb_PatientRegistration.CardNo == id).FirstOrDefault();
                ViewBag.CardNo = id;
                return new Rotativa.AspNetCore.ViewAsPdf("PrintReport", data);
            }
            catch (Exception ex)
            {

                return null;
            }

        }
        public JsonResult SaveLabListItem(Tb_LabBills tb_LabBills)
        {
            try
            {
                if (tb_LabBills.LabBillId == 0)
                {
                    _context.Tb_LabBills.Add(tb_LabBills);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_LabBills.FirstOrDefault(x => x.LabBillId == tb_LabBills.LabBillId);
                    obj.InvestigationListId = tb_LabBills.InvestigationListId;
                    obj.TotalAmount = tb_LabBills.TotalAmount;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetLabListName(int LabBillId)
        {
            try
            {
                var obj = _context.Tb_LabBills.FirstOrDefault(x => x.LabBillId == LabBillId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
        public JsonResult getUsers(string departmentID)
        {
            var users = Usermanager.Users.Where(x => x.DepartmentId == System.Convert.ToInt32(departmentID) && x.StaffId != null).ToList();
            return Json(users);
        }

        [HttpPost]
        public JsonResult AddNotification(string notification, IList<IFormFile> image)
        {
            try
            {
                var notificationDetails = JsonConvert.DeserializeObject<UserNotification>(notification);
                var fromUser = Usermanager.Users.Where(x => x.Id == GetCurrentUserId(Usermanager)).FirstOrDefault();
                foreach (string sendId in notificationDetails.ToUserId.Split(','))
                {
                    var notify = new Tb_UserNotification();
                    notify.FromUserId = fromUser.Id;
                    notify.ToUserId = Convert.ToInt64(sendId);
                    notify.Subject = notificationDetails.Subject;
                    notify.Message = notificationDetails.Message;
                    notify.UploadedFile = notificationDetails.UploadedFile;
                    notify.CreatedDate = DateTime.Now;
                    notify.isRead = false;
                    _context.Tb_UserNotification.Add(notify);
                }
                _context.SaveChanges();

                if (image != null)
                {
                    foreach (var files in image)
                    {
                        UploadFileMessage(files, this.Environment.WebRootPath + "\\Cura\\NotifyMsgFiles");
                    }
                }

            }
            catch (Exception ex)
            {

                throw;
            }

            return Json("Saved Successfully");
        }
        public JsonResult GetPermissions()
        {
            try
            {
                var loginUserId = GetCurrentUserId(Usermanager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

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
                ViewBag.Permission = Permission;
                return Json(Permission);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
        [HttpPost]
        public JsonResult UpdateNotification(string id)
        {
            try
            {
                var notification = _context.Tb_UserNotification.Where(x => x.Id == Convert.ToInt64(id)).FirstOrDefault();
                if (notification.Id != 0)
                {
                    notification.isRead = true;
                    notification.View_at = DateTime.Now;
                    _context.Entry(notification).State = EntityState.Modified;
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return Json("Saved Successfully");
        }


        [HttpPost]
        public JsonResult GetNotification(string id)
        {
            int takecount = Convert.ToInt32(id);
            if (takecount > 0)
            {
                var Notifications = (from u in _context.Users
                                     join m in _context.Tb_UserNotification on u.StaffId equals m.ToUserId into userdet
                                     from m in userdet.DefaultIfEmpty()
                                     join fu in _context.Users on m.FromUserId equals fu.Id into frmusr
                                     from fu in frmusr.DefaultIfEmpty()
                                     join dd in _context.Tb_DataListItem on fu.DepartmentId equals dd.DataListItemId
                                     where u.Id == GetCurrentUserId(Usermanager) && dd.DataListId == 11
                                     orderby m.CreatedDate descending
                                     select new NotificationAlert()
                                     {
                                         id = m.Id,
                                         Subject = m.Subject,
                                         Message = m.Message,
                                         UploadedFile = m.UploadedFile,
                                         fromDept = fu.DepartmentId,
                                         fromUser = fu.UserName,
                                         fromDeptName = dd.DataListItem,
                                         CreatedDate = m.CreatedDate.ToString("dd-MM-yyyy hh:mm tt"),
                                         isRead = m.isRead,
                                         image = _context.Tb_Staff.Where(x => x.StaffId == fu.StaffId).Select(x => x.Image).FirstOrDefault()
                                     }).Take(takecount).ToList();
                return Json(Notifications);
            }
            else
            {
                var Notifications = (from u in _context.Users
                                     join m in _context.Tb_UserNotification on u.StaffId equals m.ToUserId into userdet
                                     from m in userdet.DefaultIfEmpty()
                                     join fu in _context.Users on m.FromUserId equals fu.Id into frmusr
                                     from fu in frmusr.DefaultIfEmpty()
                                     join staff in _context.Tb_Staff on u.StaffId equals staff.StaffId
                                     join dd in _context.Tb_DataListItem on fu.DepartmentId equals dd.DataListItemId
                                     where u.Id == GetCurrentUserId(Usermanager) && dd.DataListId == 11
                                     orderby m.CreatedDate descending
                                     select new NotificationAlert()
                                     {
                                         id = m.Id,
                                         Subject = m.Subject,
                                         Message = m.Message,
                                         UploadedFile = m.UploadedFile,
                                         fromDept = fu.DepartmentId,
                                         fromUser = fu.UserName,
                                         fromDeptName = dd.DataListItem,
                                         CreatedDate = m.CreatedDate.ToString("dd-MM-yyyy hh:mm tt"),
                                         isRead = m.isRead,
                                         image = _context.Tb_Staff.Where(x => x.StaffId == fu.StaffId).Select(x => x.Image).FirstOrDefault()
                                     }).ToList();
                return Json(Notifications);
            }
        }


    }

}