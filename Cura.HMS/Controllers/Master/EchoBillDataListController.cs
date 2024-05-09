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
    public class EchoBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public EchoBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.EchoList = _context.Tb_EchoBillData.OrderBy(x => x.EchoDataName).ToList();
            return View();
        }
        public IActionResult EchoBillDataList()
        {
            ViewBag.EchoList = _context.Tb_EchoBillData.OrderBy(x => x.EchoDataName).ToList();
            ViewBag.EchoListName = _context.Tb_EchoBillDataList.ToList();
            return View();
        }

        public JsonResult UpdateEcoData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_EchoBillDataList.Find(EchoListId);
                rec.EchoListName = EchoDataName;
                _context.Tb_EchoBillDataList.Update(rec);

                var data = _context.Tb_EchoBillData.Find(rec.EchoDataId);
                data.EchoDataName = EchoListName;
                _context.Tb_EchoBillData.Update(data);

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
                    var rec = _context.Tb_EchoBillDataList.Find(id);
                    _context.Tb_EchoBillDataList.Remove(rec);

                    //var data = _context.Tb_EchoBillData.Find(rec.EchoDataId);
                    //_context.Tb_EchoBillData.Remove(data);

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
                    var obj = new Tb_EchoBillData();
                    obj.EchoDataName = EchoDataName;
                    _context.Tb_EchoBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
                else
                {
                    var obj = _context.Tb_EchoBillData.FirstOrDefault(x => x.EchoDataId == EchoDataId);
                    obj.EchoDataName = EchoDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveEchoListItem(Tb_EchoBillDataList tb_EchoBillDataList)
        {
            try
            {
                if (tb_EchoBillDataList.EchoListId == 0)
                {
                    _context.Tb_EchoBillDataList.Add(tb_EchoBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_EchoBillDataList.FirstOrDefault(x => x.EchoListId == tb_EchoBillDataList.EchoListId);
                    obj.EchoDataId = tb_EchoBillDataList.EchoDataId;
                    obj.EchoListName = tb_EchoBillDataList.EchoListName;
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
                var obj = _context.Tb_EchoBillDataList.FirstOrDefault(x => x.EchoListId == EchoListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }

    }
}