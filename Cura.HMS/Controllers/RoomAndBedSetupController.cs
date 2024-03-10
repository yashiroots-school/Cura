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
    public class RoomAndBedSetupController : Controller
    {
        private readonly CuraDbContext _context;

        public RoomAndBedSetupController(CuraDbContext context)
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
            ViewBag.BuildingRoomDetails = _context.Tb_BuildingRoonDetails.ToList();
            return View();
        }

        public ActionResult AddRoomBedDetails(string BuildingBlock, string FloorNo, string RoomNo, string RoomType, string RoomCode, string NoofBeds)
        {
            var obj = new Tb_RoomAndBedSetup();
            obj.BuildingBlockName = BuildingBlock;
            obj.FloorNo = FloorNo;
            obj.RoomNo = RoomNo;
            obj.RoomType = RoomType;
            obj.RoomCode = RoomCode;
            obj.NoofBeds = NoofBeds;

            _context.Tb_RoomAndBedSetup.Add(obj);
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
                var buildingType = await _context.Tb_RoomAndBedSetup.ToListAsync(); ;

                var result = (from m in buildingType

                              select new
                              {
                                  Name = m.BuildingBlockName,
                                  FloorNo = m.FloorNo,
                                  RoomNo = m.RoomNo,
                                  RoomType = m.RoomType,
                                  Roomcode = m.RoomCode,
                                  NoOfFeeds = m.NoofBeds
                              });


                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  Name = m.Name,
                                  FloorNo = m.FloorNo,
                                  RoomNo = m.RoomNo,
                                  RoomType = m.RoomType,
                                  Roomcode = m.Roomcode,
                                  NoOfFeeds = m.NoOfFeeds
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
    }
}