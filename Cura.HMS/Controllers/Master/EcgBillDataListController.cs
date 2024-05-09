using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CuraHMS.Data.Models.Tables;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Cura.HMS.Controllers.Master
{
    public class EcgBillDataListController : Controller
    {

        private readonly CuraDbContext _context;

        public EcgBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.EcgList = _context.Tb_EcgBillData.OrderBy(x => x.EcgDataName).ToList();
            return View();
        }
        public IActionResult EcgBillDataList()
        {
            ViewBag.EcgList = _context.Tb_EcgBillData.OrderBy(x => x.EcgDataName).ToList();
            ViewBag.EcgListName = _context.Tb_EcgBillDataList.ToList();

            return View();
        }
        public JsonResult UpdateEcgData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_EcgBillDataList.Find(EchoListId);
                rec.EcgListName = EchoDataName;
                _context.Tb_EcgBillDataList.Update(rec);

                var data = _context.Tb_EcgBillData.Find(rec.EcgDataId);
                data.EcgDataName = EchoListName;
                _context.Tb_EcgBillData.Update(data);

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
                    var rec = _context.Tb_EcgBillDataList.Find(id);
                    _context.Tb_EcgBillDataList.Remove(rec);

                    //var data = _context.Tb_EcgBillDataList.Find(rec.EcgDataId);
                    //_context.Tb_EcgBillDataList.Remove(data);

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
        public JsonResult SaveEcgList(int EcgDataId, string EcgDataName)
        {
            try
            {
                if (EcgDataId == 0)
                {
                    var obj = new Tb_EcgBillData();
                    obj.EcgDataName = EcgDataName;
                    _context.Tb_EcgBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_EcgBillData.FirstOrDefault(x => x.EcgDataId == EcgDataId);
                    obj.EcgDataName = EcgDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveEcgListItem(Tb_EcgBillDataList tb_EcgBillDataList)
        {
            try
            {
                if (tb_EcgBillDataList.EcgListId == 0)
                {
                    _context.Tb_EcgBillDataList.Add(tb_EcgBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_EcgBillDataList.FirstOrDefault(x => x.EcgListId == tb_EcgBillDataList.EcgListId);
                    obj.EcgDataId = tb_EcgBillDataList.EcgDataId;
                    obj.EcgListName = tb_EcgBillDataList.EcgListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetEcgListName(int EcgListId)
        {
            try
            {
                var obj = _context.Tb_EcgBillDataList.FirstOrDefault(x => x.EcgListId == EcgListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }

        }
    }
}
