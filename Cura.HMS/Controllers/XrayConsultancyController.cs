using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace Cura.HMS.Controllers
{
    public class XrayConsultancyController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;
        public XrayConsultancyController(CuraDbContext context,
            UserManager<ApplicationUser> userManager, IUnitOfWork uow)
        {
            _context = context;
            _userManager = userManager;
            _uow = uow;

        }
        public void GetPermissionsForCurrentUser(bool IsConsultancy)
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

                    if (IsConsultancy)
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("XrayConsultancy")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("XrayConsultancySummary")).FirstOrDefault();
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
        public IActionResult Index()
        {
            try
            {
                GetPermissionsForCurrentUser(true);
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                var summaryAll = new List<ConsultancySummary>();

                //var result = (from a in _context.Tb_XrayBill
                //              join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                //              join c in _context.Tb_DepartmentConfigure on a.DepartmentId equals c.IdNumber
                //              join d in _context.Users on a.UserId equals d.Id
                //              select new ConsultancySummary()
                //              {
                //                  EchoBillNo = a.BillNo,
                //                  Department = c.Department,
                //                  Name = b.Name,
                //                  Doctor = c.Name,
                //                  Date = a.BillDate,
                //                  TotalRecieved = a.ReceivedAmount,
                //                  GrandTotal = a.TotalAmount,
                //                  ReturnAmount = a.ReturnAmount,
                //                  StaffName = d.UserName,
                //                  ReturnStaffName = a.ReturnBy == null ? "" : _context.Users.Where(x => x.Id == a.ReturnBy).Select(x => x.UserName).FirstOrDefault()

                //              }).ToList();
                var result = (from a in _context.Tb_XrayBill
                              join b in _context.Tb_PatientRegistration
                                  on a.cardno equals b.CardNo into pr
                              from b in pr.DefaultIfEmpty()
                              join np in _context.Tb_NonHospitalPatient
                                  on a.cardno equals np.UHID into nhp
                              from np in nhp.DefaultIfEmpty()
                              join c in _context.Tb_DepartmentConfigure
                                  on a.DepartmentId equals c.IdNumber into dept
                              from c in dept.DefaultIfEmpty()
                              join d in _context.Users
                                  on a.UserId equals d.Id
                              join u in _context.Users
                                  on a.ReturnBy equals u.Id into returnStaff
                              from u in returnStaff.DefaultIfEmpty()
                              select new ConsultancySummary()
                              {
                                  EchoBillNo = a.BillNo,
                                  Department = c != null ? c.Department : null,
                                  Name = a.cardno.StartsWith("NHP") && np != null ? np.Name : b.Name,
                                  Doctor = c != null ? c.Name : null,
                                  Date = a.BillDate,
                                  TotalRecieved = a.ReceivedAmount,
                                  GrandTotal = a.TotalAmount,
                                  ReturnAmount = a.ReturnAmount,
                                  StaffName = d.UserName,
                                  ReturnStaffName = u != null ? u.UserName : ""
                              }).OrderByDescending(x => x.Date).ToList();

                if (result == null || !result.Any()) // Check for null or empty
                {
                    return NotFound("No records found.");
                }




                return View(summaryAll);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }
        public IActionResult ConsultancySummary(string fromdate, string todate)
        {
            GetPermissionsForCurrentUser(false);
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            return View(CommanSummary(fromdate, todate));
        }
        public ConsultancySummary CommanSummary(string fromdate, string todate)
        {
            var consultancySummary = new ConsultancySummary();
            var fromDate = Convert.ToDateTime(fromdate);
            var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
            var consultancyBillDetail = new List<Tb_XrayBill>();

            if (fromdate != null && todate != null)
            {
                consultancyBillDetail = _context.Tb_XrayBill.
                                       Where(x => x.BillDate >= fromDate && x.BillDate <= toDate).ToList();
            }
            else
            {
                consultancyBillDetail = _context.Tb_XrayBill.ToList();
            }

            consultancySummary.TotalAmount = consultancyBillDetail.Sum(x => x.TotalAmount);
            consultancySummary.TotalRecieved = consultancyBillDetail.Sum(x => x.ReceivedAmount);
            consultancySummary.ReturnAmount = consultancyBillDetail.Sum(x => x.ReturnAmount);
            consultancySummary.GrandTotal = consultancyBillDetail.Sum(x => x.ReceivedAmount);
            return consultancySummary;
        }
        public JsonResult SearchSummaryRecored(string fromDate, string todate)
        {
            return Json(CommanSummary(fromDate, todate));
        }
        public JsonResult SearchRecored(string fromDate, string Todate, string ReportType = null)
        {
            return Json(commanData(fromDate, Todate,ReportType));
        }
        public IActionResult GenerateSummaryReportExcel(string fromDate, string Todate)
        {
            try
            {
                var result = CommanSummary(fromDate, Todate);
                DataTable dt = new DataTable("Grid");

                List<DataColumn> col = new List<DataColumn>();
                col.Add(new DataColumn("Perticulars", typeof(string)));
                col.Add(new DataColumn("Total Received", typeof(decimal)));
                col.Add(new DataColumn("Total Bill", typeof(decimal)));
                col.Add(new DataColumn("Return Amount", typeof(decimal)));
                col.Add(new DataColumn("Grand Total", typeof(decimal)));

                dt.Columns.AddRange(col.ToArray());

                dt.Rows.Add("Xray",
                            result.TotalRecieved,
                            result.TotalAmount,
                            result.ReturnAmount,
                            result.GrandTotal
                           );
                DataRow dr = dt.NewRow();
                dr[0] = "Total";
                dr[1] = Convert.ToDecimal(result.TotalRecieved);
                dr[2] = Convert.ToDecimal(result.TotalAmount);
                dr[3] = Convert.ToDecimal(result.ReturnAmount);
                dr[4] = Convert.ToDecimal(result.GrandTotal);
                dt.Rows.Add(dr);

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Xray summary Report");
                    wb.Worksheet(1).Columns().AdjustToContents();
                    wb.Worksheet(1).Rows().AdjustToContents();
                    wb.Worksheet(1).Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Consultancy summary Report.xlsx");
                    }
                }
            }
            catch (Exception e)
            {
                return Json("Something went wrong...");
            }
        }
        public List<ConsultancySummary> commanData(string fromDate, string Todate, string ReportType = null)
        {
            if (string.IsNullOrEmpty(ReportType))
                ReportType = "Xray";
            var _xrayBill = _uow.GetSpRepository<ConsultancySummary>();
            List<ConsultancySummary> result = new List<ConsultancySummary>();
            
            if ((fromDate != "01/01/0001 12:00:00 AM" && fromDate!=null) && (Todate != "01/01/0001 12:00:00 AM" && Todate!=null))
            {
                var frmDate = Convert.ToDateTime(fromDate);
                var toDate = Convert.ToDateTime(Todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                var userParam = new Dictionary<string, string>
                {
                    { "@fromDates", frmDate.ToString("yyyy-MM-dd") },
                    { "@toDates",toDate.ToString("yyyy-MM-dd") },
                    { "@ReporType",ReportType.ToString() },
                };
                _xrayBill.GetMultiResultSetData("USP_GetXrayConsultency", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<ConsultancySummary>().ToList();
                    }
                    //Console.WriteLine(result);
                });
                return result;

                //return (from a in _context.Tb_XrayBill
                //        join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                //        join c in _context.Tb_DepartmentConfigure on a.DepartmentId equals c.IdNumber
                //        join d in _context.Users on a.UserId equals d.Id
                //        where a.BillDate >= frmDate && a.BillDate <= toDate
                //        select new ConsultancySummary()
                //        {
                //            EchoBillNo = a.BillNo,
                //            Department = c.Department,
                //            Name = b.Name,
                //            Doctor = c.Name,
                //            Date = a.BillDate,
                //            TotalRecieved = a.ReceivedAmount,
                //            GrandTotal = a.TotalAmount,
                //            ReturnAmount = a.ReturnAmount,
                //            StaffName = d.UserName,
                //            ReturnStaffName = a.ReturnBy == null ? "" : _context.Users.Where(x => x.Id == a.ReturnBy).Select(x => x.UserName).FirstOrDefault()

                //        }).ToList();
            }
            else
            {
                var userParam = new Dictionary<string, string>
                {
                    
                };
                _xrayBill.GetMultiResultSetData("USP_GetXrayConsultency", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<ConsultancySummary>().ToList();
                    }
                });
                return result;
            }
            //return (from a in _context.Tb_XrayBill
            //        join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
            //        join c in _context.Tb_DepartmentConfigure on a.DepartmentId equals c.IdNumber
            //        join d in _context.Users on a.UserId equals d.Id
            //        select new ConsultancySummary()
            //        {
            //            EchoBillNo = a.BillNo,
            //            Department = c.Department,
            //            Name = b.Name,
            //            Doctor = c.Name,
            //            Date = a.BillDate,
            //            TotalRecieved = a.ReceivedAmount,
            //            GrandTotal = a.TotalAmount,
            //            ReturnAmount = a.ReturnAmount,
            //            StaffName = d.UserName,
            //            ReturnStaffName = a.ReturnBy == null ? "" : _context.Users.Where(x => x.Id == a.ReturnBy).Select(x => x.UserName).FirstOrDefault()

            //        }).ToList();
          

        }
        public IActionResult GenerateExcel(DateTime fromDate, DateTime Todate)
        {

            try
            {
                var result = commanData(fromDate.ToString(), Todate.ToString());
                DataTable dt = new DataTable("Grid");

                List<DataColumn> col = new List<DataColumn>();
                col.Add(new DataColumn("Sr.No.", typeof(int)));
                col.Add(new DataColumn("Bill No", typeof(string)));
                col.Add(new DataColumn("Patient Name", typeof(string)));
                col.Add(new DataColumn("Doctor", typeof(string)));
                col.Add(new DataColumn("Department", typeof(string)));
                col.Add(new DataColumn("Bill Date", typeof(DateTime)));
                col.Add(new DataColumn("Total Received", typeof(decimal)));
                col.Add(new DataColumn("Total Bill", typeof(decimal)));
                col.Add(new DataColumn("Return Amount", typeof(decimal)));
                col.Add(new DataColumn("User Name", typeof(string)));
                col.Add(new DataColumn("Return By", typeof(string)));

                dt.Columns.AddRange(col.ToArray());
                int i = 0;
                double? TRecevied = 0;
                double? TBill = 0;
                double? RAmount = 0;

                foreach (var item in result)
                {
                    i = i + 1;
                    dt.Rows.Add(i,
                                item.EchoBillNo,
                                item.Name,
                                item.Doctor,
                                item.Department,
                                item.Date,
                                item.TotalRecieved,
                                item.GrandTotal,
                                item.ReturnAmount,
                                item.StaffName,
                                item.ReturnStaffName
                               );

                    TRecevied = TRecevied + (item.TotalRecieved != null ? item.TotalRecieved : 0);
                    TBill = TBill + (item.GrandTotal != null ? item.GrandTotal : 0);
                    RAmount = RAmount + (item.ReturnAmount != null ? item.ReturnAmount : 0);
                }
                DataRow dr = dt.NewRow();
                dr[4] = "Total";
                dr[6] = Convert.ToDecimal(TRecevied);
                dr[7] = Convert.ToDecimal(TBill);
                dr[8] = Convert.ToDecimal(RAmount);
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
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Xray Due Report.xlsx");
                    }
                }
            }
            catch (Exception e)
            {
                return Json("Something went wrong...");
            }
        }
    }
}
