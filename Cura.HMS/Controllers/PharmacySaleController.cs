using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using Cura.HMS.Viewmodels;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Common;
using CuraHMS.Data.Models.DTO;
using CuraHMS.Data.Models.Enum;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace Cura.HMS.Controllers
{


    public class PharmacySaleController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;
        public PharmacySaleController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
        {

            _context = context;
            _userManager = userManager;
            _uow = uow;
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
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    IsCreate = true;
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

                    IsCreate = Permission.Where(x => x.ModuleName.Equals("Pharmacy") && x.SubModuleName.Equals("Billing")).Select(x => x.Create).FirstOrDefault();
                }

                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
            }
            catch (Exception ex)
            {
                //return Json("");
            }
        }
        public IActionResult Index()
        {
            ViewBag.IsTopMenu = "false";
            GetPermissionsForCurrentUser();
            return View();
        }

        public IActionResult ReturnIndex()
        {


            ViewBag.IsTopMenu = "false";
            return View();
        }

        public IActionResult ExpiryMedicine()
        {
            GetPermissions("EXR");
            ViewBag.IsTopMenu = "false";
            var model = new ExpiryReportModel();

            var res = (from a in _context.Tb_PurchaseOrderItemDetails
                       join b in _context.Tb_PurchaseOrderDetails on a.PurchaseOrderId equals b.PurchaseOrderId
                       join c in _context.Tb_StockDetails on a.PurchaseOrderItemId equals c.PurchaseOrderItemId
                       join d in _context.Tb_ProductInformation on a.ProductInformationId equals d.ProductInformationId
                       join e in _context.Tb_SupplyInformation on b.SupplyInformationId equals e.SupplyInformationId
                       select new PurchaseItemModel
                       {
                           ProductName = d.ProductName,
                           SupplierName = e.SupplierName,
                           Gross = b.TotalAmount,
                           BatchNo = c.BatchDes,
                           ExpiryDate = c.ExpiryDate != null ? Convert.ToDateTime(c.ExpiryDate).ToShortDateString() : null,
                           Quantity = a.Quantity,
                           Amount = a.Amount,
                           GST = a.GST,
                           CGST = a.CGST,
                           SGST = a.SGST
                       }).ToList();

            var supplyInformationModel = (from a in _context.Tb_SupplyInformation
                                          select new SupplyInformationModel
                                          {
                                              SupplyInformationId = a.SupplyInformationId,
                                              SupplierName = a.SupplierName
                                          }).ToList();
            var tb = new List<Tb_StoreDataList>();

            var data = _context.Tb_DepartmentStore.Select(s => s.StoreId).Distinct().ToList();

            foreach (var item in data)
            {
                var stores = _context.Tb_StoreDataList.Where(a => a.StoreId == item).FirstOrDefault();
                if (stores != null)
                    tb.Add(stores);
            }

            model.tb_StoreDataLists = tb;
            model.PurchaseItemModel = res;
            model.SupplyInformationModel = supplyInformationModel;
            return View(model);
        }

        public IActionResult ExpiryReportPDF(int Id,string expiryFrom,string expiryTo)
        {
            var model = GetSearchData(Id,expiryFrom,expiryTo);
            //return View(model);
            return new Rotativa.AspNetCore.ViewAsPdf("ExpiryReportPDF", model)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };
        }

        public JsonResult SearchSupplier(int Id, string expiryFrom, string expiryTo)
        {
            var res = GetSearchData(Id, expiryFrom, expiryTo);
            return Json(res);
        }

        public List<PurchaseItemModel> GetSearchData(int Id, string expiryFrom, string expiryTo)
        {
            var res = new List<PurchaseItemModel>();
            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (!string.IsNullOrEmpty(expiryFrom))
            {
                fromDate = DateTime.Parse(expiryFrom);
            }
            if (!string.IsNullOrEmpty(expiryTo))
            {
                toDate = DateTime.Parse(expiryTo);
            }

            if (Id == 0)
            {
                res = (from a in _context.Tb_PurchaseOrderItemDetails
                       join b in _context.Tb_PurchaseOrderDetails on a.PurchaseOrderId equals b.PurchaseOrderId
                       join c in _context.Tb_StockDetails on a.PurchaseOrderItemId equals c.PurchaseOrderItemId
                       join d in _context.Tb_ProductInformation on a.ProductInformationId equals d.ProductInformationId
                       join e in _context.Tb_SupplyInformation on b.SupplyInformationId equals e.SupplyInformationId
                       where 
                             (fromDate == null || c.ExpiryDate >= fromDate) &&
                             (toDate == null || c.ExpiryDate <= toDate)
                       select new PurchaseItemModel
                       {
                           ProductName = d.ProductName,
                           SupplierName = e.SupplierName,
                           Gross = b.TotalAmount,
                           BatchNo = c.BatchDes,
                           ExpiryDate = c.ExpiryDate != null ? Convert.ToDateTime(c.ExpiryDate).ToShortDateString() : null,
                           Quantity = a.Quantity,
                           Amount = a.Amount,
                           GST = a.GST,
                           CGST = a.CGST,
                           SGST = a.SGST
                       }).ToList();
            }
            else
            {
                res = (from a in _context.Tb_PurchaseOrderItemDetails
                       join b in _context.Tb_PurchaseOrderDetails on a.PurchaseOrderId equals b.PurchaseOrderId
                       join c in _context.Tb_StockDetails on a.PurchaseOrderItemId equals c.PurchaseOrderItemId
                       join d in _context.Tb_ProductInformation on a.ProductInformationId equals d.ProductInformationId
                       join e in _context.Tb_SupplyInformation on b.SupplyInformationId equals e.SupplyInformationId
                       where e.SupplyInformationId == Id &&
                             (fromDate == null || c.ExpiryDate >= fromDate) &&
                             (toDate == null || c.ExpiryDate <= toDate)
                       select new PurchaseItemModel
                       {
                           ProductName = d.ProductName,
                           SupplierName = e.SupplierName,
                           Gross = b.TotalAmount,
                           BatchNo = c.BatchDes,
                           ExpiryDate = c.ExpiryDate != null ? Convert.ToDateTime(c.ExpiryDate).ToShortDateString() : null,
                           Quantity = a.Quantity,
                           Amount = a.Amount,
                           GST = a.GST,
                           CGST = a.CGST,
                           SGST = a.SGST
                       }).ToList();
            }
            return res;
        }


        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] DtParameters dtParameters)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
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

                var currentPage = (dtParameters.Start / dtParameters.Length) + 1;
                var spRepo = _uow.GetSpRepository<PharmacyBillModel>();
                var output = spRepo.ExecuteProcedure("A_GetPharmacyBillingList", new Dictionary<string, string>
                {
                    {"CurrentPageNo",  currentPage.ToString()},
                    {"PageSize", dtParameters.Length.ToString() },
                    {"Search", searchBy },
                    {"sortType", orderAscendingDirection ? "1" : "0" },
                    {"SortColumn", "" },
                    {"userId", "" }
                });

                var totalResultsCount = output.Count() > 0 ? output.FirstOrDefault().TotalRowCount : 0;
                var filteredResultsCount = totalResultsCount;
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = totalResultsCount,
                    data = output.ToList().OrderByDescending(x=>x.billno)
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReturnLoadTable([FromBody] DtParameters dtParameters)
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

                var result = (from m in _context.Tb_PharmacySaleReturnDetails
                              select new
                              {
                                  pharmacySaleReturnId = m.PharmacySaleReturnId,
                                  patientName = m.PatientName,
                                  discountAmount = m.DiscountAmount,
                                  grandTotal = m.GrandTotal,
                                  receivedAmount = m.ReceivedAmount,
                                  dueAmount = m.DueAmount,
                                  date = m.CreatedDate.Value.ToString("dd-MM-yyyy"),
                              }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.patientName != null && r.patientName.ToUpper().Contains(searchBy.ToUpper()))

                    ).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  PharmacySaleReturnId = m.pharmacySaleReturnId,
                                  patientName = m.patientName,
                                  discountAmount = m.discountAmount,
                                  grandTotal = m.grandTotal,
                                  receivedAmount = m.receivedAmount,
                                  dueAmount = m.dueAmount,
                                  date = m.date,
                              });
                var totalResultsCount = result.Count();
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

        public IActionResult ExpiryReportExcel(int Id, string expiryFrom, string expiryTo)
        {
            var res = GetSearchData(Id,expiryFrom,expiryTo);
            DataTable dt = new DataTable("Grid");

            List<DataColumn> col = new List<DataColumn>();
            col.Add(new DataColumn("Sr.No.", typeof(int)));
            col.Add(new DataColumn("ProductName"));
            col.Add(new DataColumn("SupplierName"));
            col.Add(new DataColumn("BatchNo"));
            col.Add(new DataColumn("ExpiryDate"));
            col.Add(new DataColumn("Gross", typeof(decimal)));
            col.Add(new DataColumn("Quantity", typeof(decimal)));
            col.Add(new DataColumn("GST", typeof(decimal)));
            col.Add(new DataColumn("CGST", typeof(decimal)));
            col.Add(new DataColumn("SGST", typeof(decimal)));
            col.Add(new DataColumn("Amount", typeof(decimal)));

            dt.Columns.AddRange(col.ToArray());
            int i = 0;
            decimal? Gross = 0;
            decimal? Quantity = 0;
            double? GST = 0;
            double? CGST = 0;
            double? SGST = 0;
            decimal? Amount = 0;

            foreach (var item in res)
            {
                i = i + 1;
                dt.Rows.Add(i,
                            item.ProductName,
                            item.SupplierName,
                            item.BatchNo,
                            item.ExpiryDate,
                            item.Gross,
                            item.Quantity,
                            item.GST,
                            item.CGST,
                            item.SGST,
                            item.Amount
                           );

                Gross = Gross + (item.Gross != null ? item.Gross : 0);
                Quantity = (item.Quantity != null ? item.Quantity : 0);
                GST = GST + (item.GST != null ? item.GST : 0);
                CGST = CGST + (item.CGST != null ? item.CGST : 0);
                SGST = SGST + (item.SGST != null ? item.SGST : 0);
                Amount = Amount + (item.Amount != null ? item.Amount : 0);
            }
            //dt.Rows.Add("","","","","Total",
            //                 ((decimal)Gross).ToString("N"),
            //                  ((decimal)Quantity).ToString("N"),
            //                  ((decimal)GST).ToString("N"),
            //                  ((decimal)CGST).ToString("N"),
            //                  ((decimal)SGST).ToString("N"),
            //                  ((decimal)Amount).ToString("N")

            // );
            DataRow dr = dt.NewRow();
            dr[2] = "Total";
            dr[5] = Convert.ToDecimal(Gross);
            dr[6] = Quantity;
            dr[7] = GST;
            dr[8] = CGST;
            dr[9] = SGST;
            dr[10] = Amount;
            dt.Rows.Add(dr);

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                wb.Worksheet(1).Columns().AdjustToContents();
                wb.Worksheet(1).Rows().AdjustToContents();
                wb.Worksheet(1).Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Expiry Report.xlsx");
                }
            }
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

                    if (IsPurchaseReport.Equals("PR"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Pharmacy Reports") && x.SubModuleName.Equals("PharmacySale")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsPurchaseReport.Equals("PCR"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Pharmacy Reports") && x.SubModuleName.Equals("PharmacySaleConsolidate")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else if (IsPurchaseReport.Equals("EXR"))
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Pharmacy Reports") && x.SubModuleName.Equals("ExpiryMedicine")).FirstOrDefault();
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
        public ActionResult PharmacySaleReport(string aayushamn)
        {
            GetPermissions("PR");
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            PharmacySaleReportModel pharmacySaleReportModel = new PharmacySaleReportModel();
            var result = new List<PharmacyBillingModel>();
            if (aayushamn == "On")
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && o.PatientType != 243
                          select new PharmacyBillingModel
                          {
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              Adjustamount = n.AdvanceAmount
                          }).ToList();
            }
            else
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString()
                          select new PharmacyBillingModel
                          {
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              Adjustamount = n.AdvanceAmount
                          }).ToList();
            }


            var temp = result.OrderBy(x => x.PharmacySaleId).ToList();

            var dept = (from m in _context.Tb_DepartmentConfigure
                        select new Departments
                        {
                            DeptId = m.IdNumber,
                            DeptName = m.Department
                        }).ToList();

            var products = _context.Tb_StockDetails.Select(x => new ProductInformationModel()
            {
                ProductInformationId = Convert.ToInt64(x.ProductInformationId),
                ProductType = x.Tb_ProductInformation.ProductName

            }).ToList();

            pharmacySaleReportModel.PharmacyBillingModel = temp;
            pharmacySaleReportModel.Department = dept;
            pharmacySaleReportModel.Products = products;
            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            pharmacySaleReportModel.DataListItem = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "Ayushman card").OrderBy(x => x.DataListItem).ToList();

            return View(pharmacySaleReportModel);
        }

        public JsonResult GetReportDetails(DateTime FromDate, DateTime ToDate)
        {

            var objData = _context.Tb_PharmacySaleDetails.Where(x => x.CreatedDate >= FromDate && x.CreatedDate <= ToDate).ToList();

            return Json(objData);
        }


        public IActionResult PharmacySalePDF(DateTime FromDate, DateTime ToDate, int Deptid, int MedicineId, string ReportType, int PatientType, int Switch, int PatientCategory)
        {
            var model = new PharmacySaleReportModel();
            var result = new List<PharmacyBillingModel>();
            model.ReportType = ReportType;
            if (Switch == 1)
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && (o.PatientType == 243 || o.PatientType == 242)
                          select new PharmacyBillingModel
                          {
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              DepartmentId = o.DepartmentId,
                              MedicineId = m.ProductInformationId,
                              CreateDate = Convert.ToDateTime(o.CreatedDate).ToShortDateString(),
                              Adjustamount = n.AdvanceAmount,
                              PatientType = o.PatientType.ToString(),
                              InPaitent = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == o.PatientRegistrationId).Select(x => x.InPatient).FirstOrDefault()
                          }).ToList();
            }
            else
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && o.PatientType != 243 && o.PatientType != 242
                          select new PharmacyBillingModel
                          {
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              DepartmentId = o.DepartmentId,
                              MedicineId = m.ProductInformationId,
                              CreateDate = Convert.ToDateTime(o.CreatedDate).ToShortDateString(),
                              Adjustamount = n.AdvanceAmount,
                              PatientType = o.PatientType.ToString(),
                              InPaitent = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == o.PatientRegistrationId).Select(x => x.InPatient).FirstOrDefault()
                          }).ToList();
            }

            if (PatientType != 0)
            {
                var result11 = new List<PharmacyBillingModel>();
                var te = PatientType == 1 ? true : false;
                foreach (var item in result)
                {
                    var a = _context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == item.PatientRegistrationId && x.isActive == te).FirstOrDefault();
                    if (a != null)
                        result11.Add(item);
                }
                result = result11;
            }
            if (FromDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = result.Where(x => Convert.ToDateTime(x.CreateDate) >= FromDate).ToList();
            }
            if (ToDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = result.Where(x => Convert.ToDateTime(x.CreateDate) <= ToDate).ToList();
            }
            if (Deptid != 0)
            {
                result = result.Where(x => x.DepartmentId == Deptid).ToList();
            }
            if (MedicineId != 0)
            {
                result = result.Where(x => x.MedicineId == MedicineId).ToList();
            }
            var t = new List<PharmacyBillingModel>();
            if (PatientCategory != 0)
            {
                foreach (var item in result)
                {
                    if (!string.IsNullOrEmpty(item.PatientType))
                    {
                        if (item.PatientType == PatientCategory.ToString())
                            t.Add(item);
                    }
                }
            }
            if (t.Count() != 0)
            {
                result = t;
            }
            //var t = new List<PharmacyBillingModel>();
            //if (PatientCategory != 0)
            //{
            //    foreach (var item in result)
            //    {
            //        if (!string.IsNullOrEmpty(item.PatientType))
            //        {
            //            t.Add(result.Where(x => Convert.ToInt16(x.PatientType) == PatientCategory).FirstOrDefault());
            //        }
            //    }
            //}
            //if (t.Count() != 0)
            //{
            //    model.PharmacyBillingModel = t;
            //}
            //else
            //{
            model.PharmacyBillingModel = result;
            //}

            model.FromDate = FromDate.ToString("dd/MM/yyyy");
            model.ToDate = ToDate.ToString("dd/MM/yyyy");

            return new Rotativa.AspNetCore.ViewAsPdf("PharmacySalePDF", model)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };

        }

        public IActionResult PharmacySaleExcel(DateTime FromDate, DateTime ToDate, string ReportType, int Deptid, int MedicineId, int PatientType, int Switch, int PatientCategory)
        {
            var result = new List<PharmacyBillingModel>();
            try
            {


                if (Switch == 1)
                {
                    result = (from m in _context.Tb_PharmacySaleItemDetails
                              join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                              join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                              where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && (o.PatientType == 243 || o.PatientType == 242)
                              select new PharmacyBillingModel
                              {

                                  PatientRegistrationId = o.PatientRegistrationId,
                                  PharmacySaleId = m.PharmacySaleId,
                                  BillNo = o.BillNo,
                                  PatientName = o.PatientName,
                                  TotalAmount = o.TotalAmount,
                                  DiscountAmount = o.DiscountAmount,
                                  GSTAmount = m.GST,
                                  CGST = m.CGST,
                                  SGST = m.SGST,
                                  ReceivedAmount = n.AdvanceAmount,
                                  DueAmount = o.DueAmount,
                                  GrandTotal = o.GrandTotal,
                                  DepartmentId = o.DepartmentId,
                                  MedicineId = m.ProductInformationId,
                                  CreateDate = Convert.ToDateTime(o.CreatedDate).ToShortDateString(),
                                  Adjustamount = n.AdvanceAmount,
                                  PatientType = o.PatientType.ToString()
                              }).ToList();
                }
                else
                {
                    result = (from m in _context.Tb_PharmacySaleItemDetails
                              join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                              join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                              where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && o.PatientType != 243 && o.PatientType != 242
                              select new PharmacyBillingModel
                              {
                                  PatientRegistrationId = o.PatientRegistrationId,
                                  PharmacySaleId = m.PharmacySaleId,
                                  BillNo = o.BillNo,
                                  PatientName = o.PatientName,
                                  TotalAmount = o.TotalAmount,
                                  DiscountAmount = o.DiscountAmount,
                                  GSTAmount = m.GST,
                                  CGST = m.CGST,
                                  SGST = m.SGST,
                                  ReceivedAmount = n.AdvanceAmount,
                                  DueAmount = o.DueAmount,
                                  GrandTotal = o.GrandTotal,
                                  DepartmentId = o.DepartmentId,
                                  MedicineId = m.ProductInformationId,
                                  CreateDate = Convert.ToDateTime(o.CreatedDate).ToShortDateString(),
                                  Adjustamount = n.AdvanceAmount,
                                  PatientType = o.PatientType.ToString()
                              }).ToList();
                }

                if (PatientType != 0)
                {
                    var result11 = new List<PharmacyBillingModel>();
                    var te = PatientType == 1 ? true : false;
                    foreach (var item in result)
                    {
                        var a = _context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == item.PatientRegistrationId && x.isActive == te).FirstOrDefault();
                        if (a != null)
                            result11.Add(item);
                    }
                    result = result11;
                }

                if (FromDate.ToString() != "01/01/0001 12:00:00 AM")
                {
                    result = result.Where(x => Convert.ToDateTime(x.CreateDate) >= FromDate).ToList();
                }
                if (ToDate.ToString() != "01/01/0001 12:00:00 AM")
                {
                    result = result.Where(x => Convert.ToDateTime(x.CreateDate) <= ToDate).ToList();
                }
                if (Deptid != 0)
                {
                    result = result.Where(x => x.DepartmentId == Deptid).ToList();
                }
                if (MedicineId != 0)
                {
                    result = result.Where(x => x.MedicineId == MedicineId).ToList();
                }
                var t = new List<PharmacyBillingModel>();
                if (PatientCategory != 0)
                {
                    foreach (var item in result)
                    {
                        if (!string.IsNullOrEmpty(item.PatientType))
                        {
                            if (item.PatientType == PatientCategory.ToString())
                                t.Add(item);
                        }
                    }
                }
                if (t.Count() != 0)
                {
                    result = t;
                }
                //Excel
                DataTable dt = new DataTable("Grid");
                string ReportName = "";
                List<DataColumn> col = new List<DataColumn>();

                col.Add(new DataColumn("SrNo", typeof(int)));
                if (ReportType == "PS")
                {
                    col.Add(new DataColumn("Bill No"));
                    col.Add(new DataColumn("Patient Name"));
                    col.Add(new DataColumn("Patient Type"));
                    ReportName = "Pharmacy Sale Report";
                }
                else { ReportName = "Pharmacy Sale Consolidate Report"; }
                col.Add(new DataColumn("Gross", typeof(double)));
                col.Add(new DataColumn("Discount Amount", typeof(double)));
                col.Add(new DataColumn("IGST", typeof(decimal)));
                col.Add(new DataColumn("CGST", typeof(decimal)));
                col.Add(new DataColumn("SGST", typeof(decimal)));
                col.Add(new DataColumn("Advance Received", typeof(decimal)));
                col.Add(new DataColumn("Advance Adj", typeof(decimal)));
                col.Add(new DataColumn("Due Amount", typeof(decimal)));
                col.Add(new DataColumn("Total Received", typeof(decimal)));

                dt.Columns.AddRange(col.ToArray());
                decimal? TotalAmount = 0;
                decimal? DiscountAmount = 0;
                decimal? GSTAmount = 0;
                decimal? CGST = 0;
                decimal? SGST = 0;
                decimal? ReceivedAmount = 0;
                decimal? Adjustamount = 0;
                decimal? DueAmount = 0;
                decimal? GrandTotal = 0;
                for (int i = 0; i < result.Count(); i++)
                {
                    if (ReportType == "PSC")
                    {
                        dt.Rows.Add(i + 1, result[i].TotalAmount != null ? ((decimal)result[i].TotalAmount).ToString("N") : "0",
                                            result[i].DiscountAmount != null ? ((decimal)result[i].DiscountAmount).ToString("N") : "0",
                                            result[i].GSTAmount != null ? ((decimal)result[i].GSTAmount).ToString("N") : "0",
                                             result[i].CGST != null ? ((decimal)result[i].CGST).ToString("N") : "0",
                                            result[i].SGST != null ? ((decimal)result[i].SGST).ToString("N") : "0",
                                             result[i].ReceivedAmount != null ? ((decimal)result[i].ReceivedAmount).ToString("N") : "0",
                                             result[i].Adjustamount != null ? ((decimal)result[i].Adjustamount).ToString("N") : "0",
                                             result[i].DueAmount != null ? ((decimal)result[i].DueAmount).ToString("N") : "0",
                                             result[i].GrandTotal != null ? ((decimal)result[i].GrandTotal).ToString("N") : "0"
                                    );
                    }
                    else
                    {
                        dt.Rows.Add(i + 1, result[i].BillNo,
                                            result[i].PatientName,
                                             result[i].PatientType != null ? result[i].PatientType != "1" ? "InPatient" : "OutPatient" : "",
                                            result[i].TotalAmount != null ? ((decimal)result[i].TotalAmount).ToString("N") : "0",
                                            result[i].DiscountAmount != null ? ((decimal)result[i].DiscountAmount).ToString("N") : "0",
                                            result[i].GSTAmount != null ? ((decimal)result[i].GSTAmount).ToString("N") : "0",
                                             result[i].CGST != null ? ((decimal)result[i].CGST).ToString("N") : "0",
                                            result[i].SGST != null ? ((decimal)result[i].SGST).ToString("N") : "0",
                                             result[i].ReceivedAmount != null ? ((decimal)result[i].ReceivedAmount).ToString("N") : "0",
                                             result[i].Adjustamount != null ? ((decimal)result[i].Adjustamount).ToString("N") : "0",
                                             result[i].DueAmount != null ? ((decimal)result[i].DueAmount).ToString("N") : "0",
                                             result[i].GrandTotal != null ? ((decimal)result[i].GrandTotal).ToString("N") : "0"
                                    );
                    }
                    TotalAmount = TotalAmount + (result[i].TotalAmount != null ? result[i].TotalAmount : 0);
                    DiscountAmount = DiscountAmount + (result[i].DiscountAmount != null ? result[i].DiscountAmount : 0);
                    GSTAmount = GSTAmount + (result[i].GSTAmount != null ? result[i].GSTAmount : 0);
                    CGST = CGST + (result[i].CGST != null ? result[i].CGST : 0);
                    SGST = SGST + (result[i].SGST != null ? result[i].SGST : 0);
                    ReceivedAmount = ReceivedAmount + (result[i].ReceivedAmount != null ? result[i].ReceivedAmount : 0);
                    Adjustamount = Adjustamount + (result[i].Adjustamount != null ? result[i].Adjustamount : 0);
                    DueAmount = DueAmount + (result[i].DueAmount != null ? result[i].DueAmount : 0);
                    GrandTotal = GrandTotal + (result[i].GrandTotal != null ? result[i].GrandTotal : 0);
                }
                if (ReportType == "PSC")
                {
                    //dt.Rows.Add("Total",
                    //             ((decimal)TotalAmount).ToString("N"),
                    //              ((decimal)DiscountAmount).ToString("N"),
                    //              ((decimal)GSTAmount).ToString("N"),
                    //              ((decimal)CGST).ToString("N"),
                    //              ((decimal)SGST).ToString("N"),
                    //              ((decimal)ReceivedAmount).ToString("N"),
                    //              ((decimal)Adjustamount).ToString("N"),
                    //              ((decimal)DueAmount).ToString("N"),
                    //              ((decimal)GrandTotal).ToString("N")
                    //  );
                    DataRow dr = dt.NewRow();
                    dr[1] = ((decimal)TotalAmount).ToString("N");
                    dr[2] = ((decimal)DiscountAmount).ToString("N");
                    dr[3] = ((decimal)GSTAmount).ToString("N");
                    dr[4] = ((decimal)CGST).ToString("N");
                    dr[5] = ((decimal)SGST).ToString("N");
                    dr[6] = ((decimal)ReceivedAmount).ToString("N");
                    dr[7] = ((decimal)Adjustamount).ToString("N");
                    dr[8] = ((decimal)DueAmount).ToString("N");
                    dr[9] = ((decimal)GrandTotal).ToString("N");
                    dt.Rows.Add(dr);
                }
                else
                {


                    DataRow dr = dt.NewRow();
                    dr[2] = "Total";
                    dr[3] = ((decimal)TotalAmount).ToString("N");
                    dr[4] = ((decimal)DiscountAmount).ToString("N");
                    dr[5] = ((decimal)GSTAmount).ToString("N");
                    dr[6] = ((decimal)CGST).ToString("N");
                    dr[7] = ((decimal)SGST).ToString("N");
                    dr[8] = ((decimal)ReceivedAmount).ToString("N");
                    dr[9] = ((decimal)Adjustamount).ToString("N");
                    dr[10] = ((decimal)DueAmount).ToString("N");
                    dr[11] = ((decimal)GrandTotal).ToString("N");
                    dt.Rows.Add(dr);
                }
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt);
                    var s = dt.Rows.Count + 1;
                    wb.Worksheet(1).Cell(s, 1).Value = "Total";
                    //wb.Worksheet(1).Cell(s, 1).Style.Font;
                    wb.Worksheet(1).Columns().AdjustToContents();
                    // wb.Worksheet(1).Columns().SetDataType(XLDataType.Number);
                    wb.Worksheet(1).Rows().AdjustToContents();
                    for (int i = 1; i < dt.Columns.Count; i++)
                    {
                        wb.Worksheet(1).Column(i).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ReportName + ".xlsx");
                    }
                }
            }
            catch (Exception ex)
            {

                return Json("");
            }
        }

        public ActionResult PharmacySaleCSReport(string Isswitch)
        {
            GetPermissions("PCR");
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            PharmacySaleReportModel pharmacySaleReportModel = new PharmacySaleReportModel();
            var result = new List<PharmacyBillingModel>();
            if (Isswitch.Equals("On"))
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          select new PharmacyBillingModel
                          {
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              Adjustamount = n.AdvanceAmount
                          }).ToList();

            }
            else if (Isswitch.Equals("Off"))
            {

                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && o.PatientType != 242 && o.PatientType != 242
                          select new PharmacyBillingModel
                          {
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              Adjustamount = n.AdvanceAmount
                          }).ToList();

            }
            else
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString()
                          select new PharmacyBillingModel
                          {
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              Adjustamount = n.AdvanceAmount
                          }).ToList();
            }


            var dept = (from m in _context.Tb_DepartmentConfigure
                        select new Departments
                        {
                            DeptId = m.IdNumber,
                            DeptName = m.Department
                        }).ToList();

            var products = _context.Tb_StockDetails.Select(x => new ProductInformationModel()
            {
                ProductInformationId = Convert.ToInt64(x.ProductInformationId),
                ProductType = x.Tb_ProductInformation.ProductName

            }).ToList();

            pharmacySaleReportModel.PharmacyBillingModel = result;
            pharmacySaleReportModel.Department = dept;
            pharmacySaleReportModel.Products = products;
            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            pharmacySaleReportModel.DataListItem = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "Ayushman card").OrderBy(x => x.DataListItem).ToList();
            return View(pharmacySaleReportModel);
        }

        //public JsonResult GetReportCDDetails(DateTime FromDate, DateTime ToDate)
        //{

        //    var objData = _context.Tb_PharmacySaleDetails.Where(x => x.CreatedDate >= FromDate && x.CreatedDate <= ToDate).ToList();

        //    return Json(objData);
        //}


        public IActionResult PharmacySaleCSPDF(DateTime FromDate, DateTime ToDate)
        {
            var model = new PharmacySalePdfModel();
            var data = _context.Tb_PharmacySaleDetails.Where(x => x.CreatedDate >= FromDate && x.CreatedDate <= ToDate).ToList();

            model.TotalAmount = data.Sum(x => x.TotalAmount ?? 0);
            model.DiscountAmount = data.Sum(x => x.DiscountAmount ?? 0);
            decimal gst = data.Sum(x => x.GSTAmount ?? 0);
            model.GSTAmount = gst;
            model.SGST = gst / 2;
            model.CGST = gst / 2;
            model.DueAmount = data.Sum(x => x.DueAmount ?? 0);
            model.GrandTotal = data.Sum(x => x.GrandTotal ?? 0);
            model.FromDate = FromDate.ToString("dd/MM/yyyy");
            model.ToDate = ToDate.ToString("dd/MM/yyyy");

            //model.PharmacySaleModel = new List<PharmacySaleModel>();
            model.PharmacySaleModel = (from m in data
                                       select new PharmacySaleModel
                                       {
                                           BillNo = m.BillNo,
                                           PatientName = m.PatientName,
                                           TotalAmount = m.TotalAmount,
                                           DiscountAmount = m.DiscountAmount,
                                           GSTAmount = m.GSTAmount,
                                           SGST = m.GSTAmount.HasValue ? m.GSTAmount.Value / 2 : 0,
                                           CGST = m.GSTAmount.HasValue ? m.GSTAmount.Value / 2 : 0,
                                           DueAmount = m.DueAmount,
                                           GrandTotal = m.GrandTotal,
                                       }).ToList();


            //modelList.Add(model);

            return new Rotativa.AspNetCore.ViewAsPdf("PharmacySaleCSPDF", model)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };

        }



        public string colorsystem(DateTime dt)
        {
            if (dt > DateTime.Now && dt < DateTime.Now.AddMonths(3))
            {
                return "R";
            }
            else if (dt > DateTime.Now.AddMonths(3) && dt < DateTime.Now.AddMonths(6))
            {
                return "G";
            }
            else
            {
                return "W";
            }

        }
        #region Billing
        public ActionResult Create()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            PharmacySaleModel viewModel = new PharmacySaleModel();
            StoreModel storeModel = new StoreModel();
            var loginUserId = GetCurrentUserId(_userManager);
            var userParam = new Dictionary<string, string>();
            userParam.Add("userID", loginUserId.ToString());

            var _storeMedicine = _uow.GetSpRepository<StoreMedicineDTO>();
            var _userDepartmentsRepo = _uow.GetSpRepository<Departments>();

            var storeMedicineDetails = _storeMedicine.ExecuteProcedure("SP_GetStoreAndMedicine", userParam);

            viewModel.StoreModel = storeMedicineDetails.Select(x => new { x.StoreId, x.StoreDataName }).Distinct().Select(x => new StoreModel { StoreId = x.StoreId, StoreName = x.StoreDataName }).ToList();

            viewModel.ProductInformationModel = storeMedicineDetails.Where(x => x.ProductInformationId > 0).Select(x => new ProductInformationModel() { ProductInformationId = x.ProductInformationId.Value, ProductName = x.ProductNameFromatted, Color = x.Color, TransferQuantity = x.TransferQuantity }).ToList();


            viewModel.Department = _userDepartmentsRepo.ExecuteProcedure("SP_GetDepartmentByUser", new Dictionary<string, string> { }).ToList();


            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId).OrderBy(x => x.DataListItemId).ToList();


            var ss = GenerateReturnItemBatchNo();

            return View(viewModel);
        }

        public string GetDoctorNameByDept(int deptid)
        {
            //var data = _context.Tb_HospitalVisit.Where(x => x.DepartmentId == Convert.ToInt64(deptid) && x.PatientRegistrationId == pid).Select(x => x.DoctorId).Distinct().ToList();

            var data1 = (from a in _context.Tb_DepartmentConfigure
                         where a.IdNumber == deptid
                         select a.Name).FirstOrDefault();

            return data1;
        }

        public int GetDoctorDetailsByBillNo(string billNo, long patientRegistrationId)
        {
            var result = _context.Tb_PharmacySaleDetails.Where(x => x.PatientRegistrationId == patientRegistrationId && x.PharmacySaleId == Convert.ToInt32(billNo)).Select(r => r.DoctorId).FirstOrDefault();

            return Convert.ToInt32(result);
        }

        public JsonResult GetProductDetails(long ProductId)
        {
            //Tb_StoreDetails
            StockModel store = _context.Tb_StockDetails.Where(x => x.ProductInformationId == Convert.ToInt64(ProductId)).Select(x => new StockModel()
            {
                SaleUnit = x.SaleUnit,
                MRP = x.PurchasePrice,
                GST = x.GST,
                SGST = x.SGST,
                CGST = x.CGST,
                ExpiryDate = x.ExpiryDate
            }).FirstOrDefault();


            return Json(store);
        }

        public JsonResult GetBillNo(long patientRegistrationId)
        {
            var result = _context.Tb_PharmacySaleDetails.Where(x => x.PatientRegistrationId == patientRegistrationId).Select(zone => new PharmacySaleDetails
            {
                PharmacySaleId = zone.PharmacySaleId,
                PatientRegistrationId = zone.PatientRegistrationId
            }).ToList();


            return Json(result);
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
                    dto.Cost = CalculateBedCost(dto.BedID, dto.AdmittedOn.GetValueOrDefault(), dto.DischargedOn.Value);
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

        [HttpPost]
        public ActionResult getBillNos(int patientRegistrationId)
        {
            var BillNumbers = _context.Tb_PharmacySaleDetails.Where(a => a.PatientRegistrationId == patientRegistrationId).Select(a => "<option value='" + a.PharmacySaleId + "'>" + a.PharmacySaleId + "'</option>'");

            return Content(String.Join("", BillNumbers));
        }

        public JsonResult UpdateBillData(PharmacySaleModel model)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var message = string.Empty;
            try
            {
                if (model.PharmacySaleId != 0)
                {
                    var objRet = new Tb_PharmacySaleReturnDetails();
                    if (model.IsReturn)
                    {
                        var pharmacySaleReturnDetails = _context.Tb_PharmacySaleReturnDetails.Where(x => x.PatientRegistrationId == model.PharmacySaleId).SingleOrDefault();

                        pharmacySaleReturnDetails.TotalAmount = model.TotalAmount;
                        pharmacySaleReturnDetails.DiscountAmount = model.DiscountAmount;
                        pharmacySaleReturnDetails.GSTAmount = model.GSTAmount;
                        pharmacySaleReturnDetails.GrandTotal = model.GrandTotal;
                        pharmacySaleReturnDetails.ReceivedAmount = model.ReceivedAmount;
                        pharmacySaleReturnDetails.DueAmount = model.DueAmount;
                        pharmacySaleReturnDetails.LastModifiedBy = loginUserId;
                        pharmacySaleReturnDetails.LastModifiedDate = DateTime.Now;

                        _context.Tb_PharmacySaleReturnDetails.Update(pharmacySaleReturnDetails);
                        _context.SaveChanges();

                        var obj = new List<Tb_PharmacySaleItemReturnDetails>();

                        foreach (var tmp in model.PharmacySaleItem)
                        {
                            var pharmacySaleItemReturnDetails = _context.Tb_PharmacySaleItemReturnDetails.Where(x => x.PharmacySaleItemReturnId == tmp.PharmacySaleItemId && x.PharmacySaleReturnId == model.PharmacySaleId).SingleOrDefault();

                            pharmacySaleItemReturnDetails.ProductInformationId = tmp.ProductInformationId;
                            pharmacySaleItemReturnDetails.ProductName = tmp.ProductName;
                            pharmacySaleItemReturnDetails.Amount = tmp.Amount;
                            pharmacySaleItemReturnDetails.Quantity = tmp.Quantity;
                            pharmacySaleItemReturnDetails.TaxwithAmount = tmp.TaxwithAmount;
                            obj.Add(pharmacySaleItemReturnDetails);
                        }
                        _context.Tb_PharmacySaleItemReturnDetails.UpdateRange(obj);
                        _context.SaveChanges();

                        message = "Records Updated successfully!";
                    }
                    else
                    {
                        var pharmacySaleDetails = _context.Tb_PharmacySaleDetails.Where(x => x.PharmacySaleId == model.PharmacySaleId).SingleOrDefault();

                        pharmacySaleDetails.TotalAmount = model.TotalAmount;
                        pharmacySaleDetails.DiscountAmount = model.DiscountAmount;
                        pharmacySaleDetails.GSTAmount = model.GSTAmount;
                        pharmacySaleDetails.GrandTotal = model.GrandTotal;
                        pharmacySaleDetails.ReceivedAmount = model.ReceivedAmount;
                        pharmacySaleDetails.DueAmount = model.DueAmount;
                        pharmacySaleDetails.LastModifiedBy = loginUserId;
                        pharmacySaleDetails.LastModifiedDate = DateTime.Now;

                        _context.Tb_PharmacySaleDetails.Update(pharmacySaleDetails);
                        _context.SaveChanges();

                        var obj = new List<Tb_PharmacySaleItemDetails>();

                        foreach (var tmp in model.PharmacySaleItem)
                        {
                            var pharmacySaleItemDetails = _context.Tb_PharmacySaleItemDetails.Where(x => x.PharmacySaleItemId == tmp.PharmacySaleItemId && x.PharmacySaleId == model.PharmacySaleId).SingleOrDefault();

                            pharmacySaleItemDetails.ProductInformationId = tmp.ProductInformationId;
                            pharmacySaleItemDetails.ProductName = tmp.ProductName;
                            pharmacySaleItemDetails.Amount = tmp.Amount;
                            pharmacySaleItemDetails.Quantity = tmp.Quantity;
                            pharmacySaleItemDetails.TaxwithAmount = tmp.TaxwithAmount;
                            obj.Add(pharmacySaleItemDetails);
                        }
                        _context.Tb_PharmacySaleItemDetails.UpdateRange(obj);
                        _context.SaveChanges();
                        message = "Records Updated successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                message = "error!";
            }
            return Json(message);
        }

        [HttpPost]
        public JsonResult SaveData(PharmacySaleModel model)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var message = string.Empty;
            try
            {
                if (model.IsReturn)
                {
                    var objRet = new Tb_PharmacySaleReturnDetails();
                    if (!string.IsNullOrEmpty(model.BillNo) && model.PatientRegistrationId != 0)
                    {
                        objRet.PatientRegistrationId = model.PatientRegistrationId;
                        objRet.PatientName = model.PatientName;
                        objRet.CardNo = model.CardNo;
                        objRet.Age = model.Age;
                        objRet.Sex = model.Sex;
                        objRet.Address = model.Address;
                        objRet.Company = model.Company;
                        objRet.Insurance = model.Insurance;
                        objRet.PolicyNumber = model.PolicyNumber;
                        objRet.BillNo = model.BillNo;
                        objRet.TotalAmount = model.TotalAmount;
                        objRet.DiscountAmount = model.DiscountAmount;
                        objRet.GSTAmount = model.GSTAmount;
                        objRet.GrandTotal = model.GrandTotal;
                        objRet.ReceivedAmount = model.ReceivedAmount;
                        objRet.DueAmount = model.DueAmount;
                        objRet.Description = model.Description;
                        objRet.CreatedBy = loginUserId;
                        objRet.CreatedDate = DateTime.Now;
                        objRet.DepartmentId = model.DepartmentId;
                        objRet.DoctorId = (int)_context.Tb_DepartmentConfigure.Where(x => x.IdNumber == model.DepartmentId).Select(s => s.StaffId).FirstOrDefault();

                        int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();

                        objRet.PatientType = _context.Tb_DataListItem.Where(x => x.DataListItem == model.PatientType && x.DataListId == patientTypeId).Select(x => x.DataListItemId).FirstOrDefault();


                        objRet.Tb_PharmacySaleItemReturnDetails = new List<Tb_PharmacySaleItemReturnDetails>();
                        var item = (from m in model.PharmacySaleItem
                                    select new Tb_PharmacySaleItemReturnDetails
                                    {
                                        ProductInformationId = m.ProductInformationId,
                                        ProductName = m.ProductName,
                                        SalePrice = m.SalePrice,
                                        Quantity = m.Quantity,
                                        GST = m.GST,
                                        SGST = m.SGST,
                                        CGST = m.CGST,
                                        Amount = m.Amount,
                                        TaxwithAmount = m.TaxwithAmount,
                                        Batch = m.Batch,
                                        ReturnItemNo = GenerateReturnItemBatchNo()
                                    }).ToList();

                        objRet.Tb_PharmacySaleItemReturnDetails.AddRange(item);
                        _context.Tb_PharmacySaleReturnDetails.Add(objRet);
                        _context.SaveChanges();
                    }
                    else { message = "Please select the Bill number..."; }
                }
                else
                {
                    var obj = new Tb_PharmacySaleDetails();
                    if (model.PharmacySaleId == 0)
                    {
                       
                        //obj.PharmacySaleId = model.PharmacySaleId;
                        obj.PatientRegistrationId = model.PatientRegistrationId;
                        obj.PatientName = model.PatientName;
                        obj.CardNo = model.CardNo;
                        obj.Age = model.Age;
                        obj.Sex = model.Sex;
                        obj.Address = model.Address;
                        obj.Company = model.Company;
                        obj.Insurance = model.Insurance;
                        obj.PolicyNumber = model.PolicyNumber;
                        obj.BillNo = model.BillNo;
                        obj.TotalAmount = model.TotalAmount;
                        obj.DiscountAmount = model.DiscountAmount;
                        obj.GSTAmount = model.GSTAmount;
                        obj.GrandTotal = model.GrandTotal;
                        obj.ReceivedAmount = model.ReceivedAmount;
                        obj.DueAmount = model.DueAmount;
                        obj.Description = model.Description;
                        obj.CreatedBy = loginUserId;
                        obj.CreatedDate = DateTime.Now;
                        obj.DepartmentId = model.DepartmentId;
                        obj.DoctorId = (int)_context.Tb_DepartmentConfigure.Where(x => x.IdNumber == model.DepartmentId).Select(s => s.StaffId).FirstOrDefault();

                        int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();

                        obj.PatientType = _context.Tb_DataListItem.Where(x => x.DataListItem == model.PatientType && x.DataListId == patientTypeId).Select(x => x.DataListItemId).FirstOrDefault();

                        obj.Tb_PharmacySaleItemDetails = new List<Tb_PharmacySaleItemDetails>();
                        var item = (from m in model.PharmacySaleItem
                                    select new Tb_PharmacySaleItemDetails
                                    {
                                        ProductInformationId = m.ProductInformationId,
                                        ProductName = m.ProductName,
                                        SalePrice = m.SalePrice,
                                        Quantity = m.Quantity,
                                        GST = m.GST,
                                        SGST = m.SGST,
                                        CGST = m.CGST,
                                        Amount = m.Amount,
                                        TaxwithAmount = m.TaxwithAmount,
                                        Batch = m.Batch,
                                    }).ToList();
                        obj.Tb_PharmacySaleItemDetails.AddRange(item);
                        //obj.Tb_AdvanceInfoDetails.AddRange(adv);
                        _context.Tb_PharmacySaleDetails.Add(obj);
                        _context.SaveChanges();


                        obj.BillNo = "PH-" + obj.PharmacySaleId;
                        _context.SaveChanges();

                        var objAdv = new Tb_AdvanceSummary();
                        objAdv.PatientRegistrationId = model.PatientRegistrationId;
                        objAdv.AdvanceAmount = model.AdvanceSummary.AdvanceAmount;
                        objAdv.PharmacyAmount = model.AdvanceSummary.PharmacyAmount;
                        objAdv.CreatedDate = DateTime.Now;
                        objAdv.CreatedBy = loginUserId;
                        objAdv.TypeId = obj.PharmacySaleId;
                        _context.Tb_AdvanceSummary.Add(objAdv);
                        _context.SaveChanges();
                    }
                }
                var pr = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == model.PatientRegistrationId).Single();
                pr.InPatient = model.InPatient;
                _context.Tb_PatientRegistration.Update(pr);
                _context.SaveChanges();
                message = "Saved successfully!";
            }
            catch (Exception ex)
            {
                message = "error!";
            }
            return Json(message);
        }

        private string GenerateReturnItemBatchNo()
        {
            Tb_DataListItem BatchNo;
            long cardId;
            DateTime endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59
            DateTime curDate = DateTime.Now;
            var diffOfDates = endDateTime - curDate;
            string FinYear = string.Empty;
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
            var BatchNoList = _context.Tb_DataListItem.Where(x => x.DataListId == 1).OrderBy(x => x.DataListItem).ToList();
            BatchNo = BatchNoList.Where(x => x.DataListItem == FinYear).First();
            var lastSavedCardNo = _context.Tb_PharmacySaleItemReturnDetails.Where(x => x.ReturnItemNo.Contains(BatchNo.DataListItem)).OrderByDescending(x => x.PharmacySaleReturnId).Select(x => x.ReturnItemNo).FirstOrDefault();
            cardId = 0;
            if (lastSavedCardNo != null && lastSavedCardNo != "")
            {
                string[] cardNos = lastSavedCardNo.Trim().Split('/');
                long number;

                bool isParsable = Int64.TryParse(cardNos[2], out number);

                if (isParsable)
                    cardId = number;
                else
                    throw new Exception();
            }

            cardId = cardId + 1;
            return "RI/" + BatchNo.DataListItem + "/" + Convert.ToString(cardId);
        }

        [HttpPost]
        public JsonResult GetAdvanceAmount(string patientRegistrationId)
        {
            var amt = _context.Tb_AdvanceAmount.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Sum(x => x.Amount);
            var sumarryAmt = _context.Tb_AdvanceSummary.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Sum(x => x.PharmacyAmount ?? 0 + x.InpatientAmount ?? 0 + x.LabInvestigationAmount ?? 0);
            amt = amt - sumarryAmt;
            return Json(amt);
        }

        public List<PharmacySaleDetails> GetBillNoByPatientId(string patientRegistrationId)
        {
            var BillNoList = _context.Tb_PharmacySaleDetails.Where(x => x.PatientRegistrationId == Convert.ToInt64(patientRegistrationId)).Select(x => new PharmacySaleDetails
            {
                PharmacySaleId = x.PharmacySaleId,
                PatientRegistrationId = x.PatientRegistrationId
            }).ToList();

            return BillNoList;
        }


        [HttpPost]
        public JsonResult GetSalesReturnBillNo(string prefix)
        {
            var after20dayDate = DateTime.Now.AddDays(-20);
            var product = _context.Tb_PharmacySaleDetails.Where(m => m.CreatedDate >= after20dayDate && m.CreatedDate <= DateTime.Now).ToList();

            var product1 = (from m in product
                            where m.BillNo.ToUpper().StartsWith(prefix.ToUpper())
                            select new
                            {
                                label = m.BillNo,
                                val = m.PharmacySaleId,
                                val1 = m.PatientRegistrationId
                            }).ToList();

            return Json(product1);
        }

        //public ActionResult GetEditPOItem(long id)
        //{
        //    try
        //    {
        //        var model = (from m in _context.Tb_PharmacySaleItemDetails
        //                     where(m.PharmacySaleId == id)
        //                      select new
        //                      {
        //                          PharmacySaleId = m.PharmacySaleId,
        //                          patientName = m.Tb_PharmacySaleDetails.PatientName,
        //                          productName = m.ProductName,
        //                          expiryDate = _context.Tb_StockDetails.FirstOrDefault(x => x.ProductInformationId == m.ProductInformationId).BatchDes,
        //                          batch = _context.Tb_StockDetails.FirstOrDefault(x => x.ProductInformationId == m.ProductInformationId).ExpiryDate,
        //                          quantity = m.Quantity,
        //                          medicineType = "1",
        //                      }).ToList();
        //        return Json(model);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //        return Json("");

        //    }
        //}

        ////////////////////////////////////////////////////////////////

        [HttpPost]
        public JsonResult SaveBilling(long PatientRegistrationId, string PatientName, string CardNo, string Age, string Sex,
            string Address, string Company, string Insurance, string PolicyNumber, string DischargedOn, string BedInfo,
            string AdvanceInfo, string DataList, decimal TotalCharges, decimal TotalAdvancePaid, decimal TotalAmountDue, int stockPositionId, long productInformationId, int quantity)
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
                billing.DischargedOn = Convert.ToDateTime(DischargedOn);
                billing.BedInfo = BedInfo;
                billing.AdvanceInfo = AdvanceInfo;
                billing.DataList = DataList;
                billing.TotalCharges = TotalCharges;
                billing.TotalAdvancePaid = TotalAdvancePaid;
                billing.TotalAmountDue = TotalAmountDue;
                billing.CreatedBy = User.Identities.Select(x => x.Name).FirstOrDefault();
                billing.CreatedById = loginUserId;
                billing.BillDate = DateTime.Now;

                _context.Tb_InPatientBilling.Add(billing);
                _context.SaveChanges();
                UpdateStockQuantity(stockPositionId, productInformationId, quantity);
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

        public void UpdateStockQuantity(int stockPositionId, long productInformationId, int quantity)
        {
            // Get the stock details for the selected store and medicine
            var stockDetails = _context.Tb_StockDetails
                .SingleOrDefault(s => s.StockPositionId == stockPositionId && s.ProductInformationId == productInformationId);

            // Update the stock quantity
            if (stockDetails != null)
            {
                stockDetails.BatchStock -= quantity;

                // Save changes to the database
                _context.SaveChanges();
            }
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
                        dto.Cost = CalculateBedCost(dto.BedID, dto.AdmittedOn.GetValueOrDefault(), dto.DischargedOn.Value);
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
                        bedItem.AdmittedOn = Convert.ToDateTime(token["admittedOn"]);
                        bedItem.DischargedOn = Convert.ToDateTime(token["dischargedOn"]);
                        bedItem.Cost = Convert.ToDecimal(token["cost"]);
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
        #endregion

        public IActionResult PrintBillReport(string pharmacySaleDetails)
        {
            string[] strData = pharmacySaleDetails.Split("|");

            long pharmacySaleId = Convert.ToInt32(strData[0]);
            bool IsReturnSale = Convert.ToBoolean(strData[1]);

            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();


            if (!IsReturnSale)
            {

                var patientDetails = _context.Tb_PharmacySaleDetails.Where(x => x.PharmacySaleId == pharmacySaleId).SingleOrDefault();

                var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                    {
                        TokenNo = Convert.ToInt32(x.TokenNo),
                        Department = x.Department,
                        Id = x.Id,
                        Doctor = x.Doctor,
                        PatientName = x.Tb_PatientRegistration.Name,
                        PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                        Date = x.Date,
                        CardNo = x.Tb_PatientRegistration.CardNo,
                    }).OrderByDescending(x => x.Id).FirstOrDefault();

                var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

                summaryAll.RegId = patientDetails.PatientRegistrationId;
                summaryAll.BillNo = patientDetails.BillNo;
                summaryAll.PatientName = patientDetails.PatientName;
                summaryAll.ContactNumber = patientRegDetails.ContactNumber;
                if (hospitalVisit != null)
                    summaryAll.DoctorName = hospitalVisit.Doctor;
                summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
                summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");
                summaryAll.CreatedBy = patientRegDetails.RegisteredBy;

                var productBill = (from a in _context.Tb_PharmacySaleItemDetails
                                   join b in _context.Tb_ProductInformation on a.ProductInformationId equals b.ProductInformationId
                                   join c in _context.Tb_PharmacySaleDetails on a.PharmacySaleId equals c.PharmacySaleId
                                   join d in _context.Tb_StockDetails on a.ProductInformationId equals d.ProductInformationId
                                   where
                                   //where a.Batch == d.BatchDes && 
                                   a.PharmacySaleId == pharmacySaleId
                                   select new ProductBillModel()
                                   {
                                       ProductName = a.ProductName,
                                       HSNCode = b.HSNCode,
                                       DiscountAmount = ((decimal)c.DiscountAmount).ToString("N"),
                                       Quantity = ((decimal)a.Quantity).ToString("N"),
                                       SalePrice = ((decimal)a.SalePrice).ToString("N"),
                                       Amount = ((decimal)a.Amount).ToString("N"),
                                       ExpiryDate = Convert.ToDateTime(d.ExpiryDate).ToString("MMM-yy")
                                   }).ToList();

                var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

                decimal? totalamount = 0;

                for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
                {
                    totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
                }


                if (ReturnItemTotalAmount != null)
                {
                    summaryAll.ReturnItemTotalAmount = ((decimal)totalamount).ToString("N");
                    summaryAll.NetPayable = ((decimal)(patientDetails.TotalAmount - totalamount)).ToString("N");
                }
                else
                {
                    summaryAll.ReturnItemTotalAmount = "00.00";
                    summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");
                }
                var productReturnBill = (from a in _context.Tb_PharmacySaleItemReturnDetails
                                         join b in _context.Tb_ProductInformation on a.ProductInformationId equals b.ProductInformationId
                                         join c in _context.Tb_PharmacySaleReturnDetails on a.PharmacySaleReturnId equals c.PharmacySaleReturnId
                                         where c.BillNo == patientDetails.BillNo
                                         select new ProductReturnBillModel()
                                         {
                                             ProductName = a.ProductName,
                                             HNSCode = b.HNSCode,
                                             Quantity = ((decimal)a.Quantity).ToString("N"),
                                             SalePrice = ((decimal)a.SalePrice).ToString("N"),
                                             Amount = ((decimal)a.Amount).ToString("N"),
                                             ReturnItemNo = a.ReturnItemNo
                                         }).ToList();
                summaryAll.ProductReturnBill = productReturnBill;
                summaryAll.ProductBill = productBill;
            }
            else
            {
                long pharmacySaleReturnId = pharmacySaleId;
                var patientDetails = _context.Tb_PharmacySaleReturnDetails.Where(x => x.PharmacySaleReturnId == pharmacySaleReturnId).SingleOrDefault();

                var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                    .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                    {
                        TokenNo = Convert.ToInt32(x.TokenNo),
                        Department = x.Department,
                        Id = x.Id,
                        Doctor = x.Doctor,
                        PatientName = x.Tb_PatientRegistration.Name,
                        PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                        Date = x.Date,
                        CardNo = x.Tb_PatientRegistration.CardNo
                    }).OrderByDescending(x => x.Id).FirstOrDefault();

                var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).FirstOrDefault();

                summaryAll.RegId = patientDetails.PatientRegistrationId;
                summaryAll.BillNo = patientDetails.BillNo;
                summaryAll.PatientName = patientDetails.PatientName;
                summaryAll.ContactNumber = patientRegDetails.ContactNumber;
                if (hospitalVisit != null)
                    summaryAll.DoctorName = hospitalVisit.Doctor;
                summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
                summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");
                summaryAll.CreatedBy = patientRegDetails.RegisteredBy;

                var productBill = (from a in _context.Tb_PharmacySaleItemReturnDetails
                                   join b in _context.Tb_ProductInformation on a.ProductInformationId equals b.ProductInformationId
                                   join c in _context.Tb_PharmacySaleReturnDetails on a.PharmacySaleReturnId equals c.PharmacySaleReturnId
                                   join d in _context.Tb_StockDetails on a.ProductInformationId equals d.ProductInformationId
                                   where
                                   //where a.Batch == d.BatchDes && 
                                   a.PharmacySaleReturnId == pharmacySaleId
                                   select new ProductBillModel()
                                   {
                                       ProductName = a.ProductName,
                                       HSNCode = b.HSNCode,
                                       DiscountAmount = ((decimal)c.DiscountAmount).ToString("N"),
                                       Quantity = ((decimal)a.Quantity).ToString("N"),
                                       SalePrice = ((decimal)a.SalePrice).ToString("N"),
                                       Amount = ((decimal)a.Amount).ToString("N"),
                                       ExpiryDate = Convert.ToDateTime(d.ExpiryDate).ToString("MMM-yy")
                                   }).ToList();

                var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

                decimal? totalamount = 0;

                for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
                {
                    totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
                }


                if (ReturnItemTotalAmount != null)
                {
                    summaryAll.ReturnItemTotalAmount = ((decimal)totalamount).ToString("N");
                    summaryAll.NetPayable = ((decimal)(patientDetails.TotalAmount - totalamount)).ToString("N");
                }
                else
                {
                    summaryAll.ReturnItemTotalAmount = "00.00";
                    summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");
                }
                var productReturnBill = (from a in _context.Tb_PharmacySaleItemReturnDetails
                                         join b in _context.Tb_ProductInformation on a.ProductInformationId equals b.ProductInformationId
                                         join c in _context.Tb_PharmacySaleReturnDetails on a.PharmacySaleReturnId equals c.PharmacySaleReturnId
                                         where c.BillNo == patientDetails.BillNo
                                         select new ProductReturnBillModel()
                                         {
                                             ProductName = a.ProductName,
                                             HNSCode = b.HNSCode,
                                             Quantity = ((decimal)a.Quantity).ToString("N"),
                                             SalePrice = ((decimal)a.SalePrice).ToString("N"),
                                             Amount = ((decimal)a.Amount).ToString("N"),
                                             ReturnItemNo = a.ReturnItemNo
                                         }).ToList();
                summaryAll.ProductReturnBill = productReturnBill;
                summaryAll.ProductBill = productBill;
            }
            summaryAll.AmountInWords = CommonFunction.AmountInWords(Convert.ToDouble(summaryAll.TotalAmount));
            var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
            ViewBag.Tb_HospitalName = hospitalNames;
            summaryAll.Tb_Hospital = hospitalNames.FirstOrDefault();

            return new Rotativa.AspNetCore.ViewAsPdf("PrintBillReport", summaryAll);
            //return View(summaryAll);
        }

        public IActionResult PrintPharmacyBillReport(string pharmacySaleDetails)
        {
            string[] strData = pharmacySaleDetails.Split("|");

            long pharmacySaleId = Convert.ToInt32(strData[0]);
            bool IsReturnSale = Convert.ToBoolean(strData[1]);

            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var billData = new PharmacyBillReportDTO();
            var billRepo = _uow.GetSpRepository<PharmacyBillReportDTO>();

            billRepo.GetMultiResultSetData("A_GetPrintPharmacyBill", new Dictionary<string, string>
            { { "pharmacySaleId", pharmacySaleId.ToString() },
               { "bReturn", IsReturnSale.ToString() }
            },
               (multiResulset) =>
               {
                   if (multiResulset is GridReader multResultReader)
                   {
                       billData.pharmacyDetails = multResultReader.Read<PharmacyPatientDetails>().FirstOrDefault();
                       billData.pharmacyDetails.AmountInWords = CommonFunction.AmountInWords(Convert.ToDouble(billData.pharmacyDetails.TotalAmount));
                       billData.ProductBill = multResultReader.Read<PharmacyPatientProducts>().ToList();
                       billData.ProductReturnBill = multResultReader.Read<PharmacyPatientProductsReturn>().ToList();
                   }
               });

            if (billData.ProductBill.Count > 0)
            {
                billData.saleTotal = billData.ProductBill.Sum(x => x.Amount);
            }

            if (billData.ProductReturnBill.Count > 0)
            {
                billData.returnotal = billData.ProductReturnBill.Sum(x => x.Amount);
            }

            return new Rotativa.AspNetCore.ViewAsPdf("PrintBillReport", billData);
        }

        public PharmacyBillingModel GetEditPOItem(int id)
        {
            HttpContext.Session.SetString("IsTopMenu", "false");

            ViewBag.IsTopMenu = "false";
            try
            {
                PharmacyBillingModel viewModel = new PharmacyBillingModel();
                viewModel.ProductInformationModel = _context.Tb_StockDetails.Select(x => new ProductInformationModel()
                {
                    ProductInformationId = x.ProductInformationId,
                    ProductName = x.Tb_ProductInformation.ProductName + " - " + x.BatchDes + " - " + x.ExpiryDate.Value.ToString("dd/MM/yyyy"),
                }).ToList();

                //PharmacySaleDetails
                var psd = _context.Tb_PharmacySaleDetails.Where(x => x.PharmacySaleId == id).SingleOrDefault();
                decimal? result = Convert.ToDecimal(GetAdvanceAmount(psd.PatientRegistrationId.ToString()).Value);


                var psid = _context.Tb_PharmacySaleItemDetails.Where(x => x.PharmacySaleId == id).ToList();

                decimal? advanceAmount = 0; //_context.Tb_AdvanceSummary.Where(x => x.TypeId == psd.PharmacySaleId).Select(x => x.AdvanceAmount).SingleOrDefault();
                if (!psd.CardNo.StartsWith("NHP"))
                {
                     advanceAmount =_context.Tb_AdvanceSummary.Where(x => x.TypeId == psd.PharmacySaleId).Select(x => x.AdvanceAmount).SingleOrDefault();

                }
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
                PatientRegistration data;
                if (psd.CardNo.StartsWith("NHP"))
                {
                    data = (from x in _context.Tb_NonHospitalPatient
                            where x.UHID == psd.CardNo
                            select new PatientRegistration()
                            {
                                Name = x.Name,
                                CardNo = x.UHID,
                                Age = x.Age,
                                Sex = x.Sex,
                                Address = "",
                                CompanyName = "",
                                PolicyNumber = "",
                                Institution = ""
                            }).FirstOrDefault();
                }

                //Patient details
                else
                {
                     data = (from x in _context.Tb_PatientRegistration
                                where (x.CardNo == psd.CardNo)
                                select new PatientRegistration()
                                {
                                    Name = x.Name,
                                    CardNo = x.CardNo,
                                    Age = x.Age,
                                    Sex = x.Sex,
                                    Address = x.Address,
                                    CompanyName = x.CompanyName,
                                    PolicyNumber = x.PolicyNumber,
                                    Institution = x.Institution
                                }).FirstOrDefault();
                }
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
                viewModel.PatientType = "OutPatient";
                viewModel.DischargedOn = DateTime.Now.ToShortDateString();

                return viewModel;
            }
            catch (Exception ex)
            {

                throw;
            }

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

        public JsonResult DeleteInPatient(int id)
        {
            try
            {
                var admitPatient = _context.Tb_AdmitPatient.Where(x => x.Id == id).Select(x => x).FirstOrDefault();

                if (admitPatient != null)
                {
                    admitPatient.isActive = false;
                    _context.Entry(admitPatient).State = EntityState.Modified;
                }
                _context.SaveChanges();

            }
            catch (Exception ex)
            {

                throw;
            }
            return Json("Data Updated Successfully");
        }

        public IActionResult Create1()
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

        public IActionResult AddAdmitPatient(string Name, string CardNo, string Age, int DepartmentId,
            long DoctorId, string Date, string IDBINumber, string BedNo, string SelectBed,
            string RoomType, int PatientRegistrationId, string language, string RoomNo, string Gender,
            string ContactNum, string Title, string CareOf, string Aadhaar, string Address, string institution, string insurance, string policyNumber)
        {
            var model = new Tb_AdmitPatient();
            model.DepartmentId = DepartmentId;
            model.Date = DateTime.Now;
            model.IDBINumber = IDBINumber;
            model.BedNo = BedNo;
            model.RoomType = RoomType;
            model.SelectBed = SelectBed;
            model.PatientRegistrationId = PatientRegistrationId;
            model.DoctorId = DoctorId;
            model.Language = string.IsNullOrEmpty(language) ? null : language.ToUpper();
            model.RoomNo = RoomNo;
            model.isActive = true;
            _context.Tb_AdmitPatient.Add(model);
            _context.SaveChanges();

            Tb_DataListItem item = null;
            if (!string.IsNullOrWhiteSpace(Title))
                item = _context.Tb_DataListItem.Where(x => x.DataListId == 15 && x.DataListItem.Equals(Title, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

            var bed = _context.Tb_HospitalBed.Where(x => x.RoomCode == SelectBed && x.BedNo == BedNo).FirstOrDefault();
            if (bed != null)
            {
                bed.Active = true;
                _context.Entry(bed).Property("Active").IsModified = true;
            }

            var patientReg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == PatientRegistrationId).Select(x => x).FirstOrDefault();
            if (patientReg != null)
            {
                patientReg.ContactNumber = ContactNum;
                patientReg.Sex = Gender;
                patientReg.CareOf = CareOf;
                patientReg.Title = item != null ? item.DataListItemId.ToString() : null;
                patientReg.Age = Age;
                patientReg.AadhaarNumber = Aadhaar;
                patientReg.Address = Address;
                patientReg.Institution = institution;
                patientReg.CompanyName = insurance;
                patientReg.PolicyNumber = policyNumber;
                _context.Entry(patientReg).State = EntityState.Modified;
            }

            _context.SaveChanges();

            return Json("Data Saved Successfully");
        }

        [HttpPost]
        public async Task<IActionResult> LoadTableOld([FromBody] DtParameters dtParameters, string fromdate, string todate, long doctorId, int departmentId)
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
                                  ContactNumber = m.Tb_PatientRegistration.ContactNumber
                                  //IDBINumber = m.IDBINumber,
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
                                  CareOf = m.CareOf
                                  //IDBINumber = m.IDBINumber,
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
                        .ToList().OrderByDescending(x=>x.Id)
                });
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IActionResult SurgeryUpdates()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            return View();
        }

        public IActionResult DischargeSummary()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            return View();
        }

        public JsonResult SearchPharmacySalDetails(DateTime FromDate, DateTime ToDate, int Deptid, int MedicineId, int Switch, int PatientType, int PatientCategory)
        {
            var result = new List<PharmacyBillingModel>();
            if (Switch == 1)
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && (o.PatientType == 243 || o.PatientType == 242)
                          select new PharmacyBillingModel
                          {
                              PatientRegistrationId = o.PatientRegistrationId,
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              DepartmentId = o.DepartmentId,
                              MedicineId = m.ProductInformationId,
                              CreateDate = Convert.ToDateTime(o.CreatedDate).ToShortDateString(),
                              Adjustamount = n.AdvanceAmount,
                              PatientType = o.PatientType.ToString()
                          }).ToList();
            }
            else
            {
                result = (from m in _context.Tb_PharmacySaleItemDetails
                          join n in _context.Tb_AdvanceSummary on m.PharmacySaleId equals n.TypeId
                          join o in _context.Tb_PharmacySaleDetails on m.PharmacySaleId equals o.PharmacySaleId
                          where Convert.ToDateTime(o.CreatedDate).ToShortDateString() == DateTime.Now.ToShortDateString() && o.PatientType != 243 && o.PatientType != 242
                          select new PharmacyBillingModel
                          {
                              PatientRegistrationId = o.PatientRegistrationId,
                              PharmacySaleId = m.PharmacySaleId,
                              BillNo = o.BillNo,
                              PatientName = o.PatientName,
                              TotalAmount = o.TotalAmount,
                              DiscountAmount = o.DiscountAmount,
                              GSTAmount = m.GST,
                              CGST = m.CGST,
                              SGST = m.SGST,
                              ReceivedAmount = n.AdvanceAmount,
                              DueAmount = o.DueAmount,
                              GrandTotal = o.GrandTotal,
                              DepartmentId = o.DepartmentId,
                              MedicineId = m.ProductInformationId,
                              CreateDate = Convert.ToDateTime(o.CreatedDate).ToShortDateString(),
                              Adjustamount = n.AdvanceAmount,
                              PatientType = o.PatientType.ToString()
                          }).ToList();
            }

            if (PatientType != 0)
            {
                var result11 = new List<PharmacyBillingModel>();
                var te = PatientType == 1 ? true : false;
                foreach (var item in result)
                {
                    var a = _context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == item.PatientRegistrationId && x.isActive == te).FirstOrDefault();
                    if (a != null)
                        result11.Add(item);
                }
                result = result11;
            }

            if (FromDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = result.Where(x => Convert.ToDateTime(x.CreateDate) >= FromDate).ToList();
            }
            if (ToDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = result.Where(x => Convert.ToDateTime(x.CreateDate) <= ToDate).ToList();
            }
            if (Deptid != 0)
            {
                result = result.Where(x => x.DepartmentId == Deptid).ToList();
            }
            if (MedicineId != 0)
            {
                result = result.Where(x => x.MedicineId == MedicineId).ToList();
            }
            var t = new List<PharmacyBillingModel>();
            if (PatientCategory != 0)
            {
                foreach (var item in result)
                {
                    if (!string.IsNullOrEmpty(item.PatientType))
                    {
                        if (item.PatientType == PatientCategory.ToString())
                            t.Add(item);
                    }
                }
            }
            if (t.Count() != 0)
            {
                result = t;
            }
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> GetReport([FromBody] DtParameters dtParameters, string RoomType, string TotalEmpty, string TotalOccupied)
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

        public ActionResult Advance()
        {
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

        public ActionResult AddAdvance(string patientRegId, string amount)
        {
            Tb_AdvanceAmount advance = new Tb_AdvanceAmount();
            advance.PatientRegistrationId = Convert.ToInt64(patientRegId);
            advance.Amount = Convert.ToDecimal(amount);
            advance.PaidOn = DateTime.Now;

            Tb_PatientRegistration reg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == advance.PatientRegistrationId).First();
            if (reg != null)
            {
                reg.AdvanceAmountBalance = reg.AdvanceAmountBalance.HasValue ? reg.AdvanceAmountBalance.Value + advance.Amount : advance.Amount;
            }
            else
            {

            }

            _context.Tb_AdvanceAmount.Add(advance);
            _context.SaveChanges();

            return Json("Data saved successfully!");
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

        #region Bed Transfer
        public ActionResult BedTransfer()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            BedTransferViewModel viewModel = new BedTransferViewModel();
            viewModel.BedTransfers = _context.Tb_PatientBedMovementTracking
                .Select(x => new PatientBedMovementTrackingDTO()
                {
                    Id = x.Id,
                    AdmittedOn = x.AdmittedOn.HasValue ? x.AdmittedOn.Value : DateTime.Now,
                    BedID = x.BedID,
                    BedCode = x.Bed.BedCode,
                    Building = x.Bed.BuildingBlockName,
                    RoomCode = x.Bed.RoomCode,
                    PatientRegistrationId = x.PatientRegistrationId,
                    DischargedOn = x.DischargedOn,
                    Cost = x.Cost.HasValue ? x.Cost.Value : 0.00m,
                    PatientName = x.Registration.Name,
                    CardNo = x.Registration.CardNo
                }).ToList();

            if (viewModel.BedTransfers == null)
                viewModel.BedTransfers = new List<PatientBedMovementTrackingDTO>();
            return View(viewModel);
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
        public JsonResult AddBedTransfer(long PatientRegId, long PatientTrackingId, long AdmitPatientId, string AdmittedOn, int InsertNewBed, long NewBedId)
        {
            if (InsertNewBed == 1)
            {
                Tb_PatientBedMovementTracking oldTracking = new Tb_PatientBedMovementTracking();
                oldTracking.BedID = AdmitPatientId;
                oldTracking.PatientRegistrationId = PatientRegId;
                oldTracking.AdmittedOn = Convert.ToDateTime(AdmittedOn);
                oldTracking.DischargedOn = DateTime.Now;
                oldTracking.Cost = CalculateBedCost(oldTracking.BedID, oldTracking.AdmittedOn.Value, oldTracking.DischargedOn.Value);

                _context.Add(oldTracking);
                _context.SaveChanges();
            }
            else
            {
                Tb_PatientBedMovementTracking oldTracking = _context.Tb_PatientBedMovementTracking.Where(x => x.Id == PatientTrackingId).First();
                oldTracking.DischargedOn = DateTime.Now;
                oldTracking.Cost = CalculateBedCost(oldTracking.BedID, oldTracking.AdmittedOn.Value, oldTracking.DischargedOn.Value);
                _context.SaveChanges();

            }

            Tb_PatientBedMovementTracking newTracking = new Tb_PatientBedMovementTracking();
            newTracking.BedID = NewBedId;
            newTracking.PatientRegistrationId = PatientRegId;
            newTracking.AdmittedOn = DateTime.Now;

            _context.Add(newTracking);
            _context.SaveChanges();

            return Json("Data saved successfully!");
        }
        private decimal CalculateBedCost(long bedId, DateTime fromDate, DateTime toDate)
        {
            decimal cost = 0.00m;
            try
            {
                Tb_HospitalBed bed = _context.Tb_HospitalBed.Where(x => x.Id == bedId).First();
                Tb_BedPriceSetup priceSetup = _context.Tb_BedPriceSetup.Where(x => x.RoomType.Equals(bed.RoomType, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

                List<Tb_DayChargeConfiguration> configList = _context.Tb_DayChargeConfiguration.ToList();

                string[] fromDateArr = configList[0].FromTime.Split(":");

                int fromDateHours = fromDate.Hour;
                int startHour = Convert.ToInt32(fromDateArr[0]);
                int noOfDays = (toDate - fromDate).Days;
                //int startHourDiff = 0;
                //if(startHour < fromDateHours)
                //{
                //    if(noOfDays <= 1)
                //    startHourDiff = Math.Min((24 - (fromDateHours - startHour)), toDateHours)
                //}
                int toDateHours = Convert.ToInt32(Math.Round((toDate - fromDate).TotalHours));// (noOfDays * 24) + toDate.Hour;


                List<int> splitHours = new List<int>();
                while (toDateHours > 0)
                {
                    int hoursToReduce = 0;
                    if (startHour < fromDateHours)
                    {
                        hoursToReduce = Math.Min((24 - (fromDateHours - startHour)), toDateHours);
                        splitHours.Add(hoursToReduce);
                        toDateHours -= hoursToReduce;
                        fromDateHours = startHour;
                    }
                    else if (fromDateHours < startHour)
                    {
                        hoursToReduce = Math.Min((startHour - fromDateHours), toDateHours);
                        splitHours.Add(hoursToReduce);
                        toDateHours -= hoursToReduce;
                        fromDateHours = startHour;
                    }
                    else
                    {
                        hoursToReduce = Math.Min(24, toDateHours);
                        splitHours.Add(hoursToReduce);
                        toDateHours -= 24;
                    }
                }

                SortedDictionary<int, decimal> hourlyCharges = new SortedDictionary<int, decimal>();
                foreach (Tb_DayChargeConfiguration config in configList)
                {
                    int hourComponent = Convert.ToInt32(config.Hours.Split(":")[0]);
                    if (!hourlyCharges.ContainsKey(hourComponent))
                        hourlyCharges.Add(hourComponent, config.RatePercentage);
                }

                decimal roomPrice = priceSetup.Cost;
                for (int i = 0; i < splitHours.Count; i++)
                {
                    if (hourlyCharges.ContainsKey(splitHours[i]))
                    {
                        cost += ((hourlyCharges[splitHours[i]] / 100) * roomPrice);
                    }
                    else
                    {
                        foreach (KeyValuePair<int, decimal> keyValue in hourlyCharges)
                        {
                            if (keyValue.Key >= splitHours[i])
                            {
                                cost += ((keyValue.Value / 100) * roomPrice);
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }

            return cost;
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

        public JsonResult GetProductByStore(long storeId)
        {
            var _storeMedicine = _uow.GetSpRepository<StoreMedicineDTO>();
            var storeProducts = _storeMedicine.ExecuteProcedure("SP_GetProductByStore", new Dictionary<string, string> { { "StoreId", storeId.ToString() } });
            return Json(storeProducts);
        }
        public JsonResult GetPatientDetailsByCardNo(string cardNo)
        {
            var _PatientData = _uow.GetSpRepository<PatientDataGridDTO>();
            var patientInfo = _PatientData.ExecuteProcedure("SP_GETPatientDetailsByCardNo", new Dictionary<string, string> { { "cardNo", cardNo } }).FirstOrDefault();

            var billDetails = new List<PatientBillDto>();
            if (patientInfo != null)
            {
                var _patientBillRepo = _uow.GetSpRepository<PatientBillDto>();
                billDetails = _patientBillRepo.ExecuteProcedure("SP_GetPatientBillNo", new Dictionary<string, string> { { "PatientRegistrationId", patientInfo.PatientRegistrationId.ToString() } }).ToList();
            }

            return Json(new { patientInfo = patientInfo, billDetails = billDetails });
        }

        public JsonResult GetDoctorbyDepartmentVisit(int department, long patientId)
        {
            var _docotrRepo = _uow.GetSpRepository<DoctorDTO>();
            var response = _docotrRepo.ExecuteProcedure("SP_GETDocotrByDepoartmentVisit", new Dictionary<string, string> {
                { "department", department.ToString() }, { "patientId", patientId.ToString() } }).FirstOrDefault();
            return Json(response);
        }

        public JsonResult GetProductByBill(long billId)
        {
            var _storeMedicine = _uow.GetSpRepository<StoreMedicineDTO>();
            var billDetails = _storeMedicine.ExecuteProcedure("SP_GetProductByBillNo", new Dictionary<string, string> { { "BillId", billId.ToString() } }).ToList();

            var billDepartmentDoctor = new DoctorDTO();
            if (billDetails != null && billDetails.Count() > 0)
            {
                var defaultRecord = billDetails.FirstOrDefault();
                billDepartmentDoctor = new DoctorDTO
                {
                    doctorName = defaultRecord.Doctor,
                    departmentId = defaultRecord.DepartmentId,
                    doctorId = defaultRecord.DoctorId.GetValueOrDefault()
                };

            }
            return Json(new { billDetails = billDetails, billDepartmentDoctor = billDepartmentDoctor });
        }

        [HttpPost]
        public JsonResult PostBill(BillPayment billPayment)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);
            var _billRepo = _uow.GetUdtSpRepository<ResponseDTO, BillProductItem>();
            var response = _billRepo.RunTableValuedProcedure("SP_CREATESALERETURNPharmacy", new Dictionary<string, string>
                            {
                                {"patientRegistrationId", billPayment.patientBill.patientRegistrationId.ToString() },
                                {"registrationNumber", billPayment.patientBill.registrationNumber },
                                {"isReturnBill", billPayment.patientBill?.isReturnBill?.ToString() },
                                {"billNumber", billPayment.patientBill?.billNumber },
                                {"billId", billPayment.patientBill?.billId?.ToString() },
                                {"storeId", billPayment.patientBill?.storeId?.ToString() },
                                {"departmentId", billPayment.patientBill?.departmentId?.ToString() },
                                {"isAdvanceAmount", billPayment.patientBill?.isAdvanceAmount?.ToString() },
                                {"advanceAmount", billPayment.patientBill?.advanceAmount?.ToString() },
                                {"doctorId", billPayment.patientBill?.doctorId?.ToString() },
                                {"discountAmount", billPayment.patientBill?.discountAmount?.ToString() },
                                {"receivedAmount", billPayment.patientBill?.receivedAmount?.ToString() },
                                {"userid", loginUserId.ToString() },
                                {"paymentMode", billPayment.patientBill?.paymentMode == (int)PaymentModeEnum.Cash ? PaymentModeEnum.Cash.ToString() : PaymentModeEnum.Online.ToString() },
                                {"dueAmount", billPayment.patientBill?.dueAmount?.ToString() },
                                {"CardNo",billPayment.patientBill?.CardNo?.ToString() },
                                {"PatientName",billPayment.patientBill?.Name?.ToString() },
                                { "Sex",billPayment.patientBill?.Sex?.ToString()},
                                {"Age",billPayment.patientBill?.Age?.ToString() },
                                {"PhoneNumber", billPayment.patientBill?.ContactNumber?.ToString() },
                                { "Address", billPayment.patientBill?.Address?.ToString() },
                            },
                            "udtBilling", "@udtBillingData", billPayment.billProductItem).FirstOrDefault();

            return Json(response);

        }

    }
}