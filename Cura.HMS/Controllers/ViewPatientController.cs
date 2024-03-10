using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers
{
    public class ViewPatientController : Controller
    {
        private readonly CuraDbContext _context;

        public ViewPatientController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult ViewPatient()
        {
            return View();
        }
        public JsonResult GetViewById(int Id)
        {
            var viewDetails = _context.Tb_PatientRegistration.FirstOrDefault(x => x.PatientRegistrationId == Id);
            return Json(viewDetails);
        }

       
    }
}