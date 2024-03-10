using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CuraHMS.Data.Models.Tables;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class XrayBillDataListController : Controller
    {

        private readonly CuraDbContext _context;

        public XrayBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.XrayList = _context.Tb_XrayBillData.OrderBy(x => x.XrayDataName).ToList();
            return View();
        }
        public IActionResult XrayBillDataList()
        {
            ViewBag.XrayList = _context.Tb_XrayBillData.OrderBy(x => x.XrayDataName).ToList();
            ViewBag.XrayListName = _context.Tb_XrayBillDataList.ToList();

            return View();
        }
        public JsonResult UpdateXrayData(int EchoListId, string EchoListName, string EchoDataName)
        {
            try
            {
                var rec = _context.Tb_XrayBillDataList.Find(EchoListId);
                rec.XrayListName = EchoDataName;
                _context.Tb_XrayBillDataList.Update(rec);

                var data = _context.Tb_XrayBillData.Find(rec.XrayDataId);
                data.XrayDataName = EchoListName;
                _context.Tb_XrayBillData.Update(data);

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
                    var rec = _context.Tb_XrayBillDataList.Find(id);
                    _context.Tb_XrayBillDataList.Remove(rec);

                    var data = _context.Tb_XrayBillDataList.Find(rec.XrayDataId);
                    _context.Tb_XrayBillDataList.Remove(data);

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

        public JsonResult SaveXrayList(int XrayDataId, string XrayDataName)
        {
            try
            {
                if (XrayDataId == 0)
                {
                    var obj = new Tb_XrayBillData();
                    obj.XrayDataName = XrayDataName;
                    _context.Tb_XrayBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_XrayBillData.FirstOrDefault(x => x.XrayDataId == XrayDataId);
                    obj.XrayDataName = XrayDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveXrayListItem(Tb_XrayBillDataList tb_XrayBillDataList)
        {
            try
            {
                if (tb_XrayBillDataList.XrayListId == 0)
                {
                    _context.Tb_XrayBillDataList.Add(tb_XrayBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_XrayBillDataList.FirstOrDefault(x => x.XrayListId == tb_XrayBillDataList.XrayListId);
                    obj.XrayDataId = tb_XrayBillDataList.XrayDataId;
                    obj.XrayListName = tb_XrayBillDataList.XrayListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetXrayListName(int XrayListId)
        {
            try
            {
                var obj = _context.Tb_XrayBillDataList.FirstOrDefault(x => x.XrayListId == XrayListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }

        }

    }
}