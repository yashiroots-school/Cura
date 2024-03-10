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

namespace Cura.HMS.Controllers
{
    public class SupplyInformationController : BaseHMSController
    {
        private readonly CuraDbContext _context;

        public SupplyInformationController(CuraDbContext context)
        {
            _context = context;
        }



        public IActionResult ManageSupplyInfo()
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

                //         public long SupplyInformationId { get; set; }
                //public string SupplierCode { get; set; }
                //public string SupplierName { get; set; }
                //public string DealerTypeGS { get; set; }
                //public string GSTNumber { get; set; }
                //public string AadharNumber { get; set; }
                //public string Abbreviation { get; set; }
                //public string Address { get; set; }
                //public string City { get; set; }
                //public string State { get; set; }

                var result = (from m in _context.Tb_SupplyInformation
                              select new
                              {
                                  supplyInformationId = m.SupplyInformationId,
                                  supplierCode = m.SupplierCode,
                                  supplierName = m.SupplierName,
                                  address = m.Address == null ? "" : m.Address,
                                  state = m.State,
                                  city = m.City,
                                  contactPerson = m.ContactPerson,
                                  pincode = m.Pincode,
                                  abbreviation = m.Abbreviation
                              }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.supplierCode != null && r.supplierCode.ToUpper().Contains(searchBy.ToUpper()))
                    //|| (r.MfrCode != null && r.MfrCode.ToUpper().Contains(searchBy.ToUpper()))
                    //|| (r.Abbreviation != null && r.Abbreviation.ToUpper().Contains(searchBy.ToUpper()))
                    //|| (r.State != null && r.State.ToUpper().Contains(searchBy.ToUpper()))
                    //|| (r.City != null && r.City.ToUpper().Contains(searchBy.ToUpper()))
                    //|| (r.Address != null && r.Address.ToUpper().Contains(searchBy.ToUpper()))
                    ).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  supplyInformationId = m.supplyInformationId,
                                  supplierCode = m.supplierCode,
                                  supplierName = m.supplierName,
                                  address = m.address,
                                  state = m.state,
                                  city = m.city,
                                  //contactPerson = m.ContactPerson,
                                  //pincode = m.Pincode,
                                  //abbreviation = m.Abbreviation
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


        public IActionResult Create()
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View();
        }
        public ActionResult Edit(int id)
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                var data = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == id);
                return View(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ActionResult View(int id)
        {
            try
            {
                var data = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == id);
                return View(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public JsonResult SaveData(Tb_SupplyInformation Tb_SupplyInformation)
        {
            try
            {
                if (Tb_SupplyInformation.SupplyInformationId == 0)
                {
                    var obj = new Tb_SupplyInformation();
                    //obj.SupplyInformationId = Tb_SupplyInformation.SupplyInformationId;
                    obj.SupplierCode = Tb_SupplyInformation.SupplierCode;
                    obj.SupplierName = Tb_SupplyInformation.SupplierName;
                    obj.DealerTypeGS = Tb_SupplyInformation.DealerTypeGS;
                    obj.GSTNumber = Tb_SupplyInformation.GSTNumber;
                    obj.AadharNumber = Tb_SupplyInformation.AadharNumber;
                    obj.Abbreviation = Tb_SupplyInformation.Abbreviation;
                    obj.Address = Tb_SupplyInformation.Address;
                    obj.City = Tb_SupplyInformation.City;
                    obj.State = Tb_SupplyInformation.State;
                    obj.Pincode = Tb_SupplyInformation.Pincode;
                    obj.SupplierCategoryCode = Tb_SupplyInformation.SupplierCategoryCode;
                    obj.Transport = Tb_SupplyInformation.Transport;
                    obj.Telephone = Tb_SupplyInformation.Telephone;
                    obj.ReturnMode = Tb_SupplyInformation.ReturnMode;
                    obj.LessPercentage = Tb_SupplyInformation.LessPercentage;
                    obj.SupplierTolerance = Tb_SupplyInformation.SupplierTolerance;
                    obj.ReturnAdjustment = Tb_SupplyInformation.ReturnAdjustment;
                    obj.ExpiryDamageRateMode = Tb_SupplyInformation.ExpiryDamageRateMode;
                    obj.PurchaseLocationofExiseDuty = Tb_SupplyInformation.PurchaseLocationofExiseDuty;
                    obj.MrpToleranceAmt = Tb_SupplyInformation.MrpToleranceAmt;
                    obj.MarginwithCST = Tb_SupplyInformation.MarginwithCST;
                    obj.MrpNegativeToleranceAmt = Tb_SupplyInformation.MrpNegativeToleranceAmt;
                    obj.CSTComputation = Tb_SupplyInformation.CSTComputation;
                    obj.ProductDiscAffectsMargin = Tb_SupplyInformation.ProductDiscAffectsMargin;
                    obj.ContactPerson = Tb_SupplyInformation.ContactPerson;


                    _context.Tb_SupplyInformation.Add(obj);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == Tb_SupplyInformation.SupplyInformationId);

                    //obj.SupplyInformationId = Tb_SupplyInformation.SupplyInformationId;
                    obj.SupplierCode = Tb_SupplyInformation.SupplierCode;
                    obj.SupplierName = Tb_SupplyInformation.SupplierName;
                    obj.DealerTypeGS = Tb_SupplyInformation.DealerTypeGS;
                    obj.GSTNumber = Tb_SupplyInformation.GSTNumber;
                    obj.AadharNumber = Tb_SupplyInformation.AadharNumber;
                    obj.Abbreviation = Tb_SupplyInformation.Abbreviation;
                    obj.Address = Tb_SupplyInformation.Address;
                    obj.City = Tb_SupplyInformation.City;
                    obj.State = Tb_SupplyInformation.State;
                    obj.Pincode = Tb_SupplyInformation.Pincode;
                    obj.SupplierCategoryCode = Tb_SupplyInformation.SupplierCategoryCode;
                    obj.Transport = Tb_SupplyInformation.Transport;
                    obj.Telephone = Tb_SupplyInformation.Telephone;
                    obj.ReturnMode = Tb_SupplyInformation.ReturnMode;
                    obj.LessPercentage = Tb_SupplyInformation.LessPercentage;
                    obj.SupplierTolerance = Tb_SupplyInformation.SupplierTolerance;
                    obj.ReturnAdjustment = Tb_SupplyInformation.ReturnAdjustment;
                    obj.ExpiryDamageRateMode = Tb_SupplyInformation.ExpiryDamageRateMode;
                    obj.PurchaseLocationofExiseDuty = Tb_SupplyInformation.PurchaseLocationofExiseDuty;
                    obj.MrpToleranceAmt = Tb_SupplyInformation.MrpToleranceAmt;
                    obj.MarginwithCST = Tb_SupplyInformation.MarginwithCST;
                    obj.MrpNegativeToleranceAmt = Tb_SupplyInformation.MrpNegativeToleranceAmt;
                    obj.CSTComputation = Tb_SupplyInformation.CSTComputation;
                    obj.ProductDiscAffectsMargin = Tb_SupplyInformation.ProductDiscAffectsMargin;
                    obj.ContactPerson = Tb_SupplyInformation.ContactPerson;
                    obj.Prefix= Tb_SupplyInformation.SupplierCode;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        public JsonResult GetEdit(long SupplyInformationId)
        {
            try
            {
                var objData = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == SupplyInformationId);
                return Json(objData);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


        public JsonResult Delete(long SupplyInformationId)
        {
            try
            {
                var objData = _context.Tb_SupplyInformation.FirstOrDefault(x => x.SupplyInformationId == SupplyInformationId);

                _context.Tb_SupplyInformation.Remove(objData);
                _context.SaveChanges();
                return Json("Deleted successfully!");
            }
            catch (Exception ex)
            {
                return Json("Deleted error!`");
            }
        }

    }
}