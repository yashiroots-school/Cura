using Cura.HMS.Models.Context;
using Cura.HMS.Models;
using CuraHMS.DAL.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
//using System.Web.Mvc;
using System;
using System.Linq;
using CuraHMS.Data.Models.ViewModels;
using CuraHMS.Data.Models;
using static Dapper.SqlMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Data.SqlClient;
using System.Data;
using System.Xml.Linq;

namespace Cura.HMS.Controllers
{
    public class HRMSController : Controller
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;
        public HRMSController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
        {

            _context = context;
            _userManager = userManager;
            _uow = uow;
        }
        public int GetCurrentUserId(UserManager<ApplicationUser> _userManager)
        {
            int userId = int.Parse(_userManager.GetUserId(User));

            return userId;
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

                var IsCreate = false;
                if (loginUserRoles.role.Equals("SuperAdmin"))
                {
                    IsCreate = true;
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

                    IsCreate = Permission.Where(x => x.ModuleName.Equals("Pharmacy") && x.SubModuleName.Equals("Billing")).Select(x => x.Create).FirstOrDefault();
                }

                ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
            }
            catch (Exception ex)
            {
                //return Json("");
            }
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> MarkAttendance(string shift = "0", string name = null, DateTime? date=null, DateTime? OutTime = null)
        {
            MarksAtteandancePage marksAtteandancePage = new MarksAtteandancePage(); 
            var userParam = new Dictionary<string, string>
                {
                //{ "@ShiftId", shift },
                //{ "@Name", name}
                    { "@ShiftId", string.IsNullOrEmpty(shift) ? null : shift },
                    { "@Name", string.IsNullOrEmpty(name) ? null : name },
                    { "@Date", date.HasValue ? date.Value.ToString("yyyy-MM-dd") : null }

            };

            var _StaffAttendance = _uow.GetSpRepository<StaffAttendance>();
            List<StaffAttendance> result = new List<StaffAttendance>();

            await _StaffAttendance.GetMultiResultSetDataAsync("StaffListForAttendance", userParam, (multiResult) =>
            {
                if (multiResult is GridReader multiResultReader)
                {
                    result = multiResultReader.Read<StaffAttendance>().ToList();
                }
            });

            var userParam1 = new Dictionary<string, string>
                {
                 { "@ID", string.IsNullOrEmpty(shift) ? null : shift },    
            };

            var _Tb_ShiftMaster = _uow.GetSpRepository<Tb_ShiftMaster>();
            List<Tb_ShiftMaster> result1 = new List<Tb_ShiftMaster>();

            await _Tb_ShiftMaster.GetMultiResultSetDataAsync("GetShiftMaster", userParam1, (multiResult1) =>
            {
                if (multiResult1 is GridReader multiResultReader1)
                {
                    result1 = multiResultReader1.Read<Tb_ShiftMaster>().ToList();
                }
            });


            foreach (var data in result)
            {
                if (data.InTime == new DateTime(1900, 1, 1)|| data.InTime==null)
                {
                    data.InTime = date;
                }
                if (OutTime == null || OutTime.Value.TimeOfDay == TimeSpan.Zero)
                {
                    // Either null or just date with time 00:00:00 — blank out OutTime
                    data.OutTime = null; // Only if data.OutTime is nullable
                }
                else if (data.OutTime != new DateTime(1900, 1, 1))
                {
                    // If it's default invalid date, assign new OutTime
                    data.OutTime = OutTime.Value;
                }
            }

            marksAtteandancePage.AttendanceDate =date??DateTime.Now;
            
            marksAtteandancePage.StaffAttendances = result;
            marksAtteandancePage.ShiftMasters= result1;
            return View(marksAtteandancePage);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAttendance(MarksAtteandancePage marksAtteandancePage)
        {
            foreach (var i in marksAtteandancePage.StaffAttendances)
            {
                i.AttendanceDate = marksAtteandancePage.AttendanceDate != default(DateTime)? marksAtteandancePage.AttendanceDate: DateTime.Now;
            }
                            var attendanceXml = ConvertAttendanceListToXml(marksAtteandancePage.StaffAttendances);

                            var param = new Dictionary<string, string>
                    {
                        { "@AttendanceXml", attendanceXml }
                    };

                            var repo = _uow.GetSpRepository<StaffAttendance>();
                            await repo.RunProcedureAsync("usp_SaveBulkAttendance_XML", param);

                            TempData["SuccessMessage"] = "Attendance saved successfully!";

                            return RedirectToAction("MarkAttendance", new
                            {
                                shift = marksAtteandancePage.ShiftId,
                                date = marksAtteandancePage.AttendanceDate.ToString("yyyy-MM-dd")
                            });
            //return View("MarkAttendance", marksAtteandancePage);
        }
        public static string ConvertAttendanceListToXml(List<StaffAttendance> list)
        {
            XElement xml = new XElement("Attendances",
                list.Select(x => new XElement("Attendance",
                    new XElement("StaffId", x.StaffId),
                    new XElement("AttendanceDate", x.AttendanceDate < new DateTime(1753, 1, 1)
                        ? DateTime.Now.ToString("yyyy-MM-dd")
                        : x.AttendanceDate.ToString("yyyy-MM-dd")),
                   new XElement("InTime",
                x.InTime.HasValue
                    ? (x.InTime.Value < new DateTime(1753, 1, 1)
                        ? DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
                        : x.InTime.Value.ToString("yyyy-MM-ddTHH:mm:ss"))
                    : ""),
                     new XElement("LeaveType", x.LeaveType ?? ""),
                    new XElement("OutTime", x.OutTime.HasValue
                    ? (x.OutTime.Value < new DateTime(1753, 1, 1)
                        ? DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
                        : x.OutTime.Value.ToString("yyyy-MM-ddTHH:mm:ss"))
                    : ""),
                    new XElement("ShiftId", x.ShiftId)
                ))
            );

            return xml.ToString();
        }


        //public async Task<JsonResult> StaffAttendanceList(string shift="1",string name=null)
        //{
        //    try
        //    {
        //        var userParam = new Dictionary<string, string>
        //        {
        //            //{ "@ShiftId", shift },
        //            //{ "@Name", name}
        //            { "@ShiftId", string.IsNullOrEmpty(shift) ? null : shift },
        //            { "@Name", string.IsNullOrEmpty(name) ? null : name }

        //        };

        //        var _StaffAttendance = _uow.GetSpRepository<StaffAttendance>();
        //        List<StaffAttendance> result = new List<StaffAttendance>();

        //        await _StaffAttendance.GetMultiResultSetDataAsync("StaffListForAttendance", userParam, (multiResult) =>
        //        {
        //            if (multiResult is GridReader multiResultReader)
        //            {
        //                result = multiResultReader.Read<StaffAttendance>().ToList();
        //            }
        //        });

        //        return Json(new
        //        {
        //            recordsTotal = result.Count(),
        //            recordsFiltered = result.Count(),
        //            data = result.OrderByDescending(x => x.StaffName)
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { error = "An error occurred while fetching data.", details = ex.Message });
        //    }
        //}
    }
}
