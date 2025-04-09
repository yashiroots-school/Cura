using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class ConsultancyBillDataListController : Controller
    {

        private readonly CuraDbContext _context;

        public ConsultancyBillDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.ConsultancyList = _context.Tb_ConsultancyBillData.OrderBy(x => x.ConsultancyDataName).ToList();
            return View();
        }
        public IActionResult ConsultancyBillDataList()
        {

            ViewBag.ConsultancyList = _context.Tb_ConsultancyBillData.OrderBy(x => x.ConsultancyDataName).ToList();
            ViewBag.ConsultancyListName = _context.Tb_ConsultancyBillDataList.ToList();

            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();

            ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();

            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.DataListId == departmentID).OrderBy(x => x.DataListItem).ToList();

            ViewBag.Employee = _context.Tb_DepartmentConfigure.Where(x => x.Designation.ToLower() == "doctor".ToLower()).OrderBy(x => x.Name).ToList();

            var patientTyp = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() == "general").FirstOrDefault();

            ViewBag.PatientTypeId = patientTyp != null ? patientTyp.DataListItemId : 0;
            ViewBag.PatientTypeName = patientTyp != null ? patientTyp.DataListItem : ""; ;
            return View();
        }
        public JsonResult SaveConsultancyList(int ConsultancyDataId, string ConsultancyDataName)
        {
            try
            {
                if (ConsultancyDataId == 0)
                {
                    var obj = new Tb_ConsultancyBillData();
                    obj.ConsultancyDataName = ConsultancyDataName;
                    _context.Tb_ConsultancyBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_ConsultancyBillData.FirstOrDefault(x => x.ConsultancyDataId == ConsultancyDataId);
                    obj.ConsultancyDataName = ConsultancyDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult DeleteConsultancyList(int ConsultancyDataId)
        {
            try
            {
                var obj = _context.Tb_ConsultancyBillDataList.FirstOrDefault(x => x.ConsultancyListId == ConsultancyDataId);

                if (obj != null)
                {
                    _context.Tb_ConsultancyBillDataList.Remove(obj);
                    _context.SaveChanges();
                }
                return Json("Deleted Successfully!");               
                
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveConsultancyListItem(Tb_ConsultancyBillDataList tb_ConsultancyBillDataList)
        {
            try
            {
                if (tb_ConsultancyBillDataList.ConsultancyListId == 0)
                {
                    _context.Tb_ConsultancyBillDataList.Add(tb_ConsultancyBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_ConsultancyBillDataList.FirstOrDefault(x => x.ConsultancyListId == tb_ConsultancyBillDataList.ConsultancyListId);
                    obj.ConsultancyDataId = tb_ConsultancyBillDataList.ConsultancyDataId;
                    obj.ConsultancyListName = tb_ConsultancyBillDataList.ConsultancyListName;
                    obj.NoofDays = tb_ConsultancyBillDataList.NoofDays;
                    obj.PatiebtType = tb_ConsultancyBillDataList.PatiebtType;
                    obj.DoctorId = tb_ConsultancyBillDataList.DoctorId;
                    obj.DepartmentId = tb_ConsultancyBillDataList.DepartmentId;
                    obj.AfterDaysValue = tb_ConsultancyBillDataList.AfterDaysValue;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetConsultancyListName(int ConsultancyListId)
        {
            try
            {
                var obj = _context.Tb_ConsultancyBillDataList.FirstOrDefault(x => x.ConsultancyListId == ConsultancyListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
    }
}