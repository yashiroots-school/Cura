using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class ENTBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public ENTBillDataListController(CuraDbContext context)
        {
            _context = context;
        }


        public IActionResult ENTBillDataList()
        {
            ViewBag.ENTList = _context.Tb_ENTBillData.OrderBy(x => x.ENTDataName).ToList();
            ViewBag.ENTListName = _context.Tb_ENTBillDataList.ToList();
            return View();
        }

        public JsonResult SaveENTList(int ENTDataId, string ENTDataName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ENTDataName))
                {
                    return Json("Error: GastroDataName cannot be empty.");
                }

                if (ENTDataId == 0)
                {

                    var obj = new Tb_ENTBillData
                    {
                        ENTDataName = ENTDataName
                    };

                    _context.Tb_ENTBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    // Update an existing entry
                    var obj = _context.Tb_ENTBillData.FirstOrDefault(x => x.ENTDataId == ENTDataId);
                    if (obj != null)
                    {
                        obj.ENTDataName = ENTDataName;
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


        public JsonResult SaveENTListItem(Tb_ENTBillDataList tb_ENTBillDataList)
        {
            try
            {
                if (tb_ENTBillDataList.ENTListId == 0)
                {
                    _context.Tb_ENTBillDataList.Add(tb_ENTBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_ENTBillDataList.FirstOrDefault(x => x.ENTListId == tb_ENTBillDataList.ENTListId);
                    obj.ENTDataId = tb_ENTBillDataList.ENTDataId;
                    obj.ENTListName = tb_ENTBillDataList.ENTListName;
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
