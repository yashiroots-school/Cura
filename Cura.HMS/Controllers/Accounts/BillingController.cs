using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Cura.HMS.Models;
//using Cura.HMS.Models.Common;
using Cura.HMS.Models.Context;
using Cura.HMS.Viewmodels;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Common;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers.Accounts
{
    public class BillingController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public BillingController(CuraDbContext context,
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
                return View();
            }
            catch (Exception)
            {
                return null;
                //throw;
            }

        }
        public IActionResult Report()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                string loginUserRoll = GetCurrentUserRole(User);
                ViewBag.loginUserRoll = loginUserRoll;
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }

        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters, string fromdate, string todate)
        {
            try
            {
                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;

                var loginUserRoll = GetCurrentUserRole(User);

                if (dtParameters.Order != null)
                {
                    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                }
                else
                {
                    orderCriteria = "consultancyBillId";
                    orderAscendingDirection = true;
                }

                if (orderCriteria.Equals("editedBy", StringComparison.OrdinalIgnoreCase))
                    orderCriteria = "returnUserId";

                var startDate = Convert.ToDateTime(fromdate);
                var endDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);

                var result = await _context.Tb_ConsultancyBill.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.BillDate.Date >= startDate && x.BillDate <= endDate).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => r.Tb_PatientRegistration.Name != null && r.Tb_PatientRegistration.Name.ToUpper().Contains(searchBy.ToUpper())
                    || r.ConsultancyBillId.ToString().ToUpper().Contains(searchBy.ToUpper()))
                        .ToList();
                }

                result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();
                var filteredResultsCount = result.Count();

                var totalResultsCount = await _context.Tb_ConsultancyBill
                    .Where(x => x.BillDate.Date >= startDate && x.BillDate <= endDate).CountAsync();

                List<ConsultancyBillDTO> finalResult = new List<ConsultancyBillDTO>();
                foreach (Tb_ConsultancyBill bill in result)
                {
                    ConsultancyBillDTO dto = new ConsultancyBillDTO();
                    dto.Tb_PatientRegistration = bill.Tb_PatientRegistration;
                    dto.Tb_PatientRegistration.Name = bill.Tb_PatientRegistration.Name;
                    dto.BillDate = bill.BillDate;
                    dto.ConsultancyBillId = bill.ConsultancyBillId;

                    ApplicationUser createdByUser = _userManager.Users.Where(x => x.Id == bill.UserId).FirstOrDefault();
                    dto.CreatedBy = createdByUser != null ? createdByUser.UserName : string.Empty;

                    ApplicationUser editedByUser = _userManager.Users.Where(x => x.Id == bill.ReturnUserId).FirstOrDefault();
                    dto.EditedBy = editedByUser != null ? editedByUser.UserName : string.Empty;
                    finalResult.Add(dto);
                }


                var resultSet = finalResult.Select(x => x)
                       .Skip(dtParameters.Start)
                       .Take(dtParameters.Length)
                       .ToList();

                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = resultSet
                });
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public JsonResult GetReportSummary(string fromdate, string todate)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                //var consultancyBill = await _context.Tb_ConsultancyBill.ToListAsync();
                var consultancyBillDetail = new List<Tb_ConsultancyBill>();
                //if (loginUserRoll.ToLower() == "admin")
                //{
                //    consultancyBillDetail = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyTotalBill).
                //                           Where(x => x.BillDate >= fromDate && x.BillDate <= toDate).ToList();
                //}
                //else
                //{
                //    consultancyBillDetail = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyTotalBill).
                //                            Where(x => x.BillDate >= fromDate && x.BillDate <= toDate && x.UserId == loginUserId).ToList();
                //}

                //var consultancyBillDetail1 = consultancyBillDetail.Select(x => x.Tb_ConsultancyBillDeatil).ToList();
                //var patientDetails = _context.Tb_PatientRegistration.ToList();

                var consultancySummary = (from m in _context.Tb_ConsultancyBill.Include(x => x.Tb_HospitalVisit)
                                          join n in _context.Tb_PatientRegistration on m.PatientRegistrationId equals n.PatientRegistrationId
                                          join user in _context.Users on m.UserId equals user.Id
                                          where m.BillDate >= fromDate
                                          && m.BillDate <= toDate
                                          && (m.UserId == loginUserId || loginUserRoll.ToLower() == "admin")
                                          select new ConsultancySummary
                                          {
                                              TotalAmount = m.TotalAmount,
                                              Date = m.BillDate,
                                              TotalRecieved = m.ReceivedAmount,
                                              Name = n.Name,
                                              BillNo = m.ConsultancyBillId,
                                              ReturnAmount = m.ReturnAmount,
                                              StaffName = user.UserName,
                                              ReturnUserId = m.ReturnUserId,
                                              Doctor = m.Tb_HospitalVisit.Doctor,
                                              Department = m.Tb_HospitalVisit.Department,
                                              ReturnStaffName = m.ReturnUserId == null ? "" : _context.Users.Where(x => x.Id == m.ReturnUserId).Select(x => x.UserName).FirstOrDefault()
                                          }).ToList();




                var summaryAll = new ConsultancySummary();
                summaryAll.TotalAmount = consultancySummary.Sum(x => x.TotalAmount);
                summaryAll.Discount = consultancySummary.Sum(x => x.Discount);
                summaryAll.TotalRecieved = consultancySummary.Sum(x => x.TotalRecieved);
                summaryAll.DueAmount = consultancySummary.Sum(x => x.DueAmount);
                summaryAll.PreDue = consultancySummary.Sum(x => x.PreDue);
                summaryAll.ReturnAmount = consultancySummary.Sum(x => x.ReturnAmount);
                //summaryAll.GrandTotal = summaryAll.TotalAmount - summaryAll.ReturnAmount;
                summaryAll.GrandTotal = consultancySummary.Sum(x => x.TotalRecieved);

                return Json(new { consultancySummary, summaryAll });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }
        public JsonResult GetConsultancySummary(string fromdate, string todate)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var fromDate = Convert.ToDateTime(fromdate);
            var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
            var consultancyBillDetail = new List<Tb_ConsultancyBill>();

            if (loginUserRoll.ToLower() == "admin")
            {
                consultancyBillDetail = _context.Tb_ConsultancyBill.
                                       Where(x => x.BillDate >= fromDate && x.BillDate <= toDate).ToList();
            }
            else
            {
                consultancyBillDetail = _context.Tb_ConsultancyBill.
                                        Where(x => x.BillDate >= fromDate && x.BillDate <= toDate && x.UserId == loginUserId).ToList();
            }

            //var consultancyBillDetail1 = consultancyBillDetail.Select(x => x.Tb_ConsultancyBillDeatil).ToList();

            var consultancySummary = new ConsultancySummary();
            consultancySummary.TotalAmount = consultancyBillDetail.Sum(x => x.TotalAmount);
            //consultancySummary.Discount = consultancyBillDetail.Sum(x => x.Tb_ConsultancyTotalBill.Discount);
            consultancySummary.TotalRecieved = consultancyBillDetail.Sum(x => x.ReceivedAmount);
            //consultancySummary.DueAmount = consultancyBillDetail.Sum(x => x.Tb_ConsultancyTotalBill.TotalDue);
            //consultancySummary.PreDue = consultancyBillDetail.Sum(x => x.Tb_ConsultancyTotalBill.TotalDue);
            consultancySummary.ReturnAmount = consultancyBillDetail.Sum(x => x.ReturnAmount);
            consultancySummary.GrandTotal = consultancyBillDetail.Sum(x => x.ReceivedAmount);

            return Json(consultancySummary);
        }

        public JsonResult GetInPatientBillingReport(string fromdate, string todate)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                var consultancyBillDetail = new List<Tb_ConsultancyBill>();


                var billingSummary = (from m in _context.Tb_InPatientBilling
                                      join n in _context.Tb_PatientRegistration on m.PatientRegistrationId equals n.PatientRegistrationId
                                      join user in _context.Users on m.CreatedById equals user.Id
                                      where m.BillDate >= fromDate
                                      && m.BillDate <= toDate
                                      && (m.CreatedById == loginUserId || loginUserRoll.ToLower() == "admin")
                                      select new InPatientBillingReport
                                      {
                                          InvoiceNo = m.InvoiceNo,
                                          BillDate = m.BillDate.HasValue ? m.BillDate.Value.ToString("dd-MM-yyyy") : DateTime.Now.ToString("dd-MM-yyyy"),
                                          CardNo = n.CardNo,
                                          CreatedBy = m.CreatedBy,
                                          PatientName = n.Name,
                                          TotalAdvanceAdjusted = (m.TotalCharges > m.TotalAdvancePaid) ? m.TotalAdvancePaid.Value : m.TotalCharges.Value,
                                          TotalAdvanceReceived = m.TotalAdvancePaid.Value,
                                          TotalCharges = m.TotalCharges.Value,
                                          TotalAmountPaid = m.TotalReceiveAmount,
                                          TotalAmountReturned =m.ReturnAmount ?? 0
                                      }).ToList();


                var summaryAll = new InPatientBillingReport();
                summaryAll.TotalAdvanceAdjusted = billingSummary.Sum(x => x.TotalAdvanceAdjusted);
                summaryAll.TotalAdvanceReceived = billingSummary.Sum(x => x.TotalAdvanceReceived);
                summaryAll.TotalCharges = billingSummary.Sum(x => x.TotalCharges);
                summaryAll.TotalAmountPaid = billingSummary.Sum(x => x.TotalAmountPaid);
                summaryAll.TotalAmountReturned = billingSummary.Sum(x => x.TotalAmountReturned);
                summaryAll.GrandTotal = summaryAll.TotalAmountPaid - summaryAll.TotalAmountReturned;

                return Json(new { billingSummary, summaryAll });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        public JsonResult GetInPatientBillingReportSummary(string fromdate, string todate)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var fromDate = Convert.ToDateTime(fromdate);
            var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
            var billing = new List<Tb_InPatientBilling>();

            if (loginUserRoll.ToLower() == "admin")
            {
                billing = _context.Tb_InPatientBilling.
                                       Where(x => x.BillDate >= fromDate && x.BillDate <= toDate).ToList();
            }
            else
            {
                billing = _context.Tb_InPatientBilling.
                                        Where(x => x.BillDate >= fromDate && x.BillDate <= toDate && x.CreatedById == loginUserId).ToList();
            }

            var billingSummary = new InPatientBillingReport();
            billingSummary.TotalAdvanceAdjusted = billing.Sum(x => (x.TotalCharges > x.TotalAdvancePaid) ? x.TotalAdvancePaid.Value : x.TotalCharges.Value);
            billingSummary.TotalAdvanceReceived = billing.Sum(x => x.TotalAdvancePaid.Value);
            billingSummary.TotalCharges = billing.Sum(x => x.TotalCharges.Value);
            billingSummary.TotalAmountPaid = billing.Sum(x => x.TotalReceiveAmount);
            billingSummary.TotalAmountReturned = billing.Sum(x => x.ReturnAmount ?? 0);
            billingSummary.GrandTotal = billingSummary.TotalAmountPaid - billingSummary.TotalAmountReturned;

            return Json(billingSummary);
        }

        public JsonResult GetFreeConsultationSummary(string fromdate, string todate)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var fromDate = Convert.ToDateTime(fromdate);
            var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
            var billing = new List<FreeConsultation>();

            if (loginUserRoll.ToLower() == "admin")
            {
                billing = (from hv in _context.Tb_HospitalVisit
                           join pr in _context.Tb_PatientRegistration on hv.PatientRegistrationId equals
                           pr.PatientRegistrationId
                           join user in _context.Users on hv.UserId equals user.Id
                           where
  hv.Date >= fromDate && hv.Date <= toDate && hv.FreeConsultation == true
                           select new FreeConsultation()
                           {
                               TokenNo = hv.TokenNo,
                               Date = hv.Date.ToString("dd/MM/yyyy hh:mm:ss tt"),
                               Department = hv.Department,
                               Doctor = hv.Doctor,
                               PatientName = pr.Name,
                               User = user.UserName
                           }).ToList();
            }
            else
            {
                billing = (from hv in _context.Tb_HospitalVisit
                           join pr in _context.Tb_PatientRegistration on hv.PatientRegistrationId equals
                           pr.PatientRegistrationId
                           join user in _context.Users on hv.UserId equals user.Id
                           where
  hv.Date >= fromDate && hv.Date <= toDate && hv.FreeConsultation == true && hv.UserId == loginUserId
                           select new FreeConsultation()
                           {
                               TokenNo = hv.TokenNo,
                               Date = hv.Date.ToString("dd/MM/yyyy hh:mm:ss tt"),
                               Department = hv.Department,
                               Doctor = hv.Doctor,
                               PatientName = pr.Name,
                               User = user.UserName
                           }).ToList();
            }

            return Json(billing);
        }

        [HttpPost]
        public async Task<IActionResult> LoadTableCustomized([FromBody]DtParameters dtParameters, string fromdate, string todate)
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
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }
                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                //var consultancyBill = await _context.Tb_ConsultancyBill.ToListAsync();

                var consultancyBillDetail = await _context.Tb_ConsultancyBill
                    .Include(x => x.Tb_ConsultancyBillData)
                    .Include(x => x.Tb_PatientRegistration).
                                           Where(x => x.BillDate >= fromDate && x.BillDate <= toDate && x.UserId == loginUserId).ToListAsync();

                //var consultancyBillDetail1 = consultancyBillDetail.Select(x => x.Tb_ConsultancyBillDeatil).ToList();
                //var patientDetails = await _context.Tb_PatientRegistration.ToListAsync();
                var result = (from m in consultancyBillDetail
                              join dataitem in _context.Tb_ConsultancyBillDataList
                              on m.Tb_ConsultancyBillData.ConsultancyDataId equals dataitem.ConsultancyDataId
                              select new
                              {
                                  Type = m.Tb_ConsultancyBillData.ConsultancyDataName,
                                  charge = dataitem.ConsultancyListName,
                                  Date = m.BillDate,
                                  Id = m.ConsultancyBillId,
                                  BillNo = m.ConsultancyBillId,
                                  PatientName = m.Tb_PatientRegistration.Name,
                                  TotalAmount = m.TotalAmount,
                                  AmoundRecieved = m.ReceivedAmount
                              }).ToList();

                //var result = await _context.Tb_ConsultancyBill.Include(x=>x.Tb_ConsultancyBillDeatil).ToListAsync();
                //if (!string.IsNullOrEmpty(searchBy))
                //{
                //    result = result.Where(r => r.Tb_ConsultancyBillDeatil != null && r.PatientName.ToUpper().Contains(searchBy.ToUpper()) ||
                //                               r.Department != null && r.Department.ToUpper().Contains(searchBy.ToUpper()) ||
                //                               r.Category != null && r.Category.ToUpper().Contains(searchBy.ToUpper()))
                //        .ToList();
                //}
                //result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();
                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  Type = m.Type,
                                  Charge = m.charge,
                                  Date = m.Date,
                                  Id = m.Id,
                                  billNo = m.BillNo,
                                  patientname = m.PatientName,
                                  totalAmount = m.TotalAmount,
                                  amoundRecieved = m.AmoundRecieved
                              });
                var totalResultsCount = consultancyBillDetail.Count();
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
        public void GetPermissionsForCurrentUser(string IsConsultancy)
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

                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    IsCreate = true;
                    IsView = true;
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

                    if (IsConsultancy.Equals("CR"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("Consultancy")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsConsultancy.Equals("CS"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("ConsultancySummary")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsConsultancy.Equals("FC"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("FreeConsultation")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsConsultancy.Equals("IP"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("InPatientBilling")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsConsultancy.Equals("IPS"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("InPatientBillingSummary")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                }

                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
                ViewBag.IsView = IsView == null ? false : IsView;
            }
            catch (Exception ex)
            {
                //return Json("");
            }
        }
        public ActionResult ReportSummary(bool IsConsultancy)
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                GetPermissionsForCurrentUser("CR");
                return View();
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }
        public ActionResult ConsultancySummary()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                GetPermissionsForCurrentUser("CS");
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }

        public ActionResult FreeConsultation()
        {
            try
            {
                GetPermissionsForCurrentUser("FC");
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

        public ActionResult InPatientBillingReport()
        {
            try
            {
                GetPermissionsForCurrentUser("IP");
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        public ActionResult InPatientBillingReportSummary()
        {
            try
            {
                GetPermissionsForCurrentUser("IPS");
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

        [HttpPost]
        public JsonResult AutoComplete1(string prefix)
        {
            try
            {
                var list = (from m in _context.Tb_DataListItem
                                //  where m.DataListItem.ToLower().StartsWith(prefix.ToLower())
                            select new
                            {
                                val = m.DataListItemId,
                                label = m.DataListItem
                            }).ToList();

                return Json(list);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }
        public IActionResult PrintReportSummary(string fromdate, string todate)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            if (loginUserId == 0)
            {
                return RedirectToAction("LogIn", "Account");
            }

            var fromDate = Convert.ToDateTime(fromdate);
            var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
            //var consultancyBill = await _context.Tb_ConsultancyBill.ToListAsync();
            var consultancyBillDetail = new List<Tb_ConsultancyBill>();
            if (loginUserRoll.ToLower() == "admin")
            {
                consultancyBillDetail = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData)
                    .Include(x => x.Tb_PatientRegistration).
                                       Where(x => x.BillDate >= fromDate && x.BillDate <= toDate).ToList();
            }
            else
            {
                consultancyBillDetail = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData)
                    .Include(x => x.Tb_PatientRegistration).
                                        Where(x => x.BillDate >= fromDate && x.BillDate <= toDate && x.UserId == loginUserId).ToList();
            }
            //var consultancyBillDetail1 = consultancyBillDetail.Select(x => x.Tb_ConsultancyBillDeatil).ToList();
            var patientDetails = _context.Tb_PatientRegistration.ToList();

            var consultancySummary = (from m in consultancyBillDetail
                                      join user in _context.Users on m.UserId equals user.Id
                                      select new ConsultancyReportSummary
                                      {
                                          TotalAmount = m.TotalAmount,
                                          Date = m.BillDate,
                                          TotalRecieved = m.ReceivedAmount,
                                          Name = m.Tb_PatientRegistration.Name,
                                          BillNo = m.ConsultancyBillId,
                                          ReturnAmount = m.ReturnAmount,
                                          Username = user.UserName,
                                          ReturnBy = m.ReturnUserId == null ? "" : _context.Users.Where(x => x.Id == m.ReturnUserId).Select(x => x.UserName).FirstOrDefault()
                                      }).ToList();
            var data = new PrintConsutancyReportSummary();
            data.ConsultancySummary = consultancySummary;
            data.TotalAmount = consultancySummary.Sum(x => x.TotalAmount);
            data.Discount = consultancySummary.Sum(x => x.Discount);
            data.TotalRecieved = consultancySummary.Sum(x => x.TotalRecieved);
            data.DueAmount = consultancySummary.Sum(x => x.DueAmount);
            data.PreDue = consultancySummary.Sum(x => x.PreDue);
            data.ReturnAmount = consultancySummary.Sum(x => x.ReturnAmount);

            return new Rotativa.AspNetCore.ViewAsPdf("PrintReportSummary", data);
        }
        public IActionResult PrintConsultancySummary(string fromdate, string todate)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                var consultancyBillDetail = new List<Tb_ConsultancyBill>();
                if (loginUserRoll.ToLower() == "admin")
                {
                    consultancyBillDetail = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData)
                    .Include(x => x.Tb_PatientRegistration).
                                           Where(x => x.BillDate >= fromDate && x.BillDate <= toDate).ToList();
                }
                else
                {
                    consultancyBillDetail = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData)
                    .Include(x => x.Tb_PatientRegistration).
                                            Where(x => x.BillDate >= fromDate && x.BillDate <= toDate && (x.UserId == loginUserId)).ToList();
                }
                //var consultancyBillDetail1 = consultancyBillDetail.Select(x => x.Tb_ConsultancyBillDeatil).ToList();

                var consultancySummary = new ConsultancySummary();
                consultancySummary.TotalRecieved = consultancyBillDetail.Sum(x => x.ReceivedAmount);
                consultancySummary.TotalAmount = consultancyBillDetail.Sum(x => x.TotalAmount);
                consultancySummary.ReturnAmount = consultancyBillDetail.Sum(x => x.ReturnAmount);
                consultancySummary.GrandTotal = consultancyBillDetail.Sum(x => x.TotalAmount);

                return new Rotativa.AspNetCore.ViewAsPdf("PrintConsultancySummary", consultancySummary);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        public IActionResult PrintInPatientBillingReport(string fromdate, string todate)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            //var fromDate = Convert.ToDateTime(fromdate);
            //var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);           
            if (fromdate == null && todate == null)
            {
                fromdate = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                todate = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            }


            var consultancyBillDetail = new List<Tb_ConsultancyBill>();


            var billingSummary = (from m in _context.Tb_InPatientBilling
                                  join n in _context.Tb_PatientRegistration on m.PatientRegistrationId equals n.PatientRegistrationId
                                  join user in _context.Users on m.CreatedById equals user.Id
                                  where m.BillDate >= Convert.ToDateTime(fromdate)
                                  && m.BillDate <= Convert.ToDateTime(todate)
                                  && (m.CreatedById == loginUserId || loginUserRoll.ToLower() == "admin")
                                  select new InPatientBillingReport
                                  {
                                      InvoiceNo = m.InvoiceNo,
                                      BillDate = m.BillDate.HasValue ? m.BillDate.Value.ToString("dd-MM-yyyy") : DateTime.Now.ToString("dd-MM-yyyy"),
                                      CardNo = n.CardNo,
                                      CreatedBy = m.CreatedBy,
                                      PatientName = n.Name,
                                      TotalAdvanceAdjusted = (m.TotalCharges > m.TotalAdvancePaid) ? m.TotalAdvancePaid.Value : m.TotalCharges.Value,
                                      TotalAdvanceReceived = m.TotalAdvancePaid.Value,
                                      TotalCharges = m.TotalCharges.Value,
                                      TotalAmountPaid = m.TotalAmountDue > 0 ? m.TotalAmountDue.Value : 0,
                                      TotalAmountReturned = m.TotalAmountDue < 0 ? m.TotalAmountDue.Value : 0
                                  }).ToList();


            var summaryAll = new PrintInPatientBillingReport();
            summaryAll.billingReportSummary = billingSummary;
            summaryAll.TotalAdvanceAdjusted = billingSummary.Sum(x => x.TotalAdvanceAdjusted);
            summaryAll.TotalAdvanceReceived = billingSummary.Sum(x => x.TotalAdvanceReceived);
            summaryAll.TotalCharges = billingSummary.Sum(x => x.TotalCharges);
            summaryAll.TotalAmountPaid = billingSummary.Sum(x => x.TotalAmountPaid);
            summaryAll.TotalAmountReturned = billingSummary.Sum(x => x.TotalAmountReturned);
            summaryAll.GrandTotal = summaryAll.TotalAmountPaid - summaryAll.TotalAmountReturned;

            return new Rotativa.AspNetCore.ViewAsPdf("PrintInPatientBillingReport", summaryAll);
        }

        public IActionResult PrintInPatientBillingReportSummary(string fromdate, string todate)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                var billing = new List<Tb_InPatientBilling>();

                if (loginUserRoll.ToLower() == "admin")
                {
                    billing = _context.Tb_InPatientBilling.
                                           Where(x => x.BillDate >= fromDate && x.BillDate <= toDate).ToList();
                }
                else
                {
                    billing = _context.Tb_InPatientBilling.
                                            Where(x => x.BillDate >= fromDate && x.BillDate <= toDate && x.CreatedById == loginUserId).ToList();
                }

                var billingSummary = new PrintInPatientBillingReport();
                billingSummary.TotalAdvanceAdjusted = billing.Sum(x => (x.TotalCharges > x.TotalAdvancePaid) ? x.TotalAdvancePaid.Value : x.TotalCharges.Value);
                billingSummary.TotalAdvanceReceived = billing.Sum(x => x.TotalAdvancePaid.Value);
                billingSummary.TotalCharges = billing.Sum(x => x.TotalCharges.Value);
                billingSummary.TotalAmountPaid = billing.Sum(x => x.TotalAmountDue > 0 ? x.TotalAmountDue.Value : 0);
                billingSummary.TotalAmountReturned = billing.Sum(x => x.TotalAmountDue < 0 ? x.TotalAmountDue.Value : 0);
                billingSummary.GrandTotal = billingSummary.TotalAmountPaid - billingSummary.TotalAmountReturned;

                return new Rotativa.AspNetCore.ViewAsPdf("PrintInPatientBillingReportSummary", billingSummary);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        public IActionResult PrintFreeConsultationSummary(string fromdate, string todate)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var fromDate = Convert.ToDateTime(fromdate);
            var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
            var billing = new List<FreeConsultation>();

            if (loginUserRoll.ToLower() == "admin")
            {
                billing = (from hv in _context.Tb_HospitalVisit
                           join pr in _context.Tb_PatientRegistration on hv.PatientRegistrationId equals
                           pr.PatientRegistrationId
                           join user in _context.Users on hv.UserId equals user.Id
                           where
  hv.Date >= fromDate && hv.Date <= toDate && hv.FreeConsultation == true
                           select new FreeConsultation()
                           {
                               TokenNo = hv.TokenNo,
                               Date = hv.Date.ToString("dd/MM/yyyy hh:mm:ss tt"),
                               Department = hv.Department,
                               Doctor = hv.Doctor,
                               PatientName = pr.Name,
                               User = user.UserName
                           }).ToList();
            }
            else
            {
                billing = (from hv in _context.Tb_HospitalVisit
                           join pr in _context.Tb_PatientRegistration on hv.PatientRegistrationId equals
                           pr.PatientRegistrationId
                           join user in _context.Users on hv.UserId equals user.Id
                           where
  hv.Date >= fromDate && hv.Date <= toDate && hv.FreeConsultation == true && hv.UserId == loginUserId
                           select new FreeConsultation()
                           {
                               TokenNo = hv.TokenNo,
                               Date = hv.Date.ToString("dd/MM/yyyy hh:mm:ss tt"),
                               Department = hv.Department,
                               Doctor = hv.Doctor,
                               PatientName = pr.Name,
                               User = user.UserName
                           }).ToList();
            }

            return new Rotativa.AspNetCore.ViewAsPdf("PrintFreeConsultancyReport", billing);
        }

        public IActionResult PrintReport(long id, string createdBy)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }

                Tb_ConsultancyBill consultancyBill = new Tb_ConsultancyBill();
                consultancyBill = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData)
                .Include(x => x.Tb_HospitalVisit)
                .Include(x => x.Tb_PatientRegistration).Where(x => x.ConsultancyBillId == id && (x.UserId == loginUserId || loginUserRoll.ToLower() == "admin")).FirstOrDefault();
                var data = new PrintBillReportModel();
                data.consultancyBills = consultancyBill;
                data.CreatedBy = createdBy;
                if (consultancyBill != null)
                data.AmountInWords = MoneyConvFn(consultancyBill.TotalAmount.ToString()); ;
                return new Rotativa.AspNetCore.ViewAsPdf("PrintReportNew", data);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }
        public JsonResult AddConsultancyBill(string billData, string billDetails)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                var consultancyCharge = JsonConvert.DeserializeObject<List<ConsultancyBill>>(billData);
                var consultancyDetails = JsonConvert.DeserializeObject<List<BillDetails>>(billDetails);
                var consultancyBill = new Tb_ConsultancyBill();
                consultancyBill.BillDate = Convert.ToDateTime(consultancyDetails[0].date);
                //consultancyBill.DepartmentId = Convert.ToInt32(consultancyDetails[0].departmentId);
                consultancyBill.PatientRegistrationId = Convert.ToInt64(consultancyDetails[0].staffId);

                //update NillNo
                //var getbillNo = _context.Tb_ConsultancyBill.Select(x => Convert.ToInt64(x.BillNo)).LastOrDefault();
                //var getbillDate = _context.Tb_ConsultancyBill.Select(x => Convert.ToDateTime(x.BillDate)).LastOrDefault();
                //consultancyBill.BillNo = (getbillNo + 1);

                //yearly once update the BillNo
                //if (getbillDate.Day == 1 && getbillDate.Month == 1 && getbillNo == 0)
                //{
                //    //consultancyBill.BillNo = 1;
                //}

                var listconsultancyDetail = new List<Tb_ConsultancyBillDeatil>();
                foreach (var data in consultancyCharge)
                {
                    var consultancyDetail = new Tb_ConsultancyBillDeatil();
                    consultancyDetail.ConsultancyDataName = data.ConsultancyType;
                    consultancyDetail.ConsultancyListName = data.ConsultancyCharge;
                    listconsultancyDetail.Add(consultancyDetail);
                }
                //consultancyBill.Tb_ConsultancyBillDeatil = listconsultancyDetail;

                ////consultancyBill.UserId = (int)loginUserId;
                //////consultancyBill.Tb_ConsultancyBillDeatil.ConsultancyDataName = consultancyCharge[0].ConsultancyType;
                //////consultancyBill.Tb_ConsultancyBillDeatil.ConsultancyListName = consultancyCharge[0].ConsultancyCharge;
                ////consultancyBill.Tb_ConsultancyTotalBill = new Tb_ConsultancyTotalBill();
                ////consultancyBill.Tb_ConsultancyTotalBill.PreDue = Convert.ToDouble(consultancyDetails[0].previousDue);
                ////consultancyBill.Tb_ConsultancyTotalBill.TotalAmount = Convert.ToDouble(consultancyDetails[0].totalBill);
                ////consultancyBill.Tb_ConsultancyTotalBill.ReceivedAmount = Convert.ToDouble(consultancyDetails[0].recievedAmount);
                ////consultancyBill.Tb_ConsultancyTotalBill.Discount = Convert.ToDouble(consultancyDetails[0].discount);
                ////consultancyBill.Tb_ConsultancyTotalBill.TotalDue = Convert.ToDouble(consultancyDetails[0].totalDue);
                ////consultancyBill.Tb_ConsultancyTotalBill.PreviousDue = Convert.ToDouble(consultancyDetails[0].previousDue);
                ////consultancyBill.Tb_ConsultancyTotalBill.ReturnAmount = Convert.ToDouble(consultancyDetails[0].returnAmount);

                ////consultancyBill.Tb_ConsultancyDue = new Tb_ConsultancyDue();
                ////consultancyBill.Tb_ConsultancyDue.Discount = Convert.ToDouble(consultancyDetails[0].discount);
                ////consultancyBill.Tb_ConsultancyDue.PreDue = Convert.ToDouble(consultancyDetails[0].preDue);
                ////consultancyBill.Tb_ConsultancyDue.TotalDue = Convert.ToDouble(consultancyDetails[0].totalDue);
                ////consultancyBill.Tb_ConsultancyDue.PreviousDue = Convert.ToDouble(consultancyDetails[0].previousDue);
                //consultancyBill.Type = "Consultancy";
                _context.Tb_ConsultancyBill.Add(consultancyBill);
                _context.SaveChanges();
                return Json("Saved Successfully");
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public IActionResult CustomizedReport()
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
        public string GetConsultancyCharge(long id)
        {
            try
            {
                var data = _context.Tb_ConsultancyBillDataList.Where(x => x.ConsultancyDataId == id).Select(x => x.ConsultancyListName).FirstOrDefault();
                return data;
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }

        }

        // Convert Amount in words
        // Start Code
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

        //----xrnik

        public JsonResult GetDataToPrintLastBillReport()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                var consultancyBill = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData).
                                Include(x => x.Tb_PatientRegistration).
                                Include(x => x.Tb_HospitalVisit).
                                Where(x => x.UserId == loginUserId).
                                OrderByDescending(x => x.ConsultancyBillId).FirstOrDefault();

                var regID = _context.Tb_PatientRegistration.OrderByDescending(x => x.PatientRegistrationId).FirstOrDefault();
                var data = (from pr in _context.Tb_PatientRegistration
                            join cb in _context.Tb_ConsultancyBill on pr.PatientRegistrationId equals cb.PatientRegistrationId
                            join hv in _context.Tb_HospitalVisit on cb.PatientRegistrationId equals hv.PatientRegistrationId
                            where pr.PatientRegistrationId == regID.PatientRegistrationId
                            select new
                            {
                                ConsultancyBillDataId = cb.ConsultancyBillDataId,
                                BillDate = cb.BillDate,
                                Name = pr.Name,
                                ContactNumber = pr.ContactNumber,
                                CardNo = pr.CardNo,
                                Doctor = hv.Doctor,
                                Department = hv.Department,
                                TotalAmount = cb.TotalAmount,
                                ReceivedAmount = cb.ReceivedAmount,
                                ReturnAmount = cb.ReturnAmount,
                                DueAmount = cb.DueAmount,
                                AmountInWords = "",
                                CreatedBy = pr.EditedBy,
                                ConsultancyDataName = ""
                            }).FirstOrDefault();


                ConsultancyBillModel consultancyBillModel = new ConsultancyBillModel();

                consultancyBillModel.ConsultancyBillId = Convert.ToInt64(data.ConsultancyBillDataId);
                consultancyBillModel.BillDate = data.BillDate;
                consultancyBillModel.Name = data.Name;
                consultancyBillModel.ContactNumber = data.ContactNumber;
                consultancyBillModel.CardNo = data.CardNo;
                consultancyBillModel.Doctor = data.Doctor;
                consultancyBillModel.Department = data.Department;
                consultancyBillModel.TotalAmount = consultancyBill.TotalAmount;
                consultancyBillModel.ReceivedAmount = consultancyBill.ReceivedAmount;
                consultancyBillModel.ReturnAmount = consultancyBill.ReturnAmount;
                consultancyBillModel.DueAmount = consultancyBill.DueAmount;
                consultancyBillModel.AmountInWords = CommonFunction.AmountInWords((double)consultancyBill.ReceivedAmount);// data.AmountInWords;
                consultancyBillModel.CreatedBy = data.CreatedBy;
                consultancyBillModel.ConsultancyDataName = _context.Tb_ConsultancyBillData.FirstOrDefault().ConsultancyDataName;


                return Json(consultancyBillModel);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }

        //---------

        public IActionResult PrintLastBillReport(string Id)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);

                if (loginUserId == 0)
                {
                    return RedirectToAction("LogIn", "Account");
                }
                var summaryAll = new PrintBillReportModel();

                var consultancyBill = _context.Tb_ConsultancyBill.Include(x => x.Tb_ConsultancyBillData).
                                Include(x => x.Tb_PatientRegistration).
                                Include(x => x.Tb_HospitalVisit).
                                Where(x => x.UserId == loginUserId && x.PatientRegistrationId.ToString()== Id)
                                .OrderByDescending(x => x.Tb_HospitalVisit.Id)
                                .ThenByDescending(x => x.Tb_ConsultancyBillData.ConsultancyDataId)
                               
                                .FirstOrDefault();

                summaryAll.consultancyBills = consultancyBill;
                summaryAll.AmountInWords = MoneyConvFn(consultancyBill.TotalAmount.ToString());

                summaryAll.PrintedBy = User.FindFirst(ClaimTypes.Name)?.Value;
                return new Rotativa.AspNetCore.ViewAsPdf("PrintReportNew", summaryAll);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }

        public IActionResult PrintAdvanceReport(int id, string createdBy)
        {
            try
            {
                //var loginUserId = GetCurrentUserId(_userManager);
                //var summaryAll = new PrintBillReportModel();
                //var patientDetails = _context.Tb_AdvanceAmount.Where(x => x.AdvanceAmountID== id).SingleOrDefault();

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

                //var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();
                //if (hospitalVisit != null)
                //{
                //    summaryAll.CardNo = hospitalVisit.CardNo;
                //    summaryAll.BillNo = "";// patientDetails.BillNo;
                //    summaryAll.PatientName = patientRegDetails.Name;
                //    summaryAll.ContactNumber = patientRegDetails.ContactNumber;
                //    summaryAll.DoctorName = hospitalVisit.Doctor;
                //    summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
                //    //summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");
                //};
                //summaryAll.EchoBIllItemModel = new List<EchoBIllItemModel>();

                PrintAdvanceViewModel viewModel = _context.Tb_AdvanceAmount.Where(x => x.AdvanceAmountID == id).Select(x => new PrintAdvanceViewModel()
                {
                    Amount = x.Amount,
                    CardNo = x.Registration.CardNo,
                    InvoiceNum = string.Format("10000{0}", x.AdvanceAmountID),
                    PaidOn = x.PaidOn,
                    patientName = x.Registration.Name,
                    TotalBalance = x.Registration.AdvanceAmountBalance.HasValue ? x.Registration.AdvanceAmountBalance.Value : 0.00m,
                    ContactNumber = x.Registration.ContactNumber,
                    CreatedBy = x.Registration.RegisteredBy,
                    AmountInWords = CommonFunction.AmountInWords((double)x.Amount)
                }).FirstOrDefault();
                    var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
                    viewModel.Tb_Hospital=hospitalNames.FirstOrDefault();
                //viewModel.Amount = amount.Amount;
                //viewModel.CardNo = amount.Registration.CardNo;
                //viewModel.InvoiceNum = string.Format("10000{0}", amount.AdvanceAmountID);
                //viewModel.PaidOn = amount.PaidOn;
                //viewModel.patientName = amount.Registration.Name;
                //viewModel.TotalBalance = amount.Registration.AdvanceAmountBalance.HasValue ? amount.Registration.AdvanceAmountBalance.Value : 0.00m;
                //viewModel.CompanyName = amount.Registration.CompanyName;

                return new Rotativa.AspNetCore.ViewAsPdf("PrintAdvanceReport", viewModel);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }

        public JsonResult GetBillDetails(int billNo)
        {
            try
            {
                var consultancyBill = _context.Tb_ConsultancyBill.
                                Where(x => x.ConsultancyBillId == billNo).
                                OrderByDescending(x => x.ConsultancyBillId).FirstOrDefault();

                return Json(new
                {
                    billNo,
                    totalAmount = consultancyBill.TotalAmount
                });
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public JsonResult SaveEditBill(int billNo, int returnAmount)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var consultancyBill = _context.Tb_ConsultancyBill.
                                Where(x => x.ConsultancyBillId == billNo).
                                OrderByDescending(x => x.ConsultancyBillId).FirstOrDefault();

                //var getLastHospitalVisit = (from h in _context.Tb_HospitalVisit
                //                            join p in _context.Tb_PatientRegistration on h.CardNo equals p.CardNo
                //                            where p.PatientRegistrationId == Convert.ToInt64(consultancyBill.StaffId)
                //                            orderby h.Id descending
                //                            select h).FirstOrDefault();

                if (consultancyBill != null && consultancyBill.HospitalVisitId != null)
                {
                    var getLastHospitalVisit = _context.Tb_HospitalVisit
                        .Where(x => x.Id == consultancyBill.HospitalVisitId)
                        .Select(x => x).FirstOrDefault();

                    getLastHospitalVisit.IsActive = false;
                }

                consultancyBill.ReturnUserId = loginUserId;
                consultancyBill.ReturnDatetime = DateTime.Now;
                consultancyBill.ReturnAmount = consultancyBill.ReturnAmount + Convert.ToDouble(returnAmount);
                consultancyBill.TotalAmount = consultancyBill.TotalAmount - Convert.ToDouble(returnAmount);
                consultancyBill.ReceivedAmount = consultancyBill.ReceivedAmount - Convert.ToDouble(returnAmount);
                _context.SaveChanges();

                return Json("Amount returned Successfully");

            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
    [Serializable]
    public class ConsultancyBill
    {
        public int ConsultancyTypeId { get; set; }
        public string ConsultancyType { get; set; }
        public string ConsultancyCharge { get; set; }
    }
    public class BillDetails
    {
        public string staffId { get; set; }
        public string date { get; set; }
        public string departmentId { get; set; }
        public string doctorId { get; set; }
        public string totalBill { get; set; }
        public string discount { get; set; }
        public string preDue { get; set; }
        public string recievedAmount { get; set; }
        public string totalDue { get; set; }
        public string previousDue { get; set; }
        public string returnAmount { get; set; }
        public string totalPayable { get; set; }
    }
    public class ConsultancyBillReport//not in use
    {
        public long InvoiceNo { get; set; }

        public string PatientName { get; set; }

        public DateTime BillDate { get; set; }

        public long BillNo { get; set; }

        public string CardNo { get; set; }

        public string Department { get; set; }

        public string ContactNo { get; set; }

        public virtual IEnumerable<Tb_ConsultancyBillDeatil> Tb_ConsultancyBillDeatil { get; set; }

        public virtual Tb_ConsultancyTotalBill Tb_ConsultancyTotalBill { get; set; }

        public virtual Tb_ConsultancyDue Tb_ConsultancyDue { get; set; }
    }
    public class ConsultancyReportSummary
    {
        public string Name { get; set; }
        public long BillNo { get; set; }
        public DateTime Date { get; set; }
        public double TotalAmount { get; set; }
        public double Discount { get; set; }
        public double TotalRecieved { get; set; }
        public double DueAmount { get; set; }
        public double PreDue { get; set; }
        public double ReturnAmount { get; set; }
        public string Username { get; set; }
        public string ReturnBy { get; set; }
    }

    public class PrintConsutancyReportSummary
    {
        public double TotalAmount { get; set; }
        public double Discount { get; set; }
        public double TotalRecieved { get; set; }
        public double DueAmount { get; set; }
        public double PreDue { get; set; }
        public double ReturnAmount { get; set; }
        public string Username { get; set; }
        public double ReturnBy { get; set; }

        public List<ConsultancyReportSummary> ConsultancySummary { get; set; }
    }
}