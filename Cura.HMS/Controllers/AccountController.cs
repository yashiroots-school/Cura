using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers
{
    public class AccountController : BaseHMSController
    {
        public UserManager<ApplicationUser> Usermanager { get; }
        public SignInManager<ApplicationUser> SignInManager { get; }
        public readonly RoleManager<ApplicationRole> roleManager;

        public CuraDbContext _context { get; }


        public AccountController(UserManager<ApplicationUser> usermanager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager,
            CuraDbContext context)
        {
            Usermanager = usermanager;
            SignInManager = signInManager;
            _context = context;
            this.roleManager = roleManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = registerViewModel.Username };
                var result = await Usermanager.CreateAsync(user, registerViewModel.Password);

                if (result.Succeeded)
                {
                    await SignInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "DashboardReception");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }


            return View(registerViewModel);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> LogIn(LogInModel registerViewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await SignInManager.PasswordSignInAsync(registerViewModel.Username,
                        registerViewModel.Password,
                        registerViewModel.RememberMe,
                       false);

                    if (result.Succeeded)
                    {
                        var loginUserRoll = (from u in _context.Users
                                             join ur in _context.UserRoles on u.Id equals ur.UserId
                                             join r in _context.Roles on ur.RoleId equals r.Id
                                             where u.UserName == registerViewModel.Username
                                             select new { role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                        if (loginUserRoll != null && (loginUserRoll.role.ToLower() == "admin" || loginUserRoll.role.ToLower() == "superadmin"))
                        {
                            return RedirectToAction("Index", "Dashboard");
                        } else if (loginUserRoll.role.ToLower() == "officestaff" || loginUserRoll.role.ToLower() == "account")
                        {
                            return RedirectToAction("Index", "Accounts");
                        }
                        //if (loginUserRoll != null && (loginUserRoll.role.Trim().ToLower() == "MPM Pharmacists".Trim().ToLower() || loginUserRoll.role.ToLower() == "MPM Hospital Pharmacists".Trim().ToLower()))
                        //{
                        //    return RedirectToAction("Index", "PharmacySale");
                        //}
                        else
                        {
                            if (loginUserRoll.isactive == true)
                            {
                                return RedirectToAction("Index", "DashboardReception");
                            }
                        }
                    }

                    ModelState.AddModelError("", "Invalid Login Attempt");

                }
            }
            catch (Exception ex)
            {
                //return null;
                //return View(registerViewModel);
                ModelState.AddModelError("", ex.Message);


            }

            return View(registerViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await SignInManager.SignOutAsync();

            return RedirectToAction("LogIn", "Account");
        }

        public ActionResult LogInGeneratePassword()
        {
            ViewBag.Message = TempData["Message"];
            TempData["Message"] = "";
            ViewBag.IsTopMenu = "false";
            //ViewBag.UserLogins = _context.Users.Include(x=>x.Tb_Staff).Include(x => x.Tb_DataListItem).ToList();
            ViewBag.DepartmentList = _context.Tb_DataListItem.Where(x => x.DataListId == 11).OrderBy(x => x.DataListItem).ToList();
            ViewBag.RoleList = _context.Roles.ToList();
            ViewBag.StaffList = _context.Tb_Staff.ToList();           

            return View();
        }

        public JsonResult getUsers(int departmentId)
        {
            var dapart = (from staff in _context.Tb_DataListItem
                          where staff.DataListItemId == departmentId
                          select new {
                              name =staff.DataListItem
                          }).FirstOrDefault();
            var users = (from staff in _context.Tb_Staff                         
                         join user in _context.Tb_DepartmentConfigure on staff.StaffId equals user.StaffId into staffUser
                         from su in staffUser.DefaultIfEmpty()
                         where su.Department == dapart.name
                         orderby staff.StaffName
                         select new
                         {
                             staffId=su.StaffId,
                             userName=su.Name
                         }
                         ).ToList();               
                
            return Json(users);
        }

        [HttpPost]
        public IActionResult LoadUserTable([FromBody]DtParameters dtParameters)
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
                //else
                //{
                //    orderCriteria = "Id";
                //    orderAscendingDirection = true;
                //}

                var result = (from user in _context.Users
                              select new
                              {
                                  StaffId=user.StaffId,
                                  StaffName = user.Tb_Staff.StaffName,
                                  DepartmentId = user.Tb_DataListItem.DataListItemId,
                                  DepartmentName = user.Tb_DataListItem.DataListItem,
                                  UserName = user.UserName,
                                  UserPassword = user.UserPassword,
                                  IsActive = user.IsActive
                              }).ToList().Select(p => new UserRolesModel()
                              {          
                                  StaffId=p.StaffId,
                                  StaffName = p.StaffName,   
                                  DepartmentId=p.DepartmentId,
                                  DepartmentName = p.DepartmentName,
                                  UserName = p.UserName,
                                  UserPassword = p.UserPassword,
                                  IsActive = p.IsActive
                                  //Roles = string.Join(",", p.RoleNames.Select(x=>x.Name)),
                                  //RoleId = string.Join(",", p.RoleNames.Select(x => x.Id))
                              }).ToList();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.StaffName != null && r.StaffName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.DepartmentName != null && r.DepartmentName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.UserName != null && r.UserName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Roles != null && r.Roles.ToUpper().Contains(searchBy.ToUpper()))
                    ).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  StaffId=m.StaffId,
                                  StaffName = m.StaffName,
                                  DepartmentId=m.DepartmentId,
                                  DepartmentName = m.DepartmentName,
                                  UserName = m.UserName,
                                  UserPassword = m.UserPassword,
                                  IsActive = m.IsActive,
                                  Roles = m.Roles,
                                  RoleId=m.RoleId
                              });
                var totalResultsCount = result.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = output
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

        public async Task<JsonResult> SaveLogInGeneratePassword(string userName, string password, string userPassword,
            long staffId, int departmentId, bool isActive, string Roles)
        {
            try
            {
                var roleIdlist = JsonConvert.DeserializeObject<List<int>>(Roles);
                var result = new IdentityResult();

                var user = new ApplicationUser()
                {
                    UserName = userName,
                    UserPassword = password,
                    StaffId = staffId,
                    DepartmentId = departmentId,
                    IsActive = isActive
                };

                if (!string.IsNullOrEmpty(Roles))
                    roleIdlist = JsonConvert.DeserializeObject<List<int>>(Roles);


                var isexisting = _context.Users.Where(x => x.StaffId == staffId).FirstOrDefault();

                if (isexisting != null)
                {
                    isexisting.UserName = userName;
                    isexisting.UserPassword = password;
                    isexisting.StaffId = staffId;
                    isexisting.DepartmentId = departmentId;
                    isexisting.IsActive = isActive;
                    var hashPassword = Usermanager.PasswordHasher.HashPassword(isexisting, password);
                    isexisting.PasswordHash = hashPassword;

                    result = await Usermanager.UpdateAsync(isexisting);
                }
                else
                    result = await Usermanager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    var userRoles = new List<ApplicationUserRoles>();
                    var userId = _context.Users.Where(x => x.StaffId == staffId).Select(x => x.Id).FirstOrDefault();
                    var allExistingUserRoles = _context.UserRoles.Where(x => x.UserId == userId).Select(x => x).ToList();

                    if (roleIdlist != null && roleIdlist.Count() > 0)
                    {
                        foreach (var role in roleIdlist)
                        {
                            var userRole = new ApplicationUserRoles();
                            userRole.RoleId = role;
                            userRole.UserId = userId;
                            userRoles.Add(userRole);
                        }
                    }

                    if (userRoles != null && userRoles.Count() > 0)
                    {
                        if (allExistingUserRoles.Any())
                        {
                            var removedRoles = allExistingUserRoles?.Where(x => !roleIdlist.Contains(x.RoleId)).ToList();
                            var newlyAddedRoles = userRoles?.Where(x => !allExistingUserRoles.Select(y => y.RoleId).ToList().Contains(x.RoleId)).ToList();

                            if (removedRoles.Any())
                                _context.UserRoles.RemoveRange(removedRoles);

                            if (newlyAddedRoles.Any())
                                _context.UserRoles.AddRange(newlyAddedRoles);

                        }
                        else
                        {
                            _context.UserRoles.AddRange(userRoles);
                        }

                    }
                    else
                    {
                        _context.UserRoles.RemoveRange(allExistingUserRoles);
                    }
                    _context.SaveChanges();
                    return Json("Data Saved Successfully");
                }
                else
                {
                    return Json("Error Occured");
                }
            }
            catch (Exception ex)
            {
                return Json("Error Occured");
            }
        }

        public async Task<JsonResult> ChangePassword(string oldPassword, string newPassword, string userName)
        {
            try
            {
                long? staffId = await SignInManager.UserManager.Users.Where(x => x.UserName == userName).Select(x => x.StaffId).FirstOrDefaultAsync();
                var result = new IdentityResult();
                var isexisting = _context.Users.Where(x => x.StaffId == staffId).FirstOrDefault();

                if (isexisting != null)
                {
                    if (isexisting.UserPassword == oldPassword)
                    {
                        isexisting.UserPassword = newPassword;
                        var hashPassword = Usermanager.PasswordHasher.HashPassword(isexisting, newPassword);
                        isexisting.PasswordHash = hashPassword;
                        result = await Usermanager.UpdateAsync(isexisting);
                        return Json("Password Changed Successfully");
                    }
                    else
                    {
                        return Json("Old Password Not Matched");
                    }
                }
                else
                {
                    return Json("Error Occured");
                }

            }
            catch (Exception)
            {
                return Json("Error Occured");
            }
        }
    }
}

