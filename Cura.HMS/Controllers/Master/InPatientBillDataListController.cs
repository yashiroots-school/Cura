using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class InPatientBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public InPatientBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.InPatientBillList = _context.Tb_InPatientBillData.OrderBy(x => x.PatientBillDataName).ToList();
            return View();
        }
        public IActionResult InPatientBillDataList()
        {
            ViewBag.InPatientBillList = _context.Tb_InPatientBillData.OrderBy(x => x.PatientBillDataName).ToList();
            ViewBag.InPatientBillListName = _context.Tb_InPatientBillDataList.ToList();
            return View();
        }
        public JsonResult SaveInPatientList(int InPatientDataId, string InPatientDataName)
        {
            try
            {
                if (InPatientDataId == 0)
                {
                    var obj = new Tb_InPatientBillData();
                    obj.PatientBillDataName = InPatientDataName;
                    _context.Tb_InPatientBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_InPatientBillData.FirstOrDefault(x => x.PatientBillDataId == InPatientDataId);
                    obj.PatientBillDataName = InPatientDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveInPatientListItem(Tb_InPatientBillDataList tb_InPatientBillDataList)
        {
            try
            {
                if (tb_InPatientBillDataList.InPatientBillListId == 0)
                {
                    _context.Tb_InPatientBillDataList.Add(tb_InPatientBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_InPatientBillDataList.FirstOrDefault(x => x.InPatientBillListId == tb_InPatientBillDataList.InPatientBillListId);
                    obj.PatientBillDataId = tb_InPatientBillDataList.PatientBillDataId;
                    obj.InPatientBillListName = tb_InPatientBillDataList.InPatientBillListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        public JsonResult GetInPatientListName(int InPatientBillListId)
        {
            try
            {
                var obj = _context.Tb_InPatientBillDataList.FirstOrDefault(x => x.InPatientBillListId == InPatientBillListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }

    }
}