using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers
{
    [Authorize(Roles = "Admin,HR,SuperAdmin")]
    public class AdministrationController : Controller
    {
        public readonly RoleManager<ApplicationRole> roleManager;

        public UserManager<ApplicationUser> Usermanager { get; }
        public readonly CuraDbContext _Context;



        public AdministrationController(RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> usermanager, CuraDbContext Context)
        {
            this.roleManager = roleManager;
            Usermanager = usermanager;
            _Context = Context;
        }


        [HttpGet]
        public IActionResult CreateRole()
        {
            ViewBag.IsTopMenu = "false";

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleModel createRoleModel)
        {
            var errors = string.Empty;

            if (ModelState.IsValid)
            {
                ApplicationRole identityRole = new ApplicationRole
                {
                    Name = createRoleModel.RoleName
                };

                IdentityResult result = await roleManager.CreateAsync(identityRole);

                if (result.Succeeded)
                {
                    return Json("Data Saved Successfully");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                    errors = errors + Environment.NewLine + error.Description;
                }
            }

            return Json("Error Occured: " + errors);
        }

        [HttpGet]
        public IActionResult ManageRoles()
        {
            var roles = roleManager.Roles;
            ViewBag.IsTopMenu = "false";

            return View(roles);
        }
        [HttpGet]
        public IActionResult ManageRolesPermissions()
        {
            try
            {
                var roles = roleManager.Roles;
                ViewBag.dept = _Context.Department.ToList();
                ViewBag.Staff = _Context.Tb_Staff.ToList();
                ViewBag.RoleList = _Context.Roles.Where(x=>x.Name!="SuperAdmin").ToList();
                ViewBag.Module = _Context.Tb_Modules.ToList();
                ViewBag.Menu = _Context.Tb_LeftMenus.ToList();
                ViewBag.IsTopMenu = "false";
                return View(roles);
            }
            catch (Exception ex)
            {
                return View("Something is wrong");
            }

        }
        public JsonResult SaveMenuPermission(int MenuId, int SubMenuId, bool create, bool View, bool Edit, bool Delete, int rollid)
        {
            try
            {
                var result = _Context.Tb_RolePermissions.Where(x=>x.MenuId == MenuId && x.RoleId == rollid && x.SubMenuId == SubMenuId).FirstOrDefault();
                if (result == null)
                {
                    var temp = new Tb_RolePermissions();
                    temp.MenuId = MenuId;
                    temp.SubMenuId = SubMenuId;
                    temp.RoleId = rollid;

                    if (create) { temp.Create = true; } else { temp.Create = false; }
                    if (View) { temp.View = true; } else { temp.View = false; }
                    if (Delete) { temp.Delete = true; } else { temp.Delete = false; }
                    if (Edit) { temp.Edit = true; } else { temp.Edit = false; }

                    _Context.Tb_RolePermissions.Add(temp);
                    _Context.SaveChanges();
                }
                else
                {
                    result.SubMenuId = SubMenuId;
                    if (create) { result.Create = true; } else { result.Create = false; }
                    if (View) { result.View = true; } else { result.View = false; }
                    if (Delete) { result.Delete = true; } else { result.Delete = false; }
                    if (Edit) { result.Edit = true; } else { result.Edit = false; }
                    _Context.Tb_RolePermissions.Update(result);
                    _Context.SaveChanges();
                }

                return Json("Permissoned assigned.");
            }
            catch (Exception ex)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
        public JsonResult SavePermissionSt(int ModuleId,int SubModuleId, bool create, bool View, bool Edit, bool Delete,int rollid)
        {
            try
            {
                var result = _Context.Tb_RolePermissions.Where(x => x.ModuleId == ModuleId && x.RoleId == rollid && x.SubModuleId== SubModuleId).FirstOrDefault();
                if (result==null)
                {
                    var temp = new Tb_RolePermissions();
                    temp.ModuleId = ModuleId;
                    temp.SubModuleId = SubModuleId;
                    temp.RoleId = rollid;

                    if(create){ temp.Create = true; }else{ temp.Create = false; }
                    if (View) { temp.View = true; } else { temp.View = false; }
                    if (Delete) { temp.Delete = true; } else { temp.Delete = false; }
                    if (Edit) { temp.Edit = true; } else { temp.Edit = false; }

                    _Context.Tb_RolePermissions.Add(temp);
                    _Context.SaveChanges();
                }
                else
                {
                    result.SubModuleId = SubModuleId;
                    if (create){result.Create = true;}else{result.Create = false;}
                    if (View) { result.View = true; } else { result.View = false; }
                    if (Delete) { result.Delete = true; } else { result.Delete = false; }
                    if (Edit) { result.Edit = true; } else { result.Edit = false; }
                    _Context.Tb_RolePermissions.Update(result);
                    _Context.SaveChanges();
                }
                
                return Json("Permissoned assigned.");
            }
            catch (Exception ex)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
        public JsonResult GetSubModules(int ModuleId)
        {
            try
            {
                return Json(_Context.Tb_ModuleItems.Where(x => x.ModuleId == ModuleId).ToList());
            }
            catch (Exception)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
        public JsonResult GetPermissionSt(int ModuleId,int SubModuleId,int rollid)
        {
            try
            {
                var IsPresent = _Context.Tb_RolePermissions.Where(x => x.ModuleId == ModuleId && x.SubModuleId== SubModuleId && x.RoleId== rollid).FirstOrDefault();

                return Json(IsPresent);
            }
            catch (Exception)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
        public JsonResult GetPermissionMenu(int MenuId, int SubMenuId, int rollid)
        {
            try
            {
                var IsPresent = _Context.Tb_RolePermissions.Where(x => x.MenuId == MenuId && x.SubMenuId == SubMenuId && x.RoleId == rollid).FirstOrDefault();

                return Json(IsPresent);
            }
            catch (Exception)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
        public JsonResult GetSubMenus(int MenuId)
        {
            try
            {
                return Json(_Context.Tb_LeftSideMenusSubItems.Where(x => x.LeftMenuId == MenuId).ToList());
            }
            catch (Exception)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
       
        public JsonResult SaveRoles(int Role,int ModuleId)
        {
            try
            {
                var IsPresent = _Context.Tb_RolePermissions.Where(x => x.RoleId == Role && x.DashboardId!=0).FirstOrDefault();
                if (IsPresent != null)
                {
                    IsPresent.DashboardId = ModuleId;
                    IsPresent.RoleId = Role;
                    _Context.Tb_RolePermissions.Update(IsPresent);
                    _Context.SaveChanges();
                }
                else
                {
                    var Tb_RolePermissions = new Tb_RolePermissions();
                    Tb_RolePermissions.DashboardId = ModuleId;
                    Tb_RolePermissions.RoleId = Role;
                    _Context.Tb_RolePermissions.Add(Tb_RolePermissions);
                    _Context.SaveChanges();
                }
                return Json("Role saved successfuly.");
            }
            catch (Exception)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditRole(EditRoleModel editRoleModel)
        {
            var role = await roleManager.FindByIdAsync(editRoleModel.Id);

            if (role != null)
            {
                role.Name = editRoleModel.RoleName;
                var result = await roleManager.UpdateAsync(role);

                if (result.Succeeded)
                {
                    return Json("Data updated Successfully");
                }
            }

            return Json("Error Occured !");
        }
    }
}