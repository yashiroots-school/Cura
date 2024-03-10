using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class DataListItemController : Controller
    {
        //  CuraDbContext db = new CuraDbContext();
        private readonly CuraDbContext _context;

        public DataListItemController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.DataList = _context.Tb_DataList.OrderBy(x => x.DataListName).ToList();
            return View();
        }

        public IActionResult DataListItem()
        {
            ViewBag.DataList = _context.Tb_DataList.OrderBy(x => x.DataListName).ToList();
            ViewBag.DataListItem = _context.Tb_DataListItem.ToList();
            return View();
        }
        public JsonResult SaveDataList(int DataListId, string DataListName)
        {
            try
            {
                if (DataListId == 0)
                {
                    var obj = new Tb_DataList();
                    obj.DataListName = DataListName;
                    _context.Tb_DataList.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_DataList.FirstOrDefault(x => x.DataListId == DataListId); ;
                    obj.DataListName = DataListName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        public JsonResult SaveDataListItem(Tb_DataListItem Tb_DataListItem)
        {
            try
            {
                if (Tb_DataListItem.DataListItemId == 0)
                {
                    _context.Tb_DataListItem.Add(Tb_DataListItem);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_DataListItem.FirstOrDefault(x => x.DataListItemId == Tb_DataListItem.DataListItemId); ;
                    obj.DataListId = Tb_DataListItem.DataListId;
                    obj.DataListItem = Tb_DataListItem.DataListItem;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetDistrict()
        {
            try
            {
                var id = _context.Tb_DataList.Where(x => x.DataListName == "District").Select(x=>x.DataListId).FirstOrDefault();
                var data = _context.Tb_DataListItem.Where(x => x.DataListId == id).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(null);
            }
           
        }
        public JsonResult GetTehsil()
        {
            try
            {
                var id = _context.Tb_DataList.Where(x => x.DataListName == "Tehsil").Select(x => x.DataListId).FirstOrDefault();
                var data = _context.Tb_DataListItem.Where(x => x.DataListId == id).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(null);
            }

        }
        public JsonResult GetState()
        {
            try
            {
                var id = _context.Tb_DataList.Where(x => x.DataListName == "State").Select(x => x.DataListId).FirstOrDefault();
                var data = _context.Tb_DataListItem.Where(x => x.DataListId == id).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(null);
            }

        }
        public JsonResult GetVillage()
        {
            try
            {
                var id = _context.Tb_DataList.Where(x => x.DataListName == "Village").Select(x => x.DataListId).FirstOrDefault();
                var data = _context.Tb_DataListItem.Where(x => x.DataListId == id).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(null);
            }

        }
        public JsonResult GetCity()
        {
            try
            {
                var id = _context.Tb_DataList.Where(x => x.DataListName == "City").Select(x => x.DataListId).FirstOrDefault();
                var data = _context.Tb_DataListItem.Where(x => x.DataListId == id).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(null);
            }

        }
        public JsonResult GetCountry()
        {
            try
            {
                var id = _context.Tb_DataList.Where(x => x.DataListName == "Country").Select(x => x.DataListId).FirstOrDefault();
                var data = _context.Tb_DataListItem.Where(x => x.DataListId == id).ToList();
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(null);
            }

        }
        public JsonResult GetDataListItem(int DataListItemId)
        {
            try
            {
                var obj = _context.Tb_DataListItem.FirstOrDefault(x => x.DataListItemId == DataListItemId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


    }
}