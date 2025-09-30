using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace Cura.HMS.Controllers
{
    public class RefundBillingController : Controller
    {


            private readonly CuraDbContext _context;
            public readonly UserManager<ApplicationUser> _userManager;
            private readonly IUnitOfWork _uow;
            public RefundBillingController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
            {
                _context = context;
                _userManager = userManager;
                _uow = uow;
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
                    var IsView = false;
                    var IsEdit = false;
                    var IsDelete = false;
                    if (loginUserRoles.role.Equals("SuperAdmin"))
                    {
                        ViewBag.IsSuperAdmin = true;
                        IsCreate = true;
                        IsView = true;
                        IsDelete = true;
                        IsEdit = true;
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

                        var reslut = Permission.Where(x => x.ModuleName.Equals("Billing") && x.SubModuleName.Equals("Xray")).FirstOrDefault();
                        if (reslut != null)
                        {
                            IsCreate = reslut.Create;
                            IsView = reslut.View;
                        }
                    }

                    ViewBag.IsCreate = IsCreate == null ? false : IsCreate;
                    ViewBag.IsDelete = IsDelete == null ? false : IsDelete; ;
                    ViewBag.IsEdit = IsEdit == null ? false : IsEdit; ;
                    ViewBag.IsView = IsView == null ? false : IsView;
                }
                catch (Exception ex)
                {
                    //return Json("");
                }
            }
            private void SetLoginUserDashboard()
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

                string DashboardPage = "";
                if (loginUserRoles.role.Equals("SuperAdmin") || loginUserRoles.role.Equals("Admin"))
                {
                    DashboardPage = "~/Dashboard/index";
                }
                else if (loginUserRoles.role.Equals("Account") || loginUserRoles.role.Equals("officestaff"))
                {
                    DashboardPage = "~/Accounts/index";
                }
                else
                {
                    DashboardPage = "~/DashboardReception/index";
                }
                ViewBag.DashboardPage = DashboardPage;
            }
            public async Task<IActionResult> Index()
            {
                GetPermissionsForCurrentUser();
                SetLoginUserDashboard();
                var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
                ViewBag.HospitalNames = hospitalNames;
                ViewBag.IsTopMenu = "false";
                return View();
            }

            public JsonResult SaveReturnData(int id, int TotalAmount, int ReturnAount)
            {
                try
                {
                    var loginUserId = GetCurrentUserId(_userManager);
                    var result = _context.Tb_XrayBill.Where(x => x.XrayBillId == id).First();
                    result.ReturnUserId = loginUserId;
                    result.ReturnDate = DateTime.Now;
                    result.ReturnAmount = (result.ReturnAmount == null ? 0 : result.ReturnAmount) + Convert.ToDouble(ReturnAount);
                    result.TotalAmount = result.TotalAmount - Convert.ToDouble(ReturnAount);
                    result.ReceivedAmount = result.ReceivedAmount - Convert.ToDouble(ReturnAount);
                    _context.SaveChanges();
                }
                catch (Exception)
                {
                    return Json("Something went wrong...");
                }
                return Json("Amount returned Successfully!!!");
            }
        public List<XrayBillItems> commonData(string id, string fromDates, string todates)
        {
            if (id == null)
            {
                id = "";
            }
            if (fromDates == "01-01-0001 00:00:00" && todates == "01-01-0001 00:00:00")
            {
                fromDates = null;
                todates = null;
            }
            if (fromDates == null && todates == null)
            {
                fromDates = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                todates = DateTime.Now.ToString("yyyy-MM-dd");
            }
            var frmDate = (fromDates == string.Empty || fromDates == null) ? DateTime.Now : Convert.ToDateTime(fromDates);
            var toDate = (todates == string.Empty || todates == null) ? DateTime.Now : Convert.ToDateTime(todates);
            toDate = toDate.AddDays(1);
            if (id == "")
            {
                return (from a in _context.Tb_XrayBill
                        join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                        //join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
                        //join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
                        where a.BillDate >= frmDate && a.BillDate <= toDate
                        select new XrayBillItems()
                        {
                            XrayBillId = a.XrayBillId,
                            PatientName = b.Name,
                            BillNo = a.BillNo,
                            BillDate = a.BillDate,
                            Amount = a.ReceivedAmount,
                            ReturnAmount = a.ReturnAmount,
                            ReturnBillDate = a.ReturnDate,
                            CardNo = b.CardNo,
                            TotalAmount = a.TotalAmount,
                            Dept = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == a.DepartmentId).Select(x => x.Department).FirstOrDefault(),
                            Doctor = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == a.DepartmentId).Select(x => x.Name).FirstOrDefault(),
                            DueAmount = a.DueAmount
                        }).ToList();
            }
            return (from a in _context.Tb_XrayBill
                    join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                    //join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
                    //join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
                    where a.XrayBillId == Convert.ToInt64(id) && a.BillDate >= frmDate && a.BillDate <= toDate
                    select new XrayBillItems()
                    {
                        XrayBillId = a.XrayBillId,
                        PatientName = b.Name,
                        //Item = d.EchoDataName,
                        BillNo = a.BillNo,
                        BillDate = a.BillDate,
                        TotalAmount = a.TotalAmount,
                        Amount = a.ReceivedAmount,
                        ReturnAmount = a.ReturnAmount,
                        ReturnBillDate = a.ReturnDate,
                        DueAmount = a.DueAmount
                    }).ToList();
        }


        //public async Task<JsonResult> CommonDataNew([FromBody]DtParameters dtParameters, string id, string fromDates, string todates)
        //{
        //    if (id == null)
        //    {
        //        id = "";
        //    }
        //    if (fromDates == null && todates == null)
        //    {
        //        fromDates = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
        //        todates = DateTime.Now.ToString("yyyy-MM-dd");
        //    }
        //    var searchBy = dtParameters.Search?.Value;
        //    var orderCriteria = string.Empty;
        //    var orderAscendingDirection = true;
        //    if (dtParameters.Order != null)
        //    {
        //        orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
        //        orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
        //    }
        //    else
        //    {
        //        orderCriteria = "Id";
        //        orderAscendingDirection = true;
        //    }
        //    var loginUserId = GetCurrentUserId(_userManager);
        //    var frmDate = (fromDates == string.Empty || fromDates == null) ? DateTime.Now : Convert.ToDateTime(fromDates);
        //    var toDate = (todates == string.Empty || todates == null) ? DateTime.Now : Convert.ToDateTime(todates);
        //    toDate = toDate.AddDays(1);
        //    List<XrayBillItems> result = new List<XrayBillItems>();
        //    var count = 0;
        //    var userParam = new Dictionary<string, string>();
        //    userParam.Add("@id", id?.ToString());
        //    userParam.Add("@fromDates", frmDate.ToString("MM/dd/yyyy"));
        //    userParam.Add("@toDates", toDate.ToString("MM/dd/yyyy"));
        //    userParam.Add("@pageindex", dtParameters.Start.ToString());
        //    userParam.Add("@pagesize", dtParameters.Length.ToString());
        //    userParam.Add("@search", dtParameters.Search.Value.ToString());
        //    userParam.Add("@userId", loginUserId.ToString());
        //    //int loginUserId = GetCurrentUserId(_userManager);
        //    //userParam.Add("@userId", GetCurrentUserId(_userManager).ToString());
        //    //var loginUserRoles = (from ur in _context.UserRoles
        //    //                                  join r in _context.Roles on ur.RoleId equals r.Id
        //    //                      where ur.UserId == loginUserId
        //    //                                  select new {  r.Name }).FirstOrDefault();
        //    //userParam.Add("@userRole",loginUserRoles.Name);
        //    try
        //    {
        //        var _xrayBill = _uow.GetSpRepository<XrayBillItems>();
        //        await _xrayBill.GetMultiResultSetDataAsync("SP_GetXrayBill", userParam, (multiResult) =>
        //        {
        //            if (multiResult is GridReader multiResultReader)
        //            {
        //                result = multiResultReader.Read<XrayBillItems>().ToList();
        //                count = multiResultReader.Read<ItemTotalRecord>().First().TotalRecord;
        //            }
        //        });
        //        var filteredResultsCount = result.Count();
        //        var totalResultsCount = result.Count();
        //        return Json(new
        //        {
        //            draw = dtParameters.Draw,
        //            recordsTotal = count,
        //            recordsFiltered = count,
        //            data = result.OrderByDescending(x => x.BillDate)
        //        });
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //    //if (id == "")
        //    //{

        //    //    result = (from a in _context.Tb_XrayBill
        //    //            join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
        //    //            //join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
        //    //            //join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
        //    //            where a.BillDate >= frmDate && a.BillDate <= toDate
        //    //            select new XrayBillItems()
        //    //            {
        //    //                XrayBillId = a.XrayBillId,
        //    //                PatientName = b.Name,
        //    //                BillNo = a.BillNo,
        //    //                BillDate = a.BillDate,
        //    //                Amount = a.ReceivedAmount,
        //    //                ReturnAmount = a.ReturnAmount,
        //    //                ReturnBillDate = a.ReturnDate,
        //    //                CardNo = b.CardNo,
        //    //                TotalAmount = a.TotalAmount,
        //    //                Dept = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == a.DepartmentId).Select(x => x.Department).FirstOrDefault(),
        //    //                Doctor = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == a.DepartmentId).Select(x => x.Name).FirstOrDefault(),
        //    //                DueAmount = a.DueAmount
        //    //            }).ToList();                              
        //    //}
        //    //else
        //    //{
        //    //     result = (from a in _context.Tb_XrayBill
        //    //                  join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
        //    //                  //join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
        //    //                  //join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
        //    //                  where a.XrayBillId == Convert.ToInt64(id) && a.BillDate >= frmDate && a.BillDate <= toDate
        //    //                  select new XrayBillItems()
        //    //                  {
        //    //                      XrayBillId = a.XrayBillId,
        //    //                      PatientName = b.Name,
        //    //                      BillNo = a.BillNo,
        //    //                      BillDate = a.BillDate,
        //    //                      Amount = a.ReceivedAmount,
        //    //                      ReturnAmount = a.ReturnAmount,
        //    //                      ReturnBillDate = a.ReturnDate,
        //    //                      CardNo = b.CardNo,
        //    //                      TotalAmount = a.TotalAmount,
        //    //                      Dept = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == a.DepartmentId).Select(x => x.Department).FirstOrDefault(),
        //    //                      Doctor = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == a.DepartmentId).Select(x => x.Name).FirstOrDefault(),
        //    //                      DueAmount = a.DueAmount
        //    //                  }).ToList();


        //    //}
        //    //var filteredResultsCount = result.Count();
        //    //var totalResultsCount = result.Count();
        //    //var output = await Task.Run(() => (from m in result
        //    //                                   select new
        //    //                                   {
        //    //                                       XrayBillId = m.XrayBillId,
        //    //                                       PatientName = m.PatientName,
        //    //                                       BillNo = m.BillNo,
        //    //                                       BillDate = m.BillDate,
        //    //                                       Amount = m.Amount,
        //    //                                       ReturnAmount = m.ReturnAmount,
        //    //                                       ReturnBillDate = m.ReturnBillDate,
        //    //                                       CardNo = m.CardNo,
        //    //                                       TotalAmount = m.TotalAmount,
        //    //                                       Dept = m.Dept,
        //    //                                       Doctor = m.Doctor,
        //    //                                       DueAmount = m.DueAmount
        //    //                                   }));
        //    //return Json(new
        //    //{
        //    //    draw = dtParameters.Draw,
        //    //    recordsTotal = totalResultsCount,
        //    //    recordsFiltered = filteredResultsCount,
        //    //    data = output.Skip(dtParameters.Start)
        //    //        .Take(dtParameters.Length)
        //    //        .ToList()
        //    //});
        //    //return (from a in _context.Tb_XrayBill
        //    //        join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
        //    //        //join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
        //    //        //join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
        //    //        where a.XrayBillId == Convert.ToInt64(id) && a.BillDate >= frmDate && a.BillDate <= toDate
        //    //        select new XrayBillItems()
        //    //        {
        //    //            XrayBillId = a.XrayBillId,
        //    //            PatientName = b.Name,
        //    //            //Item = d.EchoDataName,
        //    //            BillNo = a.BillNo,
        //    //            BillDate = a.BillDate,
        //    //            TotalAmount = a.TotalAmount,
        //    //            Amount = a.ReceivedAmount,
        //    //            ReturnAmount = a.ReturnAmount,
        //    //            ReturnBillDate = a.ReturnDate,
        //    //            DueAmount = a.DueAmount
        //    //        }).ToList();
        //}





        // GET: DataList/Create
        public async Task<JsonResult> CommonDataNew([FromBody] DtParameters dtParameters, string id, string fromDates, string todates)
            {
                try
                {
                    if (string.IsNullOrEmpty(id))
                        id = "";

                    if (string.IsNullOrEmpty(fromDates) || string.IsNullOrEmpty(todates))
                    {
                        fromDates = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                        todates = DateTime.Now.ToString("yyyy-MM-dd");
                    }

                    var searchBy = dtParameters.Search?.Value ?? "";
                    var loginUserId = GetCurrentUserId(_userManager);

                    var frmDate = Convert.ToDateTime(fromDates);
                    var toDate = Convert.ToDateTime(todates).AddDays(1);

                    var userParam = new Dictionary<string, string>
        {
            { "@id", id },
            { "@fromDates", frmDate.ToString("yyyy-MM-dd") },
            { "@toDates", toDate.ToString("yyyy-MM-dd") },
            { "@search", searchBy },
            { "@userId", loginUserId.ToString() }
        };

                    var _xrayBill = _uow.GetSpRepository<Tb_RefundBill_View>();
                    List<Tb_RefundBill_View> result = new List<Tb_RefundBill_View>();

                    await _xrayBill.GetMultiResultSetDataAsync("SP_RefundBill", userParam, (multiResult) =>
                    {
                        if (multiResult is GridReader multiResultReader)
                        {
                            result = multiResultReader.Read<Tb_RefundBill_View>().ToList();
                        }
                    });


                    return Json(new
                    {
                        draw = dtParameters.Draw,
                        recordsTotal = result.Count(),
                        recordsFiltered = result.Count(),
                        data = result.OrderByDescending(x => x.BillItemId)
                    });
                }
                catch (Exception ex)
                {
                    return Json(new { error = "An error occurred while fetching data.", details = ex.Message });
                }
            }


            public IActionResult Create()
            {
                ViewBag.IsTopMenu = "false";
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
            //public JsonResult BindEditData(long id)
            //{
            //    var model = new EditXrayBillModules();
            //    try
            //    {

            //        var EchoList = (from a in _context.Tb_XrayBillData.OrderBy(x => x.XrayDataName)
            //                        join b in _context.Tb_XrayBillDataList on a.XrayDataId equals b.XrayDataId
            //                        select new Tb_XrayBillData
            //                        {
            //                            XrayDataId = a.XrayDataId,
            //                            XrayDataName = a.XrayDataName
            //                        }).ToList();

            //        var EchoBill = _context.Tb_XrayBill.Where(a => a.XrayBillId == id).First();

            //        var dept = (from m in _context.Tb_DepartmentConfigure
            //                    join b in _context.Tb_XrayBill on m.IdNumber equals b.DepartmentId
            //                    select new Departments
            //                    {
            //                        DeptId = m.IdNumber,
            //                        DeptName = m.Department,
            //                        DoctorName = m.Name

            //                    }).First();

            //        //var PatientRegistrationDetails = (from a in _context.Tb_EchoBill
            //        //                                  join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
            //        //                                  where a.EchoBillId == id
            //        //                                  select new PatientRegistration
            //        //                                  {
            //        //                                      Name = b.Name,
            //        //                                      Address = b.Address,
            //        //                                      Sex = b.Sex,
            //        //                                      CardNo = b.CardNo,
            //        //                                      CompanyName = b.CompanyName,
            //        //                                      PolicyNumber = b.PolicyNumber,
            //        //                                      Age = b.Age,
            //        //                                      ContactNumber = b.ContactNumber,
            //        //                                      InPatient = b.InPatient,
            //        //                                      Institution = b.Institution,

            //        //                                  }).First();
            //        var PatientRegistrationDetails = (from a in _context.Tb_XrayBill
            //                                          join pr in _context.Tb_PatientRegistration on a.PatientRegistrationId equals pr.PatientRegistrationId
            //                                          where a.XrayBillId == id
            //                                          select new PatientRegistration()
            //                                          {
            //                                              PatientRegistrationId = pr.PatientRegistrationId,
            //                                              Title = pr.Title,
            //                                              CardNo = pr.CardNo,
            //                                              Name = pr.Name,
            //                                              Surname = pr.Surname ?? string.Empty,
            //                                              Age = pr.Age,
            //                                              ContactNumber = pr.ContactNumber ?? string.Empty,
            //                                              Sex = pr.Sex,
            //                                              Address = pr.Address,
            //                                              PatientType = (_context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == pr.PatientRegistrationId).Select(x => x.isActive).FirstOrDefault()) == true ? "InPatient" : "OutPatient",
            //                                              PatientCategory = _context.Tb_DataListItem.Where(x => x.DataListItemId == pr.PatientType).Select(x => x.DataListItem).FirstOrDefault(),
            //                                              CompanyName = pr.CompanyName,
            //                                              Institution = pr.Institution,
            //                                              PolicyNumber = pr.PolicyNumber,
            //                                              AdvanceAmount = pr.AdvanceAmountBalance
            //                                          }).FirstOrDefault();

            //        //var result = (from a in _context.Tb_XrayBill
            //        //              join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
            //        //              join c in _context.Tb_XrayBill_Items on a.XrayBillId equals c.XrayBillId
            //        //              join d in _context.Tb_XrayBillData on c.XrayDataId equals d.XrayDataId
            //        //              where a.XrayBillId == id
            //        //              select new XrayBillItemModel()
            //        //              {
            //        //                  xra = c.XrayDataId,
            //        //                  EchoBillItemId = c.XrayBillItemId,
            //        //                  XrayBillId = a.XrayBillId,
            //        //                  PatientName = b.Name,
            //        //                  Item = d.XrayDataName,
            //        //                  BillNo = a.BillNo,
            //        //                  BillDate = a.BillDate,
            //        //                  DueAmount = ((decimal)c.Amount).ToString("N"),
            //        //                  ReceivedAmount = ((decimal)a.ReceivedAmount).ToString("N"),
            //        //              }).ToList();

            //        var AdvanceSummary = (from m in _context.Tb_AdvanceSummary
            //                              join b in _context.Tb_EchoBill on m.PatientRegistrationId equals b.PatientRegistrationId
            //                              select new Tb_AdvanceSummary
            //                              {
            //                                  AdvanceAmount = m.AdvanceAmount

            //                              }).First();

            //        var ddl = (from a in _context.Tb_EchoBillData.OrderBy(x => x.EchoDataName)
            //                   join b in _context.Tb_EchoBillDataList on a.EchoDataId equals b.EchoDataId
            //                   select new Tb_XrayBillData
            //                   {
            //                       XrayDataId = a.EchoDataId,
            //                       XrayDataName = a.EchoDataName
            //                   }).ToList();

            //        model.XrayList = EchoList;
            //        model.Department = dept;
            //        //model.XrayBIllItem = result;
            //        model.PatientRegistration = PatientRegistrationDetails;
            //        model.AdvanceSummary = AdvanceSummary;
            //        model.ddlCEcho = ddl;
            //        model.XrayBill = EchoBill;
            //    }
            //    catch (Exception ex)
            //    {

            //        return Json(ex.Message); ;
            //    }


            //    return Json(model);
            //}

            public JsonResult GetXrayBills(int id)
            {
                var result = from a in _context.Tb_XrayBillData.OrderBy(x => x.XrayDataName)
                             join b in _context.Tb_XrayBillDataList on a.XrayDataId equals b.XrayDataId
                             where a.XrayDataId == id
                             select new
                             {
                                 Id = a.XrayDataId,
                                 Name = a.XrayDataName,
                                 Value = Convert.ToDecimal(b.XrayListName)
                             };
                return Json(result);

            }
            public ActionResult GetXrayEditBills(int id)
            {
                var xrayBillData = _context.Tb_XrayBill
                      .Where(a => a.XrayBillId == id).Select(e =>
                   new
                   {
                       e.PatientRegistrationId,
                       e.HospitalVisitId,
                       e.XrayBillId,
                       totalAmount = e.TotalAmount,
                       discountAmount = e.DiscountAmount,
                       //advanceAmount=e.Ad
                       grandTotalAmount = e.GrandTotalAmount,
                       receivedAmount = e.ReceivedAmount,
                       paymentMode = e.PaymentMode,
                       dueAmount = e.DueAmount,
                       cardno = e.cardno
                   }
                ).FirstOrDefault();
                object patientRegistration = null;
                patientRegistration = _context.Tb_PatientRegistration.Select(e =>
                 new
                 {
                     name = e.Name,
                     companyName = e.CompanyName,
                     cardNo = e.CardNo,
                     age = e.Age,
                     sex = e.Sex,
                     address = e.Address,
                     company = e.CompanyName,
                     policyNumber = e.PolicyNumber,
                     advanceAmount = e.AdvanceAmountBalance,
                     inPatient = e.InPatient,
                     patientType = _context.Tb_DataListItem.FirstOrDefault(a => a.DataListItemId == e.PatientType).DataListItem,
                     e.PatientRegistrationId,
                     contactNo = e.ContactNumber

                 }
              ).FirstOrDefault(e => e.PatientRegistrationId == xrayBillData.PatientRegistrationId);
                if (xrayBillData.cardno.StartsWith("NHP"))
                {
                    patientRegistration = _context.Tb_NonHospitalPatient.Select(e =>
                                  new
                                  {
                                      name = e.Name,
                                      companyName = "",
                                      cardNo = e.UHID,
                                      age = e.Age,
                                      sex = e.Sex,
                                      address = "",
                                      policyNumber = "",
                                      company = "",
                                      advanceAmount = (decimal?)0,
                                      inPatient = true,
                                      patientType = "",//_context.Tb_DataListItem.FirstOrDefault(a => a.DataListItemId == e.PatientType).DataListItem,
                                      PatientRegistrationId = (long)e.NonPatientId,
                                      contactNo = e.ContactNumber

                                  }
                               ).FirstOrDefault(e => e.PatientRegistrationId == xrayBillData.PatientRegistrationId);

                }

                var hospitalvisit = _context.Tb_HospitalVisit.FirstOrDefault(e => e.Id == xrayBillData.HospitalVisitId);

                var xrayBillDataList = _context.Tb_XrayBill_Items
                    .Where(b => b.XrayBillId == id).Select(i =>
                    new
                    {
                        value = i.Amount,
                        quantity = i.Quantity,
                        discount = i.DiscountAmount,
                        totalAmout = i.Amount * i.Quantity,
                        receviedAmount = i.ReceivedAmount,
                        dueAmount = i.DueAmount,
                        dataListItem = _context.Tb_XrayBillData.FirstOrDefault(e => e.XrayDataId == i.XrayDataId).XrayDataName,
                        id = i.XrayDataId
                    }
                    )
                    .ToList();

                return Json(new { xrayBillData, xrayBillDataList, patientRegistration, hospitalvisit });
            }


            public JsonResult EditXrayBilling(XrayBillItemModel xrayBillItemModel)
            {
                if (xrayBillItemModel.XrayBillItems.Count != 0)
                {
                    try
                    {
                        var loginUserId = GetCurrentUserId(_userManager);
                        if (xrayBillItemModel != null)
                        {
                            var temp = _context.Tb_XrayBill.Where(x => x.XrayBillId == xrayBillItemModel.XrayBillId).FirstOrDefault();
                            temp.DueAmount = xrayBillItemModel.DueAmount;
                            temp.TotalAmount = xrayBillItemModel.TotalAmount;
                            temp.DiscountAmount = xrayBillItemModel.DiscountAmount;
                            temp.GrandTotalAmount = xrayBillItemModel.GrandTotal;
                            temp.EditedUserId = loginUserId;
                            temp.ReceivedAmount = xrayBillItemModel.ReceivedAmount;
                            _context.Tb_XrayBill.Update(temp);
                            _context.SaveChanges();

                            var objAdv = _context.Tb_AdvanceSummary.Where(x => x.PatientRegistrationId == temp.PatientRegistrationId).FirstOrDefault();
                            objAdv.PharmacyAmount = xrayBillItemModel.AdvanceSummary.PharmacyAmount;
                            _context.Tb_AdvanceSummary.Update(objAdv);
                            _context.SaveChanges();
                            var items = _context.Tb_XrayBill_Items.Where(x => x.XrayBillId == xrayBillItemModel.XrayBillId).ToList();

                            var updateRange = new List<Tb_XrayBill_Items>();
                            foreach (var item1 in items)
                            {
                                foreach (var item2 in xrayBillItemModel.XrayBillItems)
                                {
                                    if (item1.XrayBillItemId == item2.XrayBillItemId)
                                    {
                                        item1.XrayDataId = item2.XrayDataId;
                                        item1.Amount = item2.Amount;
                                        updateRange.Add(item1);
                                    }
                                }
                            }

                            _context.Tb_XrayBill_Items.UpdateRange(updateRange);
                            _context.SaveChanges();

                            return Json("Records Succefully saved!!");
                        }
                    }
                    catch (Exception ex)
                    {
                        return Json("Some thing went wrong...");
                    }
                }


                return Json("");
            }

            public JsonResult PatientDetails(string id, string pageno, string name)
            {
                if (id == null && pageno == null && name == null)
                {
                    pageno = "1";
                }
                List<Paginations> pages = new List<Paginations>();
                int pageno1 = Convert.ToInt16(pageno);

                if (!string.IsNullOrEmpty(id))
                {
                    var count = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == Convert.ToInt64(id)).Count();
                }
                else
                {
                    int count = 0;
                    if (!string.IsNullOrEmpty(name))
                    {
                        count = _context.Tb_PatientRegistration.Where(x => x.Name.StartsWith(name)).Count();
                    }
                    else
                    {
                        count = _context.Tb_PatientRegistration.Count();
                    }

                    int com = count / 11;
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i == 1)
                        {
                            Paginations pg = new Paginations();
                            pg.StartNumber = 1;
                            pg.EndNumber = com;
                            pages.Add(pg);
                        }
                        else
                        {
                            Paginations pg = new Paginations();
                            pg.StartNumber = (com * i) + 1;
                            pg.EndNumber = pg.StartNumber + com;
                            pages.Add(pg);
                        }
                    }
                }
                var count1 = _context.Tb_PatientRegistration.Count();
                List<Tb_PatientRegistration> data = new List<Tb_PatientRegistration>();
                if (!string.IsNullOrEmpty(id))
                {
                    data = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == Convert.ToInt64(id)).ToList();
                }
                else if (!string.IsNullOrEmpty(name))
                {
                    data = _context.Tb_PatientRegistration.Where(x => x.Name.StartsWith(name)).ToList();
                }
                else if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(id) && count1 < 10)
                {
                    data = _context.Tb_PatientRegistration.ToList();
                }
                else
                {
                    int strindex = pages[pageno1 - 1].StartNumber;
                    int endindex = pages[pageno1 - 1].EndNumber;
                    data = _context.Tb_PatientRegistration
                       .Where(x => x.PatientRegistrationId >= strindex && x.PatientRegistrationId <= endindex)
                       .ToList();
                }

                Dictionary<int, string> titleLookup = new Dictionary<int, string>();
                foreach (Tb_DataListItem item in _context.Tb_DataListItem.Where(x => x.DataListId == 15))
                {
                    titleLookup.Add(item.DataListItemId, item.DataListItem);
                }

                foreach (Tb_PatientRegistration reg in data)
                {
                    if (!string.IsNullOrWhiteSpace(reg.Title))
                    {
                        if (titleLookup.ContainsKey(Convert.ToInt32(reg.Title)))
                            reg.Title = titleLookup[Convert.ToInt32(reg.Title)];
                    }
                }

                return Json(data);
            }

            public string GetDoctorNameByDept(string deptid)
            {
                var s = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == Convert.ToInt64(deptid)).Select(x => x.Name).SingleOrDefault();
                return s;
            }

            // POST: DataList/Create
            // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
            // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create([Bind("XrayDataId,XrayDataName")] Tb_XrayBillData tb_XrayBillData)
            {
                if (ModelState.IsValid)
                {
                    _context.Add(tb_XrayBillData);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(tb_XrayBillData);
            }

            //public JsonResult EditXrayBilling(XrayBillItemModel xrayBillModel)
            //{
            //    if (xrayBillModel.XrayBillItems.Count != 0)
            //    {
            //        try
            //        {
            //            var loginUserId = GetCurrentUserId(_userManager);
            //            if (xrayBillModel != null)
            //            {
            //                var temp = _context.Tb_XrayBill.Where(x => x.XrayBillId == xrayBillModel.XrayBillId).FirstOrDefault();
            //                temp.DueAmount = xrayBillModel.DueAmount;
            //                temp.TotalAmount = xrayBillModel.TotalAmount;
            //                temp.DiscountAmount = xrayBillModel.DiscountAmount;
            //                temp.GrandTotalAmount = xrayBillModel.GrandTotal;
            //                temp.EditedUserId = loginUserId;
            //                temp.ReceivedAmount = xrayBillModel.ReceivedAmount;
            //                _context.Tb_XrayBill.Update(temp);
            //                _context.SaveChanges();

            //                var objAdv = _context.Tb_AdvanceSummary.Where(x => x.PatientRegistrationId == temp.PatientRegistrationId).FirstOrDefault();
            //                objAdv.PharmacyAmount = xrayBillModel.AdvanceSummary.PharmacyAmount;
            //                _context.Tb_AdvanceSummary.Update(objAdv);
            //                _context.SaveChanges();

            //                var items = _context.Tb_XrayBill_Items.Where(x => x.XrayBillId == xrayBillModel.XrayBillId).ToList();

            //                var updateRange = new List<Tb_XrayBill_Items>();
            //                foreach (var item1 in items)
            //                {
            //                    foreach (var item2 in xrayBillModel.XrayBillItems)
            //                    {
            //                        if (item1.XrayBillItemId == item2.XrayBillItemId)
            //                        {
            //                            item1.XrayDataId = item2.XrayDataId;
            //                            item1.Amount = item2.Amount;
            //                            updateRange.Add(item1);
            //                        }
            //                    }
            //                }

            //                _context.Tb_XrayBill_Items.UpdateRange(updateRange);
            //                _context.SaveChanges();

            //                return Json("Records Succefully saved!!");
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            return Json("Some thing went wrong...");
            //        }
            //    }


            //    return Json("");
            //}

            public JsonResult GetValues(string id, int Billid)
            {
                if (id == null)
                {
                    var result = _context.Tb_XrayBill_Items.Where(a => a.XrayBillId == Billid).Count();
                    string rs = "" + result;
                    return Json(rs);

                }
                else
                {
                    var value_ = _context.Tb_XrayBillDataList.Where(x => x.XrayDataId == Convert.ToInt32(id)).Select(x => x.XrayListName).FirstOrDefault();
                    var result_ = _context.Tb_XrayBill_Items.Where(a => a.XrayBillId == Billid).Count();
                    string rs_ = "" + result_ + "," + value_;
                    return Json(rs_);

                }


            }

            public JsonResult BindEditData(long id)
            {
                var model = new EditXrayBillModules();
                try
                {

                    var EchoList = (from a in _context.Tb_XrayBillData.OrderBy(x => x.XrayDataName)
                                    join b in _context.Tb_XrayBillDataList on a.XrayDataId equals b.XrayDataId
                                    select new Tb_XrayBillData
                                    {
                                        XrayDataId = a.XrayDataId,
                                        XrayDataName = a.XrayDataName
                                    }).ToList();

                    var EchoBill = _context.Tb_XrayBill.Where(a => a.XrayBillId == id).First();

                    var dept = (from m in _context.Tb_DepartmentConfigure
                                join b in _context.Tb_XrayBill on m.IdNumber equals b.DepartmentId
                                select new Departments
                                {
                                    DeptId = m.IdNumber,
                                    DeptName = m.Department,
                                    DoctorName = m.Name

                                }).First();

                    var PatientRegistrationDetails = (from a in _context.Tb_XrayBill
                                                      join pr in _context.Tb_PatientRegistration on a.PatientRegistrationId equals pr.PatientRegistrationId
                                                      where a.XrayBillId == id
                                                      select new PatientRegistration()
                                                      {
                                                          PatientRegistrationId = pr.PatientRegistrationId,
                                                          Title = pr.Title,
                                                          CardNo = pr.CardNo,
                                                          Name = pr.Name,
                                                          Surname = pr.Surname ?? string.Empty,
                                                          Age = pr.Age,
                                                          ContactNumber = pr.ContactNumber ?? string.Empty,
                                                          Sex = pr.Sex,
                                                          Address = pr.Address,
                                                          PatientType = (_context.Tb_AdmitPatient.Where(x => x.PatientRegistrationId == pr.PatientRegistrationId).Select(x => x.isActive).FirstOrDefault()) == true ? "InPatient" : "OutPatient",
                                                          PatientCategory = _context.Tb_DataListItem.Where(x => x.DataListItemId == pr.PatientType).Select(x => x.DataListItem).FirstOrDefault(),
                                                          CompanyName = pr.CompanyName,
                                                          Institution = pr.Institution,
                                                          PolicyNumber = pr.PolicyNumber,
                                                          AdvanceAmount = pr.AdvanceAmountBalance
                                                      }).FirstOrDefault();

                    var result = (from a in _context.Tb_XrayBill
                                  join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                                  join c in _context.Tb_XrayBill_Items on a.XrayBillId equals c.XrayBillId
                                  join d in _context.Tb_XrayBillData on c.XrayDataId equals d.XrayDataId
                                  where a.XrayBillId == id
                                  select new XrayBillItems()
                                  {
                                      XrayDataId = c.XrayDataId,
                                      XrayBillItemId = c.XrayBillItemId,
                                      XrayBillId = a.XrayBillId,
                                      PatientName = b.Name,
                                      Item = d.XrayDataName,
                                      BillNo = a.BillNo,
                                      BillDate = a.BillDate,
                                      Amount = c.Amount,
                                      ReceivedAmount = a.ReceivedAmount,
                                      AdvanceAmount = b.AdvanceAmountBalance
                                  }).ToList();

                    var AdvanceSummary = (from m in _context.Tb_AdvanceSummary
                                          join b in _context.Tb_AmbulanceBill on m.PatientRegistrationId equals b.PatientRegistrationId
                                          select new Tb_AdvanceSummary
                                          {
                                              AdvanceAmount = m.AdvanceAmount

                                          }).FirstOrDefault();

                    var result1 = (from a in _context.Tb_XrayBillData.OrderBy(x => x.XrayDataName)
                                   join b in _context.Tb_XrayBillDataList on a.XrayDataId equals b.XrayDataId
                                   select new Tb_XrayBillData
                                   {
                                       XrayDataId = a.XrayDataId,
                                       XrayDataName = a.XrayDataName
                                   }).ToList();

                    model.XrayList = EchoList;
                    model.Department = dept;
                    model.XrayBIllItem = result;
                    model.PatientRegistration = PatientRegistrationDetails;
                    model.AdvanceSummary = AdvanceSummary;
                    model.ddlCEcho = result1;
                    model.XrayBill = EchoBill;
                }
                catch (Exception ex)
                {

                    return Json(ex.Message); ;
                }


                return Json(model);
            }

            // GET: DataList/Edit/5
            public async Task<IActionResult> Edit(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var tb_XrayBillData = await _context.Tb_XrayBillData.FindAsync(id);
                if (tb_XrayBillData == null)
                {
                    return NotFound();
                }
                return View(tb_XrayBillData);
            }

            // POST: DataList/Edit/5
            // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
            // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, [Bind("XrayDataId,XrayDataName")] Tb_XrayBillData tb_XrayBillData)
            {
                if (id != tb_XrayBillData.XrayDataId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(tb_XrayBillData);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!Tb_XrayBillDataExists(tb_XrayBillData.XrayDataId))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    return RedirectToAction(nameof(Index));
                }
                return View(tb_XrayBillData);
            }

            // GET: DataList/Delete/5
            public async Task<IActionResult> Delete(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var tb_XrayBillData = await _context.Tb_XrayBillData
                    .FirstOrDefaultAsync(m => m.XrayDataId == id);
                if (tb_XrayBillData == null)
                {
                    return NotFound();
                }

                return View(tb_XrayBillData);
            }

            public JsonResult GetNonPatientUHID(string Type)
            {
                var lastSavedCardNo = _context.Tb_NonHospitalPatient.OrderByDescending(x => x.NonPatientId).Select(x => x.UHID).FirstOrDefault();
                // var tokenNo = _context.Tb_HospitalVisit.Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Count();
                long cardId = 0;
                if (lastSavedCardNo != null && lastSavedCardNo != "")
                {

                    string[] cardNos = lastSavedCardNo.Trim().Split('/');
                    long number;
                    bool isParsable = Int64.TryParse(cardNos[2], out number);


                    if (isParsable)
                        cardId = number;
                    else
                        throw new Exception();
                }

                cardId = cardId + 1;
                /*  obj1.CardNo = string.Concat(_configuration.GetValue<string>("Prefix-CardNo"), obj1.BatchNo.Substring(data.BatchNo.Length - 2), DateTime.Now.Month.ToString("D2"), "/", Convert.ToString(cardId)); */

                var CardNo = string.Concat("NHP", Type.ToUpper(), "/", DateTime.Now.Year.ToString().Substring(2), DateTime.Now.Month.ToString("D2"), "/", Convert.ToString(cardId));


                return Json(CardNo);
            }
            public int GetCurrentUserId(UserManager<ApplicationUser> _userManager)
            {
                int userId = int.Parse(_userManager.GetUserId(User));

                return userId;
            }

            public JsonResult SaveData(XrayBillItemModel echoBillModel)
            {
                try
                {
                    var loginUserId = GetCurrentUserId(_userManager);



                    if (echoBillModel != null)
                    {
                        var obj = new Tb_XrayBill();
                        if (echoBillModel.XrayBillId <= 0 || echoBillModel.XrayBillId == null)
                        {
                            if (echoBillModel.NonHospiatalPatient)
                            {
                                Tb_NonHospitalPatient nonHospitalPatient = new Tb_NonHospitalPatient();
                                nonHospitalPatient.UHID = echoBillModel.CardNo;
                                nonHospitalPatient.Name = echoBillModel.PatientName;
                                nonHospitalPatient.Sex = echoBillModel.Sex;
                                nonHospitalPatient.Age = echoBillModel.Age;
                                nonHospitalPatient.Date = DateTime.Now;
                                nonHospitalPatient.Doctor = echoBillModel.Doctor;
                                nonHospitalPatient.ContactNumber = echoBillModel.PhoneNumber;
                                _context.Tb_NonHospitalPatient.Add(nonHospitalPatient);
                                _context.SaveChanges();
                                echoBillModel.PatientRegistrationId = nonHospitalPatient.NonPatientId;

                            }

                            obj.PatientRegistrationId = echoBillModel.PatientRegistrationId;
                            if (echoBillModel.NonHospiatalPatient)
                            {
                                obj.HospitalVisitId = echoBillModel.PatientRegistrationId;
                                obj.DepartmentId = echoBillModel.DepartmentId;
                            }
                            else
                            {
                                obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).Select(x => x.Id).First();
                                obj.DepartmentId = (int)_context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).Select(x => x.DepartmentId).First();
                            }
                            obj.BillDate = DateTime.Now;
                            obj.BillNo = "";
                            obj.DueAmount = echoBillModel.DueAmount;
                            obj.TotalAmount = echoBillModel.TotalAmount;
                            obj.DiscountAmount = echoBillModel.DiscountAmount;
                            obj.GrandTotalAmount = echoBillModel.GrandTotal;
                            obj.IsAdvancePayment = echoBillModel.IsAdvancePayment;
                            obj.UserId = loginUserId;
                            obj.EditedUserId = loginUserId;
                            obj.ReceivedAmount = echoBillModel.ReceivedAmount;
                            obj.PaymentMode = echoBillModel.PaymentMode;
                            obj.cardno = echoBillModel.CardNo;
                            if (echoBillModel.ReceivedAmount > 0)
                            {
                                obj.SettledBy = loginUserId;
                            }
                            obj.Tb_XrayBill_Items = new List<Tb_XrayBill_Items>();

                            var item = (from m in echoBillModel.XrayBillItems.Where(x => x.refundItem == false)
                                        select new Tb_XrayBill_Items
                                        {
                                            XrayDataId = m.XrayDataId,
                                            Amount = m.Amount,
                                            DiscountAmount = m.DiscountAmount,
                                            ReceivedAmount = m.ReceivedAmount,
                                            DueAmount = m.DueAmount,
                                            Quantity = m.Quantity,
                                            CreatedDate = DateTime.Now
                                        }).ToList();

                            obj.Tb_XrayBill_Items.AddRange(item);
                            _context.Tb_XrayBill.Add(obj);
                        }
                        else
                        {
                            obj = _context.Tb_XrayBill.FirstOrDefault(e => e.XrayBillId == echoBillModel.XrayBillId);
                            bool isRefundSuccess = true;
                            if (echoBillModel.XrayBillItems.Any(x => x.refundItem == true))
                            {
                                isRefundSuccess = SaveRefundBill(echoBillModel, Convert.ToDecimal(obj.ReceivedAmount), obj.BillNo);
                            }

                            if (!isRefundSuccess)
                            {
                                return Json("Refund failed. X-ray bill not Updated.");
                            }

                            obj.DueAmount = echoBillModel.DueAmount;
                            obj.TotalAmount = echoBillModel.TotalAmount;
                            obj.DiscountAmount = echoBillModel.DiscountAmount;
                            obj.GrandTotalAmount = echoBillModel.GrandTotal;
                            obj.IsAdvancePayment = echoBillModel.IsAdvancePayment;
                            //obj.UserId = loginUserId;
                            obj.EditedUserId = loginUserId;
                            obj.ReceivedAmount = echoBillModel.ReceivedAmount;
                            obj.PaymentMode = echoBillModel.PaymentMode;
                            obj.cardno = echoBillModel.CardNo;
                            if (echoBillModel.ReceivedAmount > 0)
                            {
                                obj.SettledBy = loginUserId;
                            }

                            var itsem = _context.Tb_XrayBill_Items.Where(e => e.XrayBillId == echoBillModel.XrayBillId).ToList();
                            _context.Tb_XrayBill_Items.RemoveRange(itsem);
                            var item = (from m in echoBillModel.XrayBillItems.Where(x => x.refundItem == false)
                                        select new Tb_XrayBill_Items
                                        {
                                            XrayDataId = m.XrayDataId,
                                            Amount = m.Amount,
                                            DiscountAmount = m.DiscountAmount,
                                            ReceivedAmount = m.ReceivedAmount,
                                            DueAmount = m.DueAmount,
                                            Quantity = m.Quantity,
                                            CreatedDate = DateTime.Now
                                        }).ToList();

                            obj.Tb_XrayBill_Items.AddRange(item);
                            _context.Tb_XrayBill.Update(obj);
                        }

                        _context.SaveChanges();

                        obj.BillNo = "XR-" + obj.XrayBillId;
                        _context.SaveChanges();



                        if (!echoBillModel.NonHospiatalPatient)
                        {

                            var objAdv = new Tb_AdvanceSummary();
                            objAdv.PatientRegistrationId = echoBillModel.PatientRegistrationId;
                            objAdv.AdvanceAmount = echoBillModel.AdvanceSummary.AdvanceAmount;
                            objAdv.PharmacyAmount = echoBillModel.AdvanceSummary.PharmacyAmount;
                            objAdv.CreatedDate = DateTime.Now;
                            objAdv.CreatedBy = loginUserId;
                            _context.Tb_AdvanceSummary.Add(objAdv);
                            _context.SaveChanges();


                            var patientreg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).First();
                            patientreg.InPatient = echoBillModel.InPatient;
                            _context.Tb_PatientRegistration.Update(patientreg);
                            _context.SaveChanges();
                        }

                        return Json(new { XrayBillId = obj.XrayBillId, Message = "Records Successfully saved!!" });

                    }
                }
                catch (Exception ex)
                {
                    return Json("Some thing went wrong...");
                }

                return Json("");

            }
            public bool SaveRefundBill(XrayBillItemModel echoBillModel, decimal PreviousReceivedAmount, string BillCode)
            {
                try
                {
                    var loginUserId = GetCurrentUserId(_userManager);
                    if (echoBillModel != null)
                    {
                        var obj = new Tb_RefundBill();
                        // if (echoBillModel.XrayBillId <= 0 || echoBillModel.XrayBillId == null)
                        // {
                        obj.PatientRegistrationId = echoBillModel.PatientRegistrationId;
                        if (echoBillModel.NonHospiatalPatient)
                        {
                            obj.HospitalVisitId = echoBillModel.PatientRegistrationId;
                        }
                        else
                        {
                            obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).Select(x => x.Id).First();
                        }
                        obj.BillDate = DateTime.Now;
                        //obj.CreatedDate = BillCode;
                        obj.TotalAmount = PreviousReceivedAmount;//Convert.ToDecimal(echoBillModel.TotalAmount);
                        obj.RefundAmount = Convert.ToDecimal(echoBillModel.GrandTotal);
                        obj.RefundBy = loginUserId;
                        obj.SettledBy = loginUserId.ToString();
                        obj.RefundAmount = PreviousReceivedAmount - Convert.ToDecimal(echoBillModel.ReceivedAmount);
                        obj.PaymentMode = echoBillModel.PaymentMode;
                        obj.BillCode = "XR";
                        obj.Tb_RefundBill_Items = new List<Tb_RefundBill_Items>();

                        var item = (from m in echoBillModel.XrayBillItems.Where(x => x.refundItem == true)
                                    select new Tb_RefundBill_Items
                                    {
                                        DataId = m.XrayDataId,
                                        Amount = m.Amount,
                                        ReceivedAmount = m.ReceivedAmount,
                                        RefundAmount = m.ReceivedAmount,
                                        Quantity = m.Quantity,
                                        CreatedDate = DateTime.Now
                                    }).ToList();

                        obj.Tb_RefundBill_Items.AddRange(item);
                        _context.Tb_RefundBill.Add(obj);
                        _context.SaveChanges();

                        obj.RefundBillNo = "Refund-" + obj.RefundBillId;
                        _context.SaveChanges();
                        return true;
                        //}
                    }
                }
                catch (Exception ex)
                {
                    return false;
                    //return Json("Some thing went wrong...");
                }
                return false;
            }
            public JsonResult PrintBillReport(int id, bool NonHospiatalPatient, string createdBy)
            {
                var loginUserId = GetCurrentUserId(_userManager);

                var summaryAll = new PrintBillReportModel();
                var patientDetails = _context.Tb_RefundBill.Where(x => x.RefundBillId == id).FirstOrDefault();
                if (patientDetails.CardNo.StartsWith("NHP"))
                {
                    NonHospiatalPatient = true;
                }
                var result = new List<EchoBIllItemModel>();
                try
                {
                    if (NonHospiatalPatient)
                    {
                        var nonPatient = _context.Tb_NonHospitalPatient.Where(x => x.NonPatientId == patientDetails.PatientRegistrationId).FirstOrDefault();
                        summaryAll.CardNo = nonPatient?.UHID ?? string.Empty;
                        summaryAll.BillNo = patientDetails?.RefundBillNo  ?? string.Empty;
                        summaryAll.PatientName = nonPatient?.Name ?? string.Empty;
                        summaryAll.ContactNumber = nonPatient?.ContactNumber ?? string.Empty;
                        summaryAll.DoctorName = nonPatient?.Doctor ?? string.Empty;
                        summaryAll.PatientRegDate = nonPatient.Date;
                        summaryAll.TotalAmount = ((decimal)patientDetails.RefundAmount).ToString("N");
                        summaryAll.SettledBy = (from u in _context.Users where u.Id.ToString() == patientDetails.SettledBy select u.UserName).FirstOrDefault() ?? "";


                    var tempResult = (from a in _context.Tb_RefundBill
                                      join b in _context.Tb_NonHospitalPatient on a.PatientRegistrationId equals b.NonPatientId into bJoin
                                      from b in bJoin.DefaultIfEmpty()
                                      join c in _context.Tb_RefundBill_Items on a.RefundBillId equals c.RefundBillId into cJoin
                                      from c in cJoin.DefaultIfEmpty()
                                      join xray in _context.Tb_XrayBillData on c.DataId equals xray.XrayDataId into xrayJoin
                                      from xray in xrayJoin.DefaultIfEmpty()
                                      join ecg in _context.Tb_EcgBillData on c.DataId equals ecg.EcgDataId into ecgJoin
                                      from ecg in ecgJoin.DefaultIfEmpty()
                                      join opd in _context.Tb_OPDBillData on c.DataId equals opd.OPDDataId into opdJoin
                                      from opd in opdJoin.DefaultIfEmpty()
                                      join BB in _context.Tb_BloodBankBillData on c.DataId equals BB.BloodBankDataId into BBJoin
                                      from BB in BBJoin.DefaultIfEmpty()
                                      join phy in _context.Tb_PhysiotherapyBillData on c.DataId equals phy.PhysiotherapyDataId into phyJoin
                                      from phy in phyJoin.DefaultIfEmpty()
                                      join Den in _context.Tb_DentalBillData on c.DataId equals Den.DentalDataId into DenJoin
                                      from Den in DenJoin.DefaultIfEmpty()
                                      join Mor in _context.Tb_MortuaryBillData on c.DataId equals Mor.MortuaryDataId into MorJoin
                                      from Mor in MorJoin.DefaultIfEmpty()
                                      join Echo in _context.Tb_EchoBillData on c.DataId equals Echo.EchoDataId into EchoJoin
                                      from Echo in EchoJoin.DefaultIfEmpty()
                                      join Gas in _context.Tb_GastroBillData on c.DataId equals Gas.GastroDataId into GasJoin
                                      from Gas in GasJoin.DefaultIfEmpty()
                                      join ENT in _context.Tb_ENTBillData on c.DataId equals ENT.ENTDataId into ENTJoin
                                      from ENT in ENTJoin.DefaultIfEmpty()
                                      join inves in _context.Tb_InvestigationData on c.DataId equals inves.InvestigationListId into invesJoin
                                      from inves in invesJoin.DefaultIfEmpty()
                                      join sono in _context.Tb_SonographyData on c.DataId equals sono.SonographyDataId into sonoJoin
                                      from sono in sonoJoin.DefaultIfEmpty()
                                      join Ambu in _context.Tb_AmbulanceData on c.DataId equals Ambu.AmbulanceDataId into AmbuJoin
                                      from Ambu in AmbuJoin.DefaultIfEmpty()
                                      where a.RefundBillId == id
                                      select new
                                      {
                                          DataId = c.DataId,
                                          BillItemId = c.BillItemId,
                                          RefundBillId = a.RefundBillId,
                                          Name = b.Name,
                                          BillCode = a.BillCode,
                                          xray.XrayDataName,
                                          ecg.EcgDataName,
                                          opd.OPDDataName,
                                          BB.BloodBankDataName,
                                          phy.PhysiotherapyDataName,
                                          Den.DentalDataName,
                                          Mor.MortuaryDataName,
                                          Echo.EchoDataName,
                                          Gas.GastroDataName,
                                          ENT.ENTDataName,
                                          inves.InvestigationListName,
                                          sono.SonographyDataName,
                                          Ambu.AmbulanceDataName,
                                          RefundBillNo = a.RefundBillNo,
                                          RefundDate = a.RefundDate,
                                          Amount = c.Amount,
                                          ReceivedAmount = c.ReceivedAmount,
                                          RefundAmount = a.RefundAmount,
                                          Quantity = c.Quantity
                                      }).ToList();

                    foreach (var item in tempResult)
                    {
                        string itemName = "Unknown";

                        if (item.BillCode == "XR") itemName = item.XrayDataName;
                        else if (item.BillCode == "ECG") itemName = item.EcgDataName;
                        else if (item.BillCode == "OPD") itemName = item.OPDDataName;
                        else if (item.BillCode == "BC") itemName = item.BloodBankDataName;
                        else if (item.BillCode == "PHY") itemName = item.PhysiotherapyDataName;
                        else if (item.BillCode == "Dental") itemName = item.DentalDataName;
                        else if (item.BillCode == "Mortuary") itemName = item.MortuaryDataName;
                        else if (item.BillCode == "ECHO") itemName = item.EchoDataName;
                        else if (item.BillCode == "GB") itemName = item.GastroDataName;
                        else if (item.BillCode == "ENT") itemName = item.ENTDataName;
                        else if (item.BillCode == "Lab") itemName = item.InvestigationListName;
                        else if (item.BillCode == "SN") itemName = item.SonographyDataName;
                        else if (item.BillCode == "AMB") itemName = item.AmbulanceDataName;

                        result.Add(new EchoBIllItemModel
                        {
                            EchoDataId = item.DataId,
                            EchoBillItemId = item.BillItemId,
                            EchoBillId = item.RefundBillId,
                            PatientName = item.Name,
                            Item = itemName,
                            BillNo = item.RefundBillNo,
                            BillDate = item.RefundDate,
                            Amount = ((decimal)item.Amount).ToString("N"),
                            ReceivedAmount = ((decimal)item.ReceivedAmount).ToString("N"),
                            DiscountAmount = "0",
                            ReturnAmount = item.RefundAmount.ToString("N"),
                            DueAmount = "0",
                            Quantity = item.Quantity
                        });
                    }


                }
                    else
                    {
                        var hospitalVisit = (from a in _context.Tb_HospitalVisit
                                             join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                                             where a.UserId == loginUserId && a.Id == patientDetails.HospitalVisitId
                                             select (new HospitalVisitModel
                                             {
                                                 TokenNo = Convert.ToInt32(a.TokenNo),
                                                 Department = a.Department,
                                                 Id = a.Id,
                                                 Doctor = a.Doctor,
                                                 PatientName = b.Name,
                                                 PatientRegistrationId = b.PatientRegistrationId,
                                                 Date = a.Date,
                                                 CardNo = b.CardNo
                                             })).FirstOrDefault();

                        var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

                        summaryAll.CardNo = hospitalVisit?.CardNo ?? string.Empty;
                        summaryAll.BillNo = patientDetails?.RefundBillNo ?? string.Empty;
                        summaryAll.PatientName = patientRegDetails?.Name ?? string.Empty;
                        summaryAll.ContactNumber = patientRegDetails?.ContactNumber ?? string.Empty;
                        summaryAll.DoctorName = hospitalVisit?.Doctor ?? string.Empty;
                        summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
                        summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");


                    var tempResult = (from a in _context.Tb_RefundBill
                                      join b in _context.Tb_NonHospitalPatient on a.PatientRegistrationId equals b.NonPatientId into bJoin
                                      from b in bJoin.DefaultIfEmpty()
                                      join c in _context.Tb_RefundBill_Items on a.RefundBillId equals c.RefundBillId into cJoin
                                      from c in cJoin.DefaultIfEmpty()
                                      join xray in _context.Tb_XrayBillData on c.DataId equals xray.XrayDataId into xrayJoin
                                      from xray in xrayJoin.DefaultIfEmpty()
                                      join ecg in _context.Tb_EcgBillData on c.DataId equals ecg.EcgDataId into ecgJoin
                                      from ecg in ecgJoin.DefaultIfEmpty()
                                      join opd in _context.Tb_OPDBillData on c.DataId equals opd.OPDDataId into opdJoin
                                      from opd in opdJoin.DefaultIfEmpty()
                                      join BB in _context.Tb_BloodBankBillData on c.DataId equals BB.BloodBankDataId into BBJoin
                                      from BB in BBJoin.DefaultIfEmpty()
                                      join phy in _context.Tb_PhysiotherapyBillData on c.DataId equals phy.PhysiotherapyDataId into phyJoin
                                      from phy in phyJoin.DefaultIfEmpty()
                                      join Den in _context.Tb_DentalBillData on c.DataId equals Den.DentalDataId into DenJoin
                                      from Den in DenJoin.DefaultIfEmpty()
                                      join Mor in _context.Tb_MortuaryBillData on c.DataId equals Mor.MortuaryDataId into MorJoin
                                      from Mor in MorJoin.DefaultIfEmpty()
                                      join Echo in _context.Tb_EchoBillData on c.DataId equals Echo.EchoDataId into EchoJoin
                                      from Echo in EchoJoin.DefaultIfEmpty()
                                      join Gas in _context.Tb_GastroBillData on c.DataId equals Gas.GastroDataId into GasJoin
                                      from Gas in GasJoin.DefaultIfEmpty()
                                      join ENT in _context.Tb_ENTBillData on c.DataId equals ENT.ENTDataId into ENTJoin
                                      from ENT in ENTJoin.DefaultIfEmpty()
                                      join inves in _context.Tb_InvestigationData on c.DataId equals inves.InvestigationListId into invesJoin
                                      from inves in invesJoin.DefaultIfEmpty()
                                      join sono in _context.Tb_SonographyData on c.DataId equals sono.SonographyDataId into sonoJoin
                                      from sono in sonoJoin.DefaultIfEmpty()
                                      join Ambu in _context.Tb_AmbulanceData on c.DataId equals Ambu.AmbulanceDataId into AmbuJoin
                                      from Ambu in AmbuJoin.DefaultIfEmpty()
                                      where a.RefundBillId == id
                                      select new
                                      {
                                          DataId = c.DataId,
                                          BillItemId = c.BillItemId,
                                          RefundBillId = a.RefundBillId,
                                          Name = b.Name,
                                          BillCode = a.BillCode,
                                          xray.XrayDataName,
                                          ecg.EcgDataName,
                                          opd.OPDDataName,
                                          BB.BloodBankDataName,
                                          phy.PhysiotherapyDataName,
                                          Den.DentalDataName,
                                          Mor.MortuaryDataName,
                                          Echo.EchoDataName,
                                          Gas.GastroDataName,
                                          ENT.ENTDataName,
                                          inves.InvestigationListName,
                                          sono.SonographyDataName,
                                          Ambu.AmbulanceDataName,
                                          RefundBillNo = a.RefundBillNo,
                                          RefundDate = a.RefundDate,
                                          Amount = c.Amount,
                                          ReceivedAmount = c.ReceivedAmount,
                                          RefundAmount = a.RefundAmount,
                                          Quantity = c.Quantity
                                      }).ToList();

                    foreach (var item in tempResult)
                    {
                        string itemName = "Unknown";

                        if (item.BillCode == "XR") itemName = item.XrayDataName;
                        else if (item.BillCode == "ECG") itemName = item.EcgDataName;
                        else if (item.BillCode == "OPD") itemName = item.OPDDataName;
                        else if (item.BillCode == "BC") itemName = item.BloodBankDataName;
                        else if (item.BillCode == "PHY") itemName = item.PhysiotherapyDataName;
                        else if (item.BillCode == "Dental") itemName = item.DentalDataName;
                        else if (item.BillCode == "Mortuary") itemName = item.MortuaryDataName;
                        else if (item.BillCode == "ECHO") itemName = item.EchoDataName;
                        else if (item.BillCode == "GB") itemName = item.GastroDataName;
                        else if (item.BillCode == "ENT") itemName = item.ENTDataName;
                        else if (item.BillCode == "Lab") itemName = item.InvestigationListName;
                        else if (item.BillCode == "SN") itemName = item.SonographyDataName;
                        else if (item.BillCode == "AMB") itemName = item.AmbulanceDataName;

                        result.Add(new EchoBIllItemModel
                        {
                            EchoDataId = item.DataId,
                            EchoBillItemId = item.BillItemId,
                            EchoBillId = item.RefundBillId,
                            PatientName = item.Name,
                            Item = itemName,
                            BillNo = item.RefundBillNo,
                            BillDate = item.RefundDate,
                            Amount = ((decimal)item.Amount).ToString("N"),
                            ReceivedAmount = ((decimal)item.ReceivedAmount).ToString("N"),
                            DiscountAmount = "0",
                            ReturnAmount = item.RefundAmount.ToString("N"),
                            DueAmount = "0",
                            Quantity = item.Quantity
                        });
                    }
                    //select new EchoBIllItemModel()
                    //{
                    //    EchoDataId = c.DataId,
                    //    EchoBillItemId = c.BillItemId,
                    //    EchoBillId = a.RefundBillId,
                    //    PatientName = b.Name,
                    //    Item = a.BillCode == "XR" ? xray.XrayDataName :a.BillCode == "ECG" ? ecg.EcgDataName:a.BillCode=="OPD"?opd.OPDDataName:a.BillCode=="BC"?BB.BloodBankDataName:a.BillCode=="PHY"?phy.PhysiotherapyDataName:a.BillCode== "Dental"?Den.DentalDataName:a.BillCode== "Mortuary"?Mor.MortuaryDataName:a.BillCode== "ECHO"?Echo.EchoDataName:a.BillCode== "GB"?Gas.GastroDataName:a.BillCode== "ENT"?ENT.ENTDataName:a.BillCode== "Lab"?inves.InvestigationListName:a.BillCode== "SN" ? sono.SonographyDataName:a.BillCode== "AMB"? Ambu.AmbulanceDataName:"Unknown",
                    //    BillNo = a.RefundBillNo,
                    //    BillDate = a.RefundDate,
                    //    Amount = ((decimal)c.Amount).ToString("N"),
                    //    ReceivedAmount = ((decimal)c.ReceivedAmount).ToString("N"),
                    //    DiscountAmount = "0",
                    //    ReturnAmount = a.RefundAmount.ToString(),
                    //    DueAmount = "0",
                    //    Quantity = c.Quantity,

                    //}).ToList();



                }

                    var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

                    decimal? totalamount = 0;

                    for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
                    {
                        totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
                    }

                    summaryAll.ReturnItemTotalAmount = "00.00";
                    summaryAll.CreatedBy = (from u in _context.Users where u.Id.ToString() == patientDetails.SettledBy select u.UserName).FirstOrDefault() ?? "";
                    summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount - (decimal)patientDetails.RefundAmount).ToString("N");
                    summaryAll.AmountInWords = MoneyConvFn(summaryAll.NetPayable);
                    summaryAll.ReceivedAmount = ((decimal)patientDetails.RefundAmount).ToString("N");
                    summaryAll.DiscountAmount ="0";
                    summaryAll.DueAmount = "0";
                    summaryAll.SettledBy = (from u in _context.Users where u.Id.ToString() == patientDetails.SettledBy select u.UserName).FirstOrDefault() ?? "";
                    summaryAll.EchoBIllItemModel = result;
                    return Json(summaryAll);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine("Inner Exception: " + ex.InnerException.Message);
                    }
                    throw;
                }
                //return View(summaryAll);
            }
            // Convert Amount in words
            // Start Code
            public static string MoneyConvFn(string MVal)
            {
                string TxtMon = MVal;
                string iout = "";

                if (TxtMon.Trim().Length > 18)
                {
                    iout = "Maximum 18 digits only Allowed";
                }
                else
                {
                    iout = NToW(TxtMon.Trim());
                }

                return iout;
            }

            public static string NToW(string ParaNum)
            {

                if (ParaNum.Length > 18)
                {
                    return "Maximum 18 digits only Allowed";
                }
                decimal a1 = Convert.ToDecimal(ParaNum);
                Int64 a2 = (Int64)decimal.Floor(a1);
                decimal a3 = a1 - a2;
                if (a2.ToString().Length > 18)
                {
                    return "Maximum 18 digits only Allowed";
                }

                Int64 Part1 = default(Int64);
                Int64 Part2 = default(Int64);
                Int64 Part3 = default(Int64);
                Int64 TempV1 = default(Int64);
                Int64 TempV2 = default(Int64);
                TempV1 = TempV2 = Part1 = Part2 = Part3 = 0;
                Int64 Fr = (Int64)(a3 * 100);
                TempV1 = a2;

                TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
                Part1 = TempV1 - TempV2 * 10000000;
                TempV1 = TempV2;

                if (TempV1 >= 10000000)
                {
                    TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
                    Part2 = TempV1 - TempV2 * 10000000;
                    TempV1 = TempV2;
                }
                else
                {
                    Part2 = TempV1;
                    TempV1 = 0;
                }

                if (TempV1 >= 10000000)
                {
                    TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
                    Part3 = TempV1 - TempV2 * 10000000;
                    TempV1 = TempV2;
                }
                else
                {
                    Part3 = TempV1;
                    TempV1 = 0;
                }
                if (TempV1 >= 10000000)
                {
                    return "Rupees Conversion Error: Number exceeds the Length 21 digits";
                }

                string NName = "";
                int ln = NName.Trim().Length;

                if (Part3 > 0)
                {
                    NName = NName.Trim() + NToWConv(Part3.ToString()) + " Crore Crore ";
                }
                if (Part2 > 0)
                {
                    if (Part2 == 1)
                    {
                        NName = NName.Trim() + "" + NToWConv(Part2.ToString()) + " Crore ";
                    }
                    else
                    {
                        NName = NName.Trim() + "" + NToWConv(Part2.ToString()) + " Crores ";
                    }
                }
                if (Part1 > 0)
                {
                    NName = NName.Trim() + "" + NToWConv(Part1.ToString());
                }
                if (NName.Trim().Length > 0)
                {
                    NName = " " + NName;
                    //NName = "Rupees " + NName;
                }
                if (Fr > 0)
                {
                    if (NName.Trim().Length > 0)
                    {
                        NName = NName.Trim() + " And " + NToWConv(Fr.ToString()) + " Paise";
                    }
                    else
                    {
                        NName = NToWConv(Fr.ToString()) + " Paise";
                    }
                }
                if (NName.Trim().Length > 0)
                {
                    NName = NName + " Rupees Only";
                }
                return NName;
            }

            private static string NToWConv(String aaa)
            {
                Int64[] no = new Int64[10];
                int k = 0;
                string a = "";
                k = aaa.Length;
                for (int j = 0; j <= 6; j++)
                {
                    if (k > 0)
                    {
                        no[j] = Convert.ToInt64(aaa.Substring(k - 1, 1));
                    }
                    else
                    {
                        no[j] = 0;
                    }
                    k = k - 1;
                }

                a = a + sxsn(no[6], no[5]);
                a = a + frfv(no[4], no[3]);
                a = a + three(no[2]);

                if (a.Trim().Length > 0)
                {
                    if (no[1] != 0 || no[0] != 0)
                    {
                        a = a + " And ";
                    }
                }

                a = a + two(no[1], no[0]);
                if (no[1] != 1)
                {
                    a = a + One(no[0]);
                }
                return a;
            }

            private static string sxsn(Int64 x, Int64 y)
            {
                if (x == 0 && y == 0)
                {
                    return "";
                }
                else
                {
                    if (x != 0)
                    {
                        if (x != 1)
                        {
                            return two(x, y) + One(y) + " Lakhs ";
                        }
                        else
                        {
                            return two(x, y) + " Lakhs ";
                        }
                    }
                    else
                    {
                        return One(y) + " Lakh ";
                    }
                }
            }
            private static string frfv(Int64 x, Int64 y)
            {
                if (x == 0 && y == 0)
                {
                    return "";
                }
                else
                {
                    if (x != 0)
                    {
                        if (x != 1)
                        {
                            return two(x, y) + One(y) + " Thousand ";
                        }
                        else
                        {
                            return two(x, y) + " Thousand ";
                        }
                    }
                    else
                    {
                        return One(y) + " Thousand ";
                    }
                }
            }

            private static string three(Int64 x)
            {
                if (x != 0)
                {
                    //to avoid empty hundred for 1000
                    string xx = One(x) + " Hundred ";
                    return xx;
                }
                else
                {
                    return "";
                }
            }

            private static string two(Int64 x, Int64 y)
            {
                switch (x)
                {
                    case 1:
                        switch (y)
                        {
                            case 0:
                                return "Ten";
                            case 1:
                                return "Eleven";
                            case 2:
                                return "Twelve";
                            case 3:
                                return "Thirteen";
                            case 4:
                                return "Fourteen";
                            case 5:
                                return "Fifteen";
                            case 6:
                                return "Sixteen";
                            case 7:
                                return "Seventeen";
                            case 8:
                                return "Eighteen";
                            case 9:
                                return "Nineteen";
                            default:
                                return "";
                        }
                        break;
                    case 2:
                        return "Twenty ";
                    case 3:
                        return "Thirty ";
                    case 4:
                        return "Forty ";
                    case 5:
                        return "Fifty ";
                    case 6:
                        return "Sixty ";
                    case 7:
                        return "Seventy ";
                    case 8:
                        return "Eighty ";
                    case 9:
                        return "Ninety ";
                    default:
                        return "";
                }
            }

            private static string One(Int64 x)
            {
                switch (x)
                {
                    case 1:
                        return "One";
                    case 2:
                        return "Two";
                    case 3:
                        return "Three";
                    case 4:
                        return "Four";
                    case 5:
                        return "Five";
                    case 6:
                        return "Six";
                    case 7:
                        return "Seven";
                    case 8:
                        return "Eight";
                    case 9:
                        return "Nine";
                    default:

                        return "";
                }
            }

            // End code : Convert Amount in words

            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var tb_XrayBillData = await _context.Tb_XrayBillData.FindAsync(id);
                _context.Tb_XrayBillData.Remove(tb_XrayBillData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            private bool Tb_XrayBillDataExists(int id)
            {
                return _context.Tb_XrayBillData.Any(e => e.XrayDataId == id);
            }
            public IActionResult GenerateExcel(string id, DateTime fromDates, DateTime Todates)
            {
                if (id == null)
                {
                    id = "";
                }
                try
                {
                    var result = commonData(id.ToString(), fromDates.ToString(), Todates.ToString());
                    DataTable dt = new DataTable("Grid");

                    List<DataColumn> col = new List<DataColumn>();
                    col.Add(new DataColumn("Sr.No.", typeof(int)));
                    col.Add(new DataColumn("Patient Name", typeof(string)));
                    col.Add(new DataColumn("Card No.", typeof(string)));
                    col.Add(new DataColumn("Bill No", typeof(string)));
                    col.Add(new DataColumn("Department", typeof(string)));
                    col.Add(new DataColumn("Doctor", typeof(string)));
                    col.Add(new DataColumn("Payable Amount", typeof(float)));
                    col.Add(new DataColumn("Due Amount", typeof(float)));
                    col.Add(new DataColumn("Received Amount", typeof(float)));

                    dt.Columns.AddRange(col.ToArray());
                    int i = 0;
                    double? TRecevied = 0;
                    double? TBill = 0;
                    double? RAmount = 0;

                    foreach (var item in result)
                    {
                        i = i + 1;
                        dt.Rows.Add(i,
                                    item.PatientName,
                                    item.CardNo,
                                    item.BillNo,
                                    item.Dept,
                                    item.Doctor,
                                    item.TotalAmount,
                                    item.DueAmount,
                                    item.Amount

                                   );

                        TRecevied = TRecevied + (item.Amount != null ? item.Amount : 0);
                        TBill = TBill + (item.TotalAmount != null ? item.TotalAmount : 0);
                        RAmount = RAmount + (item.DueAmount != null ? item.DueAmount : 0);
                    }
                    DataRow dr = dt.NewRow();
                    dr[5] = "Total";
                    dr[6] = Convert.ToDecimal(TBill);
                    dr[7] = Convert.ToDecimal(RAmount);
                    dr[8] = Convert.ToDecimal(TRecevied);
                    dt.Rows.Add(dr);

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt, "Due Report");
                        wb.Worksheet(1).Columns().AdjustToContents();
                        wb.Worksheet(1).Rows().AdjustToContents();
                        wb.Worksheet(1).Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        using (MemoryStream stream = new MemoryStream())
                        {
                            wb.SaveAs(stream);
                            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Xray Due Report.xlsx");
                        }
                    }
                }
                catch (Exception e)
                {
                    return Json("Something went wrong...");
                }
            }
            //public List<string> PatientDetails(string terms)
            //{

            //    var data = _context.Tb_PatientRegistration.ToList();

            //    List<string> listdata = new List<string>();         

            //    foreach (Tb_PatientRegistration reg in data)
            //    {
            //        if (reg.CardNo.Contains(terms))
            //        {
            //            listdata.Add(reg.CardNo);
            //        }                
            //    }

            //    return listdata;
            //}
        }
    }




