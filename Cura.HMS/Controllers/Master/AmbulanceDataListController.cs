using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers.Master
{

    namespace Cura.HMS.Controllers.Master
    {
        public class AmbulanceDataListController : Controller
        {
            private readonly CuraDbContext _context;

            public AmbulanceDataListController(CuraDbContext context)
            {
                _context = context;
            }
            //public IActionResult Index()
            //{
            //    ViewBag.EchoList = _context.Tb_EchoBillData.OrderBy(x => x.EchoDataName).ToList();
            //    return View();
            //}
            public IActionResult AmbulanceDataList()
            {
                ViewBag.EchoList = _context.Tb_AmbulanceData.OrderBy(x => x.AmbulanceDataName).ToList();
                ViewBag.EchoListName = _context.Tb_AmbulanceDataLists.ToList();
                return View();
            }

            public JsonResult UpdateEcoData(int EchoListId, string EchoListName, string EchoDataName, int KiloMeter, int ChargesPerKM,decimal MinimumCharges)
            {
                try
                {
                    var rec = _context.Tb_AmbulanceDataLists.Find(EchoListId);
                    rec.AmbulanceListName = EchoDataName;
                    rec.KiloMeter = KiloMeter;
                    rec.ChargesPerKM = ChargesPerKM;
                    rec.MinimumCharges = MinimumCharges;
                    _context.Tb_AmbulanceDataLists.Update(rec);

                    var data = _context.Tb_AmbulanceData.Find(rec.AmbulanceDataId);
                    data.AmbulanceDataName = EchoListName;
                    _context.Tb_AmbulanceData.Update(data);

                    _context.SaveChanges();
                    return Json("Record Updated!!");
                }
                catch (Exception)
                {
                    return Json("Some thing went wrong !!");
                }
            }

            public JsonResult DeleteRecords(int id)
            {
                if (id != 0)
                {
                    try
                    {
                        var rec = _context.Tb_AmbulanceDataLists.Find(id);
                        _context.Tb_AmbulanceDataLists.Remove(rec);

                        //var data = _context.Tb_AmbulanceData.Find(rec.AmbulanceDataId);
                        //_context.Tb_AmbulanceData.Remove(data);

                        _context.SaveChanges();

                        //var EchoList = (from a in _context.Tb_EchoBillData.OrderBy(x => x.EchoDataName)
                        //                select new EcoBillModel
                        //                {
                        //                    EchoDataId = a.EchoDataId,
                        //                    EchoDataName = a.EchoDataName

                        //                }).ToList();
                        //var EchoListName = (from b in _context.Tb_EchoBillDataList
                        //                    join c in _context.Tb_EchoBillData on b.EchoDataId equals c.EchoDataId
                        //                    select new EcoBillListModel
                        //                    {
                        //                        EchoDataId = b.EchoDataId,
                        //                        EchoListId = b.EchoListId,
                        //                        EchoListName = b.EchoListName,
                        //                         EchoDataName = c.EchoDataName
                        //                    }).ToList();

                        //EcoBillDataListModel eco  = new EcoBillDataListModel()
                        //{
                        //    EcoBillListModel = EchoListName,
                        //    EcoBillModel = EchoList
                        //};
                        return Json("Record deleted!!");
                    }
                    catch (Exception)
                    {
                        return Json("Some thing went wrong !!");
                    }
                }
                return Json("");
            }
            public JsonResult SaveEchoList(int EchoDataId, string EchoDataName)
            {
                try
                {
                    if (EchoDataId == 0)
                    {
                        var obj = new Tb_AmbulanceData();
                        obj.AmbulanceDataName = EchoDataName;
                        _context.Tb_AmbulanceData.Add(obj);
                        _context.SaveChanges();

                        return Json("Updated Successfully!");
                    }
                    else
                    {
                        var obj = _context.Tb_AmbulanceData.FirstOrDefault(x => x.AmbulanceDataId == EchoDataId);
                        obj.AmbulanceDataName = EchoDataName;
                        _context.SaveChanges();

                        return Json("Updated Successfully!");
                    }
                }
                catch (Exception ex)
                {
                    return Json("Error");
                }
            }
            public JsonResult SaveEchoListItem(Tb_AmbulanceDataList tb_EchoBillDataList)
            {
                try
                {
                    if (tb_EchoBillDataList.AmbulanceListId == 0)
                    {
                        _context.Tb_AmbulanceDataLists.Add(tb_EchoBillDataList);
                        _context.SaveChanges();
                        return Json("Created Successfully!");
                    }
                    else
                    {
                        var obj = _context.Tb_AmbulanceDataLists.FirstOrDefault(x => x.AmbulanceListId == tb_EchoBillDataList.AmbulanceListId);
                        obj.AmbulanceDataId = tb_EchoBillDataList.AmbulanceDataId;
                        obj.AmbulanceListName = tb_EchoBillDataList.AmbulanceListName;
                        obj.ChargesPerKM = tb_EchoBillDataList.ChargesPerKM;
                        obj.MinimumCharges = tb_EchoBillDataList.MinimumCharges;
                        _context.SaveChanges();
                        return Json("Updated Successfully!");
                    }
                }
                catch (Exception ex)
                {
                    return Json("Error");
                }
            }
            public JsonResult GetEchoListName(int EchoListId)
            {
                try
                {
                    var obj = _context.Tb_AmbulanceDataLists.FirstOrDefault(x => x.AmbulanceListId == EchoListId); ;
                    return Json(obj);
                }
                catch (Exception ex)
                {
                    return Json("");
                }
            }

        }
    }
}