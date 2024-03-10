using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class InvestigationDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public InvestigationDataListController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.InvestigationList = _context.Tb_InvestigationData.OrderBy(x => x.InvestigationListName).ToList();
            return View();
        }
        public IActionResult InvestigationDataList()
        {
            ViewBag.InvestigationList = _context.Tb_InvestigationData.OrderBy(x => x.InvestigationListName).ToList();
            ViewBag.InvestigationListItem = _context.Tb_InvestigationDataList.ToList();

            return View();
        }
        public JsonResult SaveInvestigationList(int InvestigationDataId, string InvestigationDataName)
        {
            try
            {
                if (InvestigationDataId == 0)
                {
                    var obj = new Tb_InvestigationData();
                    obj.InvestigationListName = InvestigationDataName;
                    _context.Tb_InvestigationData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_InvestigationData.FirstOrDefault(x => x.InvestigationListId == InvestigationDataId); 
                    obj.InvestigationListName = InvestigationDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveInvestigationListItem(Tb_InvestigationDataList tb_InvestigationDataList)
        {
            try
            {
                if (tb_InvestigationDataList.InvestigationDataId == 0)
                {
                    _context.Tb_InvestigationDataList.Add(tb_InvestigationDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_InvestigationDataList.FirstOrDefault(x => x.InvestigationDataId == tb_InvestigationDataList.InvestigationDataId); 
                    obj.InvestigationListId = tb_InvestigationDataList.InvestigationDataId;
                    obj.InvestigationListItem = tb_InvestigationDataList.InvestigationListItem;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetInvestigationListItem(int InvestigationDataId)
        {
            try
            {
                var obj = _context.Tb_InvestigationDataList.FirstOrDefault(x => x.InvestigationDataId == InvestigationDataId);
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
    }
}