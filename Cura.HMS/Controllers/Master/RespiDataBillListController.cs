using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class RespiDataBillListController : Controller
    {

        private readonly CuraDbContext _context;

        public RespiDataBillListController(CuraDbContext context)
        {
            _context = context;
        }


        public IActionResult RespiBillDataList()
        {
            ViewBag.RespiList = _context.Tb_RespiBillData.OrderBy(x => x.RespiDataName).ToList();
            ViewBag.RespiListName = _context.Tb_RespiBillDataList.ToList();
            return View();
        }

        public JsonResult SaveRespiList(int RespiDataId, string RespiDataName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RespiDataName))
                {
                    return Json("Error: GastroDataName cannot be empty.");
                }

                if (RespiDataId == 0)
                {

                    var obj = new Tb_RespiBillData
                    {
                        RespiDataName = RespiDataName
                    };

                    _context.Tb_RespiBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    // Update an existing entry
                    var obj = _context.Tb_RespiBillData.FirstOrDefault(x => x.RespiDataId == RespiDataId);
                    if (obj != null)
                    {
                        obj.RespiDataName = RespiDataName;
                        _context.SaveChanges();
                        return Json("Updated Successfully!");
                    }
                    else
                    {
                        return Json("Error: Entry not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                return Json("Error: " + ex.Message);
            }
        }


        public JsonResult SaveRespiListItem(Tb_RespiBillDataList tb_RespiBillDataList)
        {
            try
            {
                if (tb_RespiBillDataList.RespiListId == 0)
                {
                    _context.Tb_RespiBillDataList.Add(tb_RespiBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_ENTBillDataList.FirstOrDefault(x => x.ENTListId == tb_RespiBillDataList.RespiListId);
                    obj.ENTDataId = tb_RespiBillDataList.RespiDataId;
                    obj.ENTListName = tb_RespiBillDataList.RespiListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
    }
}
