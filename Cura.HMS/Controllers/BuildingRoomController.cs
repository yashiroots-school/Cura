using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers
{
    public class BuildingRoomController : Controller
    {
        private readonly CuraDbContext _context;

        public object BulCrudClass { get; private set; }

        public BuildingRoomController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            return View();
        }
        public IActionResult Create()
        {
            ViewBag.Page = "HospitalSetup";
            ViewBag.BuildingType = _context.Tb_BuildingTypes.ToList();
            ViewBag.RoomType = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Room Type").ToList();
            return View();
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
                var buildingType = await _context.Tb_BuildingRoonDetails.ToListAsync(); ;

                var result = (from m in buildingType

                              select new
                              {
                                  RoomCode = m.RoomCode,
                                  RoomType = m.RoomType,
                                  RoomCharges = m.RoomCharges,
                                  AddRoomSetup = m.AddRoomSetup,
                                  SelectBuildingBlock = m.SelectBuildingBlock,
                                  SelectFloorNo = m.SelectFloorNo,
                                  Id = m.BuildingID
                              });


                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  RoomCode = m.RoomCode,
                                  RoomType = m.RoomType,
                                  RoomCharges = m.RoomCharges,
                                  AddRoomSetup = m.AddRoomSetup,
                                  SelectBuildingBlock = m.SelectBuildingBlock,
                                  SelectFloorNo = m.SelectFloorNo,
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
        public ActionResult AddRoomDetails(string RoomCode, string RoomType, string RoomCharges, string AddRoomSetup, string SelectBuildingBlock, string SelectFloorNo, string NoofRooms, int BuildingID,string DoctorCharges, string NurshingCharges)
        {
            if (BuildingID == 0)
            {
                var obj = new Tb_BuildingRoomDetails();
                obj.RoomCode = RoomCode;
                obj.RoomType = RoomType;
                obj.RoomCharges = RoomCharges;
                obj.AddRoomSetup = "";
                obj.SelectBuildingBlock = SelectBuildingBlock;
                obj.SelectFloorNo = SelectFloorNo;
                obj.NoofRooms = NoofRooms;
                obj.BuildingID = BuildingID;
                obj.RoomDoctorCharges = DoctorCharges;  
                obj.Nurshing = NurshingCharges;
                _context.Tb_BuildingRoonDetails.Add(obj);
                _context.SaveChanges();
            }
            else
            {
                var existing = _context.Tb_BuildingRoonDetails.FirstOrDefault(x => x.BuildingID == BuildingID);

                if (existing != null)
                {
                    existing.RoomCode = RoomCode;
                    existing.RoomType = RoomType;
                    existing.RoomCharges = RoomCharges;
                    existing.AddRoomSetup = "";
                    existing.SelectBuildingBlock = SelectBuildingBlock;
                    existing.SelectFloorNo = SelectFloorNo;
                    existing.NoofRooms = NoofRooms;
                    existing.RoomDoctorCharges = DoctorCharges;
                    existing.Nurshing = NurshingCharges;

                    _context.SaveChanges();
                }
                else
                {
                    return Json("No record found to update.");
                }

            }
            return Json("Data Saved Successfully");
        }
        public JsonResult GetRoomDetails(int Id)
        {
            try
            {
                var room = _context.Tb_BuildingRoonDetails.Where(x => x.BuildingID == Id);
                return Json(room);

            }
            catch (Exception ex)
            {

                throw;
            }
            //return Json("Data Updated Successfully");
        }

    }
}