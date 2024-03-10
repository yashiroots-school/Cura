using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Tables;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers
{
    public class LoginGenerateController : Controller
    {
        //public CuraDbContext db = new CuraDbContext();
        //public LoginGenerateController(CuraDbContext db1)
        //{
        //    db = db1;
        //}
        public IActionResult Index()
        {
            var model = new Tb_AuthorizedUser();
            return View(model);
        }
    }
}