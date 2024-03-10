using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CuraHMS.Data.Models.Tables;
using Cura.HMS.Models.Context;

namespace Cura.HMS.Controllers.Master
{
    public class OutPatientBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public OutPatientBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.OutPatientList = _context.Tb_OutPatientBillData.OrderBy(x => x.OutPatientDataName).ToList();
             return View();
        }
        public IActionResult OutPatientBillDataList()
        {
            ViewBag.OutPatientList = _context.Tb_OutPatientBillData.OrderBy(x => x.OutPatientDataName).ToList();
            ViewBag.OutPatientListName = _context.Tb_OutPatientBillDataList.ToList();

            return View();
        }

        public JsonResult SaveOutPatientList(int OutPatientDataId, string OutPatientDataName)
        {
            try
            {
                if (OutPatientDataId == 0)
                {
                    var obj = new Tb_OutPatientBillData();
                    obj.OutPatientDataName = OutPatientDataName;
                    _context.Tb_OutPatientBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_OutPatientBillData.FirstOrDefault(x => x.OutPatientDataId == OutPatientDataId);
                    obj.OutPatientDataName = OutPatientDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }


        public JsonResult SaveOutPatientListItem(Tb_OutPatientBillDataList tb_OutPatientBillDataList)
        {
            try
            {
                if (tb_OutPatientBillDataList.OutPatientListId == 0)
                {
                    _context.Tb_OutPatientBillDataList.Add(tb_OutPatientBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_OutPatientBillDataList.FirstOrDefault(x => x.OutPatientListId == tb_OutPatientBillDataList.OutPatientListId);
                    obj.OutPatientDataId = tb_OutPatientBillDataList.OutPatientDataId;
                    obj.OutPatientListName = tb_OutPatientBillDataList.OutPatientListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetOutPatientItem(int OutPatientListId)
        {
            try
            {
                var obj = _context.Tb_OutPatientBillDataList.FirstOrDefault(x => x.OutPatientListId == OutPatientListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


    }
}