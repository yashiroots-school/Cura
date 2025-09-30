using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Http;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Identity;
using Cura.HMS.Models;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace Cura.HMS.Controllers
{

    public class DepartmentStockController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public DepartmentStockController(CuraDbContext context, UserManager<ApplicationUser> userManager)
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

                    IsCreate = Permission.Where(x => x.ModuleName.Equals("Pharmacy") && x.SubModuleName.Equals("StockAndShare")).Select(x => x.Create).FirstOrDefault();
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
                ViewBag.IsTopMenu = "false";
                GetPermissionsForCurrentUser();
                var list = new List<Tb_DepartmentStore>();
                ViewBag.DepartmentStore = _context.Tb_StoreDataList.ToList();
                getStoreDetails();
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
        public int getStoreDetails()
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var reslut = (from a in _context.Tb_DepartmentStoreDetails
                          join b in _context.DepartmentStore on a.DepartmentStoreId equals b.DepartmentStoreId
                          where a.CreatedBy == loginUserId.ToString()
                          select new
                          {
                              b.DepartmentStoreId,
                              b.DepartmentStoreName,
                              b.DepartmentId,
                              b.IsActive
                          }).ToList();
            if (reslut.Any())
            {
                ViewBag.Stores = reslut.OrderBy(x => x.DepartmentStoreId).Select(x => x.DepartmentStoreName).ToList();
            }
            return reslut.Count();
        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters)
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
                var result = new List<DepartmentStoresModel>();
                if (loginUserRoll.Equals("SuperAdmin") || loginUserRoll.Equals("Admin"))
                {
                    result = (from m in _context.Tb_DepartmentStockDetails
                              where m.ExpiryDate >= DateTime.Now.Date
                              select new DepartmentStoresModel
                              {
                                  PurchaseOrderItemId = m.PurchaseOrderItemId,
                                  StockId = m.StockId,
                                  ProductName = m.Tb_ProductInformation.ProductName,
                                  BatchDes = m.BatchDes,
                                  BatchStock = m.BatchStock,
                                  ExpiryDate = m.ExpiryDate,
                                  ProductInformationId = m.ProductInformationId,
                                  BatchNo = m.BatchDes,

                                  CurrentStock = m.PurchaseUnit - (m.WastageQty ?? 0),

                                  StockPosition = _context.Tb_ProductBillDataList.Where(x => x.ProductListId == m.StockPositionId).Select(x => x.ProductListName).FirstOrDefault(),

                              }).ToList();
                }
                else
                {
                    result = (from m in _context.Tb_DepartmentStockDetails
                              where m.CreatedBy == loginUserId && m.ExpiryDate >= DateTime.Now.Date
                              let totalSoldQty = _context.Tb_DepartmentSaleItemDetails
                    .Where(e => e.ProductInformationId == m.ProductInformationId && e.Batch == m.BatchDes)
                   .Sum(e => (decimal?)e.Quantity) ?? 0M
                              select new DepartmentStoresModel
                              {
                                  PurchaseOrderItemId = m.PurchaseOrderItemId,
                                  StockId = m.StockId,
                                  ProductName = m.Tb_ProductInformation.ProductName,
                                  BatchDes = m.BatchDes,
                                  BatchStock = m.BatchStock,
                                  ExpiryDate = m.ExpiryDate,
                                  ProductInformationId = m.ProductInformationId,
                                  BatchNo = m.BatchDes,
                                  CurrentStock = m.PurchaseUnit - (m.WastageQty ?? 0),
                                  DepartmentId = m.DepartmentId,
                                 // StoreId=m.store
                                  StockPosition = _context.Tb_ProductBillDataList.Where(x => x.ProductListId == m.StockPositionId).Select(x => x.ProductListName).FirstOrDefault(),

                              }).ToList();
                }
                if (!string.IsNullOrWhiteSpace(searchBy))
                {
                    result = result.Where(x => x.ProductName.Contains(searchBy, StringComparison.OrdinalIgnoreCase)
                                            || (x.ExpiryDate.HasValue && x.ExpiryDate.Value.ToString("yyyy-MM-dd").Contains(searchBy))
                                            ||(x.StockId.ToString().Contains(searchBy))
                                            ||(x.CurrentStock.ToString().Contains(searchBy))
                                            )
                                   .ToList();
                }

                foreach (var item in result)
                {

                    item.Store_1_Position = (from a in _context.Tb_DepartmentStoreDetails
                                             join b in _context.Tb_ProductBillDataList on a.StorePositionId equals b.ProductListId
                                             where a.DepartmentStoreId == 3 && a.PurchaseOrderItemId == item.PurchaseOrderItemId
                                             select b.ProductListName).FirstOrDefault();

                    item.Store_1_Stock = _context.Tb_DepartmentStoreDetails.Where(x => x.StockId == item.StockId && x.DepartmentStoreId == 3).Select(x => x.TransferQuantity).FirstOrDefault();
                    var wastageQty1 = _context.Tb_DepartmentStoreDetails.Where(x => x.StockId == item.StockId && x.DepartmentStoreId == 3).Select(x => x.WastageQty).FirstOrDefault() ?? 0;
                    item.Store_1_Stock = item.Store_1_Stock - wastageQty1;
                    item.Store_2_Position = (from a in _context.Tb_DepartmentStoreDetails
                                             join b in _context.Tb_ProductBillDataList on a.StorePositionId equals b.ProductListId
                                             where a.DepartmentStoreId == 4 && a.PurchaseOrderItemId == item.PurchaseOrderItemId
                                             select b.ProductListName).FirstOrDefault();

                    item.Store_2_Stock = _context.Tb_DepartmentStoreDetails.Where(x => x.StockId == item.StockId && x.DepartmentStoreId == 4).Select(x => x.TransferQuantity).FirstOrDefault();
                    var wastageQty2 = _context.Tb_StoreDetails.Where(x => x.StockId == item.StockId && x.DepartmentStoreId == 4).Select(x => x.WastageQty).FirstOrDefault() ?? 0;
                    item.Store_2_Stock = item.Store_2_Stock - wastageQty2;
                }

                var filteredResultsCount = result.Count();

                var relsr = new List<DepartmentStoresModel>();
                foreach (var item in result)
                {
                    if (item.CurrentStock != 0)
                    {
                        relsr.Add(item);
                        continue;
                    }
                    if (item.Store_1_Stock != 0)
                    {
                        relsr.Add(item);
                        continue;
                    }
                    if (item.Store_2_Stock != 0)
                    {
                        relsr.Add(item);
                        continue;
                    }
                }

                var output = (from m in relsr
                              let totalSoldQty = _context.Tb_DepartmentSaleItemDetails
                  .Where(e => e.ProductInformationId == m.ProductInformationId && e.Batch == m.BatchDes)
                  .GroupBy(e => new { e.PharmacySaleId, e.ProductInformationId })
                  .Select(g => g.FirstOrDefault().Quantity)
                  .Sum(q => (decimal?)q) ?? 0M
                              let returnqty = _context.Tb_DepartmentSaleItemReturnDetails
                                        .Where(e => e.ProductInformationId == m.ProductInformationId && e.Batch == m.BatchDes)
                                        .Sum(g => g.Quantity) ?? 0M
                              select new Stock
                              {
                                  stockId = m.StockId,
                                  productName = m.ProductName,
                                  batchDes = m.BatchDes,
                                  BatchStock = m.BatchStock,
                                  expiryDate = Convert.ToDateTime(m.ExpiryDate),

                                  stockPosition = m.StockPosition,
                                  mPM_PHARMACY_Store = m.Store_1_Stock,
                                  mPM_PHARMACY_Position = m.Store_1_Position,
                                  mPM_HOSPITAL_PHARMACY_Store = m.Store_2_Stock,
                                  mPM_HOSPITAL_PHARMACY_Position = m.Store_2_Position,
                                  currentStock = Convert.ToInt32(m.CurrentStock) - (m.Store_1_Stock + m.Store_2_Stock + ((int)totalSoldQty - (int)returnqty)),
                              });

                if (searchBy.Length > 0)
                {
                    output = output.ToList();
                    //output = output.Where(x => (x.productName.ToUpper().Contains(searchBy.ToUpper()))
                    //            ||
                    //            (x.batchDes.ToUpper().Contains(searchBy.ToUpper()))
                    //            || 
                    //            (x.stockPosition.ToUpper().Contains(searchBy.ToUpper()))
                    //            //||
                    //            //(x.mPM_PHARMACY_Position.Contains(searchBy))
                    //            //||
                    //            //(x.mPM_HOSPITAL_PHARMACY_Position.Contains(searchBy)
                    //            //)
                    //            ).ToList();
                }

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
            var model = new DepartmentStockModel();
            try
            {
                ViewBag.Store = _context.DepartmentStore.Where(x => x.IsActive == true).ToList();
                ViewBag.IsTopMenu = "false";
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

            model.PODate = DateTime.Now;
            model.DeliveryDate = DateTime.Now;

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
            catch (Exception ex)
            {

            }
            return View(model);

        }
        public ActionResult GetOrderItem()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
                ViewBag.IsTopMenu = "false";
                var purchaseOrderItemIds = _context.Tb_DepartmentStockDetails.Select(x => x.PurchaseOrderItemId);
                var common = new DepartmentOrderItems();
                var model = new List<DepartmentPurchaseOrderItem>();
                if (loginUserRoll.Equals("SuperAdmin") || loginUserRoll.Equals("Admin"))
                {
                    model = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                             join b in _context.Tb_DepartmentPurchaseOrderDetails on m.PurchaseOrderId equals b.PurchaseOrderId
                             where !purchaseOrderItemIds.Contains(m.PurchaseOrderItemId)
                             && (m.BatchNo != null || m.BatchNo == "")
                             select new DepartmentPurchaseOrderItem
                             {
                                 PurchaseOrderItemId = m.PurchaseOrderItemId,
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = m.Tb_ProductInformation.ProductName,
                                 ProductCode = m.Tb_ProductInformation.ProductCode,
                                 ItemCode = m.Tb_ProductInformation.ProductCode,
                                 Quantity = Getuantity(m.Quantity.ToString(), m.FreeQuantity.ToString()),
                                 UnitPrice = GetCalulate(m.UnitPrice, m.Quantity.ToString(), m.FreeQuantity.ToString()),
                                 GST = m.GST,
                                 SGST = m.SGST,
                                 CGST = m.CGST,
                                 Amount = m.MRP,
                                 BatchNo = m.BatchNo,
                                 ExpiryDate = m.Expiry,
                                 DiscountAmount = 0,
                                 VendorPrice = m.UnitPrice,
                                 DepartmentName= _context.Department.FirstOrDefault(x => x.Id == b.DepartmentId).Name,
                                 DepartmentId=b.DepartmentId,
                             }).ToList();
                }
                else
                {
                    model = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                             join b in _context.Tb_DepartmentPurchaseOrderDetails on m.PurchaseOrderId equals b.PurchaseOrderId
                             where b.CreatedBy == loginUserId.ToString() && !purchaseOrderItemIds.Contains(m.PurchaseOrderItemId)
                             && (m.BatchNo != null || m.BatchNo == "")
                             select new DepartmentPurchaseOrderItem
                             {
                                 PurchaseOrderItemId = m.PurchaseOrderItemId,
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = m.Tb_ProductInformation.ProductName,
                                 ProductCode = m.Tb_ProductInformation.ProductCode,
                                 ItemCode = m.Tb_ProductInformation.ProductCode,
                                 Quantity = Getuantity(m.Quantity.ToString(), m.FreeQuantity.ToString()),
                                 UnitPrice = GetCalulate(m.UnitPrice, m.Quantity.ToString(), m.FreeQuantity.ToString()),
                                 GST = m.GST,
                                 SGST = m.SGST,
                                 CGST = m.CGST,
                                 Amount = m.MRP,
                                 BatchNo = m.BatchNo,
                                 ExpiryDate = m.Expiry,
                                 DiscountAmount = 0,
                                 VendorPrice = m.UnitPrice,
                                 DepartmentName = _context.Department.FirstOrDefault(x => x.Id == b.DepartmentId).Name,
                                 DepartmentId = b.DepartmentId,
                             }).ToList();
                }


                var id = _context.Tb_ProductBillData.Where(a => a.ProductDataName.Contains("Stock")).Select(a => a.ProductDataId).FirstOrDefault();

                var positions = (from a in _context.Tb_ProductBillDataList
                                 where a.ProductDataId == id
                                 select new Tb_ProductBillDataList
                                 {
                                     ProductListId = a.ProductListId,
                                     ProductListName = a.ProductListName
                                 }).ToList();
                common.DepartmentPcurchaseOrderItem = model;
                common.Tb_ProductBillDataList = positions;
                common.DepartmentStore = _context.DepartmentStore.Where(x => x.IsActive == true).ToList();
                return Json(common);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
        public ActionResult GetOrderItem1()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
                ViewBag.IsTopMenu = "false";
                var purchaseOrderItemIds = _context.Tb_StockDetails.Select(x => x.PurchaseOrderItemId);
                var common = new OrderItems();
                var model = new List<PurchaseOrderItem>();
                if (loginUserRoll.Equals("SuperAdmin") || loginUserRoll.Equals("Admin"))
                {
                    model = (from m in _context.Tb_PurchaseOrderItemDetails
                             join b in _context.Tb_PurchaseOrderDetails on m.PurchaseOrderId equals b.PurchaseOrderId
                             where m.Tb_PurchaseOrderDetails.BillNo != "" && m.Tb_PurchaseOrderDetails.BillNo != null && !purchaseOrderItemIds.Contains(m.PurchaseOrderItemId)
                             && (m.BatchNo != null || m.BatchNo == "")
                             select new PurchaseOrderItem
                             {
                                 PurchaseOrderItemId = m.PurchaseOrderItemId,
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = m.Tb_ProductInformation.ProductName,
                                 ProductCode = m.Tb_ProductInformation.ProductCode,
                                 ItemCode = m.Tb_ProductInformation.ProductCode,
                                 Quantity = Getuantity(m.Quantity.ToString(), m.FreeQuantity.ToString()),
                                 UnitPrice = m.UnitPrice,
                                 GST = m.GST,
                                 SGST = m.SGST,
                                 CGST = m.CGST,
                                 Amount = m.MRP,
                                 BatchNo = m.BatchNo,
                                 ExpiryDate = m.Expiry,
                                 DiscountAmount = 0,
                             }).ToList();
                }
                else
                {
                    model = (from m in _context.Tb_PurchaseOrderItemDetails
                             join b in _context.Tb_PurchaseOrderDetails on m.PurchaseOrderId equals b.PurchaseOrderId
                             where b.CreatedBy == loginUserId.ToString() && m.Tb_PurchaseOrderDetails.BillNo != "" && m.Tb_PurchaseOrderDetails.BillNo != null && !purchaseOrderItemIds.Contains(m.PurchaseOrderItemId)
                             && (m.BatchNo != null || m.BatchNo == "")
                             select new PurchaseOrderItem
                             {
                                 PurchaseOrderItemId = m.PurchaseOrderItemId,
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = m.Tb_ProductInformation.ProductName,
                                 ProductCode = m.Tb_ProductInformation.ProductCode,
                                 ItemCode = m.Tb_ProductInformation.ProductCode,
                                 Quantity = Getuantity(m.Quantity.ToString(), m.FreeQuantity.ToString()),
                                 UnitPrice = m.UnitPrice,
                                 GST = m.GST,
                                 SGST = m.SGST,
                                 CGST = m.CGST,
                                 Amount = m.MRP,
                                 BatchNo = m.BatchNo,
                                 ExpiryDate = m.Expiry,
                                 DiscountAmount = 0,
                             }).ToList();
                }


                var id = _context.Tb_ProductBillData.Where(a => a.ProductDataName.Contains("Stock")).Select(a => a.ProductDataId).FirstOrDefault();

                var positions = (from a in _context.Tb_ProductBillDataList
                                 where a.ProductDataId == id
                                 select new Tb_ProductBillDataList
                                 {
                                     ProductListId = a.ProductListId,
                                     ProductListName = a.ProductListName
                                 }).ToList();
                common.PurchaseOrderItem = model;
                common.Tb_ProductBillDataList = positions;
                return Json(common);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
        public decimal? GetCalulate(decimal? a, string b, string c)
        {
            decimal? rs = 0;
            decimal? result = 0;
            try
            {
                result = Getuantity(b, c);
                rs = string.IsNullOrEmpty(a.ToString()) ? 0 : a;
                var calculateSaleprice = rs / result;
                return calculateSaleprice;
            }
            catch (Exception ex)
            {
                //return 0;
            }
            return 0;
        }
        public int? Getuantity(string a, string b)
        {
            var temp = string.IsNullOrEmpty(a) ? "0" : a;
            var temp1 = string.IsNullOrEmpty(b) ? "0" : b;
            var qu = Convert.ToInt16(temp) + Convert.ToInt16(temp1);
            return qu;
        }
        public ActionResult GetOrderItemById(string id)
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                var commom = new DepartmentCommonPurchareStore();
                if (commom.DepartmentPurchaseOrderItem == null)
                {
                    commom.DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
                }
                if (commom.Tb_ProductBillDataList == null)
                {
                    commom.Tb_ProductBillDataList = new List<Tb_ProductBillDataList>();
                }
                var ids = id.Split(',');
                foreach (var stockId in ids)
                {
                    // Parse the stockId to long
                    if (long.TryParse(stockId, out long idValue))
                    {
                        var totalConsumed = _context.Tb_DepartmentStoreDetails.Where(x => x.StockId == idValue)
                                                                             .Sum(x => x.TransferQuantity);
                        var poItems = (from stock in _context.Tb_DepartmentStockDetails
                                       join poItem in _context.Tb_DepartmentPurchaseOrderItemDetails
                                       on stock.PurchaseOrderItemId equals poItem.PurchaseOrderItemId
                                       where stock.StockId == idValue
                                       select new DepartmentPurchaseOrderItem
                                       {
                                           PurchaseOrderItemId = poItem.PurchaseOrderItemId,
                                           ProductInformationId = poItem.ProductInformationId,
                                           ProductName = poItem.Tb_ProductInformation.ProductName,
                                           ProductCode = poItem.Tb_ProductInformation.ProductCode,
                                           ItemCode = poItem.Tb_ProductInformation.ProductCode,
                                           Quantity = stock.PurchaseUnit - totalConsumed,
                                           UnitPrice = poItem.UnitPrice,
                                           MRP = poItem.MRP,
                                           GST = poItem.GST,
                                           SGST = poItem.SGST,
                                           CGST = poItem.CGST,
                                           Amount = poItem.Amount,
                                           DiscountAmount = 0,
                                           BatchDes = stock.BatchDes.Trim(),
                                           ExpiryDate = stock.ExpiryDate,
                                           StockId = stock.StockId,
                                           SaleUnit = stock.SaleUnit,
                                           DepartmentId = stock.DepartmentId,
                                       }).ToList();

                        commom.DepartmentPurchaseOrderItem.AddRange(poItems);
                        commom.Tb_ProductBillDataList.AddRange(_context.Tb_ProductBillDataList.ToList());
                    }

                }
                return Json(commom);

            }

            catch (Exception ex)
            {
                return Json("");
            }
        }

        public ActionResult GetEditStock(long id, int storeId)
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                if (storeId <= 0)
                {
                    var totalConsumed = _context.Tb_DepartmentStoreDetails.Where(x => x.StockId == id).Sum(x => x.TransferQuantity);
                    var model = (from m in _context.Tb_DepartmentStockDetails
                                 where m.StockId == id
                                 select new
                                 //select new PurchaseOrderItem
                                 {
                                     StockId = m.StockId,
                                     PurchaseOrderItemId = m.PurchaseOrderItemId.Value,
                                     ProductInformationId = m.ProductInformationId,
                                     ProductName = m.Tb_ProductInformation.ProductName,
                                     ProductCode = m.Tb_ProductInformation.ProductCode,
                                     ItemCode = m.Tb_ProductInformation.ProductCode,
                                     Quantity = m.PurchaseUnit - totalConsumed,
                                     UnitPrice = m.PurchasePrice,
                                     GST = m.GST,
                                     SGST = m.SGST,
                                     CGST = m.CGST,
                                     Amount = 0,
                                     DiscountAmount = 0,
                                     m.BatchDes,
                                     m.BatchStock,
                                     m.ExpiryDate,
                                     m.SalePrice,
                                     m.MRP,
                                     m.SaleUnit,
                                     m.PurchasePrice,
                                     m.PurchaseUnit,
                                     m.StockPositionId,
                                     m.WastageQty,
                                     m.ReasonOfWastage
                                 }).ToList();
                    return Json(model);
                }
                else
                {
                    var model = (from m in _context.Tb_StoreDetails
                                 join n in _context.Tb_StoreDetails on m.StockId equals n.StockId
                                 where m.StockId == id && m.DepartmentStoreId == storeId
                                 select new
                                 //select new PurchaseOrderItem
                                 {
                                     StockId = m.StockId,
                                     PurchaseOrderItemId = m.PurchaseOrderItemId.Value,
                                     ProductInformationId = m.ProductInformationId,
                                     ProductName = m.Tb_ProductInformation.ProductName,
                                     ProductCode = m.Tb_ProductInformation.ProductCode,
                                     ItemCode = m.Tb_ProductInformation.ProductCode,
                                     Quantity = n.TransferQuantity,
                                     UnitPrice = m.PurchasePrice,
                                     GST = m.GST,
                                     SGST = m.SGST,
                                     CGST = m.CGST,
                                     Amount = 0,
                                     DiscountAmount = 0,
                                     m.BatchDes,
                                     m.BatchStock,
                                     m.ExpiryDate,
                                     m.SalePrice,
                                     m.MRP,
                                     m.SaleUnit,
                                     m.PurchasePrice,
                                     m.PurchaseUnit,
                                     m.WastageQty,
                                     m.ReasonOfWastage
                                 }).ToList();
                    return Json(model);
                }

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

        public DateTime ConvertToDateTimeFormat1(string date)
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

        public JsonResult SaveData(List<DepartmentStockModel> model)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var obj = new Tb_DepartmentStockDetails();
                var objList = new List<Tb_DepartmentStockDetails>();

                if (model.Any(e => string.IsNullOrEmpty(e.ExpiryDate.ToString())))
                {
                    return Json("Please select the expiry date !!");
                }

                for (int i = 0; i < model.Count; i++)
                {
                    obj = new Tb_DepartmentStockDetails();
                    if (model[i].StockId != 0)
                        obj = _context.Tb_DepartmentStockDetails.FirstOrDefault(x => x.StockId == model[i].StockId);
                    //obj.StockId=model[i].StockId
                    obj.PurchaseOrderItemId = model[i].PurchaseOrderItemId.Value;
                    obj.ProductInformationId = model[i].ProductInformationId;
                    obj.BatchDes = model[i].BatchDes;
                    obj.IsMultiBatch = model[i].IsMultiBatch;
                    obj.BatchStock = model[i].BatchStock;
                    obj.ExpiryDate = model[i].ExpiryDate;
                    obj.CreatedBy = loginUserId;
                    obj.SalePrice = model[i].SalePrice;
                    obj.MRP = model[i].MRP;
                    obj.GST = model[i].GST;
                    obj.SGST = model[i].SGST;
                    obj.CGST = model[i].CGST;
                    obj.SaleUnit = model[i].SaleUnit;
                    obj.PurchasePrice = model[i].PurchasePrice;
                    obj.PurchaseUnit = model[i].PurchaseUnit;
                    obj.DepartmentId = model[i].DepartmentId;
                    obj.StoreId = model[i].StoreId;
                    if (obj != null && obj.StockPositionId != null && obj.StockPositionId != 0)
                        obj.StockPositionId = obj.StockPositionId;
                    else
                        obj.StockPositionId = model[i].StockPositionId;


                    if (model[i].StockId == 0)
                    {
                        obj.ExpiryDate = ConvertToDateTimeFormat(model[i].ExpiryDate.Value.ToShortDateString());
                        _context.Tb_DepartmentStockDetails.Add(obj);

                    }
                    //objList.Add(obj);
                    _context.SaveChanges();

                }
                //_context.Tb_StockDetails.AddRange(objList);
                //_context.SaveChanges();


                return Json("Stock updated Successfully!");

            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        [HttpPost]
        public JsonResult UpdateData(int StockId, int batchStock, int WastageQty, string ReasonWastage, int DepartmentStoreId, int poItemId)
        {

            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                bool needtransaction = false;

                if (DepartmentStoreId <= 0)
                {
                    var data = _context.Tb_StockDetails.Where(e => e.StockId == StockId).FirstOrDefault();
                    if (data == null)
                    {
                        return Json("No data found for the provided parameters.");
                    }
                    if (data.WastageQty != WastageQty)
                        needtransaction = true;
                    data.WastageQty = WastageQty;
                    data.ReasonOfWastage = ReasonWastage;
                }
                else
                {
                    var data = _context.Tb_StoreDetails.Where(e => e.StockId == StockId && e.DepartmentStoreId == DepartmentStoreId).FirstOrDefault();
                    if (data == null)
                    {
                        return Json("No data found for the provided parameters.");
                    }
                    if (data.WastageQty != WastageQty)
                        needtransaction = true;
                    data.WastageQty = WastageQty;
                    data.ReasonOfWastage = ReasonWastage;

                }
                if (needtransaction)
                {
                    // Insert into WastageTransaction table
                    var wastageTransaction = new WastageTransaction
                    {
                        StoreId = DepartmentStoreId,
                        WastageQty = WastageQty,
                        WastageDate = DateTime.Now.Date,
                        CreatedBy = loginUserId.ToString(),
                        ReasonOfWastage = ReasonWastage,
                        PoItemId = poItemId,
                        StockId = StockId
                    };

                    _context.WastageTransaction.Add(wastageTransaction);
                }

                // Save changes to the database
                _context.SaveChanges();

                return Json("Stock updated Successfully!");

            }
            catch (Exception ex)
            {
                return Json("Error -" + ex.InnerException.Message);
            }
        }

        public JsonResult SaveDataIntoStoreSaveDepartmentStoreData(List<StoreModel> model)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                for (int i = 0; i < model.Count; i++)
                {
                    var IsPresent = _context.Tb_StoreDetails.Any(x => x.StockId == model[i].StockId.Value & x.DepartmentStoreId == model[i].DepartmentStoreId);
                    var obj = new Tb_StoreDetails();
                    if (IsPresent)
                    {
                        obj = _context.Tb_StoreDetails.Where(x => x.StockId == model[i].StockId.Value && x.DepartmentStoreId == model[i].DepartmentStoreId).Single();
                    }
                    obj.StockId = model[i].StockId;
                    obj.PurchaseOrderItemId = model[i].PurchaseOrderItemId.Value;
                    obj.ProductInformationId = model[i].ProductInformationId;
                    obj.BatchDes = model[i].BatchDes;
                    obj.IsMultiBatch = model[i].IsMultiBatch;
                    obj.BatchStock = model[i].BatchStock;
                    obj.ExpiryDate = model[i].ExpiryDate;
                    obj.SalePrice = model[i].SalePrice;
                    obj.MRP = model[i].MRP;
                    obj.GST = model[i].GST;
                    obj.SGST = model[i].SGST;
                    obj.CGST = model[i].CGST;
                    obj.CreatedBy = loginUserId.ToString();
                    obj.CreatedDate = DateTime.Now;
                    obj.SaleUnit = model[i].SaleUnit;
                    obj.PurchasePrice = model[i].PurchasePrice;
                    obj.PurchaseUnit = model[i].PurchaseUnit;
                    obj.TransferQuantity = Convert.ToInt16(model[i].TransferQuantity) + Convert.ToInt16(obj.TransferQuantity);
                    //obj.DepartmentId = model[i].DepartmentId;
                    obj.DepartmentStoreId = model[i].DepartmentStoreId;
                    obj.StorePositionId = model[i].StorePositionId;

                    if (IsPresent)
                    {
                        _context.Tb_StoreDetails.Update(obj);
                    }
                    else
                    {
                        _context.Tb_StoreDetails.Add(obj);
                    }
                    _context.SaveChanges();

                    //Tb_PurchaseOrderItemDetails objitem = _context.Tb_PurchaseOrderItemDetails.Where(x => x.PurchaseOrderItemId == model[i].PurchaseOrderItemId.Value).SingleOrDefault();
                    //objitem.Quantity = objitem.Quantity - model[i].TransferQuantity;

                    //_context.Tb_PurchaseOrderItemDetails.Update(objitem);
                    //_context.SaveChanges();
                }

                return Json("Record Inserted Successfully!");
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }


        public JsonResult Delete(long id)
        {
            try
            {
                var objitem = _context.Tb_StockDetails.Where(x => x.StockId == id).FirstOrDefault();
                _context.Tb_StockDetails.Remove(objitem);
                _context.SaveChanges();

                //var objitem = _context.Tb_PurchaseOrderItemDetails.Where(x => x.PurchaseOrderId == id);
                //_context.Tb_PurchaseOrderItemDetails.RemoveRange(objitem);
                //_context.SaveChanges();

                //var objData = _context.Tb_PurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == id);
                ////_context.Tb_PurchaseOrderItemDetails.RemoveRange(objData.Tb_PurchaseOrderItemDetails);
                //_context.Tb_PurchaseOrderDetails.Remove(objData);
                //_context.SaveChanges();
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
            var product = (from m in _context.Tb_ProductInformation
                           where m.ProductName.StartsWith(prefix)
                           select new
                           {
                               label = m.ProductName,
                               label1 = m.ProductCode,
                               val = m.ProductInformationId
                           }).ToList();

            return Json(product);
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
                var model = new PurchaseOrderModel();
                var data = _context.Tb_PurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == Id);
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

                //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
                //obj.PODate = model.PODate;

                model.PurchaseOrderItem = new List<PurchaseOrderItem>();
                model.PurchaseOrderItem = (from m in _context.Tb_PurchaseOrderItemDetails
                                           where m.PurchaseOrderId == model.PurchaseOrderId
                                           select new PurchaseOrderItem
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

        [AllowAnonymous]
        public ActionResult PrintHeader(long Id)
        {
            var model = new PurchaseOrderModel();
            var data = _context.Tb_PurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == Id);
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

            //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
            //obj.PODate = model.PODate;

            model.PurchaseOrderItem = new List<PurchaseOrderItem>();
            model.PurchaseOrderItem = (from m in _context.Tb_PurchaseOrderItemDetails
                                       where m.PurchaseOrderId == model.PurchaseOrderId
                                       select new PurchaseOrderItem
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

        [HttpPost]
        public JsonResult AutoCompletePONo(string prefix)
        {
            //model.Description = DateTime.Now.ToString("yyyy-MM-dd");

            var poData = (from m in _context.Tb_PurchaseOrderDetails
                          where m.PONo.StartsWith(prefix)
                          select new
                          {
                              label = m.PONo,
                              val = m.PurchaseOrderId,
                              poDate = m.PODate.ToString("yyyy-MM-dd"),
                              deliveryDate = m.DeliveryDate.ToString("yyyy-MM-dd"),
                              supplyInformationId = m.SupplyInformationId,
                              supplierName = m.Tb_SupplyInformation.SupplierName,
                              supplierCode = m.Tb_SupplyInformation.SupplierCode,
                              description = m.Description
                          }).ToList();

            return Json(poData);
        }


        public JsonResult GetDepartmentStore(int DepartmentStoreId)
        {
            try
            {
                var tb = new List<Tb_StoreDataList>();

                var data = _context.Tb_DepartmentStore.Select(s => s.StoreId).Distinct().ToList();

                //if(DepartmentStoreId != 0)
                //    data = data.Where(x => x. == DepartmentStoreId)
                foreach (var item in data)
                {
                    var stores = _context.Tb_StoreDataList.Where(a => a.StoreId == item).FirstOrDefault();
                    if (stores != null)
                        tb.Add(stores);
                }

                return Json(tb);

            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}




