using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers
{
    public class InstitutionController : Controller
    {
        private readonly CuraDbContext _context;

        public InstitutionController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Institution()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            ViewBag.Institution = _context.Tb_Institution.ToList();
            return View();
        }
        public JsonResult SaveItem(Tb_Institution tb_Institution)
        {
            try
            {
                if (tb_Institution.InstituteName == " ")
                {

                    Tb_Institution tb_Institut = new Tb_Institution();
                    tb_Institut.InstituteName = tb_Institution.InstituteName;
                    tb_Institut.Id = tb_Institution.Id;
                    tb_Institut.PhoneNo = tb_Institution.PhoneNo;
                    tb_Institut.EmailId = tb_Institution.EmailId;
                    tb_Institut.Address = tb_Institution.Address;
                    _context.Tb_Institution.Add(tb_Institut);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {

                    var obj = _context.Tb_Institution.FirstOrDefault(x => x.InstituteName == tb_Institution.InstituteName);
                    obj.InstituteName = tb_Institution.InstituteName;
                    obj.Id = tb_Institution.Id;
                    obj.PhoneNo = tb_Institution.PhoneNo;
                    obj.EmailId = tb_Institution.EmailId;
                    obj.Address = tb_Institution.Address;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }


            catch (Exception ex)
            {
                return Json("Error");
            }
}
        public JsonResult GetDataItem(int Id)
        {
            try
            {
                var obj = _context.Tb_Institution.FirstOrDefault(x => x.InstituteName =="");
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }

    }
}




    
