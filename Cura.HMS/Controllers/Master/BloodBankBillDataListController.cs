using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class BloodBankBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public BloodBankBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.BloodBankList = _context.Tb_BloodBankBillData.OrderBy(x => x.BloodBankDataName).ToList();
            return View();
        }
        public IActionResult BloodBankBillDataList()
        {
            ViewBag.BloodBankList = _context.Tb_BloodBankBillData.OrderBy(x => x.BloodBankDataName).ToList();
            ViewBag.BloodBankListName = _context.Tb_BloodBankBillDataList.ToList();

            return View();
        }
        public JsonResult UpdateBloodBankData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_BloodBankBillDataList.Find(EchoListId);
                rec.BloodBankListName = EchoDataName;
                _context.Tb_BloodBankBillDataList.Update(rec);

                var data = _context.Tb_BloodBankBillData.Find(rec.BloodBankDataId);
                data.BloodBankDataName = EchoListName;
                _context.Tb_BloodBankBillData.Update(data);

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
                    var rec = _context.Tb_BloodBankBillDataList.Find(id);
                    _context.Tb_BloodBankBillDataList.Remove(rec);

                    //var data = _context.Tb_BloodBankBillDataList.Find(rec.BloodBankDataId);
                    //_context.Tb_BloodBankBillDataList.Remove(data);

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
        public JsonResult SaveBloodBankList(int BloodBankDataId, string BloodBankDataName)
        {
            try
            {
                if (BloodBankDataId == 0)
                {
                    var obj = new Tb_BloodBankBillData();
                    obj.BloodBankDataName = BloodBankDataName;
                    _context.Tb_BloodBankBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_BloodBankBillData.FirstOrDefault(x => x.BloodBankDataId == BloodBankDataId);
                    obj.BloodBankDataName = BloodBankDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveBloodBankListItem(Tb_BloodBankBillDataList tb_BloodBankBillDataList)
        {
            try
            {
                if (tb_BloodBankBillDataList.BloodBankListId == 0)
                {
                    _context.Tb_BloodBankBillDataList.Add(tb_BloodBankBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_BloodBankBillDataList.FirstOrDefault(x => x.BloodBankListId == tb_BloodBankBillDataList.BloodBankListId);
                    obj.BloodBankDataId = tb_BloodBankBillDataList.BloodBankDataId;
                    obj.BloodBankListName = tb_BloodBankBillDataList.BloodBankListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetBloodBankListName(int BloodBankListId)
        {
            try
            {
                var obj = _context.Tb_BloodBankBillDataList.FirstOrDefault(x => x.BloodBankListId == BloodBankListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }

        }
    }
}