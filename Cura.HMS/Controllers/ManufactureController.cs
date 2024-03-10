using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;

namespace Cura.HMS.Controllers
{
    public class ManufactureController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public IHostingEnvironment Environment { get; }

        public ManufactureController(CuraDbContext context)//, IHostingEnvironment _environment)
        {
            _context = context;
            //Environment = _environment;
        }

        public IActionResult Manufacture()
        {
            try
            {
                //ViewBag.Id = "PMH-" + (_context.Tb_Staff.Select(x => x.StaffId).Last() + 1);
                //ViewBag.EducationalQualification = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "EducationalQualification".Trim().ToLower()).ToList();
                ////ViewBag.Page = "Staff";
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View();
        }

        public IActionResult ManageManufacture()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                //ViewBag.IsTopMenu = "false";
                ViewBag.Tb_Manufacture = _context.Tb_Manufacture.ToList();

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
        //public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters, string fromdate, string todate, string department, string designation, string qualification)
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
                
                var result =  (from m in _context.Tb_Manufacture
                                    select new
                                    {
                                        manufactureId = m.ManufactureId,
                                        mfrCode = m.MfrCode,
                                        mfrName = m.MfrName,
                                        address = m.Address ==null?"":m.Address,
                                        state = m.State,
                                        city = m.City,
                                        contactPerson = m.ContactPerson,
                                        pincode = m.Pincode,
                                        abbreviation = m.Abbreviation
                                    }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.mfrName != null && r.mfrName.ToUpper().Contains(searchBy.ToUpper()))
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
                                  manufactureId = m.manufactureId,
                                  mfrCode = m.mfrCode,
                                  mfrName = m.mfrName,
                                  address = m.address ,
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

        public ActionResult Edit(int id)
        {
            try
            {
                var data = _context.Tb_Manufacture.FirstOrDefault(x => x.ManufactureId == id);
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
                var data = _context.Tb_Manufacture.FirstOrDefault(x => x.ManufactureId == id);
                return View(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public JsonResult SaveData(Tb_Manufacture Tb_Manufacture)
        {
            try
            {
                if (Tb_Manufacture.ManufactureId == 0)
                {
                    var obj = new Tb_Manufacture();
                    //obj.ManufactureId = Tb_Manufacture.ManufactureId;
                    obj.MfrCode = Tb_Manufacture.MfrCode;
                    obj.MfrName = Tb_Manufacture.MfrName;
                    obj.Abbreviation = Tb_Manufacture.Abbreviation;
                    obj.City = Tb_Manufacture.City;
                    obj.State = Tb_Manufacture.State;
                    obj.Pincode = Tb_Manufacture.Pincode;
                    obj.Address = Tb_Manufacture.Address;
                    obj.ContactPerson = Tb_Manufacture.ContactPerson;
                    _context.Tb_Manufacture.Add(obj);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_Manufacture.FirstOrDefault(x => x.ManufactureId == Tb_Manufacture.ManufactureId); 
                    obj.MfrCode = Tb_Manufacture.MfrCode;
                    obj.MfrName = Tb_Manufacture.MfrName;
                    obj.Abbreviation = Tb_Manufacture.Abbreviation;
                    obj.City = Tb_Manufacture.City;
                    obj.State = Tb_Manufacture.State;
                    obj.Pincode = Tb_Manufacture.Pincode;
                    obj.Address = Tb_Manufacture.Address;
                    obj.ContactPerson = Tb_Manufacture.ContactPerson;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        public JsonResult GetEdit(long ManufactureId)
        {
            try
            {
                var objData = _context.Tb_Manufacture.FirstOrDefault(x => x.ManufactureId == ManufactureId);
                return Json(objData);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


        public JsonResult Delete(long ManufactureId)
        {
            try
            {
                var objData = _context.Tb_Manufacture.FirstOrDefault(x => x.ManufactureId == ManufactureId);

                _context.Tb_Manufacture.Remove(objData);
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