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
    public class InsuranceController : Controller
    {

        private readonly CuraDbContext _context;

        public InsuranceController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Insurance()
        {
            HttpContext.Session.SetString("IsTopMenu", "false");
            ViewBag.IsTopMenu = "false";
            ViewBag.Insurance = _context.Tb_Insurance.ToList();
            return View();
        }
        public JsonResult SaveItem(Tb_Insurance tb_Insurance)
        {
            try
            {

                Tb_Insurance tb_Insurance1 = new Tb_Insurance();
                tb_Insurance1.InsuranceName = tb_Insurance.InsuranceName;
                tb_Insurance1.Id = tb_Insurance.Id;
                tb_Insurance1.PhoneNo = tb_Insurance.PhoneNo;
                tb_Insurance1.EmailId = tb_Insurance.EmailId;
                tb_Insurance1.Address = tb_Insurance.Address;
                _context.Tb_Insurances.Add(tb_Insurance1);
                _context.SaveChanges();
                return Json("Created Successfully!");
            }


            catch (Exception ex)
            {
                return Json("Error");
            }


        }
    }
}