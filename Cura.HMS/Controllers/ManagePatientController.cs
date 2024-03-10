using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using ClosedXML.Excel;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Cura.HMS.Models;

namespace Cura.HMS.Controllers
{
    public class ManagePatientController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public ManagePatientController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public void GetPermissionsForCurrentUser()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                var IsEdit = false;
                var IsPrint = false;
                var IsCreate = false;
                var IsDelete = false;
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    IsEdit = true;
                    IsPrint = true;
                    IsCreate = true;
                    IsDelete = true;
                }
                else
                {
                    var Permission = (from a in _context.Tb_RolePermissions
                                      join b in _context.Tb_Modules on a.ModuleId equals b.ModuleId
                                      join c in _context.Tb_ModuleItems on a.SubModuleId equals c.ModuleItemId
                                      where a.RoleId == loginUserRoles.RoleId
                                      select new MenuRolePermissionModel
                                      {
                                          RoleId = a.RoleId,
                                          ModuleName = b.ModuleName,
                                          SubModuleName = c.ItemName,
                                          Create = a.Create,
                                          Edit = a.Edit,
                                          Delete = a.Delete,
                                          View = a.View
                                      }).ToList();

                    var result = Permission.Where(x => x.ModuleName.Equals("Reception") && x.SubModuleName.Equals("PatientRegistration")).FirstOrDefault();
                    if (result != null)
                    {
                        IsEdit = result.Edit;
                        IsPrint = result.View;
                        IsCreate = result.Create;
                        IsDelete = result.Create;
                    }

                }
                ViewBag.IsEdit = IsEdit;
                ViewBag.IsPrint = IsPrint;
                ViewBag.IsCreate = IsCreate;
                ViewBag.IsDelete = IsDelete;
            }
            catch (Exception ex)
            {
            }
            //return Json("");
        }
        public IActionResult ManagePatient()
        {
            try
            {
                var data = _context.Tb_PatientRegistration.Where(x => x.AdmissionDate.Date == DateTime.Today);
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                GetPermissionsForCurrentUser();
                ViewBag.District = _context.Tb_DataListItem.Where(x => x.DataListId == 2).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Tehsil = _context.Tb_DataListItem.Where(x => x.DataListId == 5).OrderBy(x => x.DataListItem).ToList();
                ViewBag.Village = _context.Tb_DataListItem.Where(x => x.DataListId == 7).OrderBy(x => x.DataListItem).ToList();

                return View(data);
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public async Task<IActionResult> GetPatientDetails([FromBody]DtParameters dtParameters, string fromDate, string toDate,
            string age, string sex, string religion, string filterDistrict, string filterTehsil, string filterVillage)
        {
            try
            {
                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;

                var loginUserRoll = GetCurrentUserRole(User);

                if (dtParameters.Order != null)
                {
                    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                }
                else
                {
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }
                var startDate = Convert.ToDateTime(fromDate);
                var endDate = Convert.ToDateTime(toDate).AddHours(23).AddMinutes(59).AddSeconds(59);

                List<Tb_PatientRegistration> result = null;
                if (!string.IsNullOrWhiteSpace(searchBy))
                {
                    searchBy = searchBy.ToUpper();

                    result = await (from p in _context.Tb_PatientRegistration
                                    join district in _context.Tb_DataListItem on p.District equals district.DataListItemId.ToString()
                                    into x
                                    from district in x.DefaultIfEmpty()
                                    join tehsil in _context.Tb_DataListItem on p.Tehsil equals tehsil.DataListItemId.ToString()
                                    into y
                                    from tehsil in y.DefaultIfEmpty()
                                    join village in _context.Tb_DataListItem on p.Village equals village.DataListItemId.ToString()
                                    into z
                                    from village in z.DefaultIfEmpty()
                                    join title in _context.Tb_DataListItem on p.Title equals title.DataListItemId.ToString()
                                    into t
                                    from title in t.DefaultIfEmpty()
                                    where p.AdmissionDate.Date >= startDate && p.AdmissionDate <= endDate
                                    && (string.IsNullOrEmpty(age) || p.Age == age)
                                    && (string.IsNullOrEmpty(sex) || p.Sex == sex)
                                    && (string.IsNullOrEmpty(filterDistrict) || p.District == filterDistrict)
                                    && (string.IsNullOrEmpty(filterTehsil) || p.Tehsil == filterTehsil)
                                    && (string.IsNullOrEmpty(filterVillage) || p.Sex == filterVillage)
                                    && ((!string.IsNullOrWhiteSpace(p.Name) && p.Name.ToUpper().Contains(searchBy))
                                    || (!string.IsNullOrWhiteSpace(p.CardNo) && p.CardNo.ToUpper().Contains(searchBy))
                                    || (!string.IsNullOrWhiteSpace(p.BatchNo) && p.BatchNo.ToUpper().Contains(searchBy))
                                    || (!string.IsNullOrWhiteSpace(p.CareOf) && p.CareOf.ToUpper().Contains(searchBy))
                                    || (!string.IsNullOrWhiteSpace(p.ContactNumber) && p.ContactNumber.ToUpper().Contains(searchBy))
                                    || (!string.IsNullOrWhiteSpace(p.Address) && p.Address.ToUpper().Contains(searchBy))
                                    || (!string.IsNullOrWhiteSpace(p.RegisteredBy) && p.RegisteredBy.ToUpper().Contains(searchBy)))
                                    select new Tb_PatientRegistration
                                    {
                                        Name = p.Name,
                                        CardNo = p.CardNo,
                                        BatchNo = p.BatchNo,
                                        Title = title != null ? title.DataListItem : null,
                                        CareOf = p.CareOf,
                                        ContactNumber = p.ContactNumber,
                                        Address = p.Address,
                                        Age = p.Age,
                                        Sex = p.Sex,
                                        Religion = p.Religion,
                                        RegisteredBy = p.RegisteredBy,
                                        District = district != null ? district.DataListItem : null,
                                        Tehsil = tehsil != null ? tehsil.DataListItem : null,
                                        Village = village != null ? village.DataListItem : null,
                                        PatientRegistrationId = p.PatientRegistrationId,
                                        EditedBy = p.EditedBy,
                                        CancelledBy = p.CancelledBy,
                                        isCancelled = p.isCancelled
                                    }).OrderByDynamic(orderCriteria, orderAscendingDirection ? DtOrderDir.Asc : DtOrderDir.Desc).ToListAsync();
                }
                else
                {
                    result = await (from p in _context.Tb_PatientRegistration
                                    join district in _context.Tb_DataListItem on p.District equals district.DataListItemId.ToString()
                                    into x
                                    from district in x.DefaultIfEmpty()
                                    join tehsil in _context.Tb_DataListItem on p.Tehsil equals tehsil.DataListItemId.ToString()
                                    into y
                                    from tehsil in y.DefaultIfEmpty()
                                    join village in _context.Tb_DataListItem on p.Village equals village.DataListItemId.ToString()
                                    into z
                                    from village in z.DefaultIfEmpty()
                                    join title in _context.Tb_DataListItem on p.Title equals title.DataListItemId.ToString()
                                    into t
                                    from title in t.DefaultIfEmpty()
                                    where p.AdmissionDate.Date >= startDate && p.AdmissionDate <= endDate
                                    && (string.IsNullOrEmpty(age) || p.Age == age)
                                    && (string.IsNullOrEmpty(sex) || p.Sex == sex)
                                    && (string.IsNullOrEmpty(filterDistrict) || p.District == filterDistrict)
                                    && (string.IsNullOrEmpty(filterTehsil) || p.Tehsil == filterTehsil)
                                    && (string.IsNullOrEmpty(filterVillage) || p.Sex == filterVillage)
                                    select new Tb_PatientRegistration
                                    {
                                        Name = p.Name,
                                        CardNo = p.CardNo,
                                        BatchNo = p.BatchNo,
                                        Title = title != null ? title.DataListItem : null,
                                        CareOf = p.CareOf,
                                        ContactNumber = p.ContactNumber,
                                        Address = p.Address,
                                        Age = p.Age,
                                        Sex = p.Sex,
                                        Religion = p.Religion,
                                        RegisteredBy = p.RegisteredBy,
                                        District = district != null ? district.DataListItem : null,
                                        Tehsil = tehsil != null ? tehsil.DataListItem : null,
                                        Village = village != null ? village.DataListItem : null,
                                        PatientRegistrationId = p.PatientRegistrationId,
                                        EditedBy = p.EditedBy,
                                        CancelledBy = p.CancelledBy,
                                        isCancelled = p.isCancelled
                                    }).OrderByDynamic(orderCriteria, orderAscendingDirection ? DtOrderDir.Asc : DtOrderDir.Desc).ToListAsync();
                }


                //if (!string.IsNullOrEmpty(searchBy))
                //{
                //    result = result.Where(r => r.Name != null && r.Name.ToUpper().Contains(searchBy.ToUpper()) || r.CardNo != null && r.CardNo.ToUpper().Contains(searchBy.ToUpper()) ||
                //    r.BatchNo != null && r.BatchNo.ToUpper().Contains(searchBy.ToUpper()) || r.CareOf != null && r.CareOf.ToUpper().Contains(searchBy.ToUpper())
                //    || r.ContactNumber != null && r.ContactNumber.ToUpper().Contains(searchBy.ToUpper()) || r.Address != null && r.Address.ToUpper().Contains(searchBy.ToUpper())
                //    || r.RegisteredBy != null && r.RegisteredBy.ToUpper().Contains(searchBy.ToUpper())).ToList();
                //}

                //result = orderAscendingDirection ? result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Asc).ToList() : result.AsQueryable().OrderByDynamic(orderCriteria, DtOrderDir.Desc).ToList();

                var filteredResultsCount = result.Count();
                var totalResultsCount = await _context.Tb_PatientRegistration.Where(x => x.AdmissionDate.Date >= startDate && x.AdmissionDate <= endDate).CountAsync();

                var resultSet = result
                       .Skip(dtParameters.Start)
                       .Take(dtParameters.Length)
                       .ToList();

                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = resultSet
                });
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public FileResult GetManagePatientExcelReport(string fromDate, string toDate,
            string age, string sex, string religion, string filterDistrict, string filterTehsil, string filterVillage)
        {
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    var workbook = new XLWorkbook();

                    var startDate = Convert.ToDateTime(fromDate);
                    var endDate = Convert.ToDateTime(toDate).AddHours(23).AddMinutes(59).AddSeconds(59);

                    var result = (from p in _context.Tb_PatientRegistration
                                  join district in _context.Tb_DataListItem on p.District equals district.DataListItemId.ToString()
                                  into x
                                  from district in x.DefaultIfEmpty()
                                  join tehsil in _context.Tb_DataListItem on p.Tehsil equals tehsil.DataListItemId.ToString()
                                  into y
                                  from tehsil in y.DefaultIfEmpty()
                                  join village in _context.Tb_DataListItem on p.Village equals village.DataListItemId.ToString()
                                  into z
                                  from village in z.DefaultIfEmpty()
                                  where p.AdmissionDate.Date >= startDate && p.AdmissionDate <= endDate
                                  && (string.IsNullOrEmpty(age) || p.Age == age)
                                  && (string.IsNullOrEmpty(sex) || p.Sex == sex)
                                  && (string.IsNullOrEmpty(filterDistrict) || p.District == filterDistrict)
                                  && (string.IsNullOrEmpty(filterTehsil) || p.Tehsil == filterTehsil)
                                  && (string.IsNullOrEmpty(filterVillage) || p.Sex == filterVillage)
                                  select new
                                  {
                                      Name = p.Name,
                                      CardNo = p.CardNo,
                                      BatchNo = p.BatchNo,
                                      CareOf = p.CareOf,
                                      ContactNumber = p.ContactNumber,
                                      Address = p.Address,
                                      Age = p.Age,
                                      Sex = p.Sex,
                                      Religion = p.Religion,
                                      RegisteredBy = p.RegisteredBy,
                                      District = district != null ? district.DataListItem : null,
                                      Tehsil = tehsil != null ? tehsil.DataListItem : null,
                                      Village = village != null ? village.DataListItem : null,
                                  }).ToList();

                    var worksheet = workbook.Worksheets.Add("ManagePatient");

                    var columnNames = GetFieldNames(result.FirstOrDefault());

                    for (int i = 0; i < columnNames.Count(); i++)
                    {
                        worksheet.Cell(1, i + 1).Value = columnNames[i];
                    }

                    worksheet.Cell(2, 1).InsertData(result);

                    workbook.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    return this.File(
                        fileContents: stream.ToArray(),
                        contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileDownloadName: "ManagePatient_" + fromDate.Replace("\"", "") + "_" + toDate.Replace("\"", "") + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IActionResult ViewPatient(int id)
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                var data = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == id).FirstOrDefault();

                ViewBag.District = _context.Tb_DataListItem.Where(x => x.DataListItemId == Convert.ToInt32(data.District)).Select(x => x.DataListItem).FirstOrDefault();
                ViewBag.State = _context.Tb_DataListItem.Where(x => x.DataListItemId == Convert.ToInt32(data.State)).Select(x => x.DataListItem).FirstOrDefault();
                ViewBag.City = _context.Tb_DataListItem.Where(x => x.DataListItemId == Convert.ToInt32(data.City)).Select(x => x.DataListItem).FirstOrDefault();
                ViewBag.Tehsil = _context.Tb_DataListItem.Where(x => x.DataListItemId == Convert.ToInt32(data.Tehsil)).Select(x => x.DataListItem).FirstOrDefault();
                ViewBag.Village = _context.Tb_DataListItem.Where(x => x.DataListItemId == Convert.ToInt32(data.Village)).Select(x => x.DataListItem).FirstOrDefault();

                return View(data);
            }
            catch (Exception ex)
            {

                return null;
            }

        }
        public ActionResult Report()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}