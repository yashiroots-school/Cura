using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class SonographyDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public SonographyDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.SonographyList = _context.Tb_SonographyData.OrderBy(x => x.SonographyDataName).ToList();
            return View();
        }
        public IActionResult SonographyDataList()
        {
            ViewBag.SonographyList = _context.Tb_SonographyData.OrderBy(x => x.SonographyDataName).ToList();
            ViewBag.SonographyListName = _context.Tb_SonographyDataList.ToList();
            return View();
        }
        public JsonResult SaveSonographyList(int SonographyDataId, string SonographyDataName)
        {
            try
            {
                if (SonographyDataId == 0)
                {
                    var obj = new Tb_SonographyData();
                    obj.SonographyDataName = SonographyDataName;
                    _context.Tb_SonographyData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_SonographyData.FirstOrDefault(x => x.SonographyDataId == SonographyDataId);
                    obj.SonographyDataName = SonographyDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult UpdateSonographyData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_SonographyDataList.Find(EchoListId);
                rec.SonographyListName = EchoDataName;
                _context.Tb_SonographyDataList.Update(rec);

                var data = _context.Tb_SonographyData.Find(rec.SonographyListId);
                data.SonographyDataName = EchoListName;
                _context.Tb_SonographyData.Update(data);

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
                    var rec = _context.Tb_SonographyDataList.Find(id);
                    _context.Tb_SonographyDataList.Remove(rec);

                    var data = _context.Tb_SonographyData.Find(rec.SonographyListId);
                    _context.Tb_SonographyData.Remove(data);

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

        public JsonResult DeleteRecordsListItem(int id)
        {
            if (id != 0)
            {
                try
                {
                    var rec = _context.Tb_SonographyDataList.Find(id);
                    if (rec == null)
                    {
                        return Json("Some thing went wrong !!");
                    }
                    _context.Tb_SonographyDataList.Remove(rec);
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

        public JsonResult SaveSonographyListItem(Tb_SonographyDataList tb_SonographyDataList)
        {
            try
            {
                if (tb_SonographyDataList.SonographyListId == 0)
                {
                    _context.Tb_SonographyDataList.Add(tb_SonographyDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_SonographyDataList.FirstOrDefault(x => x.SonographyDataId == tb_SonographyDataList.SonographyDataId);
                    if (obj == null)
                        return Json("Some thing went wrong !!");
                    obj.SonographyListId = tb_SonographyDataList.SonographyListId;
                    obj.SonographyListName = tb_SonographyDataList.SonographyListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        public JsonResult GetSonographyData(int SonographyListId)
        {
            try
            {
                var obj = _context.Tb_SonographyDataList.FirstOrDefault(x => x.SonographyListId == SonographyListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
    }
}