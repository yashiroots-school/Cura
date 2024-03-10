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

    public class TaxDetailsController : BaseHMSController
    {
        private readonly CuraDbContext _context;

        public TaxDetailsController(CuraDbContext context)
        {
            _context = context;
        }

        public IActionResult ManageTaxDetails()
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

                var result = (from m in _context.Tb_TaxDetails
                              select new
                              {
                                  taxDetailsId = m.TaxDetailsId,
                                  code = m.Code,
                                  name = m.Name
                              }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.name != null && r.name.ToUpper().Contains(searchBy.ToUpper()))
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
                                  taxDetailsId = m.taxDetailsId,
                                  name = m.name,
                                  code = m.code,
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


         
        public ActionResult GetEdit(int id)
        {
            try
            {
                ViewBag.IsTopMenu = "false";
                var data = _context.Tb_TaxDetails.FirstOrDefault(x => x.TaxDetailsId == id);
                return Json(data);
            }
            catch (Exception ex)
            {

                //throw;
                return Json("");

            }
        }
        
        public JsonResult SaveData(Tb_TaxDetails Tb_TaxDetails)
        {
            try
            {
                if (Tb_TaxDetails.TaxDetailsId == 0)
                {
                    var obj = new Tb_TaxDetails();
                    //obj.TaxDetailsId = Tb_TaxDetails.TaxDetailsId;
                    obj.Code = Tb_TaxDetails.Code;
                    obj.Name = Tb_TaxDetails.Name;

                    _context.Tb_TaxDetails.Add(obj);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_TaxDetails.FirstOrDefault(x => x.TaxDetailsId == Tb_TaxDetails.TaxDetailsId);

                    obj.Code = Tb_TaxDetails.Code;
                    obj.Name = Tb_TaxDetails.Name;
                    
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }




        public JsonResult Delete(long TaxDetailsId)
        {
            try
            {
                var objData = _context.Tb_TaxDetails.FirstOrDefault(x => x.TaxDetailsId == TaxDetailsId);

                _context.Tb_TaxDetails.Remove(objData);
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