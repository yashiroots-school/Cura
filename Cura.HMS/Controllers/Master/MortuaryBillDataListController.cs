using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class MortuaryBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public MortuaryBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.MortuaryList = _context.Tb_MortuaryBillData.OrderBy(x => x.MortuaryDataName).ToList();
            return View();
        }
        public IActionResult MortuaryBillDataList()
        {
            ViewBag.MortuaryList = _context.Tb_MortuaryBillData.OrderBy(x => x.MortuaryDataName).ToList();
            ViewBag.MortuaryListName = _context.Tb_MortuaryBillDataList.ToList();

            return View();
        }
        public JsonResult UpdateMortuaryData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_MortuaryBillDataList.Find(EchoListId);
                rec.MortuaryListName = EchoDataName;
                _context.Tb_MortuaryBillDataList.Update(rec);

                var data = _context.Tb_MortuaryBillData.Find(rec.MortuaryDataId);
                data.MortuaryDataName = EchoListName;
                _context.Tb_MortuaryBillData.Update(data);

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
                    var rec = _context.Tb_MortuaryBillDataList.Find(id);
                    _context.Tb_MortuaryBillDataList.Remove(rec);

                    //var data = _context.Tb_MortuaryBillDataList.Find(rec.MortuaryDataId);
                    //_context.Tb_MortuaryBillDataList.Remove(data);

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
        public JsonResult SaveMortuaryList(int MortuaryDataId, string MortuaryDataName)
        {
            try
            {
                if (MortuaryDataId == 0)
                {
                    var obj = new Tb_MortuaryBillData();
                    obj.MortuaryDataName = MortuaryDataName;
                    _context.Tb_MortuaryBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_MortuaryBillData.FirstOrDefault(x => x.MortuaryDataId == MortuaryDataId);
                    obj.MortuaryDataName = MortuaryDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveMortuaryListItem(Tb_MortuaryBillDataList tb_MortuaryBillDataList)
        {
            try
            {
                if (tb_MortuaryBillDataList.MortuaryListId == 0)
                {
                    _context.Tb_MortuaryBillDataList.Add(tb_MortuaryBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_MortuaryBillDataList.FirstOrDefault(x => x.MortuaryListId == tb_MortuaryBillDataList.MortuaryListId);
                    obj.MortuaryDataId = tb_MortuaryBillDataList.MortuaryDataId;
                    obj.MortuaryListName = tb_MortuaryBillDataList.MortuaryListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetMortuaryListName(int MortuaryListId)
        {
            try
            {
                var obj = _context.Tb_MortuaryBillDataList.FirstOrDefault(x => x.MortuaryListId == MortuaryListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }

        }
    }
}