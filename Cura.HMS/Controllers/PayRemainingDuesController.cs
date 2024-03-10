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
    public class PayRemainingDuesController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public PayRemainingDuesController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public void GetPermissions(string IsPurchaseReport)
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

                    if (IsPurchaseReport.Equals("PH"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("PayRemainingDues") && x.SubModuleName.Equals("PayDuePharmacy")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsPurchaseReport.Equals("EH"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("PayRemainingDues") && x.SubModuleName.Equals("PayDueEcho")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsPurchaseReport.Equals("LB"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("PayRemainingDues") && x.SubModuleName.Equals("PayDueLab")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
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
        public IActionResult PayDues()
        {
            GetPermissions("PH");
            ViewBag.IsTopMenu = "false";
            var result = commanData(Convert.ToDateTime("01/01/0001 12:00:00 AM"), Convert.ToDateTime("01/01/0001 12:00:00 AM"), "", "Pharmacy");
            return View(result);
        }

        public IActionResult LabDues()
        {
            GetPermissions("LB");
            ViewBag.IsTopMenu = "false";
            var result = commanData(Convert.ToDateTime("01/01/0001 12:00:00 AM"), Convert.ToDateTime("01/01/0001 12:00:00 AM"), "", "Lab");
            return View(result);
        }

        public JsonResult SearchDuePhamacyDetails(DateTime FromDate, DateTime ToDate, string SearchText, string type)
        {
            ViewBag.IsTopMenu = "false";

            var result = commanData(FromDate, ToDate, SearchText, type);
            return Json(result);
        }

        public JsonResult PayDue(int id, decimal due, string type)
        {
            try
            {
                if (type == "Lab")
                {
                    var psd = _context.Tb_LabBills.Where(x => x.LabBillId == id).SingleOrDefault();
                    double dueAmt = (double)psd.DueAmount - Convert.ToDouble(due);
                    double ReceviedAmt = (double)psd.ReceivedAmount + Convert.ToDouble(due);

                    psd.DueAmount = dueAmt;
                    psd.ReceivedAmount = ReceviedAmt;
                    psd.DueAmount = Convert.ToDouble(dueAmt);
                    psd.ReceivedDueDate = DateTime.Now;

                    _context.Tb_LabBills.Update(psd);
                    _context.SaveChanges();
                }
                else
                {
                    var psd = _context.Tb_PharmacySaleDetails.Where(x => x.PharmacySaleId == id).SingleOrDefault();
                    decimal dueAmt = (decimal)psd.DueAmount - due;
                    decimal ReceviedAmt = (decimal)psd.ReceivedAmount + due;

                    psd.DueAmount = dueAmt;
                    psd.ReceivedAmount = ReceviedAmt;
                    psd.ReceivedDueAmount = due;
                    psd.ReceivedDueDate = DateTime.Now;

                    _context.Tb_PharmacySaleDetails.Update(psd);
                    _context.SaveChanges();
                }



                return Json("Saved successfully!");
            }
            catch (Exception e)
            {
                return Json("Something went wrong..");
            }

        }

        public PharmacyBillingModel GetPOItem(int id, string type)
        {
            ViewBag.IsTopMenu = "false";
            PharmacyBillingModel viewModel = new PharmacyBillingModel();
            try
            {
                if (type == "Lab")
                {
                    var data = (from x in _context.Tb_PatientRegistration
                                join y in _context.Tb_LabBills on x.PatientRegistrationId equals y.PatientRegistrationId
                                where (y.LabBillId == id)
                                select new
                                {
                                    x.Name,
                                    x.CardNo,
                                    x.Age,
                                    x.Sex,
                                    x.Address,
                                    x.CompanyName,
                                    x.PolicyNumber,
                                    x.Institution,
                                    y.LabBillId,
                                    x.PatientRegistrationId,
                                    y.BillNumber,
                                    y.TotalAmount,
                                    y.DueAmount,
                                    x.InPatient,
                                    y.ReceivedAmount

                                }).Single();
                    var advanceSummary = new AdvanceSummary();
                    advanceSummary.AdvanceAmount = 0;

                    decimal? result = Convert.ToDecimal(GetAdvanceAmount(data.PatientRegistrationId.ToString()).Value);
                    viewModel.PharmacySaleId = data.LabBillId;
                    viewModel.PatientName = data.Name;
                    viewModel.CardNo = data.CardNo;
                    viewModel.Age = data.Age;
                    viewModel.Address = data.Address;
                    viewModel.Sex = data.Sex;
                    viewModel.Company = data.CompanyName;
                    viewModel.PolicyNumber = data.PolicyNumber;
                    viewModel.Insurance = data.Institution;
                    viewModel.BillNo = data.BillNumber;
                    viewModel.IsReturn = false;
                    viewModel.AdvanceSummary = advanceSummary;
                    viewModel.TotalAmount = Convert.ToDecimal(data.TotalAmount);
                    viewModel.DiscountAmount = 0;
                    viewModel.GSTAmount = 0;
                    viewModel.GrandTotal = 0;
                    viewModel.ReceivedAmount = Convert.ToDecimal(data.ReceivedAmount);
                    viewModel.DueAmount = Convert.ToDecimal(data.DueAmount);
                    viewModel.StockModels = null;
                    viewModel.IsAdvancePayment = advanceSummary.AdvanceAmount != 0 ? true : false;
                    viewModel.PatientType = data.InPatient == true ? "InPatient" : "OutPatient";
                    viewModel.DischargedOn = DateTime.Now.ToShortDateString();
                }
                else
                {

                    viewModel.ProductInformationModel = _context.Tb_StockDetails.Select(x => new ProductInformationModel()
                    {
                        ProductInformationId = x.ProductInformationId,
                        ProductName = x.Tb_ProductInformation.ProductName + " - " + x.BatchDes + " - " + x.ExpiryDate.Value.ToString("dd/MM/yyyy"),
                    }).ToList();

                    //PharmacySaleDetails
                    var psd = _context.Tb_PharmacySaleDetails.Where(x => x.PharmacySaleId == id).SingleOrDefault();
                    decimal? result = Convert.ToDecimal(GetAdvanceAmount(psd.PatientRegistrationId.ToString()).Value);


                    var psid = _context.Tb_PharmacySaleItemDetails.Where(x => x.PharmacySaleId == id).ToList();

                    var advanceAmount = _context.Tb_AdvanceSummary.Where(x => x.TypeId == psd.PharmacySaleId).Select(x => x.AdvanceAmount).SingleOrDefault();

                    var advanceSummary = new AdvanceSummary();
                    advanceSummary.AdvanceAmount = advanceAmount;

                    var IsReturn_ = _context.Tb_PharmacySaleDetails.Where(x => x.PharmacySaleId == id);

                    List<PharmacyBillingStockModel> store = new List<PharmacyBillingStockModel>();
                    foreach (var item in psid)
                    {
                        PharmacyBillingStockModel tempstore = _context.Tb_StockDetails
                            .Where(x => x.ProductInformationId == Convert.ToInt64(item.ProductInformationId))
                            .Select(x => new PharmacyBillingStockModel()
                            {
                                PharmacySaleItemDetails = new PharmacySaleItem()
                                {
                                    PharmacySaleItemId = item.PharmacySaleItemId,
                                    PharmacySaleId = item.PharmacySaleId,
                                    ProductName = item.ProductName,
                                    Quantity = item.Quantity,
                                    SalePrice = item.SalePrice,
                                    Amount = item.Amount,
                                    GST = item.GST,
                                    SGST = item.SGST,
                                    CGST = item.CGST,
                                    ProductInformationId = item.ProductInformationId
                                },
                                //SaleUnit = x.SaleUnit,
                                //MRP = x.MRP,
                                //GST = x.GST,
                                //SGST = x.SGST,
                                //CGST = x.CGST,
                                BillingExpiryDate = Convert.ToDateTime(x.ExpiryDate).ToShortDateString(),
                                BatchDes = x.BatchDes
                            }).FirstOrDefault();
                        store.Add(tempstore);
                    }

                    //Patient details
                    var data = (from x in _context.Tb_PatientRegistration
                                where (x.PatientRegistrationId == psd.PatientRegistrationId)
                                select new PatientRegistration()
                                {
                                    Name = x.Name,
                                    CardNo = x.CardNo,
                                    Age = x.Age,
                                    Sex = x.Sex,
                                    Address = x.Address,
                                    CompanyName = x.CompanyName,
                                    PolicyNumber = x.PolicyNumber,
                                    Institution = x.Institution,
                                    InPatient = x.InPatient
                                }).Single();

                    viewModel.PharmacySaleId = psd.PharmacySaleId;
                    viewModel.PatientName = data.Name;
                    viewModel.CardNo = data.CardNo;
                    viewModel.Age = data.Age;
                    viewModel.Address = data.Address;
                    viewModel.Sex = data.Sex;
                    viewModel.Company = psd.Company;
                    viewModel.PolicyNumber = data.PolicyNumber;
                    viewModel.Insurance = psd.Insurance;
                    viewModel.BillNo = psd.BillNo;
                    viewModel.IsReturn = IsReturn_.Any() ? false : true;
                    viewModel.AdvanceSummary = advanceSummary;
                    viewModel.TotalAmount = psd.TotalAmount;
                    viewModel.DiscountAmount = psd.DiscountAmount;
                    viewModel.GSTAmount = psd.GSTAmount;
                    viewModel.GrandTotal = psd.GrandTotal;
                    viewModel.ReceivedAmount = psd.ReceivedAmount;
                    viewModel.DueAmount = psd.DueAmount;
                    viewModel.StockModels = store;
                    viewModel.IsAdvancePayment = advanceSummary.AdvanceAmount != 0 ? true : false;
                    viewModel.PatientType = data.InPatient == true ? "InPatient" : "OutPatient";
                    viewModel.DischargedOn = DateTime.Now.ToShortDateString();

                }

                return viewModel;
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        public JsonResult GetAdvanceAmount(string patientRegistrationId)
        {
            var amt = _context.Tb_AdvanceAmount.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Sum(x => x.Amount);
            var sumarryAmt = _context.Tb_AdvanceSummary.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Sum(x => x.PharmacyAmount ?? 0 + x.InpatientAmount ?? 0 + x.LabInvestigationAmount ?? 0);
            amt = amt - sumarryAmt;
            return Json(amt);
        }

        public IActionResult DueReportPDF(DateTime FromDate, DateTime ToDate, string PatientName, string BillNo, string type)
        {
            ViewBag.IsTopMenu = "false";

            var result = commanData(FromDate, ToDate, PatientName, type);

            return new Rotativa.AspNetCore.ViewAsPdf("DueReportPDF", result)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };

        }
        public List<PayDuesModel> commanData(DateTime FromDate, DateTime ToDate, string SearchText, string type)
        {
            var result = new List<PayDuesModel>();
            if (type == "Lab")
            {
                result = (from n in _context.Tb_LabBills
                          where n.DueAmount > 0
                          select new PayDuesModel
                          {
                              PharmacySaleId = n.LabBillId,
                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == n.PatientRegistrationId).Select(x => x.Name).First(),
                              BillNo = n.BillNumber,
                              MedicineType = "1",
                              ReceivedAmount = Convert.ToDecimal(n.ReceivedAmount),
                              DueAmount = Convert.ToDecimal(n.DueAmount),
                              CreatedDate = n.BillDate.ToShortDateString(),
                              TotalAmount = Convert.ToDecimal(n.TotalAmount)
                          }).ToList();
            }
            else
            {
                result = (from n in _context.Tb_PharmacySaleDetails
                          where n.DueAmount > 0
                          select new PayDuesModel
                          {
                              PharmacySaleId = n.PharmacySaleId,
                              PatientName = n.PatientName,
                              BillNo = n.BillNo,
                              MedicineType = "1",
                              ReceivedAmount = n.ReceivedAmount,
                              DueAmount = n.DueAmount,
                              CreatedDate = Convert.ToDateTime(n.CreatedDate).ToShortDateString(),
                              TotalAmount = n.TotalAmount
                          }).ToList();
            }


            if (FromDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = result.Where(x => Convert.ToDateTime(x.CreatedDate) >= FromDate).ToList();
            }
            if (ToDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = result.Where(x => Convert.ToDateTime(x.CreatedDate) <= ToDate).ToList();
            }
            if (!string.IsNullOrEmpty(SearchText))
            {
                result = result.Where(x => x.PatientName.ToLower().StartsWith(SearchText.ToLower()) || x.BillNo.ToLower().StartsWith(SearchText.ToLower())).ToList();
            }
            return result;
        }

        public IActionResult DueReportExcel(DateTime FromDate, DateTime ToDate, string SearcText, string type)
        {
            try
            {
                var result = commanData(FromDate, ToDate, SearcText, type);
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
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Due Report.xlsx");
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