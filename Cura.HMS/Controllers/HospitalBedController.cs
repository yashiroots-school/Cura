using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using Cura.HMS.Viewmodels;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cura.HMS.Controllers
{
    public class HospitalBedController : Controller
    {
        private readonly CuraDbContext _context;

        public HospitalBedController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            ViewBag.Page = "HospitalSetup";
            //ViewBag.BuildingRoomDetails = _context.Tb_BuildingRoonDetails.ToList();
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
                var hospitalBed = await _context.Tb_HospitalBed.ToListAsync(); ;

                var result = (from m in hospitalBed

                              select new
                              {
                                  RoomCode = m.RoomCode,
                                  RoomType = m.RoomType,
                                  NoOfBeds = m.NoOfBeds,
                                  BedNo = m.BedNo,
                                  BedCode = m.BedCode,
                                  RoomNoBedId = m.RoomNoBedId,
                                  Id = m.Id,
                                  BuildingBlockName = m.BuildingBlockName,
                                  FloorNo = m.FloorNo,
                                  RoomNo = m.RoomNo
                              });


                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  RoomCode = m.RoomCode,
                                  RoomType = m.RoomType,
                                  NoOfBeds = m.NoOfBeds,
                                  BedNo = m.BedNo,
                                  BedCode = m.BedCode,
                                  RoomNoBedId = m.RoomNoBedId,
                                  Id = m.Id,
                                  BuildingBlockName = m.BuildingBlockName,
                                  FloorNo = m.FloorNo,
                                  RoomNo = m.RoomNo
                              });
                var totalResultsCount = hospitalBed.Count();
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
        public ActionResult AddRoomBedDetails(string RoomCode, string NoofBeds, string BedNo, string BedCode, string BedIdAndRoomNo, string BlockName, string FloorNo, string RoomNo, string RoomType)
        {
            var obj = new Tb_HospitalBed();
            obj.RoomCode = RoomCode;
            obj.NoOfBeds = NoofBeds;
            obj.BedNo = BedNo;
            obj.BedCode = BedCode;
            obj.RoomCode = RoomCode;
            obj.RoomNoBedId = BedIdAndRoomNo;
            obj.BuildingBlockName = BlockName;
            obj.FloorNo = FloorNo;
            obj.RoomNo = RoomNo;
            obj.RoomType = RoomType;
            obj.Active = false;
            _context.Tb_HospitalBed.Add(obj);
            _context.SaveChanges();
            return Json("Data Saved Successfully");
        }
        public ActionResult RoomAndBedSetupDetails()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            return View();
        }
        public ActionResult HospitalBed()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            HospitalBedViewModel viewModel = new HospitalBedViewModel();
            viewModel.IsTopMenu = false;
            viewModel.Beds = _context.Tb_HospitalBed.ToList();
            foreach(Tb_HospitalBed bed in viewModel.Beds)
            {
                if (!bed.Active)
                    viewModel.OccupiedBedCount++;               
                else
                    viewModel.AvailableBedCount++;
            }

            viewModel.RoomTypes = _context.Tb_BuildingRoonDetails.Select(x => x.RoomType).Distinct().ToList();

            //ViewBag.IsActive = _context.Tb_HospitalBed.Where(x => x.Active == true).Count();
            //ViewBag.DeActive = _context.Tb_HospitalBed.Where(x => x.Active == false).Count();
            //var data = _context.Tb_HospitalBed.Where(x => x.Active == false).ToList();
            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> GetReport([FromBody]DtParameters dtParameters, string RoomType, string emptyParameter, string occupiedParameter)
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
                var hospitalBed = await _context.Tb_HospitalBed.ToListAsync();
                int totalCount = hospitalBed.Count;
                if(emptyParameter.Equals("1") && !occupiedParameter.Equals("1"))
                {
                    if (RoomType.ToLower() != "All".ToLower())
                        hospitalBed = hospitalBed.Where(x => x.RoomType == RoomType && x.Active == true).ToList();
                    else
                        hospitalBed = hospitalBed.Where(x => x.Active == true).ToList();
                }
                else if(occupiedParameter.Equals("1") && !emptyParameter.Equals("1"))
                {
                    if (RoomType.ToLower() != "All".ToLower())
                        hospitalBed = hospitalBed.Where(x => x.RoomType == RoomType && x.Active == false).ToList();
                    else
                        hospitalBed = hospitalBed.Where(x => x.Active == false).ToList();
                }
                else
                {
                    if (RoomType.ToLower() != "All".ToLower())
                        hospitalBed = hospitalBed.Where(x => x.RoomType == RoomType).ToList();
                }

                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalCount,
                    recordsFiltered = hospitalBed.Count,
                    data = hospitalBed
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public ActionResult BedPriceSetup(string errorMsg = "", string statusMsg = "")
        {
            BedPriceSetupViewModel model = new BedPriceSetupViewModel();
            model.RoomTypes = _context.Tb_BuildingRoonDetails.Select(x => x.RoomType).Distinct().ToList();
            model.Data = _context.Tb_BedPriceSetup.ToList();
            model.successMsg = statusMsg;
            model.errorMsg = errorMsg;
            ViewBag.Page = "HospitalSetup";

            return View(model);
        }

        [HttpPost]
        public ActionResult AddBedPriceSetup(string RoomType, string Cost)
        {
            decimal price = 0.00m;
            string errorMsg = string.Empty;
            string statusMsg = string.Empty;
            if(!string.IsNullOrWhiteSpace(RoomType) && Decimal.TryParse(Cost, out price))
            {
                Tb_BedPriceSetup setup = new Tb_BedPriceSetup();
                setup.RoomType = RoomType;
                setup.Cost = price;
                _context.Add(setup);
                _context.SaveChanges();

                statusMsg = "Added Successfully!";
            }
            else
            {
                errorMsg = "Unable to add price. Please try again!";
            }

            return RedirectToAction("BedPriceSetup", new { errorMsg = errorMsg, statusMsg = statusMsg });
        }

        [HttpPost]
        public ActionResult UpdatePrice(string ID, string cost)
        {
            string msg = string.Empty;
            try
            {
                Tb_BedPriceSetup setup = _context.Tb_BedPriceSetup.Where(x => x.BedPriceSetupID == Convert.ToInt32(ID)).FirstOrDefault();
                if (setup != null)
                {
                    setup.Cost = Convert.ToDecimal(cost);
                    _context.SaveChanges();
                }
                else
                {
                    msg = "Unable to find the bed room type that is being edited.";
                }
            }
            catch(Exception e)
            {
                msg = e.Message;
            }

            return Json(msg);
        }

        [HttpPost]
        public ActionResult DeletePrice(string id)
        {
            bool isSuccess = false;
            try
            {
                Tb_BedPriceSetup setup = _context.Tb_BedPriceSetup.Where(x => x.BedPriceSetupID == Convert.ToInt32(id)).FirstOrDefault();
                if (setup != null)
                {
                    _context.Remove(setup);
                    _context.SaveChanges();
                    isSuccess = true;
                }
            }
            catch (Exception e)
            {
                
            }

            return Json(isSuccess);
        }

        public ActionResult DayChargeConfig(string errorMsg = "", string statusMsg = "")
        {
            DayChargeConfigViewModel model = new DayChargeConfigViewModel();
            model.Data = _context.Tb_DayChargeConfiguration.ToList();
            model.RoomType = _context.Tb_BuildingRoonDetails.Select(x => x.RoomType).Distinct().ToList();
            model.successMsg = statusMsg;
            model.errorMsg = errorMsg;
            ViewBag.Page = "HospitalSetup";

            return View(model);
        }

        [HttpPost]
        public ActionResult AddDayChargeConfig(string ChargeName, string RatePercentage, string FromTime, string ToTime, string Hours, string RoomType)
        {
            decimal rate = 0.00m;
            string errorMsg = string.Empty;
            string statusMsg = string.Empty;
            if (!string.IsNullOrWhiteSpace(ChargeName) && Decimal.TryParse(RatePercentage, out rate))
            {
                Tb_DayChargeConfiguration setup = new Tb_DayChargeConfiguration();
                setup.ChargeName = ChargeName;
                setup.RatePercentage = rate;
                setup.FromTime = FromTime;
                setup.ToTime = ToTime;
                setup.Hours = Hours;
                setup.RoomType = RoomType;
                _context.Add(setup);
                _context.SaveChanges();

                statusMsg = "Added Successfully!";
            }
            else
            {
                errorMsg = "Unable to add configuration. Please try again!";
            }

            return RedirectToAction("DayChargeConfig", new { errorMsg = errorMsg, statusMsg = statusMsg });
        }

        [HttpPost]
        public ActionResult UpdateDayCharge(string ID, string rate, string fromTime, string toTime, string hours)
        {
            string msg = string.Empty;
            try
            {
                Tb_DayChargeConfiguration setup = _context.Tb_DayChargeConfiguration.Where(x => x.DayChargeConfigurationID == Convert.ToInt32(ID)).FirstOrDefault();
                if (setup != null)
                {
                    setup.RatePercentage = Convert.ToDecimal(rate);
                    setup.FromTime = fromTime;
                    setup.ToTime = toTime;
                    setup.Hours = hours;
                    _context.SaveChanges();
                }
                else
                {
                    msg = "Unable to find the bed room type that is being edited.";
                }
            }
            catch (Exception e)
            {
                msg = e.Message;
            }

            return Json(msg);
        }

        [HttpPost]
        public ActionResult DeleteDayCharge(string id)
        {
            bool isSuccess = false;
            try
            {
                Tb_DayChargeConfiguration setup = _context.Tb_DayChargeConfiguration.Where(x => x.DayChargeConfigurationID == Convert.ToInt32(id)).FirstOrDefault();
                if (setup != null)
                {
                    _context.Remove(setup);
                    _context.SaveChanges();
                    isSuccess = true;
                }
            }
            catch (Exception e)
            {

            }

            return Json(isSuccess);
        }
    }
}