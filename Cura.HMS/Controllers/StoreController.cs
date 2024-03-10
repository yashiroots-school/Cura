using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;



using System.IO;
using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using Cura.HMS.Viewmodels;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using CuraHMS.Data.Models.ViewModels;

namespace Cura.HMS.Controllers
{

    public class StoreController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;


        public StoreController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;

        }

        public IActionResult Index()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                //ViewBag.IsTopMenu = "false";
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
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters)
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

                var result = (from m in _context.Tb_StoreDetails
                              select new
                              {
                                  StoreId = m.StoreId,
                                  //productInformationId = m.ProductInformationId,
                                  productName = m.Tb_ProductInformation.ProductName,
                                  batchDes = m.BatchDes,
                                  batchStock = m.BatchStock,
                                  expiryDate = m.ExpiryDate,
                                  mrp = m.MRP,
                                  gst = m.GST,
                                  sgst = m.SGST,
                                  cgst = m.CGST,
                                  saleUnit = m.SaleUnit,
                                  //purchasePrice = m.PurchasePrice,
                                  //purchaseUnit = m.PurchaseUnit,
                              }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.batchDes != null && r.batchDes.ToUpper().Contains(searchBy.ToUpper()))

                    ).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  StoreId = m.StoreId,
                                  //productInformationId = m.productInformationId,
                                  productName = m.productName,
                                  batchDes = m.batchDes,
                                  batchStock = m.batchStock,
                                  expiryDate = m.expiryDate,
                                  mrp = m.mrp,
                                  gst = m.gst,
                                  sgst = m.sgst,
                                  cgst = m.cgst,
                                  saleUnit = m.saleUnit,
                                  //purchasePrice = m.purchasePrice,
                                  //purchaseUnit = m.purchaseUnit,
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
            var model = new StoreModel();


            try
            {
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
            var model = new PurchaseOrderModel();

            model.PODate = DateTime.Now;
            model.DeliveryDate = DateTime.Now;

            try
            {
                ViewBag.IsTopMenu = "false";

                var data = _context.Tb_PurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == id);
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
            catch (Exception ex)
            {

            }
            return View(model);

        }




        public ActionResult GetOrderItem()
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                var purchaseOrderItemIds = _context.Tb_StoreDetails.Select(x => x.PurchaseOrderItemId);

                var model = (from m in _context.Tb_PurchaseOrderItemDetails
                             where m.Tb_PurchaseOrderDetails.BillNo != "" && m.Tb_PurchaseOrderDetails.BillNo != null && !purchaseOrderItemIds.Contains(m.PurchaseOrderItemId)
                             select new PurchaseOrderItem
                             {
                                 PurchaseOrderItemId = m.PurchaseOrderItemId,
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = m.Tb_ProductInformation.ProductName,
                                 ProductCode = m.Tb_ProductInformation.ProductCode,
                                 ItemCode = m.Tb_ProductInformation.ProductCode,
                                 Quantity = m.Quantity,
                                 UnitPrice = m.UnitPrice,
                                 GST = m.GST,
                                 SGST = m.SGST,
                                 CGST = m.CGST,
                                 Amount = 0,
                                 DiscountAmount = 0,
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

        public JsonResult SaveData(List<StoreModel> model)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            try
            {
                var obj = new Tb_StoreDetails();
                var objList = new List<Tb_StoreDetails>();
                for (int i = 0; i < model.Count; i++)
                {
                    obj = new Tb_StoreDetails();
                    //obj.StoreId=model[i].StoreId
                    obj.PurchaseOrderItemId = model[i].PurchaseOrderItemId.Value;
                    obj.ProductInformationId = model[i].ProductInformationId;
                    obj.StoreName = model[i].StoreName;
                    obj.StoreNo = model[i].StoreNo;
                    obj.StoreType = model[i].StoreType;
                    obj.BatchDes = model[i].BatchDes;
                    obj.IsMultiBatch = model[i].IsMultiBatch;
                    obj.BatchStock = model[i].BatchStock;
                    obj.ExpiryDate = model[i].ExpiryDate;
                    obj.ExpiryDate = ConvertToDateTimeFormat(model[i].ExpiryDate.Value.ToShortDateString());

                    obj.SalePrice = model[i].SalePrice;
                    obj.MRP = model[i].MRP;
                    obj.GST = model[i].GST;
                    obj.SGST = model[i].SGST;
                    obj.CGST = model[i].CGST;
                    obj.SaleUnit = model[i].SaleUnit;
                    obj.PurchasePrice = model[i].PurchasePrice;
                    obj.PurchaseUnit = model[i].PurchaseUnit;
                    obj.CreatedBy = loginUserId.ToString();
                    obj.CreatedDate = DateTime.Now;
                    //objList.Add(obj);
                    _context.Tb_StoreDetails.Add(obj);
                    _context.SaveChanges();

                }
                //_context.Tb_StoreDetails.AddRange(objList);
                //_context.SaveChanges();


                return Json("Store updated Successfully!");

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
                var objData = _context.Tb_PurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == id);
                //_context.Tb_PurchaseOrderItemDetails.RemoveRange(objData.Tb_PurchaseOrderItemDetails);

                var objitem = _context.Tb_PurchaseOrderItemDetails.Where(x => x.PurchaseOrderId == id);
                _context.Tb_PurchaseOrderItemDetails.RemoveRange(objitem);

                _context.Tb_PurchaseOrderDetails.Remove(objData);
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

        [HttpPost]
        public JsonResult GetStockItem(string prefix)
        {
            //var productIds1 = (from m in _context.Tb_ProductInformation
            //                   where m.ProductName.StartsWith(prefix)
            //                   select new
            //                   {
            //                       m.ProductInformationId
            //                   }).ToList();


            //var product = (from m in _context.Tb_ProductInformation
            //               where m.ProductName.StartsWith(prefix)
            //               select new
            //               {
            //                   label = m.ProductName,
            //                   label1 = m.ProductCode,
            //                   val = m.ProductInformationId
            //               }).ToList();

            var productIds = _context.Tb_ProductInformation.Where(m => m.ProductName.StartsWith(prefix)).Select(x => x.ProductInformationId).ToList();
            var product = (from m in _context.Tb_StockDetails
                           where productIds.Contains(m.ProductInformationId)
                           select new
                           {
                               label = m.Tb_ProductInformation.ProductName,
                               val = m.ProductInformationId,
                               stockId = m.StockId
                           }).ToList();

            return Json(product);
        }

        [HttpPost]
        public JsonResult GetStockDetails(long StockId)
        {
            try
            {
                var product = (from m in _context.Tb_StockDetails
                               where StockId == StockId
                               select new
                               {
                                   StockId = m.StockId,
                                   PurchaseOrderItemId = m.PurchaseOrderItemId.Value,
                                   ProductInformationId = m.ProductInformationId,
                                   ProductName = m.Tb_ProductInformation.ProductName,
                                   ProductCode = m.Tb_ProductInformation.ProductCode,
                                   ItemCode = m.Tb_ProductInformation.ProductCode,
                                   Quantity = m.PurchaseUnit,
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
                                   m.PurchaseUnit
                               }).ToList();

                return Json(product);

            }
            catch (Exception ex)
            {

                //throw;
            }
            return Json("");

        }

    }
}