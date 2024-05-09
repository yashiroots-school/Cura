using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class PhysiotherapyBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public PhysiotherapyBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.PhysiotherapyList = _context.Tb_PhysiotherapyBillData.OrderBy(x => x.PhysiotherapyDataName).ToList();
            return View();
        }
        public IActionResult PhysiotherapyBillDataList()
        {
            ViewBag.PhysiotherapyList = _context.Tb_PhysiotherapyBillData.OrderBy(x => x.PhysiotherapyDataName).ToList();
            ViewBag.PhysiotherapyListName = _context.Tb_PhysiotherapyBillDataList.ToList();

            return View();
        }
        public JsonResult UpdatePhysiotherapyData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_PhysiotherapyBillDataList.Find(EchoListId);
                rec.PhysiotherapyListName = EchoDataName;
                _context.Tb_PhysiotherapyBillDataList.Update(rec);

                var data = _context.Tb_PhysiotherapyBillData.Find(rec.PhysiotherapyDataId);
                data.PhysiotherapyDataName = EchoListName;
                _context.Tb_PhysiotherapyBillData.Update(data);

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
                    var rec = _context.Tb_PhysiotherapyBillDataList.Find(id);
                    if (rec != null)
                        _context.Tb_PhysiotherapyBillDataList.Remove(rec);

                    //var data = _context.Tb_PhysiotherapyBillDataList.Find(rec.PhysiotherapyDataId);
                    //if (data != null)
                    //    _context.Tb_PhysiotherapyBillDataList.Remove(data);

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
        public JsonResult SavePhysiotherapyList(int PhysiotherapyDataId, string PhysiotherapyDataName)
        {
            try
            {
                if (PhysiotherapyDataId == 0)
                {
                    var obj = new Tb_PhysiotherapyBillData();
                    obj.PhysiotherapyDataName = PhysiotherapyDataName;
                    _context.Tb_PhysiotherapyBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_PhysiotherapyBillData.FirstOrDefault(x => x.PhysiotherapyDataId == PhysiotherapyDataId);
                    obj.PhysiotherapyDataName = PhysiotherapyDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SavePhysiotherapyListItem(Tb_PhysiotherapyBillDataList tb_PhysiotherapyBillDataList)
        {
            try
            {
                if (tb_PhysiotherapyBillDataList.PhysiotherapyListId == 0)
                {
                    _context.Tb_PhysiotherapyBillDataList.Add(tb_PhysiotherapyBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_PhysiotherapyBillDataList.FirstOrDefault(x => x.PhysiotherapyListId == tb_PhysiotherapyBillDataList.PhysiotherapyListId);
                    obj.PhysiotherapyDataId = tb_PhysiotherapyBillDataList.PhysiotherapyDataId;
                    obj.PhysiotherapyListName = tb_PhysiotherapyBillDataList.PhysiotherapyListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetPhysiotherapyListName(int PhysiotherapyListId)
        {
            try
            {
                var obj = _context.Tb_PhysiotherapyBillDataList.FirstOrDefault(x => x.PhysiotherapyListId == PhysiotherapyListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }

        }
    }
}