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
using Cura.HMS.Models;
using Microsoft.AspNetCore.Identity;

namespace Cura.HMS.Controllers
{

    public class ProductInformationController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public ProductInformationController(CuraDbContext context, UserManager<ApplicationUser> userManager)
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

                    IsCreate = Permission.Where(x => x.ModuleName.Equals("Pharmacy") && x.SubModuleName.Equals("PharmacyMaster")).Select(x => x.Create).FirstOrDefault();
                }

                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
            }
            catch (Exception ex)
            {
                //return Json("");
            }
        }
        public IActionResult ProductInfo()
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

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters)
        {
            try
            {
                //var loginUserId = GetCurrentUserId(_userManager);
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

                var result = (from m in _context.Tb_ProductInformation
                              select new
                              {
                                  productInformationId = m.ProductInformationId,
                                  productCode = m.ProductCode,
                                  productName = m.ProductName,
                                  hnsCode = m.HNSCode,
                                  tax = m.Tax,

                              }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.productCode != null && r.productCode.ToUpper().Contains(searchBy.ToUpper())) ||
                     r.productName.ToLower().Contains(searchBy.ToLower())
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
                                  productInformationId = m.productInformationId,
                                  productCode = m.productCode,
                                  productName = m.productName,
                                  hnsCode = m.hnsCode,
                                  tax = m.tax,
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

               var products = _context.Tb_ProductType.Select(x => new ProductTypModel()
                {
                    ProductId = x.ProductId,
                     ProductType = x.ProductType

                }).ToList();
                ViewBag.schedule = _context.Tb_Schedules.ToList();

                var no = new Random();
                var test =no.Next(10000,99999);
                ViewBag.No = test;

                var BarCode1 = new Random();
                ViewBag.BarCode = BarCode1.Next(10000, 99999).ToString()+""+ BarCode1.Next(10000, 99999).ToString() + "" + BarCode1.Next(10, 99).ToString();


                return View(products);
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
                ViewBag.Products = _context.Tb_ProductType.Select(x => new ProductTypModel()
                {
                    ProductId = x.ProductId,
                    ProductType = x.ProductType

                }).ToList();
                ViewBag.schedule = _context.Tb_Schedules.ToList();
                ViewBag.IsTopMenu = "false";
                var data = _context.Tb_ProductInformation.FirstOrDefault(x => x.ProductInformationId == id);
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
                var data = _context.Tb_ProductInformation.FirstOrDefault(x => x.ProductInformationId == id);
                return View(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public JsonResult SaveData(Tb_ProductInformation Tb_ProductInformation)
        {
            try
            {
                if (Tb_ProductInformation.ProductInformationId == 0)
                {
                    var obj = new Tb_ProductInformation();
                    //obj.ProductInformationId = Tb_ProductInformation.ProductInformationId;
                    obj.ProductCode = Tb_ProductInformation.ProductCode;
                    obj.ProductName = Tb_ProductInformation.ProductName;
                    obj.HNSCode = Tb_ProductInformation.HNSCode;
                    obj.Tax = Tb_ProductInformation.Tax;
                    obj.Igst = Tb_ProductInformation.Igst;
                    obj.Cgst = Tb_ProductInformation.Cgst;
                    obj.Sgst = Tb_ProductInformation.Sgst;
                    obj.IsTaxinclusive = Tb_ProductInformation.IsTaxinclusive;
                    obj.FullName = Tb_ProductInformation.FullName;
                    obj.Division = Tb_ProductInformation.Division;
                    obj.Supplier = Tb_ProductInformation.Supplier;
                    obj.UnitDesc = Tb_ProductInformation.UnitDesc;
                    obj.Category = Tb_ProductInformation.Category;
                    obj.SubCategory = Tb_ProductInformation.SubCategory;
                    obj.ProductType = Tb_ProductInformation.ProductType;
                    obj.ScheduleCode = Tb_ProductInformation.ScheduleCode;
                    obj.ScheduleType = Tb_ProductInformation.ScheduleType;
                    obj.HSNCode = Tb_ProductInformation.HSNCode;
                    obj.BarCode = Tb_ProductInformation.BarCode;
                    obj.CheckCostInReturn = Tb_ProductInformation.CheckCostInReturn;
                    obj.IsTopProduct = Tb_ProductInformation.IsTopProduct;
                    obj.LooseQtyAsNewBatch = Tb_ProductInformation.LooseQtyAsNewBatch;
                    obj.ProductTpeforTheProduction = Tb_ProductInformation.ProductTpeforTheProduction;
                    obj.AllowSlabBilling = Tb_ProductInformation.AllowSlabBilling;
                    obj.BarCodeDesignDisplayCaption = Tb_ProductInformation.BarCodeDesignDisplayCaption;
                    obj.IndentProductGroup = Tb_ProductInformation.IndentProductGroup;
                    obj.IsMultiBatch = Tb_ProductInformation.IsMultiBatch;
                    obj.MaintainSingleBatch = Tb_ProductInformation.MaintainSingleBatch;
                    obj.MarkUpRate1 = Tb_ProductInformation.MarkUpRate1;
                    obj.MarkDownRate1 = Tb_ProductInformation.MarkDownRate1;
                    obj.MarkUpRate2 = Tb_ProductInformation.MarkUpRate2;
                    obj.SalepriceAndmrpCalcPercent = Tb_ProductInformation.SalepriceAndmrpCalcPercent;
                    obj.MarketDownRate = Tb_ProductInformation.MarketDownRate;
                    obj.TouchscreeName = Tb_ProductInformation.TouchscreeName;
                    obj.AcceptRemarkbill = Tb_ProductInformation.AcceptRemarkbill;
                    obj.IsGiftRemarksproducts = Tb_ProductInformation.IsGiftRemarksproducts;
                    obj.AcceptRangeForSerialNumber = Tb_ProductInformation.AcceptRangeForSerialNumber;
                    obj.OrderType = Tb_ProductInformation.OrderType;
                    obj.ScheduleId = Tb_ProductInformation.ScheduleId;


                    _context.Tb_ProductInformation.Add(obj);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_ProductInformation.FirstOrDefault(x => x.ProductInformationId == Tb_ProductInformation.ProductInformationId);

                    obj.ProductCode = Tb_ProductInformation.ProductCode;
                    obj.ProductName = Tb_ProductInformation.ProductName;
                    obj.HNSCode = Tb_ProductInformation.HNSCode;
                    obj.Tax = Tb_ProductInformation.Tax;
                    obj.Igst = Tb_ProductInformation.Igst;
                    obj.Cgst = Tb_ProductInformation.Cgst;
                    obj.Sgst = Tb_ProductInformation.Sgst;
                    obj.IsTaxinclusive = Tb_ProductInformation.IsTaxinclusive;
                    obj.FullName = Tb_ProductInformation.FullName;
                    obj.Division = Tb_ProductInformation.Division;
                    obj.Supplier = Tb_ProductInformation.Supplier;
                    obj.UnitDesc = Tb_ProductInformation.UnitDesc;
                    obj.Category = Tb_ProductInformation.Category;
                    obj.SubCategory = Tb_ProductInformation.SubCategory;
                    obj.ProductType = Tb_ProductInformation.ProductType;
                    obj.ScheduleCode = Tb_ProductInformation.ScheduleCode;
                    obj.ScheduleType = Tb_ProductInformation.ScheduleType;
                    obj.HSNCode = Tb_ProductInformation.HSNCode;
                    obj.BarCode = Tb_ProductInformation.BarCode;
                    obj.CheckCostInReturn = Tb_ProductInformation.CheckCostInReturn;
                    obj.IsTopProduct = Tb_ProductInformation.IsTopProduct;
                    obj.LooseQtyAsNewBatch = Tb_ProductInformation.LooseQtyAsNewBatch;
                    obj.ProductTpeforTheProduction = Tb_ProductInformation.ProductTpeforTheProduction;
                    obj.AllowSlabBilling = Tb_ProductInformation.AllowSlabBilling;
                    obj.BarCodeDesignDisplayCaption = Tb_ProductInformation.BarCodeDesignDisplayCaption;
                    obj.IndentProductGroup = Tb_ProductInformation.IndentProductGroup;
                    obj.IsMultiBatch = Tb_ProductInformation.IsMultiBatch;
                    obj.MaintainSingleBatch = Tb_ProductInformation.MaintainSingleBatch;
                    obj.MarkUpRate1 = Tb_ProductInformation.MarkUpRate1;
                    obj.MarkDownRate1 = Tb_ProductInformation.MarkDownRate1;
                    obj.MarkUpRate2 = Tb_ProductInformation.MarkUpRate2;
                    obj.SalepriceAndmrpCalcPercent = Tb_ProductInformation.SalepriceAndmrpCalcPercent;
                    obj.MarketDownRate = Tb_ProductInformation.MarketDownRate;
                    obj.TouchscreeName = Tb_ProductInformation.TouchscreeName;
                    obj.AcceptRemarkbill = Tb_ProductInformation.AcceptRemarkbill;
                    obj.IsGiftRemarksproducts = Tb_ProductInformation.IsGiftRemarksproducts;
                    obj.AcceptRangeForSerialNumber = Tb_ProductInformation.AcceptRangeForSerialNumber;
                    obj.OrderType = Tb_ProductInformation.OrderType;
                    obj.ScheduleId = Tb_ProductInformation.ScheduleId;
                    _context.Tb_ProductInformation.Update(obj);
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }




        public JsonResult Delete(long ProductInformationId)
        {
            try
            {
                var objData = _context.Tb_ProductInformation.FirstOrDefault(x => x.ProductInformationId == ProductInformationId);

                _context.Tb_ProductInformation.Remove(objData);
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