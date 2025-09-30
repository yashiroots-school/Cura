using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Cura.HMS.Models;
using System.Security.Claims;

namespace Cura.HMS.Controllers
{
    public class DepartmentPurchaseOrderController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public DepartmentPurchaseOrderController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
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

                    IsCreate = Permission.Where(x => x.ModuleName.Equals("Pharmacy") && x.SubModuleName.Equals("PurchaseOrder")).Select(x => x.Create).FirstOrDefault();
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
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                //ViewBag.IsTopMenu = "false";
                ViewBag.IsTopMenu = "false";
                GetPermissionsForCurrentUser();
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
        public string GetCurrentUserRole(ClaimsPrincipal currentUser)
        {
            //return currentUser.IsInRole("Admin") ? "Admin" : currentUser.IsInRole("HR") ? "HR" : "User";
            return currentUser.Claims.ToList()[3].Value;
        }
        //[HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters, string fromDate, string toDate)
        {
            try
            {
                var loginUserRoll = GetCurrentUserRole(User);
                var loginUserId = GetCurrentUserId(_userManager);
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
                var result = new List<DepartmentPOOrdersModel>();
                if (loginUserRoll.Equals("SuperAdmin") || loginUserRoll.Equals("Admin"))
                {
                    result = (from m in _context.Tb_DepartmentPurchaseOrderDetails
                              join s in _context.Tb_SupplyInformation
                              on m.SupplyInformationId equals s.SupplyInformationId
                              join p in _context.Tb_DepartmentPurchaseOrderItemDetails
                              on m.PurchaseOrderId equals p.PurchaseOrderId
                              join d in _context.Department
                             on m.DepartmentId equals d.Id
                              where
                            //where (m.BillNo == "" || m.BillNo == null) 
                            //&& 
                            (p.BatchNo == "" || p.BatchNo == null)
                              select new DepartmentPOOrdersModel
                              {
                                  purchaseOrderId = m.PurchaseOrderId,
                                  poNo = m.PONo,
                                  poDate = m.PODate,
                                  supplierName = s.SupplierName,
                                  DepartmentName=d.Name
                                  // deliveryDate = m.DeliveryDate
                              }).ToList().GroupBy(x => new
                              {
                                  purchaseOrderId = x.purchaseOrderId,
                                  poNo = x.poNo,
                                  poDate = x.poDate,
                                  supplierName = x.supplierName,
                                  DepartmentName = x.DepartmentName
                              })
                                   .Select(x => new DepartmentPOOrdersModel
                                   {
                                       purchaseOrderId = x.Key.purchaseOrderId,
                                       poNo = x.Key.poNo,
                                       poDate = x.Key.poDate,
                                       supplierName = x.Key.supplierName,
                                       DepartmentName = x.Key.DepartmentName
                                   }).ToList(); ;
                }
                else
                {
                    result = (from m in _context.Tb_DepartmentPurchaseOrderDetails
                              join s in _context.Tb_SupplyInformation
                              on m.SupplyInformationId equals s.SupplyInformationId
                              join p in _context.Tb_DepartmentPurchaseOrderItemDetails
                              on m.PurchaseOrderId equals p.PurchaseOrderId
                              join d in _context.Department
                            on m.DepartmentId equals d.Id
                              where //(m.BillNo == "" || m.BillNo == null)
                                    //&& 
                              (p.BatchNo == "" || p.BatchNo == null)
                              where (m.BillNo == "" || m.BillNo == null) && m.CreatedBy == loginUserId.ToString()
                              select new DepartmentPOOrdersModel
                              {
                                  purchaseOrderId = m.PurchaseOrderId,
                                  poNo = m.PONo,
                                  poDate = m.PODate,
                                  supplierName = s.SupplierName,
                                  DepartmentName = d.Name
                                  //deliveryDate = m.DeliveryDate
                              }).ToList()
                                  .GroupBy(x => new
                                  {
                                      purchaseOrderId = x.purchaseOrderId,
                                      poNo = x.poNo,
                                      poDate = x.poDate,
                                      supplierName = x.supplierName,
                                      DepartmentName = x.DepartmentName
                                  })
                                   .Select(x => new DepartmentPOOrdersModel
                                   {
                                       purchaseOrderId = x.Key.purchaseOrderId,
                                       poNo = x.Key.poNo,
                                       poDate = x.Key.poDate,
                                       supplierName = x.Key.supplierName,
                                       DepartmentName = x.Key.DepartmentName
                                   }).ToList();
                }


                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.poNo != null && r.poNo.ToUpper().Contains(searchBy.ToUpper()) || r.supplierName.ToLower().Contains(searchBy.ToLower()))
                    ).ToList();
                }

                if (fromDate != "undefined" && fromDate != null && fromDate.Length > 0)
                {
                    DateTime fd = DateTime.Parse(fromDate);
                    result = result.Where(r => r.poDate >= fd).ToList();
                }

                if (toDate != "undefined" && toDate != null && toDate.Length > 0)
                {
                    DateTime td = DateTime.Parse(toDate);
                    result = result.Where(r => r.poDate <= td).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  purchaseOrderId = m.purchaseOrderId,
                                  poNo = m.poNo,
                                  poDate = m.poDate,
                                  supplierName = m.supplierName,
                                  departmentName = m.DepartmentName,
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

        public ActionResult Create()
        {
            var model = new DepartmentPurchaseOrderModel();
            model.PODate = DateTime.Now;
            try
            {
                ViewBag.IsTopMenu = "false";
                var dt = DateTime.Now;
                var FinincialYear = dt.Year + "-" + dt.Year + 1;
                FinincialYear = FinincialYear.Replace("20", "");

                var manufacture = _context.Tb_Manufacture.ToList();
                ViewBag.Manu = manufacture;
                ViewBag.Department = _context.Department.ToList();
                ViewBag.Productqty = _context.Tb_ProductTypeQty.ToList();
                return View(model);
            }
            catch (Exception ex)
            {

            }
            return View(model);

        }

        public ActionResult Edit(long id)
        {
            var model = new DepartmentPurchaseOrderModel();

            try
            {
                ViewBag.IsTopMenu = "false";
                var data = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == id);
                var SupplyInfo = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == data.SupplyInformationId);
                model.PurchaseOrderId = data.PurchaseOrderId;
                model.PONo = data.PONo;
                model.SupplyInformationId = data.SupplyInformationId;
                model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
                model.SupplierName = data.Tb_SupplyInformation.SupplierName;

                // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                model.PODate = data.PODate;
                model.DeliveryDate = data.DeliveryDate;
                model.Description = data.Description;
                model.GrandTotal = 0;
                model.GrandTotal = 0;
                model.TotalAmount = 0;
                model.DepartmentId=data.DepartmentId;
                //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
                //obj.PODate = model.PODate;

                model.DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
                model.DepartmentPurchaseOrderItem = (from m in _context.Tb_PurchaseOrderItemDetails
                                           where m.PurchaseOrderId == model.PurchaseOrderId
                                           select new DepartmentPurchaseOrderItem
                                           {
                                               ProductInformationId = m.ProductInformationId,
                                               ProductName = m.Tb_ProductInformation.ProductName,
                                               ProductCode = m.Tb_ProductInformation.ProductCode,
                                               ItemCode = m.Tb_ProductInformation.ProductCode,
                                               Quantity = m.POQty,
                                               UnitPrice = 0,
                                               Amount = 0,
                                               DiscountAmount = 0,
                                           }).ToList();

                var manufacture = _context.Tb_Manufacture.ToList();
                ViewBag.Manu = manufacture;
                ViewBag.Productqty = _context.Tb_ProductTypeQty.ToList();
                ViewBag.Department = _context.Department.ToList();
                return View(model);
            }
            catch (Exception ex)
            {

            }
            return View(model);

        }
        public JsonResult GetPQty()
        {
            try
            {
                var obj = new POEditModel();
                obj.Qty = _context.Tb_ProductTypeQty.ToList();
                obj.Mftr = _context.Tb_Manufacture.ToList();
                return Json(obj);
            }
            catch (Exception)
            {
                return Json("Something went wrong.");
            }
        }
        public ActionResult GetOrderItem(int id)
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                var model = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                             where m.PurchaseOrderId == id
                              && (m.BatchNo == null || m.BatchNo == "")
                             select new DepartmentPurchaseOrderItem
                             {
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = m.Tb_ProductInformation.ProductName,
                                 ProductCode = m.Tb_ProductInformation.ProductCode,
                                 ItemCode = m.Tb_ProductInformation.ProductCode,
                                 Quantity = m.POQty,
                                 UnitPrice = 0,
                                 Amount = 0,
                                 DiscountAmount = 0,
                                 ProductTypeId = m.ProductTypeId,
                                 ProductTypeName = _context.Tb_ProductType.Where(x => x.ProductId == m.ProductTypeId).Select(x => x.ProductType).FirstOrDefault(),
                                 ManufactureId = m.ManufactureId,
                                 ProductQty = m.ProductQtyId == null ? "0" : m.ProductQtyId.ToString()
                             }).ToList();
                return Json(model);
            }
            catch (Exception ex)
            {

                //throw;
                return Json("");

            }
        }
        public DateTime ConvertToDateTimeFormat(string date)
        {
            var dateTime = DateTime.Now;
            try
            {
                dateTime = Convert.ToDateTime(date, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);

            }
            catch (Exception ex)
            {
                //ErrorLog(ex); ;
            }

            return dateTime;
        }
        public JsonResult SaveData(DepartmentPurchaseOrderModel model)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            try
            {
                if (model.PurchaseOrderId == 0)
                {
                    var obj = new Tb_DepartmentPurchaseOrderDetails();
                    var deliverdate = model.DeliveryDate.ToShortDateString() == "01/01/0001" ? "00/00/0000" : model.DeliveryDate.ToShortDateString();
                    //obj.PurchaseOrderId = Tb_PurchaseOrder.PurchaseOrderId;
                    obj.PONo = "PO";
                    //obj.PODate = model.PODate;
                    obj.SupplyInformationId = model.SupplyInformationId;
                    obj.PODate = model.PODate;
                    //obj.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                    //obj.DeliveryDate = ConvertToDateTimeFormat(model.DeliveryDate.ToShortDateString());
                    //model.PODate.ToShortDateString() == "01/01/0001";
                    obj.DeliveryDate = ConvertToDateTimeFormat(deliverdate);

                    //obj.DeliveryDate = model.DeliveryDate;
                    obj.Description = model.Description;
                    obj.GrandTotal = 0;
                    obj.GrandTotal = 0;
                    obj.TotalAmount = 0;
                    obj.GSTAmount = 0;
                    obj.CreatedBy = loginUserId.ToString();
                    obj.CreatedDate = ConvertToDateTimeFormat(DateTime.Now.ToShortDateString());
                    obj.LastModifiedDate = ConvertToDateTimeFormat(DateTime.Now.ToShortDateString());
                    obj.DepartmentId = model.DepartmentId;
                    //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
                    //obj.PODate = model.PODate;

                    obj.Tb_DepartmentPurchaseOrderItemDetails = new List<Tb_DepartmentPurchaseOrderItemDetails>();
                    var item = (from m in model.DepartmentPurchaseOrderItem
                                select new Tb_DepartmentPurchaseOrderItemDetails
                                {
                                    ProductInformationId = m.ProductInformationId,
                                    ItemCode = m.ProductCode,
                                    POQty = m.Quantity,
                                    Quantity = 0,
                                    UnitPrice = 0,
                                    Amount = 0,
                                    DiscountAmount = 0,
                                    GST =0,
                                    CGST=0,
                                    SGST=0,
                                    ManufactureId = m.ManufactureId,
                                    ProductTypeId = m.ProductTypeId,
                                    ProductQtyId = m.ProductQtyId
                                }).ToList();

                    obj.Tb_DepartmentPurchaseOrderItemDetails.AddRange(item);
                    _context.Tb_DepartmentPurchaseOrderDetails.Add(obj);
                    _context.SaveChanges();

                    //
                    var dt = DateTime.Now;
                    var FinincialYear = dt.Year + "-" + (dt.Year + 1);
                    FinincialYear = FinincialYear.Replace("20", "");
                    var Prefix = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == model.SupplyInformationId).Prefix;

                    var poNum = Prefix + "-" + obj.PurchaseOrderId + "-" + FinincialYear;
                    if (obj.PurchaseOrderId <= 9)
                        poNum = Prefix + "-0" + obj.PurchaseOrderId + "-" + FinincialYear;
                    obj.PONo = poNum;
                    _context.SaveChanges();
                    return Json("PO Number : " + poNum + " Created Successfully!");
                }

                else
                {
                    var obj = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PONo == model.PONo);

                    if (obj != null)
                    {
                        // Update the fields
                        obj.SupplyInformationId = model.SupplyInformationId;
                        obj.PODate = model.PODate;
                        obj.DeliveryDate = ConvertToDateTimeFormat(model.DeliveryDate.ToShortDateString());
                        obj.Description = model.Description;
                        obj.GrandTotal = 0; // Consider whether these values need to be updated
                        obj.TotalAmount = 0;
                        obj.CreatedBy = loginUserId.ToString();
                        obj.CreatedDate = ConvertToDateTimeFormat(DateTime.Now.ToShortDateString());
                        obj.LastModifiedDate = ConvertToDateTimeFormat(DateTime.Now.ToShortDateString());
                        obj.DepartmentId = model.DepartmentId;
                        // Remove existing items
                        var objItems = _context.Tb_DepartmentPurchaseOrderItemDetails.Where(x => x.PurchaseOrderId == obj.PurchaseOrderId);
                        _context.Tb_DepartmentPurchaseOrderItemDetails.RemoveRange(objItems);

                        // Add new items
                      var items = model.DepartmentPurchaseOrderItem.Select(m => new Tb_DepartmentPurchaseOrderItemDetails
                        {
                            ProductInformationId = m.ProductInformationId,
                            ItemCode = m.ProductCode,
                            POQty = m.Quantity,
                            UnitPrice = 0,
                            Amount = 0,
                            DiscountAmount = 0,
                            ManufactureId = m.ManufactureId,
                            ProductTypeId = m.ProductTypeId,
                            ProductQtyId = m.ProductQtyId
                        }).ToList();
                        obj.Tb_DepartmentPurchaseOrderItemDetails.AddRange(items);
                        _context.Update(obj); // Update the entity
                        _context.SaveChanges(); // Save changes

                        return Json("Purchase Order Updated Successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex.InnerException.Message);
            }
            return Json("Not Updated");
        }




        public JsonResult Delete(long id)
        {
            try
            {
                var objData = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == id);
                //_context.Tb_PurchaseOrderItemDetails.RemoveRange(objData.Tb_PurchaseOrderItemDetails);

                var objitem = _context.Tb_DepartmentPurchaseOrderItemDetails.Where(x => x.PurchaseOrderId == id);
                _context.Tb_DepartmentPurchaseOrderItemDetails.RemoveRange(objitem);

                _context.Tb_DepartmentPurchaseOrderDetails.Remove(objData);
                _context.SaveChanges();
                return Json("Deleted successfully!");
            }
            catch (Exception ex)
            {
                return Json("Deleted error!`");
            }
        }


        [HttpPost]
        public JsonResult AutoCompleteProduct(string prefix)
        {
            try
            {
                var product = (from m in _context.Tb_ProductInformation
                               where m.ProductName.StartsWith(prefix)
                               select new
                               {
                                   label = m.ProductName,
                                   label1 = m.ProductCode,
                                   val = m.ProductInformationId,
                                   productType = m.ProductType,
                                   manufatureName = _context.Tb_Manufacture.Where(x => x.ManufactureId == (string.IsNullOrEmpty(m.ManufactureId) ? 0 : Convert.ToInt16(m.ManufactureId))).Select(x => x.MfrName).FirstOrDefault(),
                                   manufatureid = _context.Tb_Manufacture.Where(x => x.ManufactureId == (string.IsNullOrEmpty(m.ManufactureId) ? 0 : Convert.ToInt16(m.ManufactureId))).Select(x => x.ManufactureId).FirstOrDefault(),
                                   pro = _context.Tb_ProductType.Where(x => x.ProductId == (string.IsNullOrEmpty(m.ProductType) ? 0 : Convert.ToInt16(m.ProductType))).Select(x => x.ProductType).FirstOrDefault()
                               }).ToList();
                return Json(product);
            }
            catch (Exception ex)
            {
                return Json("Something went wrong.");
            }

        }
        public JsonResult GetQuantityCount(int id)
        {
            var quantity = (from a in _context.Tb_StoreDetails
                            where a.ProductInformationId == id
                            select new
                            {
                                a.TransferQuantity
                            }).FirstOrDefault();
            if (quantity == null)
            {
                return Json(0);
            }
            return Json(quantity.TransferQuantity);
        }
        [HttpPost]
        public JsonResult AutoCompleteSupplyInfo(string prefix)
        {
            var product = (from m in _context.Tb_SupplyInformation
                           where m.SupplierName.StartsWith(prefix)
                           select new
                           {
                               label = m.SupplierName,
                               label1 = m.SupplierCode,
                               val = m.SupplyInformationId
                           }).ToList();

            return Json(product);
        }



        public IActionResult PrintLabReport(long Id)
        {
            try
            {
                var model = new DepartmentPurchaseOrderModel();
                var data = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == Id);
                var SupplyInfo = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == data.SupplyInformationId);
                model.PurchaseOrderId = data.PurchaseOrderId;
                model.PONo = data.PONo;
                model.SupplyInformationId = data.SupplyInformationId;
                model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
                model.SupplierName = data.Tb_SupplyInformation.SupplierName;
                model.DepartmentId=data.DepartmentId;
                model.DepartmentName = _context.Department.FirstOrDefault(x => x.Id == data.DepartmentId).Name;
                // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                model.PODate = data.PODate;
                model.DeliveryDate = data.DeliveryDate;
                model.Description = data.Description;
                model.GrandTotal = 0;
                model.GrandTotal = 0;
                model.TotalAmount = 0;

                //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
                //obj.PODate = model.PODate;

                model.DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
                model.DepartmentPurchaseOrderItem = (from m in _context.Tb_PurchaseOrderItemDetails
                                           where m.PurchaseOrderId == model.PurchaseOrderId
                                           select new DepartmentPurchaseOrderItem
                                           {
                                               ProductInformationId = m.ProductInformationId,
                                               ProductName = m.Tb_ProductInformation.ProductName,
                                               ProductCode = m.Tb_ProductInformation.ProductCode,
                                               ItemCode = m.Tb_ProductInformation.ProductCode,
                                               Quantity = m.Quantity,
                                               UnitPrice = 0,
                                               Amount = 0,
                                               DiscountAmount = 0,
                                           }).ToList();





                string header = "Uhid:" + model.PONo;
                var CustomSwitches = $" --header-spacing 10 --header-html \"{Url.Action("PrintHeader", "PurchaseOrder", new { Id = Id }, "https")}\" --footer-html \"{Url.Action("PrintFooter", "PurchaseOrder", new { area = "" }, "https")}\"" + " --footer-line --footer-font-size \"12\" --footer-spacing 7 --footer-font-name \"Segoe UI\"";

                return new Rotativa.AspNetCore.ViewAsPdf("PrintLabReport", model)
                {
                    CustomSwitches = CustomSwitches
                };


            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public IActionResult DemoViewAsPDF(long Id)
        {
            //return new Rotativa.AspNetCore.ViewAsPdf("DemoViewAsPDF");
            var model = new DepartmentPurchaseOrderModel();
            var data = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == Id);

            var SupplyInfo = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == data.SupplyInformationId);
            model.PurchaseOrderId = data.PurchaseOrderId;
            model.PONo = data.PONo;
            model.SupplyInformationId = data.SupplyInformationId;
            model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
            model.SupplierName = data.Tb_SupplyInformation.SupplierName;
            model.DepartmentName =_context.Department.FirstOrDefault(x => x.Id == data.DepartmentId).Name ; 
            model.DepartmentId=data.DepartmentId;
            // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
            model.PODate = data.PODate;
            model.DeliveryDate = data.DeliveryDate;
            model.Description = data.Description;
            model.GrandTotal = 0;
            model.GrandTotal = 0;
            model.TotalAmount = 0;

            //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
            //obj.PODate = model.PODate;

            model.DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
            model.DepartmentPurchaseOrderItem = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                                       where m.PurchaseOrderId == model.PurchaseOrderId
                                       select new DepartmentPurchaseOrderItem
                                       {
                                           ProductInformationId = m.ProductInformationId,
                                           ProductName = m.Tb_ProductInformation.ProductName,
                                           ProductCode = m.Tb_ProductInformation.ProductCode,
                                           ItemCode = m.Tb_ProductInformation.ProductCode,
                                           Quantity = m.Quantity,
                                           UnitPrice = 0,
                                           Amount = 0,
                                           DiscountAmount = 0,
                                       }).ToList();





            string header = "Uhid:" + model.PONo;
            var CustomSwitches = $" --header-spacing 10 --header-html \"{Url.Action("PrintHeader", "PurchaseOrder", new { Id = Id }, "https")}\" --footer-html \"{Url.Action("PrintFooter", "PurchaseOrder", new { area = "" }, "https")}\"" + " --footer-line --footer-font-size \"12\" --footer-spacing 7 --footer-font-name \"Segoe UI\"";

            return new Rotativa.AspNetCore.ViewAsPdf("DemoViewAsPDF", model)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };

        }

        public IActionResult POViewAsPDF(long Id)
        {
            try
            {
                //return new Rotativa.AspNetCore.ViewAsPdf("DemoViewAsPDF");
                var model = new DepartmentPurchaseOrderModel();
                var data = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == Id);
                var SupplyInfo = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == data.SupplyInformationId);

                model.BillNo = data.BillNo;
                model.CGST = (double)data.GSTAmount;
                model.CreatedBy = data.CreatedBy;

                model.CreatedDate = data.CreatedDate;
                model.Description = data.Description;
                model.LastModifiedBy = data.LastModifiedBy;

                model.PurchaseOrderId = data.PurchaseOrderId;
                model.PONo = data.PONo;
                model.SupplyInformationId = data.SupplyInformationId;
                model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
                model.SupplierName = data.Tb_SupplyInformation.SupplierName;
                model.Address = SupplyInfo.Address + " " + SupplyInfo.City + " " + SupplyInfo.State + " " + SupplyInfo.Pincode;
                model.Telephone = SupplyInfo.Telephone;
                model.GSTNumber = SupplyInfo.GSTNumber;
                model.AadharNumber = SupplyInfo.AadharNumber;

                // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                model.PODate = data.PODate;
                model.DeliveryDate = data.DeliveryDate;
                model.Description = data.Description;
                model.GrandTotal = 0;
                model.GrandTotal = 0;
                model.TotalAmount = 0;
                model.DepartmentName = _context.Department.FirstOrDefault(x => x.Id == data.DepartmentId).Name;
                model.DepartmentId = data.DepartmentId; 
                //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
                //obj.PODate = model.PODate;

                model.DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
                model.DepartmentPurchaseOrderItem = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                                           where m.PurchaseOrderId == model.PurchaseOrderId
                                           select new DepartmentPurchaseOrderItem
                                           {
                                               ProductInformationId = m.ProductInformationId,
                                               ProductName = m.Tb_ProductInformation.ProductName,
                                               ProductCode = m.Tb_ProductInformation.ProductCode,
                                               ItemCode = m.Tb_ProductInformation.ProductCode,
                                               Quantity = m.POQty,
                                               UnitPrice = 0,
                                               Amount = 0,
                                               DiscountAmount = 0,
                                               ManufactureName = _context.Tb_Manufacture.Where(x => x.ManufactureId == (string.IsNullOrEmpty(m.ManufactureId) ? 0 : Convert.ToInt16(m.ManufactureId))).Select(x => x.MfrName).FirstOrDefault(),
                                               ProductTypeName = _context.Tb_ProductType.Where(x => x.ProductId == (string.IsNullOrEmpty(m.ProductTypeId.ToString()) ? 0 : Convert.ToInt16(m.ProductTypeId))).Select(x => x.ProductType).FirstOrDefault(),
                                               ProductQty = string.IsNullOrEmpty(m.ProductQtyId.ToString()) ? "" : _context.Tb_ProductTypeQty.Where(x => x.ProductQtyIs == m.ProductQtyId).Select(x => x.ProductQty).FirstOrDefault()
                                           }).ToList();

                string header = "Uhid:" + model.PONo;
                var CustomSwitches = $" --header-spacing 10 --header-html \"{Url.Action("PrintHeader", "PurchaseOrder", new { Id = Id }, "https")}\" --footer-html \"{Url.Action("PrintFooter", "PurchaseOrder", new { area = "" }, "https")}\"" + " --footer-line --footer-font-size \"12\" --footer-spacing 7 --footer-font-name \"Segoe UI\"";

                return new Rotativa.AspNetCore.ViewAsPdf("POViewAsPDF", model)
                {
                    //CustomSwitches = CustomSwitches
                    CustomSwitches =
                "--footer-center \"  Created Date: " +
              DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
              " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
                };
            }
            catch (Exception ex)
            {
                return Json("Something Went wrong.");
            }
        }

        [AllowAnonymous]
        public ActionResult PrintHeader(long Id)
        {
            var model = new DepartmentPurchaseOrderModel();
            var data = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == Id);
            var SupplyInfo = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == data.SupplyInformationId);
            model.PurchaseOrderId = data.PurchaseOrderId;
            model.PONo = data.PONo;
            model.SupplyInformationId = data.SupplyInformationId;
            model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
            model.SupplierName = data.Tb_SupplyInformation.SupplierName;
            model.DepartmentName = _context.Department.FirstOrDefault(x => x.Id == data.DepartmentId).Name;
            model.DepartmentId =data.DepartmentId;
            // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
            model.PODate = data.PODate;
            model.DeliveryDate = data.DeliveryDate;
            model.Description = data.Description;
            model.GrandTotal = 0;
            model.GrandTotal = 0;
            model.TotalAmount = 0;

            //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
            //obj.PODate = model.PODate;

            model.DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
            model.DepartmentPurchaseOrderItem = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                                                 where m.PurchaseOrderId == model.PurchaseOrderId
                                       select new DepartmentPurchaseOrderItem
                                       {
                                           ProductInformationId = m.ProductInformationId,
                                           ProductName = m.Tb_ProductInformation.ProductName,
                                           ProductCode = m.Tb_ProductInformation.ProductCode,
                                           ItemCode = m.Tb_ProductInformation.ProductCode,
                                           Quantity = m.Quantity,
                                           UnitPrice = 0,
                                           Amount = 0,
                                           DiscountAmount = 0,
                                       }).ToList();


            return View(model);
        }

        [AllowAnonymous]
        public ActionResult PrintFooter()
        {
            return View();
        }



    }


}
