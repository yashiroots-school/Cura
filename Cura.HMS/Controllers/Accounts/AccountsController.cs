using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers.Accounts
{
    public class AccountsController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountsController(CuraDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
                ;
        }
        public IActionResult Index()
        {
            GetPermissionsForCurrentUser();
            ViewBag.IsTopMenu = "false";
            ViewBag.DepartmentList = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Department".Trim().ToLower()).ToList();

            var loginUserRole = GetCurrentUserRole(User);
            if (loginUserRole == "SuperAdmin" || loginUserRole == "Admin" || loginUserRole == "Account" || loginUserRole == "OfficeStaff")
            {
                ViewBag.IsLabIn = false;
            }
            else
            {
                ViewBag.IsLabIn = true;
            }

            return View();
        }
        private void GetPermissionsForCurrentUser()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                //var IsCreate = false;
                Boolean IsViewCoommonBilling = false;
                //var IsEdit = false;
                //var IsDelete = false;
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    ViewBag.IsSuperAdmin = true;
                    //IsCreate = true;
                    IsViewCoommonBilling = true;
                    //IsDelete = true;
                    //IsEdit = true;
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

                    var reslut = Permission.Where(x => x.ModuleName.Equals("Billing") && x.SubModuleName.Equals("CommonBilling")).FirstOrDefault();
                    if (reslut != null)
                    {
                        IsViewCoommonBilling = true;
                        //IsCreate = reslut.Create;
                        //IsView = reslut.View;
                    }
                }

                ViewBag.IsViewCoommonBilling = IsViewCoommonBilling;
                //ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
                //ViewBag.IsDelete = IsDelete == null ? false : IsDelete; ;
                //ViewBag.IsEdit = IsEdit == null ? false : IsEdit; ;
                //ViewBag.IsView = IsView == null ? false : IsView;
            }
            catch (Exception ex)
            {
            }
        }

    }
}