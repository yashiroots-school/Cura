using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Master
{
    public class GastroBillDataListController : Controller
    {
        private readonly CuraDbContext _context;

        public GastroBillDataListController(CuraDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GastroBillDataList()
        {
            ViewBag.GastroList = _context.Tb_GastroBillData.OrderBy(x => x.GastroDataName).ToList();
            ViewBag.GastroListName = _context.Tb_GastroBillDataList.ToList();

            return View();
        }


        public JsonResult SaveGastroList(int GastroDataId, string GastroDataName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(GastroDataName))
                {
                    return Json("Error: GastroDataName cannot be empty.");
                }

                if (GastroDataId == 0)
                {

                    var obj = new Tb_GastroBillData
                    {
                        GastroDataName = GastroDataName
                    };

                    _context.Tb_GastroBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Created Successfully!");
                }
                else
                {
                    // Update an existing entry
                    var obj = _context.Tb_GastroBillData.FirstOrDefault(x => x.GastroDataId == GastroDataId);
                    if (obj != null)
                    {
                        obj.GastroDataName = GastroDataName;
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

        public JsonResult SaveGastroListItem(Tb_GastroBillDataList tb_GastroBillDataList)
        {
            try
            {
                if (tb_GastroBillDataList.GastroListId == 0)
                {
                    _context.Tb_GastroBillDataList.Add(tb_GastroBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_GastroBillDataList.FirstOrDefault(x => x.GastroListId == tb_GastroBillDataList.GastroListId);
                    obj.GastroDataId = tb_GastroBillDataList.GastroDataId;
                    obj.GastroListName = tb_GastroBillDataList.GastroListName;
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
