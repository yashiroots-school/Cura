using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers
{
    public class PayDueEchoBillController : BaseHMSController
    {
        private readonly CuraDbContext _context;

        public readonly UserManager<ApplicationUser> _userManager;

        public PayDueEchoBillController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public void GetPermissions()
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

                        var reslut = Permission.Where(x => x.ModuleName.Equals("PayRemainingDues") && x.SubModuleName.Equals("PayDueEcho")).FirstOrDefault();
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
        public IActionResult Index()
        {
            GetPermissions();
            ViewBag.IsTopMenu = "false";
            var result = commanData(Convert.ToDateTime("01/01/0001 12:00:00 AM"), Convert.ToDateTime("01/01/0001 12:00:00 AM"), "", "");
            return View(result);
        }
        public JsonResult SearchDuePhamacyDetails(DateTime FromDate, DateTime ToDate, string PatientName, string BillNo)
        {
            ViewBag.IsTopMenu = "false";
            var result = commanData(FromDate, ToDate, PatientName, BillNo);
            return Json(result);
        }

        public JsonResult PayDue(int id, decimal due)
        {
            try
            {
                var psd = _context.Tb_EchoBill.Where(x => x.EchoBillId == id).SingleOrDefault();
                decimal dueAmt = (decimal)psd.DueAmount - due;
                decimal ReceviedAmt = (decimal)psd.ReceivedAmount + due;

                psd.DueAmount = Convert.ToDouble(dueAmt);
                psd.ReceivedAmount = Convert.ToDouble(ReceviedAmt);
                psd.ReceivedDueAmount = Convert.ToDouble(due);
                psd.ReceivedDueDate = DateTime.Now;

                _context.Tb_EchoBill.Update(psd);
                _context.SaveChanges();

                return Json("Saved successfully!");
            }
            catch (Exception e)
            {
                return Json("Something went wrong..");
            }

        }

        public JsonResult GetAdvanceAmount(string patientRegistrationId)
        {
            var amt = _context.Tb_AdvanceAmount.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Sum(x => x.Amount);
            var sumarryAmt = _context.Tb_AdvanceSummary.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Sum(x => x.PharmacyAmount ?? 0 + x.InpatientAmount ?? 0 + x.LabInvestigationAmount ?? 0);
            amt = amt - sumarryAmt;
            return Json(amt);
        }

        public IActionResult DueReportPDF(DateTime FromDate, DateTime ToDate, string PatientName, string BillNo)
        {
            ViewBag.IsTopMenu = "false";

            var result = commanData(FromDate, ToDate, PatientName, BillNo);

            return new Rotativa.AspNetCore.ViewAsPdf("DueReportPDF", result)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };

        }
        public List<PayDuesModel> commanData(DateTime FromDate, DateTime ToDate, string PatientName, string BillNo)
        {

            var GetNames = (from a in _context.Tb_EchoBill
                            join b in _context.Tb_EchoBill_Items on a.EchoBillId equals b.EchoBillId
                            join c in _context.Tb_EchoBillData on b.EchoDataId equals c.EchoDataId
                            select new
                            {
                                a.EchoBillId,
                                b.EchoDataId,
                                c.EchoDataName
                            }).ToList();

            var result = (from n in _context.Tb_EchoBill
                          where n.DueAmount > 0
                          select new PayDuesModel
                          {
                              PharmacySaleId = n.EchoBillId,
                              PatientName = (from a in GetNames where a.EchoBillId == n.EchoBillId select a.EchoDataName).FirstOrDefault(),
                              BillNo = n.BillNo,
                              MedicineType = "1",
                              ReceivedAmount = Convert.ToDecimal(n.ReceivedAmount),
                              DueAmount = Convert.ToDecimal(n.DueAmount),
                              CreatedDate = n.BillDate.ToShortDateString(),
                              TotalAmount = Convert.ToDecimal(n.TotalAmount)
                          }).ToList();

            if (FromDate.ToString() != "01/01/0001 12:00:00 AM" && ToDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = result.Where(x => Convert.ToDateTime(x.CreatedDate) >= FromDate && Convert.ToDateTime(x.CreatedDate) <= ToDate).ToList();
            }
            if (!string.IsNullOrEmpty(PatientName))
            {
                result = result.Where(x => x.PatientName == PatientName).ToList();
            }
            if (!string.IsNullOrEmpty(BillNo))
            {
                result = result.Where(x => x.BillNo == BillNo).ToList();
            }
            return result;
        }

        public IActionResult DueReportExcel(DateTime FromDate, DateTime ToDate, string PatientName, string BillNo)
        {
            try
            {
                var result = commanData(FromDate, ToDate, PatientName, BillNo);
                DataTable dt = new DataTable("Grid");

                List<DataColumn> col = new List<DataColumn>();
                col.Add(new DataColumn("Sr.No.", typeof(int)));
                col.Add(new DataColumn("Patient Name", typeof(string)));
                col.Add(new DataColumn("Bill No", typeof(string)));
                col.Add(new DataColumn("Madiation Type", typeof(string)));
                col.Add(new DataColumn("Received Amount", typeof(decimal)));
                col.Add(new DataColumn("Due Amount", typeof(decimal)));
                col.Add(new DataColumn("Total Amount", typeof(decimal)));

                dt.Columns.AddRange(col.ToArray());
                int i = 0;
                decimal? Recev = 0;
                decimal? DueAmt = 0;
                decimal? TotalAmt = 0;

                foreach (var item in result)
                {
                    i = i + 1;
                    dt.Rows.Add(i,
                                item.PatientName,
                                item.BillNo,
                                item.MedicineType,
                                item.ReceivedAmount,
                                item.DueAmount,
                                item.TotalAmount
                               );

                    Recev = Recev + (item.ReceivedAmount != null ? item.ReceivedAmount : 0);
                    DueAmt = (item.DueAmount != null ? item.DueAmount : 0);
                    TotalAmt = TotalAmt + (item.TotalAmount != null ? item.TotalAmount : 0);
                }
                DataRow dr = dt.NewRow();
                dr[3] = "Total";
                dr[4] = Convert.ToDecimal(Recev);
                dr[5] = Convert.ToDecimal(DueAmt);
                dr[6] = Convert.ToDecimal(TotalAmt);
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
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Echo Due Report.xlsx");
                    }
                }
            }
            catch (Exception e)
            {
                return Json("");
            }
        }
    }
}