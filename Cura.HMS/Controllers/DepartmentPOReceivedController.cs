using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Controllers
{
    public class DepartmentPOReceivedController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public DepartmentPOReceivedController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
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
                var purchaseOrderItemIds = _context.Tb_DepartmentStockDetails.Select(x => x.PurchaseOrderItemId);

                var purchaseOrderIds = _context.Tb_DepartmentPurchaseOrderItemDetails.Where(x => purchaseOrderItemIds.Contains(x.PurchaseOrderItemId)).Select(x => x.PurchaseOrderId);

                var result = (from m in _context.Tb_DepartmentPurchaseOrderDetails
                              join s in _context.Tb_SupplyInformation
                               on m.SupplyInformationId equals s.SupplyInformationId
                               join d in _context.Department on m.DepartmentId equals d.Id
                              where m.BillNo != "" && m.BillNo != null && !purchaseOrderIds.Contains(m.PurchaseOrderId)
                              select new
                              {
                                  purchaseOrderId = m.PurchaseOrderId,
                                  parentPurchaseOrderId = m.ParentPurchaseOrderId,
                                  supplierName = s.SupplierName,
                                  poNo = m.PONo,
                                  billNo = m.BillNo,
                                  poDate = m.PODate.ToString("dd-MM-yyyy"),
                                  DepartmentName = d.Name,
                                  deliveryDate = m.DeliveryDate.ToString("dd-MM-yyyy")
                              }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    //result = result.Where(r => (r.poNo != null || r.poNo.ToUpper().Contains(searchBy.ToUpper()))
                    //    || ( r.billNo.ToUpper().Contains(searchBy.ToUpper()))
                    //    || (r.supplierName.ToLower().Contains(searchBy))
                    //).ToList();

                    result = result.Where(r => r.poNo != null || r.poNo.ToLower().Contains(searchBy.ToLower())).ToList();

                    result = result.Where(r => r.billNo.ToLower().Contains(searchBy.ToLower()) || r.supplierName.ToLower().Contains(searchBy.ToLower())).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  purchaseOrderId = m.purchaseOrderId,
                                  supplierName = m.supplierName,
                                  poNo = m.poNo,
                                  billNo = m.billNo,
                                  poDate = m.poDate,
                                  deliveryDate = m.deliveryDate,
                                  DepartmentName = m.DepartmentName,
                                  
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


        public ActionResult Create(long? id)
        {
            var model = new DepartmentPurchaseOrderModel();

            model.PODate = DateTime.Now;
            model.DeliveryDate = DateTime.Now;

            try
            {
                ViewBag.IsTopMenu = "false";
                if (id.HasValue)
                {
                    var data = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == id);
                    var SupplyInfo = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == data.SupplyInformationId);
                    model.PurchaseOrderId = data.PurchaseOrderId;
                    model.PONo = data.PONo;
                    model.SupplyInformationId = data.SupplyInformationId;
                    model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
                    model.SupplierName = data.Tb_SupplyInformation.SupplierName;
                    model.DepartmentId = data.DepartmentId;

                    // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                    model.PODate = data.PODate;
                    if(data.DeliveryDate.ToString("yyyy-MM-dd")!= "0001-01-01")
                    model.DeliveryDate = data.DeliveryDate;
                    else
                        model.DeliveryDate = DateTime.Now;
                    model.Description = data.Description;
                    model.GrandTotal = 0;
                    model.GSTAmount = 0;
                    model.TotalAmount = 0;

                    //obj.CreatedDate = DateTime.Now.ToShortDateString(); 
                    //obj.PODate = model.PODate;

                    model.DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
                    model.DepartmentPurchaseOrderItem = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                                               where m.PurchaseOrderId == model.PurchaseOrderId
                                               && (m.BatchNo == null || m.BatchNo == "")
                                               select new DepartmentPurchaseOrderItem
                                               {
                                                   ProductInformationId = m.ProductInformationId,
                                                   ProductName = m.Tb_ProductInformation.ProductName,
                                                   ProductCode = m.Tb_ProductInformation.ProductCode,
                                                   ItemCode = m.Tb_ProductInformation.ProductCode,
                                                   POQty = m.POQty,
                                                   Quantity = m.Quantity,
                                                   UnitPrice = 0,
                                                   Amount = 0,
                                                   ManufactureId = m.ManufactureId,
                                                   ProductTypeId = m.ProductTypeId,
                                                   ProductQtyId = m.ProductQtyId,
                                                   DiscountAmount = 0,
                                               }).ToList();

                }
                ViewBag.Department = _context.Department.ToList();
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
                model.ParentPurchaseOrderId = data.ParentPurchaseOrderId;
                model.PONo = data.PONo;
                model.BillNo = data.BillNo;
                model.SupplyInformationId = data.SupplyInformationId;
                model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
                model.SupplierName = data.Tb_SupplyInformation.SupplierName;
                model.DepartmentName = _context.Department.FirstOrDefault(x => x.Id == data.DepartmentId).Name;
                model.DepartmentId = data.DepartmentId;
                // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                model.PODate = data.PODate;
                model.DeliveryDate = data.DeliveryDate;
                model.Description = data.Description;
                model.GrandTotal = data.GrandTotal;
                model.DiscountAmount = data.DiscountAmount;
                model.TotalAmount = data.TotalAmount;


                return View(model);
            }
            catch (Exception ex)
            {

            }
            return View(model);

        }




        public JsonResult GetOrderItem(long id)
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                var model = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                             join p in _context.Tb_ProductInformation on m.ProductInformationId equals p.ProductInformationId
                             where m.PurchaseOrderId == id && (m.BatchNo == null || m.BatchNo == "") && ((from subM in _context.Tb_DepartmentPurchaseOrderItemDetails
                                                                                                          where subM.PurchaseOrderId == m.PurchaseOrderId && subM.ProductInformationId == m.ProductInformationId
                                                                                                          select subM.POQty).Sum() ?? 0) - ((from subM in _context.Tb_DepartmentPurchaseOrderItemDetails
                                                                                                                                             where subM.ParentPurchaseOrderId == m.PurchaseOrderId && subM.ProductInformationId == m.ProductInformationId
                                                                                                                                             select subM.Quantity).Sum() ?? 0) > 0
                             select new DepartmentPurchaseOrderItem
                             {
                                 PurchaseOrderId = m.PurchaseOrderId,
                                 ParentPurchaseOrderId = m.ParentPurchaseOrderId,
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = p.ProductName,
                                 ProductCode = p.ProductCode,
                                 ItemCode = p.ProductCode,
                                 Quantity = 0,
                                 POQty = ((from subM in _context.Tb_DepartmentPurchaseOrderItemDetails
                                           where subM.PurchaseOrderId == m.PurchaseOrderId && subM.ProductInformationId == m.ProductInformationId
                                           select subM.POQty).Sum() ?? 0) - ((from subM in _context.Tb_DepartmentPurchaseOrderItemDetails
                                                                              where subM.ParentPurchaseOrderId == m.PurchaseOrderId && subM.ProductInformationId == m.ProductInformationId
                                                                              select subM.Quantity).Sum() ?? 0),
                                 UnitPrice = m.UnitPrice ?? 0,
                                 Amount = m.Amount ?? 0,
                                 FreeQuantity = m.FreeQuantity ?? 0,
                                 DiscountAmount = m.DiscountAmount ?? 0,
                                 GST = string.IsNullOrEmpty(p.Tax) ? 0 : Convert.ToDouble(p.Tax.Replace("%", "")),
                                 SGST = string.IsNullOrEmpty(p.Sgst) ? 0 : Convert.ToDouble(p.Sgst.Replace("%", "")),
                                 CGST = string.IsNullOrEmpty(p.Cgst) ? 0 : Convert.ToDouble(p.Cgst.Replace("%", "")),
                                 BatchNo = m.BatchNo,
                                 ExpiryDate = m.Expiry,
                                 MRP = string.IsNullOrEmpty(m.MRP.ToString()) ? 0 : Convert.ToDecimal(m.MRP),
                                 ManufactureId = m.ManufactureId,
                                 ProductTypeId = m.ProductTypeId,
                                 ProductQtyId = m.ProductQtyId,
                             }).ToList();


                return Json(model);
            }
            catch (Exception ex)
            {

                //throw;
                return Json("");

            }
        }
        public JsonResult GetOrderItemEdit(long id)
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                var model = (from m in _context.Tb_DepartmentPurchaseOrderItemDetails
                             join p in _context.Tb_ProductInformation on m.ProductInformationId equals p.ProductInformationId
                             where m.ParentPurchaseOrderId == id
                             select new DepartmentPurchaseOrderItem
                             {
                                 PurchaseOrderId = m.PurchaseOrderId,
                                 ParentPurchaseOrderId = m.ParentPurchaseOrderId,
                                 ProductInformationId = m.ProductInformationId,
                                 ProductName = p.ProductName,
                                 ProductCode = p.ProductCode,
                                 ItemCode = p.ProductCode,
                                 Quantity = m.Quantity,
                                 POQty = _context.Tb_PurchaseOrderItemDetails.FirstOrDefault(e => e.PurchaseOrderId == m.ParentPurchaseOrderId && e.ProductInformationId == m.ProductInformationId).POQty,
                                 UnitPrice = m.UnitPrice ?? 0,
                                 Amount = m.Amount ?? 0,
                                 FreeQuantity = m.FreeQuantity ?? 0,
                                 DiscountAmount = m.DiscountAmount ?? 0,
                                 GST = m.GST,
                                 CGST = m.CGST,
                                 SGST = m.SGST,
                                 BatchNo = m.BatchNo,
                                 ExpiryDate = m.Expiry,
                                 MRP = string.IsNullOrEmpty(m.MRP.ToString()) ? 0 : Convert.ToDecimal(m.MRP),
                                 ManufactureId = m.ManufactureId,
                                 ProductTypeId = m.ProductTypeId,
                                 ProductQtyId = m.ProductQtyId,
                             }).Distinct().ToList();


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
            try
            {

                //var obj = _context.Tb_PurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == model.PurchaseOrderId);

                //obj.PONo = model.PONo;
                //obj.SupplyInformationId = model.SupplyInformationId;
                //obj.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                //obj.DeliveryDate = ConvertToDateTimeFormat(model.DeliveryDate.ToShortDateString());
                //obj.Description = model.Description;
                //obj.BillNo = model.BillNo;
                //obj.GrandTotal = model.GrandTotal;
                //obj.TotalAmount = model.TotalAmount;

                //obj.DiscountAmount = model.DiscountAmount;
                //obj.LastModifiedDate = ConvertToDateTimeFormat(DateTime.Now.ToShortDateString());
                //_context.SaveChanges();
                // Create a new entity
                var newObj = new Tb_DepartmentPurchaseOrderDetails
                {
                    PONo = model.PONo,
                    SupplyInformationId = model.SupplyInformationId,
                    PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString()),
                    DeliveryDate = ConvertToDateTimeFormat(model.DeliveryDate.ToShortDateString()),
                    Description = model.Description,
                    BillNo = model.BillNo,
                    GrandTotal = model.GrandTotal,
                    TotalAmount = model.TotalAmount,
                    DiscountAmount = model.DiscountAmount,
                    LastModifiedDate = ConvertToDateTimeFormat(DateTime.Now.ToShortDateString()),
                    ParentPurchaseOrderId = model.PurchaseOrderId,
                    DepartmentId=model.DepartmentId,
                };

                _context.Tb_DepartmentPurchaseOrderDetails.Add(newObj);

                var objitem = _context.Tb_DepartmentPurchaseOrderItemDetails.Where(x => x.PurchaseOrderId == model.PurchaseOrderId);
                //var objUpdate = new Tb_PurchaseOrderItemDetai ls();
                //for (int i = 0; i < model.PurchaseOrderItem.Count; i++)
                //{
                //    var objUpdate = objitem.FirstOrDefault(x => x.PurchaseOrderItemId == model.PurchaseOrderItem[i].PurchaseOrderItemId);

                //    objUpdate.ProductInformationId = model.PurchaseOrderItem[i].ProductInformationId;
                //    objUpdate.ItemCode = model.PurchaseOrderItem[i].ProductCode;
                //    objUpdate.Quantity = model.PurchaseOrderItem[i].Quantity.HasValue ? model.PurchaseOrderItem[i].Quantity.Value : 0;
                //    objUpdate.UnitPrice = model.PurchaseOrderItem[i].UnitPrice.HasValue ? model.PurchaseOrderItem[i].UnitPrice.Value : 0;
                //    objUpdate.Amount = model.PurchaseOrderItem[i].Amount.HasValue ? model.PurchaseOrderItem[i].Amount.Value : 0;
                //    objUpdate.DiscountAmount = model.PurchaseOrderItem[i].DiscountAmount.HasValue ? model.PurchaseOrderItem[i].DiscountAmount.Value : 0;
                //    objUpdate.FreeQuantity = model.PurchaseOrderItem[i].FreeQuantity.HasValue ? model.PurchaseOrderItem[i].FreeQuantity : 0;
                //    objUpdate.GST = model.PurchaseOrderItem[i].GST.HasValue ? model.PurchaseOrderItem[i].GST.Value : 0;
                //    objUpdate.SGST = model.PurchaseOrderItem[i].SGST.HasValue ? model.PurchaseOrderItem[i].SGST.Value : 0;
                //    objUpdate.CGST = model.PurchaseOrderItem[i].CGST.HasValue ? model.PurchaseOrderItem[i].CGST.Value : 0;

                //    objUpdate.MRP = model.PurchaseOrderItem[i].MRP.HasValue ? model.PurchaseOrderItem[i].MRP.Value : 0;
                //    objUpdate.BatchNo = model.PurchaseOrderItem[i].BatchNo;
                //    objUpdate.Expiry = model.PurchaseOrderItem[i].ExpiryDate;

                //    _context.SaveChanges();

                //    var p = _context.Tb_ProductInformation.Where(x => x.ProductInformationId == model.PurchaseOrderItem[i].ProductInformationId).FirstOrDefault();
                //    if (p.Tax == null && p.Cgst == null && p.Sgst == null)
                //    {
                //        p.Tax = model.PurchaseOrderItem[i].GST.Value.ToString() + "%";
                //        p.Cgst = model.PurchaseOrderItem[i].CGST.Value.ToString() + "%";
                //        p.Sgst = model.PurchaseOrderItem[i].SGST.Value.ToString() + "%";
                //        _context.Tb_ProductInformation.Update(p);
                //        _context.SaveChanges();
                //    }
                //    else
                //    {
                //        var gst = p.Tax?.Replace("%", "") ?? "0";
                //        var cgst = p.Cgst?.Replace("%", "") ?? "0";
                //        var sgst = p.Sgst?.Replace("%", "") ?? "0";
                //        var IsChanging = false;

                //        if (model.PurchaseOrderItem[i].GST.HasValue && gst == model.PurchaseOrderItem[i].GST.Value.ToString())
                //        {
                //            IsChanging = true;
                //            p.Tax = model.PurchaseOrderItem[i].GST.Value.ToString() + "%";
                //        }

                //        if (model.PurchaseOrderItem[i].CGST.HasValue && cgst == model.PurchaseOrderItem[i].CGST.Value.ToString())
                //        {
                //            IsChanging = true;
                //            p.Cgst = model.PurchaseOrderItem[i].CGST.Value.ToString() + "%";
                //        }

                //        if (model.PurchaseOrderItem[i].SGST.HasValue && sgst == model.PurchaseOrderItem[i].SGST.Value.ToString())
                //        {
                //            IsChanging = true;
                //            p.Sgst = model.PurchaseOrderItem[i].SGST.Value.ToString() + "%";
                //        }

                //        if (IsChanging)
                //        {
                //            _context.Tb_ProductInformation.Update(p);
                //            _context.SaveChanges();
                //        }

                //    }

                //}
                for (int i = 0; i < model.DepartmentPurchaseOrderItem.Count; i++)
                {
                    var newItem = new Tb_DepartmentPurchaseOrderItemDetails
                    {
                        PurchaseOrderId = newObj.PurchaseOrderId,
                        ParentPurchaseOrderId = model.PurchaseOrderId,
                        ProductInformationId = model.DepartmentPurchaseOrderItem[i].ProductInformationId,
                        ProductTypeId = model.DepartmentPurchaseOrderItem[i].ProductTypeId,
                        ProductQtyId = model.DepartmentPurchaseOrderItem[i].ProductQtyId,
                        ManufactureId = model.DepartmentPurchaseOrderItem[i].ManufactureId,
                        ItemCode = model.DepartmentPurchaseOrderItem[i].ProductCode,
                        Quantity = model.DepartmentPurchaseOrderItem[i].Quantity ?? 0,
                        UnitPrice = model.DepartmentPurchaseOrderItem[i].UnitPrice ?? 0,
                        Amount = model.DepartmentPurchaseOrderItem[i].Amount ?? 0,
                        DiscountAmount = model.DepartmentPurchaseOrderItem[i].DiscountAmount ?? 0,
                        FreeQuantity = model.DepartmentPurchaseOrderItem[i].FreeQuantity.HasValue ? model.DepartmentPurchaseOrderItem[i].FreeQuantity : 0,
                        GST = model.DepartmentPurchaseOrderItem[i].GST ?? 0,
                        SGST = model.DepartmentPurchaseOrderItem[i].SGST ?? 0,
                        CGST = model.DepartmentPurchaseOrderItem[i].CGST ?? 0,

                        MRP = model.DepartmentPurchaseOrderItem[i].MRP ?? 0,
                        BatchNo = model.DepartmentPurchaseOrderItem[i].BatchNo,
                        Expiry = model.DepartmentPurchaseOrderItem[i].ExpiryDate
                    };

                    _context.Tb_DepartmentPurchaseOrderItemDetails.Add(newItem);

                    var p = _context.Tb_ProductInformation.Where(x => x.ProductInformationId == model.DepartmentPurchaseOrderItem[i].ProductInformationId).FirstOrDefault();
                    if (p.Tax == null && p.Cgst == null && p.Sgst == null)
                    {
                        p.Tax = model.DepartmentPurchaseOrderItem[i].GST.Value.ToString() + "%";
                        p.Cgst = model.DepartmentPurchaseOrderItem[i].CGST.Value.ToString() + "%";
                        p.Sgst = model.DepartmentPurchaseOrderItem[i].SGST.Value.ToString() + "%";
                        _context.Tb_ProductInformation.Update(p);
                    }
                    else
                    {
                        var gst = p.Tax?.Replace("%", "") ?? "0";
                        var cgst = p.Cgst?.Replace("%", "") ?? "0";
                        var sgst = p.Sgst?.Replace("%", "") ?? "0";
                        var IsChanging = false;

                        if (model.DepartmentPurchaseOrderItem[i].GST.HasValue && gst.Trim() == model.DepartmentPurchaseOrderItem[i].GST.Value.ToString())
                        {
                            IsChanging = true;
                            p.Tax = model.DepartmentPurchaseOrderItem[i].GST.Value.ToString() + "%";
                        }

                        if (model.DepartmentPurchaseOrderItem[i].CGST.HasValue && cgst.Trim() == model.DepartmentPurchaseOrderItem[i].CGST.Value.ToString())
                        {
                            IsChanging = true;
                            p.Cgst = model.DepartmentPurchaseOrderItem[i].CGST.Value.ToString() + "%";
                        }

                        if (model.DepartmentPurchaseOrderItem[i].SGST.HasValue && sgst.Trim() == model.DepartmentPurchaseOrderItem[i].SGST.Value.ToString())
                        {
                            IsChanging = true;
                            p.Sgst = model.DepartmentPurchaseOrderItem[i].SGST.Value.ToString() + "%";
                        }

                        if (IsChanging)
                        {
                            _context.Tb_ProductInformation.Update(p);
                        }

                    }
                }
                _context.SaveChanges();
                return Json("Purchase Order received Updated Successfully!");

            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        public JsonResult UpdateSaveData(DepartmentPurchaseOrderModel model)
        {
            try
            {

                var obj = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == model.PurchaseOrderId);

                obj.PONo = model.PONo;
                obj.SupplyInformationId = model.SupplyInformationId;
                obj.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());
                obj.DeliveryDate = ConvertToDateTimeFormat(model.DeliveryDate.ToShortDateString());
                obj.Description = model.Description;
                obj.BillNo = model.BillNo;
                obj.GrandTotal = model.GrandTotal;
                obj.TotalAmount = model.TotalAmount;

                obj.DiscountAmount = model.DiscountAmount;
                obj.DepartmentId = model.DepartmentId;
                obj.LastModifiedDate = ConvertToDateTimeFormat(DateTime.Now.ToShortDateString());
                _context.SaveChanges();
                // Create a new entity


                var objitem = _context.Tb_DepartmentPurchaseOrderItemDetails.Where(x => x.PurchaseOrderId == model.PurchaseOrderId);
                var objUpdate = new Tb_DepartmentPurchaseOrderItemDetails();
                for (int i = 0; i < model.DepartmentPurchaseOrderItem.Count; i++)
                {
                    objUpdate = objitem.FirstOrDefault(x => x.ParentPurchaseOrderId == model.DepartmentPurchaseOrderItem[i].ParentPurchaseOrderId && x.ProductInformationId == model.DepartmentPurchaseOrderItem[i].ProductInformationId);

                    objUpdate.ProductInformationId = model.DepartmentPurchaseOrderItem[i].ProductInformationId;
                    objUpdate.ItemCode = model.DepartmentPurchaseOrderItem[i].ProductCode;
                    objUpdate.Quantity = model.DepartmentPurchaseOrderItem[i].Quantity.HasValue ? model.DepartmentPurchaseOrderItem[i].Quantity.Value : 0;
                    objUpdate.UnitPrice = model.DepartmentPurchaseOrderItem[i].UnitPrice.HasValue ? model.DepartmentPurchaseOrderItem[i].UnitPrice.Value : 0;
                    objUpdate.Amount = model.DepartmentPurchaseOrderItem[i].Amount.HasValue ? model.DepartmentPurchaseOrderItem[i].Amount.Value : 0;
                    objUpdate.DiscountAmount = model.DepartmentPurchaseOrderItem[i].DiscountAmount.HasValue ? model.DepartmentPurchaseOrderItem[i].DiscountAmount.Value : 0;
                    objUpdate.FreeQuantity = model.DepartmentPurchaseOrderItem[i].FreeQuantity.HasValue ? model.DepartmentPurchaseOrderItem[i].FreeQuantity : 0;
                    objUpdate.GST = model.DepartmentPurchaseOrderItem[i].GST.HasValue ? model.DepartmentPurchaseOrderItem[i].GST.Value : 0;
                    objUpdate.SGST = model.DepartmentPurchaseOrderItem[i].SGST.HasValue ? model.DepartmentPurchaseOrderItem[i].SGST.Value : 0;
                    objUpdate.CGST = model.DepartmentPurchaseOrderItem[i].CGST.HasValue ? model.DepartmentPurchaseOrderItem[i].CGST.Value : 0;

                    objUpdate.MRP = model.DepartmentPurchaseOrderItem[i].MRP.HasValue ? model.DepartmentPurchaseOrderItem[i].MRP.Value : 0;
                    objUpdate.BatchNo = model.DepartmentPurchaseOrderItem[i].BatchNo;
                    objUpdate.Expiry = model.DepartmentPurchaseOrderItem[i].ExpiryDate;

                    _context.SaveChanges();

                    var p = _context.Tb_ProductInformation.Where(x => x.ProductInformationId == model.DepartmentPurchaseOrderItem[i].ProductInformationId).FirstOrDefault();
                    if (p.Tax == null && p.Cgst == null && p.Sgst == null)
                    {
                        p.Tax = model.DepartmentPurchaseOrderItem[i].GST.Value.ToString() + "%";
                        p.Cgst = model.DepartmentPurchaseOrderItem[i].CGST.Value.ToString() + "%";
                        p.Sgst = model.DepartmentPurchaseOrderItem[i].SGST.Value.ToString() + "%";
                        _context.Tb_ProductInformation.Update(p);
                        _context.SaveChanges();
                    }
                    else
                    {
                        var gst = p.Tax?.Replace("%", "") ?? "0";
                        var cgst = p.Cgst?.Replace("%", "") ?? "0";
                        var sgst = p.Sgst?.Replace("%", "") ?? "0";
                        var IsChanging = false;

                        if (model.DepartmentPurchaseOrderItem[i].GST.HasValue && gst == model.DepartmentPurchaseOrderItem[i].GST.Value.ToString())
                        {
                            IsChanging = true;
                            p.Tax = model.DepartmentPurchaseOrderItem[i].GST.Value.ToString() + "%";
                        }

                        if (model.DepartmentPurchaseOrderItem[i].CGST.HasValue && cgst == model.DepartmentPurchaseOrderItem[i].CGST.Value.ToString())
                        {
                            IsChanging = true;
                            p.Cgst = model.DepartmentPurchaseOrderItem[i].CGST.Value.ToString() + "%";
                        }

                        if (model.DepartmentPurchaseOrderItem[i].SGST.HasValue && sgst == model.DepartmentPurchaseOrderItem[i].SGST.Value.ToString())
                        {
                            IsChanging = true;
                            p.Sgst = model.DepartmentPurchaseOrderItem[i].SGST.Value.ToString() + "%";
                        }

                        if (IsChanging)
                        {
                            _context.Tb_ProductInformation.Update(p);
                            _context.SaveChanges();
                        }

                    }

                }

                return Json("Purchase Order received Updated Successfully!");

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
                var model = new DepartmentPurchaseOrderModel();
                var data = _context.Tb_DepartmentPurchaseOrderDetails.FirstOrDefault(x => x.PurchaseOrderId == Id);
                var SupplyInfo = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == data.SupplyInformationId);
                model.PurchaseOrderId = data.PurchaseOrderId;
                model.PONo = data.PONo;
                model.SupplyInformationId = data.SupplyInformationId;
                model.SupplierCode = data.Tb_SupplyInformation.SupplierCode;
                model.SupplierName = data.Tb_SupplyInformation.SupplierName;

                model.Address = SupplyInfo.Address;
                model.AadharNumber = "";
                model.BillNo = String.IsNullOrEmpty(data.BillNo) ? "" : "";
                model.CGST = (double)data.GSTAmount;
                model.CreatedBy = data.CreatedBy;
                model.CreatedDate = data.CreatedDate;
                model.DepartmentName = _context.Department.FirstOrDefault(x => x.Id == data.DepartmentId).Name;
                model.DepartmentId = data.DepartmentId;



                // model.PODate = ConvertToDateTimeFormat(model.PODate.ToShortDateString());


                model.PODate = data.PODate;
                model.DeliveryDate = data.DeliveryDate;
                model.Description = data.Description;
                model.GrandTotal = 0;
                model.GrandTotal = 0;
                model.TotalAmount = 0;

                model.LastModifiedBy = data.LastModifiedBy;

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

                if (model.DepartmentPurchaseOrderItem.Count == 0)
                {
                    DepartmentPurchaseOrderItem purchaseOrder = new DepartmentPurchaseOrderItem();

                    purchaseOrder.PurchaseOrderItemId = 0;
                    purchaseOrder.PurchaseOrderId = 0;
                    purchaseOrder.ProductInformationId = 0;
                    purchaseOrder.ProductCode = "";
                    purchaseOrder.ProductName = "";
                    purchaseOrder.ItemCode = "";
                    purchaseOrder.Quantity = 0;
                    purchaseOrder.FreeQuantity = 0;
                    purchaseOrder.UnitPrice = 0;
                    purchaseOrder.DiscountAmount = 0;
                    purchaseOrder.Amount = 0;
                    purchaseOrder.GST = 0;
                    purchaseOrder.SGST = 0;
                    purchaseOrder.CGST = 0;
                    purchaseOrder.ActualQuantity = 0;
                    purchaseOrder.BatchNo = "";
                    purchaseOrder.Expiry = DateTime.Now;
                    purchaseOrder.MRP = 0;
                    purchaseOrder.ManufactureId = "";
                    purchaseOrder.ProductTypeId = 0;
                    purchaseOrder.ProductTypeName = "";
                    purchaseOrder.ManufactureName = "";
                    purchaseOrder.ProductQtyId = 0;
                    purchaseOrder.ProductQty = "";

                    //if (model.billno.length != 0)
                    //{
                    purchaseOrder.Tb_ProductBillDataList = new List<Tb_ProductBillDataList>();
                    purchaseOrder.Tb_ProductBillDataList = (from x in _context.Tb_ProductBillDataList
                                                            where x.ProductListId == purchaseOrder.ProductQtyId
                                                            select new Tb_ProductBillDataList
                                                            {
                                                                ProductDataId = 0,
                                                                ProductListName = ""
                                                            }).ToList();
                    if (purchaseOrder.Tb_ProductBillDataList.Count == 0)
                    {
                        Tb_ProductBillDataList tb_ProductBillDataList = new Tb_ProductBillDataList();
                        tb_ProductBillDataList.ProductDataId = 0;
                        tb_ProductBillDataList.ProductListId = 0;
                        tb_ProductBillDataList.ProductListName = "";

                        tb_ProductBillDataList.Tb_ProductBillDatas = new Tb_ProductBillData();

                        tb_ProductBillDataList.Tb_ProductBillDatas = (from x in _context.Tb_ProductBillData
                                                                      where x.ProductDataId == tb_ProductBillDataList.ProductDataId
                                                                      select new Tb_ProductBillData
                                                                      {
                                                                          ProductDataId = 0,
                                                                          ProductDataName = ""
                                                                      }).FirstOrDefault();

                        if (tb_ProductBillDataList.Tb_ProductBillDatas == null)
                        {

                            tb_ProductBillDataList.Tb_ProductBillDatas = new Tb_ProductBillData();
                            tb_ProductBillDataList.Tb_ProductBillDatas.ProductDataId = 0;
                            tb_ProductBillDataList.Tb_ProductBillDatas.ProductDataName = "";
                        }

                        purchaseOrder.Tb_ProductBillDataList.Add(tb_ProductBillDataList);
                    }
                    //}

                    model.DepartmentPurchaseOrderItem.Add(purchaseOrder);
                }


                model.GSTNumber = "";
                model.LastModifiedBy = "";
                model.CGST = 0;
                model.SupplyInformation = SupplyInfo;
                model.SGST = 0;
                model.Telephone = "";


                string header = "Uhid:" + model.PONo;
                var CustomSwitches = $" --header-spacing 10 --header-html \"{Url.Action("PrintHeader", "PurchaseOrder", new { Id = Id }, "https")}\" --footer-html \"{Url.Action("PrintFooter", "PurchaseOrder", new { area = "" }, "https")}\"" + " --footer-line --footer-font-size \"12\" --footer-spacing 7 --footer-font-name \"Segoe UI\"";

                return new Rotativa.AspNetCore.ViewAsPdf("PrintLabReport", model)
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
                return null;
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

        [HttpPost]
        public JsonResult AutoCompletePONo(string prefix)
        {
            //model.Description = DateTime.Now.ToString("yyyy-MM-dd");

            var poData = (from m in _context.Tb_DepartmentPurchaseOrderDetails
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

        public void GetPermissionsForCurrentUser(bool IsPurchaseReport)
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

                    if (IsPurchaseReport)
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Pharmacy Reports") && x.SubModuleName.Equals("Purchase")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Pharmacy Reports") && x.SubModuleName.Equals("PurchaseConsolidate")).FirstOrDefault();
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
        public ActionResult PharmacyPOCSReport()
        {
            GetPermissionsForCurrentUser(false);
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            var result = (from P in _context.Tb_PurchaseOrderDetails
                          join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                          join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                          select new PurchaseOrderReportModel
                          {
                              PartyName = Si.SupplierName,
                              BillNo = P.BillNo,
                              Gross = P.GrandTotal,
                              DiscountAmount = Po.DiscountAmount,
                              GST = Po.GST,
                              CGST = Po.CGST,
                              SGST = Po.SGST,
                              TotalAmount = P.TotalAmount,
                              CreatedDate = P.DeliveryDate
                          }).ToList();

            return View(result);
        }
        public ActionResult PharmacyPOReport(int page = 1, int pageSize = 10)
        {
            GetPermissionsForCurrentUser(true);
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            var result = (from P in _context.Tb_PurchaseOrderDetails
                          join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                          join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                          where (Po.Expiry != null)
                          && Po.BatchNo != null && (P.PODate >= DateTime.Now.AddYears(1) || P.PODate <= DateTime.Now)

                          select new PurchaseOrderReportModel
                          {
                              PartyName = Si.SupplierName,
                              BillNo = P.BillNo,
                              Gross = P.GrandTotal,
                              DiscountAmount = Po.DiscountAmount,
                              GST = Po.GST,
                              CGST = Po.CGST,
                              SGST = Po.SGST,
                              TotalAmount = Po.Amount,
                              CreatedDate = P.DeliveryDate,
                              ExpiryDate = Po.Expiry,
                              BatchNo = Po.BatchNo
                          }).ToList();

            var paginatedData = result.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var totalItems = result.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var viewModel = new CuraHMS.Data.Models.ViewModels.PurchaseOrderReportViewModel
            {
                Data = paginatedData,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        public JsonResult GetPOReportDetails(DateTime FromDate, DateTime ToDate, string status)
        {
            //var objData = _context.Tb_PurchaseOrderDetails.Where(x => x.CreatedDate >= FromDate && x.CreatedDate <= ToDate).ToList();
            //var objData = (from m in _context.Tb_PurchaseOrderDetails
            //               where m.PODate >= FromDate && m.PODate <= ToDate
            //               select new PurchaseOrderModel
            //               {
            //                   BillNo = m.BillNo,
            //                   SupplierName = m.Tb_SupplyInformation.SupplierName,
            //                   TotalAmount = m.TotalAmount,
            //                   DiscountAmount = m.DiscountAmount,
            //                   GSTAmount = m.GSTAmount,
            //                   SGST = m.GSTAmount / 2,
            //                   CGST = m.GSTAmount / 2,
            //                   GrandTotal = m.GrandTotal,
            //               }).ToList();
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";

            int year = FromDate.Year;
            DateTime fDate;
            if (year == 1)
                fDate = DateTime.Now.AddYears(-1);
            else
                fDate = FromDate;

            year = ToDate.Year;
            DateTime tDate;
            if (year == 1)
                tDate = DateTime.Now;
            else
                tDate = ToDate.AddDays(1);

            //var result = PharmacyPOData(FromDate, ToDate);
            var result = (from P in _context.Tb_PurchaseOrderDetails
                          join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                          join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                          //where (String.IsNullOrEmpty(FromDate.ToString()) || P.DeliveryDate >= FromDate)
                          //&& (String.IsNullOrEmpty(ToDate.ToString()) || P.DeliveryDate <= ToDate)
                          where P.PODate >= fDate
                          && P.PODate >= tDate
                          select new PurchaseOrderReportModel
                          {
                              purchaseOrderID = P.PurchaseOrderId,
                              PartyName = Si.SupplierName,
                              BillNo = P.BillNo == null ? "" : P.BillNo,
                              Gross = P.GrandTotal,
                              DiscountAmount = Po.DiscountAmount,
                              GST = Po.GST == null ? 0 : Po.GST,
                              CGST = Po.CGST == null ? 0 : Po.CGST,
                              SGST = Po.SGST == null ? 0 : Po.SGST,
                              TotalAmount = P.TotalAmount,
                              CreatedDate = P.DeliveryDate,
                              ReportType = "POC",
                              BatchNo = Po.BatchNo,
                              ExpiryDate = Po.Expiry
                          }).ToList();

            if (status.ToLower().Contains("created and processed"))
            {

                result = (from r in result
                          where r.ExpiryDate != null && r.BatchNo != null
                          select new PurchaseOrderReportModel
                          {
                              purchaseOrderID = r.purchaseOrderID,
                              PartyName = r.SupplierName,
                              BillNo = r.BillNo == null ? "" : r.BillNo,
                              Gross = r.Gross,
                              DiscountAmount = r.DiscountAmount,
                              GST = r.GST == null ? 0 : r.GST,
                              CGST = r.CGST == null ? 0 : r.CGST,
                              SGST = r.SGST == null ? 0 : r.SGST,
                              TotalAmount = r.TotalAmount,
                              CreatedDate = r.CreatedDate,
                              ReportType = "POC"
                          }).ToList();
            }
            else if (status.ToLower().Contains("created and completed"))
            {
                result = (from r in result
                          where r.ExpiryDate != null && r.BatchNo != null
                          select new PurchaseOrderReportModel
                          {
                              purchaseOrderID = r.purchaseOrderID,
                              PartyName = r.SupplierName,
                              BillNo = r.BillNo == null ? "" : r.BillNo,
                              Gross = r.Gross,
                              DiscountAmount = r.DiscountAmount,
                              GST = r.GST == null ? 0 : r.GST,
                              CGST = r.CGST == null ? 0 : r.CGST,
                              SGST = r.SGST == null ? 0 : r.SGST,
                              TotalAmount = r.TotalAmount,
                              CreatedDate = r.CreatedDate,
                              ReportType = "POC"
                          }).ToList();
            }
            return Json(result);
        }

        public PharmacyPOPdfModel PharmacyPOData(DateTime FromDate, DateTime ToDate)
        {
            var model = new PharmacyPOPdfModel();
            var result = new List<PurchaseOrderModel>();

            model.FromDate = FromDate.ToString("dd/MM/yyyy");
            model.ToDate = ToDate.ToString("dd/MM/yyyy");
            if (FromDate.ToString() != "01/01/0001 12:00:00 AM" && ToDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = (from P in _context.Tb_PurchaseOrderDetails
                          join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                          join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                          where P.DeliveryDate >= FromDate && P.DeliveryDate <= ToDate
                          select new PurchaseOrderModel
                          {
                              SupplierName = Si.SupplierName,
                              BillNo = P.BillNo == null ? "" : P.BillNo,
                              GrandTotal = P.GrandTotal == null ? 0 : (Decimal)P.GrandTotal,
                              DiscountAmount = Po.DiscountAmount == null ? 0 : (Decimal)Po.DiscountAmount,
                              GSTAmount = Po.GST == null ? 0 : (double)Po.GST,
                              CGST = Po.CGST == null ? 0 : (Double)Po.CGST,
                              SGST = Po.SGST == null ? 0 : (Double)Po.SGST,
                              TotalAmount = P.TotalAmount,
                          }).ToList();
            }
            else if (ToDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = (from P in _context.Tb_PurchaseOrderDetails
                          join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                          join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                          where P.DeliveryDate <= ToDate
                          select new PurchaseOrderModel
                          {
                              SupplierName = Si.SupplierName,
                              BillNo = P.BillNo == null ? "" : P.BillNo,
                              GrandTotal = P.GrandTotal == null ? 0 : (Decimal)P.GrandTotal,
                              DiscountAmount = Po.DiscountAmount == null ? 0 : (Decimal)Po.DiscountAmount,
                              GSTAmount = Po.GST == null ? 0 : (double)Po.GST,
                              CGST = Po.CGST == null ? 0 : (Double)Po.CGST,
                              SGST = Po.SGST == null ? 0 : (Double)Po.SGST,
                              TotalAmount = P.TotalAmount,
                          }).ToList();
            }
            if (FromDate.ToString() != "01/01/0001 12:00:00 AM")
            {
                result = (from P in _context.Tb_PurchaseOrderDetails
                          join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                          join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                          where P.DeliveryDate >= FromDate
                          select new PurchaseOrderModel
                          {
                              SupplierName = Si.SupplierName,
                              BillNo = P.BillNo == null ? "" : P.BillNo,
                              GrandTotal = P.GrandTotal == null ? 0 : (Decimal)P.GrandTotal,
                              DiscountAmount = Po.DiscountAmount == null ? 0 : (Decimal)Po.DiscountAmount,
                              GSTAmount = Po.GST == null ? 0 : (double)Po.GST,
                              CGST = Po.CGST == null ? 0 : (Double)Po.CGST,
                              SGST = Po.SGST == null ? 0 : (Double)Po.SGST,
                              TotalAmount = P.TotalAmount,
                          }).ToList();
            }
            else
            {
                result = (from P in _context.Tb_PurchaseOrderDetails
                          join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                          join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                          select new PurchaseOrderModel
                          {
                              SupplierName = Si.SupplierName,
                              BillNo = P.BillNo,
                              GrandTotal = P.GrandTotal == null ? 0 : P.GrandTotal,
                              DiscountAmount = Po.DiscountAmount == null ? 0 : (Decimal)Po.DiscountAmount,
                              GSTAmount = Po.GST == null ? 0 : (double)Po.GST,
                              CGST = Po.CGST == null ? 0 : (Double)Po.CGST,
                              SGST = Po.SGST == null ? 0 : (Double)Po.SGST,
                              TotalAmount = P.TotalAmount == null ? 0 : (Decimal)P.TotalAmount,

                          }).ToList();
            }


            double? gst = 0;
            double? cgst = 0;
            double? sgst = 0;
            decimal? total = 0;
            decimal? grandtotal = 0;
            decimal? DiscountAmount = 0;

            for (int i = 0; i < result.Count(); i++)
            {
                gst = gst + (Double)result[i].GSTAmount;
                cgst = cgst + result[i].CGST;
                sgst = sgst + result[i].SGST;
                total = total + result[i].TotalAmount;
                DiscountAmount = DiscountAmount + result[i].DiscountAmount;
                grandtotal = grandtotal + result[i].GrandTotal;
            }
            model.GSTAmount = gst;
            model.SGST = sgst;
            model.CGST = cgst;
            model.GrandTotal = grandtotal;
            model.DiscountAmount = DiscountAmount;
            model.TotalAmount = total;
            model.PurchaseOrderModel = result;
            //modelList.Add(model);
            return model;
        }

        public IActionResult PharmacyPOPDF(DateTime FromDate, DateTime ToDate)
        {
            var model = PharmacyPOData(FromDate, ToDate);

            return new Rotativa.AspNetCore.ViewAsPdf("PharmacyPOPDF", model)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };

        }

        public IActionResult PharmacyPOExcel(DateTime FromDate, DateTime ToDate, string ReportType)
        {
            double? gst = 0;
            double? cgst = 0;
            double? sgst = 0;
            decimal? total = 0;
            decimal? grandtotal = 0;
            decimal? DiscountAmount = 0;
            string ReportName = "";
            var model = new PharmacyPOPdfModel();
            var result = new List<PurchaseOrderModel>();
            try
            {
                model.FromDate = FromDate.ToString("dd/MM/yyyy");
                model.ToDate = ToDate.ToString("dd/MM/yyyy");
                DataTable dt = new DataTable("Grid");

                if (ReportType == "PO")
                {
                    ReportName = "Purchase Report";
                    if (FromDate.ToString() != "01/01/0001 12:00:00 AM" && ToDate.ToString() != "01/01/0001 12:00:00 AM")
                    {
                        result = (from P in _context.Tb_PurchaseOrderDetails
                                  join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                                  join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                                  where P.DeliveryDate >= FromDate && P.DeliveryDate <= ToDate
                                  select new PurchaseOrderModel
                                  {
                                      SupplierName = Si.SupplierName,
                                      BillNo = P.BillNo,
                                      GrandTotal = P.GrandTotal,
                                      DiscountAmount = (Decimal)Po.DiscountAmount,
                                      GSTAmount = (double)Po.GST,
                                      CGST = Po.CGST,
                                      SGST = Po.SGST,
                                      TotalAmount = P.TotalAmount,
                                  }).ToList();
                    }
                    else
                    {
                        result = (from P in _context.Tb_PurchaseOrderDetails
                                  join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                                  join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                                  select new PurchaseOrderModel
                                  {
                                      SupplierName = Si.SupplierName,
                                      BillNo = P.BillNo,
                                      GrandTotal = P.GrandTotal == null ? 0 : P.GrandTotal,
                                      DiscountAmount = Po.DiscountAmount == null ? 0 : (Decimal)Po.DiscountAmount,
                                      GSTAmount = Po.GST == null ? 0 : (double)Po.GST,
                                      CGST = Po.CGST == null ? 0 : (double)Po.CGST,
                                      SGST = Po.SGST == null ? 0 : (double)Po.SGST,
                                      TotalAmount = P.TotalAmount == null ? 0 : (Decimal)P.TotalAmount,
                                  }).ToList();
                    }

                    for (int i = 0; i < result.Count(); i++)
                    {
                        gst = gst + result[i].GSTAmount;
                        cgst = cgst + result[i].CGST;
                        sgst = sgst + result[i].SGST;
                        total = total + result[i].TotalAmount;
                        DiscountAmount = DiscountAmount + result[i].DiscountAmount;
                        grandtotal = grandtotal + result[i].GrandTotal;
                    }
                    model.GSTAmount = gst;
                    model.SGST = sgst;
                    model.CGST = cgst;
                    model.GrandTotal = grandtotal;
                    model.DiscountAmount = DiscountAmount;
                    model.TotalAmount = total;
                    model.PurchaseOrderModel = result;

                    List<DataColumn> col = new List<DataColumn>()
                {
                     new DataColumn("Sr.No"),
                     new DataColumn("Bill No"),
                     new DataColumn("Party Name"),
                     new DataColumn("Gross"),
                     new DataColumn("Discount Amount"),
                     new DataColumn("IGST"),
                     new DataColumn("CGST"),
                     new DataColumn("SGST"),
                     new DataColumn("Total")
                };
                    dt.Columns.AddRange(col.ToArray());
                }
                else if (ReportType == "POC")
                {
                    ReportName = "Purchase Consolidate Report";
                    if (FromDate.ToString() != "01/01/0001 12:00:00 AM" && ToDate.ToString() != "01/01/0001 12:00:00 AM")
                    {
                        result = (from P in _context.Tb_PurchaseOrderDetails
                                  join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                                  join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                                  where P.DeliveryDate >= FromDate && P.DeliveryDate <= ToDate
                                  select new PurchaseOrderModel
                                  {
                                      GrandTotal = P.GrandTotal,
                                      DiscountAmount = (Decimal)Po.DiscountAmount,
                                      GSTAmount = (double)(Po.GST == null ? 0 : Po.GST),
                                      CGST = Po.CGST == null ? 0 : (double)Po.CGST,
                                      SGST = Po.SGST == null ? 0 : (double)Po.SGST,
                                      TotalAmount = P.TotalAmount,
                                  }).ToList();
                    }
                    else
                    {
                        result = (from P in _context.Tb_PurchaseOrderDetails
                                  join Po in _context.Tb_PurchaseOrderItemDetails on P.PurchaseOrderId equals Po.PurchaseOrderId
                                  join Si in _context.Tb_SupplyInformation on P.SupplyInformationId equals Si.SupplyInformationId
                                  select new PurchaseOrderModel
                                  {
                                      GrandTotal = P.GrandTotal == null ? 0 : P.GrandTotal,
                                      DiscountAmount = Po.DiscountAmount == null ? 0 : (Decimal)Po.DiscountAmount,
                                      GSTAmount = Po.GST == null ? 0 : (double)Po.GST,
                                      CGST = Po.CGST == null ? 0 : (double)Po.CGST,
                                      SGST = Po.SGST == null ? 0 : (double)Po.SGST,
                                      TotalAmount = P.TotalAmount == null ? 0 : (Decimal)P.TotalAmount,
                                  }).ToList();
                    }

                    for (int i = 0; i < result.Count(); i++)
                    {
                        gst = gst + result[i].GSTAmount;
                        cgst = cgst + result[i].CGST;
                        sgst = sgst + result[i].SGST;
                        total = total + result[i].TotalAmount;
                        DiscountAmount = DiscountAmount + result[i].DiscountAmount;
                        grandtotal = grandtotal + result[i].GrandTotal;
                    }
                    model.GSTAmount = gst;
                    model.SGST = sgst;
                    model.CGST = cgst;
                    model.GrandTotal = grandtotal;
                    model.DiscountAmount = DiscountAmount;
                    model.TotalAmount = total;
                    model.PurchaseOrderModel = result;


                    List<DataColumn> col = new List<DataColumn>()
                {
                     new DataColumn("Sr.No",typeof(int)),
                     new DataColumn("Gross",typeof(decimal)),
                     new DataColumn("Discount Amount",typeof(decimal)),
                     new DataColumn("IGST",typeof(decimal)),
                     new DataColumn("CGST",typeof(decimal)),
                     new DataColumn("SGST",typeof(decimal)),
                     new DataColumn("Total",typeof(decimal))
                };
                    dt.Columns.AddRange(col.ToArray());

                }

                for (int i = 0; i < result.Count(); i++)
                {
                    dt.Rows.Add(i + 1,
                                result[i].TotalAmount,
                                result[i].DiscountAmount,
                                result[i].GSTAmount,
                                result[i].SGST,
                                result[i].CGST,
                                result[i].GrandTotal
                                );
                }
                //dt.Rows.Add("Total", total, DiscountAmount, gst, cgst, sgst, grandtotal);
                DataRow r = dt.NewRow();
                r[1] = total;
                r[2] = DiscountAmount;
                r[3] = gst;
                r[4] = cgst;
                r[5] = sgst;
                r[6] = grandtotal;
                dt.Rows.Add(r);


                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt);
                    wb.Worksheet(1).Columns().AdjustToContents();
                    wb.Worksheet(1).Rows().AdjustToContents();
                    wb.Worksheet(1).Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ReportName + ".xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }




        public IActionResult PharmacyPOCSPDF(DateTime FromDate, DateTime ToDate)
        {
            //var model = new PharmacyPOPdfModel();
            //var data = _context.Tb_PurchaseOrderDetails.Where(x => x.PODate >= FromDate && x.PODate <= ToDate).ToList();
            //var ids = data.Select(x => x.PurchaseOrderId);
            //model.TotalAmount = data.Sum(x => x.TotalAmount);
            //model.DiscountAmount = data.Sum(x => x.DiscountAmount);
            //decimal gst = data.Sum(x => x.GSTAmount);
            ////decimal gst = _context.Tb_PurchaseOrderItemDetails.Where(x => ids.Contains(x.PurchaseOrderId)).Sum(z => z.GST ?? 0);//data.Sum(x => x.GSTAmount);
            //model.GSTAmount = gst;
            //model.SGST = gst / 2;
            //model.CGST = gst / 2;
            //model.GrandTotal = data.Sum(x => x.GrandTotal);
            //model.FromDate = FromDate.ToString("dd/MM/yyyy");
            //model.ToDate = ToDate.ToString("dd/MM/yyyy");

            ////model.PharmacySaleModel = new List<PharmacySaleModel>();
            //model.PurchaseOrderModel = (from m in data
            //                            select new PurchaseOrderModel
            //                            {
            //                                BillNo = m.BillNo,
            //                                SupplierName = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == m.SupplyInformationId).SupplierName,
            //                                TotalAmount = m.TotalAmount,
            //                                DiscountAmount = m.DiscountAmount,
            //                                GSTAmount = m.GSTAmount,
            //                                SGST = m.GSTAmount / 2,
            //                                CGST = m.GSTAmount / 2,
            //                                GrandTotal = m.GrandTotal,
            //                            }).ToList();


            ////modelList.Add(model);
            ///
            var model = PharmacyPOData(FromDate, ToDate);

            return new Rotativa.AspNetCore.ViewAsPdf("PharmacyPOCSPDF", model)
            {
                //CustomSwitches = CustomSwitches
                CustomSwitches =
            "--footer-center \"  Created Date: " +
          DateTime.Now.Date.ToString("dd/MM/yyyy") + "  Page: [page]/[toPage]\"" +
          " --footer-line --footer-font-size \"12\" --footer-spacing 1 --footer-font-name \"Segoe UI\""
            };

        }



    }
}