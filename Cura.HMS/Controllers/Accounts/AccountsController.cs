using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Accounts
{
    public class AccountsController : Controller
    {
        private readonly CuraDbContext _context;
        public AccountsController(CuraDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.IsTopMenu = "false";
            ViewBag.DepartmentList = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Department".Trim().ToLower()).ToList();
            return View();
        }
    }
}