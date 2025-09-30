using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Security.Claims;
using static Microsoft.AspNetCore.Razor.Language.TagHelperMetadata;
using System.Threading.Tasks;
using CuraHMS.DAL.Interface;
using static Dapper.SqlMapper;

namespace Cura.HMS.Controllers.Master
{
    public class CommonBillsController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _uow;
        public CommonBillsController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _uow = uow;

        }
        public IActionResult Index()
        {
            ViewBag.IsTopMenu = "false";
            var BillCodeList=_context.BillNameCode.Where(x=>x.IsActive==true).Select(x => new Tb_CommonBillData
            {
                BillCode = x.BillCode,
                BillName = x.BillName
            }).ToList();
            ViewBag.BillcodeList=BillCodeList;
            var result = (from a in _context.Tb_XrayBillData.OrderBy(x => x.XrayDataName)
                          join b in _context.Tb_XrayBillDataList on a.XrayDataId equals b.XrayDataId
                          select new Tb_XrayBillData
                          {
                              XrayDataId = a.XrayDataId,
                              XrayDataName = a.XrayDataName
                          }).ToList();
            ViewBag.EchoList = result;
            ViewBag.EchoListName = _context.Tb_XrayBillDataList.ToList();
            //var dept = (from m in _context.Tb_DepartmentConfigure
            //            select new Departments
            //            {
            //                DeptId = m.IdNumber,
            //                DeptName = m.Department
            //            }).ToList();
            // ViewBag.Department = dept;
            ViewBag.UserName = User.FindFirst(ClaimTypes.Name)?.Value;

            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();

            ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();


            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();

            // Retrieve department items from the database based on the departmentID
            var departmentItems = (from dl in _context.Tb_DataListItem
                                   join cbd in _context.Tb_ConsultancyBillDataList
                                   on dl.DataListItemId equals cbd.DepartmentId
                                   where dl.DataListId == departmentID
                                   orderby dl.DataListItem
                                   select new Tb_DataListItem
                                   {
                                       DataListItemId = dl.DataListItemId,
                                       DataListItem = dl.DataListItem,

                                   }).Distinct().ToList();


            // Store the department items in the ViewBag.Department property
            ViewBag.Department = departmentItems;

            // Retrieve hospital names
            var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
            ViewBag.HospitalNames = hospitalNames;
            return View();
        }
        public async Task<JsonResult> GetBillMasterItems(string billCode)
        {
            try
            {
                if (string.IsNullOrEmpty(billCode))
                    return Json(new { error = "BillCode is required." });

                // Prepare parameters
                var parameters = new Dictionary<string, string>
        {
            { "@BillCode", billCode }
        };

                // Create repository
                var _billRepo = _uow.GetSpRepository<Tb_CommonBillData>();
                List<Tb_CommonBillData> result = new List<Tb_CommonBillData>();

                // Call stored procedure
                await _billRepo.GetMultiResultSetDataAsync("usp_GetBillMasterData", parameters, (multiResult) =>
                {
                    if (multiResult is GridReader reader)
                    {
                        result = reader.Read<Tb_CommonBillData>().ToList();
                    }
                });

                return Json(new
                {
                    success = true,
                    //count = result.Count,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while fetching bill master data.",
                    error = ex.Message
                });
            }
        }
    }
}
