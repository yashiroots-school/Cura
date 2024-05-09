using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class DentalBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public DentalBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.DentalList = _context.Tb_DentalBillData.OrderBy(x => x.DentalDataName).ToList();
            return View();
        }
        public IActionResult DentalBillDataList()
        {
            ViewBag.DentalList = _context.Tb_DentalBillData.OrderBy(x => x.DentalDataName).ToList();
            ViewBag.DentalListName = _context.Tb_DentalBillDataList.ToList();

            return View();
        }
        public JsonResult UpdateDentalData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_DentalBillDataList.Find(EchoListId);
                rec.DentalListName = EchoDataName;
                _context.Tb_DentalBillDataList.Update(rec);

                var data = _context.Tb_DentalBillData.Find(rec.DentalDataId);
                data.DentalDataName = EchoListName;
                _context.Tb_DentalBillData.Update(data);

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
                    var rec = _context.Tb_DentalBillDataList.Find(id);
                    _context.Tb_DentalBillDataList.Remove(rec);

                    //var data = _context.Tb_DentalBillDataList.Find(rec.DentalDataId);
                    //_context.Tb_DentalBillDataList.Remove(data);

                    _context.SaveChanges();

                    return Json("Record deleted!!");
                }
                catch (Exception)
                {
                    return Json("Some thing went wrong !!");
                }
            }
            return Json("");
        }
        public JsonResult SaveDentalList(int DentalDataId, string DentalDataName)
        {
            try
            {
                if (DentalDataId == 0)
                {
                    var obj = new Tb_DentalBillData();
                    obj.DentalDataName = DentalDataName;
                    _context.Tb_DentalBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_DentalBillData.FirstOrDefault(x => x.DentalDataId == DentalDataId);
                    obj.DentalDataName = DentalDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveDentalListItem(Tb_DentalBillDataList tb_DentalBillDataList)
        {
            try
            {
                if (tb_DentalBillDataList.DentalListId == 0)
                {
                    _context.Tb_DentalBillDataList.Add(tb_DentalBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_DentalBillDataList.FirstOrDefault(x => x.DentalListId == tb_DentalBillDataList.DentalListId);
                    obj.DentalDataId = tb_DentalBillDataList.DentalDataId;
                    obj.DentalListName = tb_DentalBillDataList.DentalListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetDentalListName(int DentalListId)
        {
            try
            {
                var obj = _context.Tb_DentalBillDataList.FirstOrDefault(x => x.DentalListId == DentalListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }

        }
    }
}