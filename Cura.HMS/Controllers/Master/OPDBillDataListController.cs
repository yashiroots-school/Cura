using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class OPDBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public OPDBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.OPDList = _context.Tb_OPDBillData.OrderBy(x => x.OPDDataName).ToList();
            return View();
        }
        public IActionResult OPDBillDataList()
        {
            ViewBag.OPDList = _context.Tb_OPDBillData.OrderBy(x => x.OPDDataName).ToList();
            ViewBag.OPDListName = _context.Tb_OPDBillDataList.ToList();

            return View();
        }
        public JsonResult UpdateOPDData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_OPDBillDataList.Find(EchoListId);
                rec.OPDListName = EchoDataName;
                _context.Tb_OPDBillDataList.Update(rec);

                var data = _context.Tb_OPDBillData.Find(rec.OPDDataId);
                data.OPDDataName = EchoListName;
                _context.Tb_OPDBillData.Update(data);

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
                    var rec = _context.Tb_OPDBillDataList.Find(id);
                    _context.Tb_OPDBillDataList.Remove(rec);

                    //var data = _context.Tb_OPDBillDataList.Find(rec.OPDDataId);
                    //_context.Tb_OPDBillDataList.Remove(data);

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
        public JsonResult SaveOPDList(int OPDDataId, string OPDDataName)
        {
            try
            {
                if (OPDDataId == 0)
                {
                    var obj = new Tb_OPDBillData();
                    obj.OPDDataName = OPDDataName;
                    _context.Tb_OPDBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_OPDBillData.FirstOrDefault(x => x.OPDDataId == OPDDataId);
                    obj.OPDDataName = OPDDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveOPDListItem(Tb_OPDBillDataList tb_OPDBillDataList)
        {
            try
            {
                if (tb_OPDBillDataList.OPDListId == 0)
                {
                    _context.Tb_OPDBillDataList.Add(tb_OPDBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_OPDBillDataList.FirstOrDefault(x => x.OPDListId == tb_OPDBillDataList.OPDListId);
                    obj.OPDDataId = tb_OPDBillDataList.OPDDataId;
                    obj.OPDListName = tb_OPDBillDataList.OPDListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetOPDListName(int OPDListId)
        {
            try
            {
                var obj = _context.Tb_OPDBillDataList.FirstOrDefault(x => x.OPDListId == OPDListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }

        }
    }
}