using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers
{
    public class LabInvetigationConsultancyController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LabInvetigationConsultancyController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            GetPermissionsForCurrentUser(true);
            ViewBag.IsTopMenu = "false";
            return View();
        }
        public void GetPermissionsForCurrentUser(bool IsConsultancy)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                var IsCreate = false;
                var IsView = false;

                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    IsCreate = true;
                    IsView = true;
                }
                else
                {
                    var Permission = (from a in _context.Tb_RolePermissions
                                      join b in _context.Tb_LeftMenus on a.MenuId equals b.LeftMenuId
                                      join c in _context.Tb_LeftSideMenusSubItems on a.SubMenuId equals c.LeftSideMenusSubItemsId
                                      where a.RoleId == loginUserRoles.RoleId
                                      select new MenuRolePermissionModel
                                      {
                                          RoleId = a.RoleId,
                                          ModuleName = b.Name,
                                          SubModuleName = c.SubItemName,
                                          Create = a.Create,
                                          Edit = a.Edit,
                                          Delete = a.Delete,
                                          View = a.View
                                      }).ToList();

                    if (IsConsultancy)
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("LabInvestigation")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else 
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("LabInvestigationSummary")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    
                }

                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
                ViewBag.IsView = IsView == null ? false : IsView;
            }
            catch (Exception ex)
            {
                //return Json("");
            }
        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters,string fromdate=null,string todate=null)
        {
            try
            {

                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;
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
                //var purchaseOrderItemIds = _context.Tb_StockDetails.Select(x => x.PurchaseOrderItemId);

                var result = (from m in _context.Tb_LabBills
                                select new
                                {
                                    type = "Echo",
                                    id = m.LabBillId,
                                    patientName = _context.Tb_PatientRegistration.Where(x => x.CardNo == m.cardNo).Select(x => x.Name).FirstOrDefault()?? _context.Tb_NonHospitalPatient.Where(x => x.UHID == m.cardNo).Select(x => x.Name).FirstOrDefault(),
                                    DoctorName = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == (long)m.DepartmentId).Select(x => x.Name).FirstOrDefault(),
                                    Department = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == (long)m.DepartmentId).Select(x => x.Department).FirstOrDefault(),
                                    BillDate = m.BillDate.ToString("dd/MM/yyyy"),
                                    TotalReceived = m.ReceivedAmount,
                                    TotalBill = m.TotalAmount,
                                    UserName = _context.Users.Where(x=>x.Id==m.UserId).Select(x=>x.UserName).FirstOrDefault(),//_userManager.FindByIdAsync(m.UserId.ToString()),
                                    due = m.DueAmount,
                                }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.patientName != null && r.patientName.ToUpper().Contains(searchBy.ToUpper()))

                    ).ToList();
                }

                var filteredResultsCount = result.Count();
               
                var totalResultsCount = result.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = result
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }
    }
}