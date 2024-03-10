using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Controllers
{
    public class EcgConsultancyController : BaseHMSController
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public EcgConsultancyController(CuraDbContext context,
           UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;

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
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("EcgConsultancy")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }
                    else
                    {
                        var reslut = Permission.Where(x => x.ModuleName.Equals("Reports") && x.SubModuleName.Equals("EcgConsultancySummary")).FirstOrDefault();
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
       
    }
}
