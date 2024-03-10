using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cura.HMS.Controllers
{
    public class BuildingTypeController : Controller
    {
        private readonly CuraDbContext _context;

        public BuildingTypeController(CuraDbContext context)
        {
            _context = context;
        }
        public Microsoft.AspNetCore.Mvc.IActionResult Index()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            ViewBag.BuildingTypes = _context.Tb_BuildingTypes.ToList();
            return View();

        }
        public Microsoft.AspNetCore.Mvc.IActionResult Create()
        {
            ViewBag.Page = "HospitalSetup";
            return View();

        }
        public ActionResult AddBuildingdetails(string buildingName, string NoOFFloors)
        {
            var obj = new Tb_BuildingTypes();
            obj.BuldingBlockName = buildingName;
            obj.NoofFloors = NoOFFloors;

            _context.Tb_BuildingTypes.Add(obj);
            _context.SaveChanges();
            return Json("Data Saved Successfully");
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
                var buildingType = await _context.Tb_BuildingTypes.ToListAsync(); ;

                var result = (from m in buildingType

                              select new
                              {
                                  Name = m.BuldingBlockName,
                                  NoOfFloors = m.NoofFloors,
                                  Id = m.Bulid
                              });


                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  Name = m.Name,
                                  NoOfFloors = m.NoOfFloors,
                                  Id = m.Id
                              });
                var totalResultsCount = buildingType.Count();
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
        [HttpPost]
        public ActionResult BuildingTypesDetail(Tb_BuildingTypes Building)
        {
            _context.Tb_BuildingTypes.Add(Building);
            _context.SaveChanges();
            ViewBag.BuildingBlockName = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "BuldingBlockName".Trim().ToLower()).ToList();
            ViewBag.SelectBuildingBlock = _context.Tb_BuildingTypes.ToList();
            ViewBag.AutoGenerateNumber = _context.Tb_BuildingTypes.Count();
            return View();
        }
        public JsonResult GetNoOfFloors(string Name)
        {
            try
            {
                var data = _context.Tb_BuildingTypes.Where(x => x.BuldingBlockName.Trim().ToLower() == Name.Trim().ToLower()).FirstOrDefault();
                return Json(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public JsonResult GetRoomType(string Name)
        {
            try
            {
                var data = _context.Tb_BuildingRoonDetails.Where(x => x.NoofRooms.Trim().ToLower() == Name.Trim().ToLower()).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public JsonResult GetRoomCode(string Name, string Type)
        {
            try
            {
                var data = _context.Tb_BuildingRoonDetails.Where(x => x.NoofRooms.Trim().ToLower() == Name.Trim().ToLower() && x.RoomType == Type).FirstOrDefault();
                return Json(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public JsonResult GetRoomDetails(string Name, string FloorNo)
        {
            try
            {
                var data = _context.Tb_BuildingRoonDetails.Where(x => x.SelectBuildingBlock.Trim().ToLower() == Name.Trim().ToLower() && x.SelectFloorNo == FloorNo).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}