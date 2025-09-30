using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CuraHMS.Data.Models.Tables;
using Cura.HMS.Models.Context;
using Microsoft.AspNetCore.Mvc;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Cura.HMS.Models;
using Newtonsoft.Json;
using CuraHMS.Data.Models;
using System.IO;
using ClosedXML.Excel;
using System.Data;
using CuraHMS.DAL.Interface;
using static Dapper.SqlMapper;
using System.Security.Claims;

namespace Cura.HMS.Controllers.Master
{
    public class EcgBillDataController : Controller
    {

        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;
        public EcgBillDataController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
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

                    var reslut = Permission.Where(x => x.ModuleName.Equals("Billing") && x.SubModuleName.Equals("Ecg")).FirstOrDefault();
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
            ViewBag.IsTopMenu = "false";
         var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
         ViewBag.HospitalNames = hospitalNames;
            return View(commonData("", "", ""));
        }
        public JsonResult SaveReturnData(int id, int TotalAmount, int ReturnAount)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var result = _context.Tb_EcgBill.Where(x => x.EcgBillId == id).First();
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
        public List<EcgBillItems> commonData(string id, string fromDates, string todates)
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
                var list = (from a in _context.Tb_EcgBill
                            join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                            //join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
                            //join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
                            where a.BillDate >= frmDate && a.BillDate <= toDate
                            select new EcgBillItems()
                            {
                                EcgBillId = a.EcgBillId,
                                PatientName = b.Name,
                                BillNo = a.BillNo,
                                BillDate = a.BillDate,
                                Amount = a.ReceivedAmount,
                                ReturnAmount = a.ReturnAmount,
                                ReturnBillDate = a.ReturnDate,
                                CardNo = b.CardNo,
                                TotalAmount = a.TotalAmount,
                                Dept = _context.Tb_DataListItem.Where(x => x.DataListItemId == a.DepartmentId).Select(x => x.DataListItem).FirstOrDefault(),
                                Doctor = _context.Tb_DepartmentConfigure.Where(x => x.IdNumber == a.DepartmentId).Select(x => x.Name).FirstOrDefault(),
                                DueAmount = a.DueAmount
                            }).ToList();
                return list;
            }
            return (from a in _context.Tb_EcgBill
                    join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                    //join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
                    //join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
                    where a.EcgBillId == Convert.ToInt64(id) && a.BillDate >= frmDate && a.BillDate <= toDate
                    select new EcgBillItems()
                    {
                        EcgBillId = a.EcgBillId,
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
        public async Task<JsonResult> CommonDataNew([FromBody]DtParameters dtParameters, string id, string fromDates, string todates)
        {
            if (id == null)
            {
                id = "";
            }
            if (fromDates == null && todates == null)
            {
                fromDates = DateTime.Today.ToString("yyyy-MM-dd");
                todates = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            }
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
            var loginUserId = GetCurrentUserId(_userManager);
            var frmDate = (fromDates == string.Empty || fromDates == null) ? DateTime.Now : Convert.ToDateTime(fromDates);
            var toDate = (todates == string.Empty || todates == null) ? DateTime.Now : Convert.ToDateTime(todates);
            toDate = toDate.AddDays(1);
            List<EcgBillItems> result = new List<EcgBillItems>();
            var count = 0;
            var userParam = new Dictionary<string, string>();
            userParam.Add("@id", id?.ToString());
            userParam.Add("@fromDates", frmDate.ToString("yyyy-MM-dd"));
            userParam.Add("@toDates", toDate.ToString("yyyy-MM-dd"));
            //userParam.Add("@pageindex", dtParameters.Start.ToString());
            //userParam.Add("@pagesize", dtParameters.Length.ToString());
            userParam.Add("@search", dtParameters.Search.Value.ToString());
            userParam.Add("@userId", loginUserId.ToString());
            try
            {
                var _ecgBill = _uow.GetSpRepository<EcgBillItems>();
                await _ecgBill.GetMultiResultSetDataAsync("SP_GetECGBill", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<EcgBillItems>().ToList();
                       
                    }
                });
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = count,
                    recordsFiltered = count,
                    data = result.OrderByDescending(x => x.BillDate)
                });
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        public IActionResult Create()
        {
            ViewBag.IsTopMenu = "false";
            var result = (from a in _context.Tb_EcgBillData.OrderBy(x => x.EcgDataName)
                          join b in _context.Tb_EcgBillDataList on a.EcgDataId equals b.EcgDataId
                          select new Tb_EcgBillData
                          {
                              EcgDataId = a.EcgDataId,
                              EcgDataName = a.EcgDataName
                          }).ToList();
            ViewBag.EchoList = result;
            ViewBag.EchoListName = _context.Tb_EcgBillDataList.ToList();
            //var dept = (from m in _context.Tb_DepartmentConfigure
            //            select new Departments
            //            {
            //                DeptId = m.IdNumber,
            //                DeptName = m.Department
            //            }).ToList();
            //ViewBag.Department = dept;
            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            ViewBag.PatientType = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "general").OrderBy(x => x.DataListItem).ToList();

            int departmentID = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "department".ToLower()).Select(x => x.DataListId).FirstOrDefault();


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

            ViewBag.Department = departmentItems;

            var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
            ViewBag.HospitalNames = hospitalNames;

            return View();
        }
        public JsonResult GetEcgBills(int id)
        {
            var result = from a in _context.Tb_EcgBillData.OrderBy(x => x.EcgDataName)
                         join b in _context.Tb_EcgBillDataList on a.EcgDataId equals b.EcgDataId
                         where a.EcgDataId == id
                         select new
                         {
                             Id = a.EcgDataId,
                             Name = a.EcgDataName,
                             Value = Convert.ToDecimal(b.EcgListName)
                         };
            return Json(result);

        }
        public JsonResult EditEcgBilling(EcgBillItemModel EcgBillItemModel)
        {
            if (EcgBillItemModel.EcgBillItems.Count != 0)
            {
                try
                {
                    var loginUserId = GetCurrentUserId(_userManager);
                    if (EcgBillItemModel != null)
                    {
                        var temp = _context.Tb_EcgBill.Where(x => x.EcgBillId == EcgBillItemModel.EcgBillId).FirstOrDefault();
                        temp.DueAmount = EcgBillItemModel.DueAmount;
                        temp.TotalAmount = EcgBillItemModel.TotalAmount;
                        temp.DiscountAmount = EcgBillItemModel.DiscountAmount;
                        temp.GrandTotalAmount = EcgBillItemModel.GrandTotal;
                        temp.EditedUserId = loginUserId;
                        temp.ReceivedAmount = EcgBillItemModel.ReceivedAmount;
                        _context.Tb_EcgBill.Update(temp);
                        _context.SaveChanges();

                        var objAdv = _context.Tb_AdvanceSummary.Where(x => x.PatientRegistrationId == temp.PatientRegistrationId).FirstOrDefault();
                        objAdv.PharmacyAmount = EcgBillItemModel.AdvanceSummary.PharmacyAmount;
                        _context.Tb_AdvanceSummary.Update(objAdv);
                        _context.SaveChanges();
                        var items = _context.Tb_EcgBill_Items.Where(x => x.EcgBillId == EcgBillItemModel.EcgBillId).ToList();

                        var updateRange = new List<Tb_EcgBill_Items>();
                        foreach (var item1 in items)
                        {
                            foreach (var item2 in EcgBillItemModel.EcgBillItems)
                            {
                                if (item1.EcgBillItemId == item2.EcgBillItemId)
                                {
                                    item1.EcgDataId = item2.EcgDataId;
                                    item1.Amount = item2.Amount;
                                    updateRange.Add(item1);
                                }
                            }
                        }

                        _context.Tb_EcgBill_Items.UpdateRange(updateRange);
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

        public ActionResult GetEcgEditBills(int id)
        {
            var EcgBillData = _context.Tb_EcgBill
                  .Where(a => a.EcgBillId == id).Select(e =>
               new
               {
                   e.PatientRegistrationId,
                   e.HospitalVisitId,
                   e.EcgBillId,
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
                  contactNo=e.ContactNumber,
                  
              }
           ).FirstOrDefault(e => e.PatientRegistrationId == EcgBillData.PatientRegistrationId);
            if (EcgBillData.cardno.StartsWith("NHP"))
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
                                  policyNumber ="",
                                  company = "",
                                  advanceAmount = (decimal?)0,
                                  inPatient = true,
                                  patientType = "",//_context.Tb_DataListItem.FirstOrDefault(a => a.DataListItemId == e.PatientType).DataListItem,
                                  PatientRegistrationId = (long)e.NonPatientId,
                                  contactNo = e.ContactNumber

                              }
                           ).FirstOrDefault(e => e.PatientRegistrationId == EcgBillData.PatientRegistrationId);

            }
            var hospitalvisit = _context.Tb_HospitalVisit.FirstOrDefault(e => e.Id == EcgBillData.HospitalVisitId);

            var EcgBillDataList = _context.Tb_EcgBill_Items
                .Where(b => b.EcgBillId == id).Select(i =>
                new
                {
                    value = i.Amount,
                    quantity = i.Quantity,
                    discount = i.DiscountAmount,
                    totalAmout = i.Amount * i.Quantity,
                    receviedAmount = i.ReceivedAmount,
                    dueAmount = i.DueAmount,
                    dataListItem = _context.Tb_EcgBillData.FirstOrDefault(e => e.EcgDataId == i.EcgDataId).EcgDataName,
                    id = i.EcgDataId
                }
                )
                .ToList();

            return Json(new { EcgBillData, patientRegistration, hospitalvisit, EcgBillDataList });
            //return Json(new { EcgBillData, patientRegistration });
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EcgDataId,EcgDataName")] Tb_EcgBillData tb_EcgBillData)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tb_EcgBillData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tb_EcgBillData);
        }
        public JsonResult GetValues(string id, int Billid)
        {
            if (id == null)
            {
                var result = _context.Tb_EcgBill_Items.Where(a => a.EcgDataId == Billid).Count();
                string rs = "" + result;
                return Json(rs);

            }
            else
            {
                var value_ = _context.Tb_EcgBillDataList.Where(x => x.EcgDataId == Convert.ToInt32(id)).Select(x => x.EcgListName).FirstOrDefault();
                var result_ = _context.Tb_EcgBill_Items.Where(a => a.EcgDataId == Billid).Count();
                string rs_ = "" + result_ + "," + value_;
                return Json(rs_);

            }


        }
        public JsonResult BindEditData(long id)
        {
            var model = new EditEcgBillModules();
            try
            {

                var EchoList = (from a in _context.Tb_EcgBillData.OrderBy(x => x.EcgDataName)
                                join b in _context.Tb_EcgBillDataList on a.EcgDataId equals b.EcgDataId
                                select new Tb_EcgBillData
                                {
                                    EcgDataId = a.EcgDataId,
                                    EcgDataName = a.EcgDataName
                                }).ToList();

                var EchoBill = _context.Tb_EcgBill.Where(a => a.EcgBillId == id).First();

                var dept = (from m in _context.Tb_DepartmentConfigure
                            join b in _context.Tb_EcgBill on m.IdNumber equals b.DepartmentId
                            select new Departments
                            {
                                DeptId = m.IdNumber,
                                DeptName = m.Department,
                                DoctorName = m.Name

                            }).First();

                var PatientRegistrationDetails = (from a in _context.Tb_EcgBill
                                                  join pr in _context.Tb_PatientRegistration on a.PatientRegistrationId equals pr.PatientRegistrationId
                                                  where a.EcgBillId == id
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

                var result = (from a in _context.Tb_EcgBill
                              join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                              join c in _context.Tb_EcgBill_Items on a.EcgBillId equals c.EcgBillId
                              join d in _context.Tb_EcgBillData on c.EcgDataId equals d.EcgDataId
                              where a.EcgBillId == id
                              select new EcgBillItems()
                              {
                                  EcgDataId = c.EcgDataId,
                                  EcgBillItemId = c.EcgBillItemId,
                                  EcgBillId = a.EcgBillId,
                                  PatientName = b.Name,
                                  Item = d.EcgDataName,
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

                var result1 = (from a in _context.Tb_EcgBillData.OrderBy(x => x.EcgDataName)
                               join b in _context.Tb_EcgBillDataList on a.EcgDataId equals b.EcgDataId
                               select new Tb_EcgBillData
                               {
                                   EcgDataId = a.EcgDataId,
                                   EcgDataName = a.EcgDataName
                               }).ToList();

                model.EcgList = EchoList;
                model.Department = dept;
                model.EcgBIllItem = result;
                model.PatientRegistration = PatientRegistrationDetails;
                model.AdvanceSummary = AdvanceSummary;
                model.ddlCEcho = result1;
                model.EcgBill = EchoBill;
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

            var tb_EcgBillData = await _context.Tb_EcgBillData.FindAsync(id);
            if (tb_EcgBillData == null)
            {
                return NotFound();
            }
            return View(tb_EcgBillData);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EcgDataId,EcgDataName")] Tb_EcgBillData tb_EcgBillData)
        {
            if (id != tb_EcgBillData.EcgDataId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tb_EcgBillData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tb_EcgBillDataExists(tb_EcgBillData.EcgDataId))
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
            return View(tb_EcgBillData);
        }
        // GET: DataList/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tb_EcgBillData = await _context.Tb_EcgBillData
                .FirstOrDefaultAsync(m => m.EcgDataId == id);
            if (tb_EcgBillData == null)
            {
                return NotFound();
            }

            return View(tb_EcgBillData);
        }
        public int GetCurrentUserId(UserManager<ApplicationUser> _userManager)
        {
            int userId = int.Parse(_userManager.GetUserId(User));

            return userId;
        }
        public JsonResult SaveData(EcgBillItemModel echoBillModel)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                if (echoBillModel != null)
                {
                    // Handle non-hospital patients
                   

                    Tb_EcgBill obj;

                    if (echoBillModel.EcgBillId <= 0)
                    {
                        if (echoBillModel.NonHospiatalPatient)
                        {
                            var nonHospitalPatient = new Tb_NonHospitalPatient
                            {
                                UHID = echoBillModel.CardNo,
                                Name = echoBillModel.PatientName,
                                Sex = echoBillModel.Sex,
                                Age = echoBillModel.Age,
                                Date = DateTime.Now,
                                Doctor = echoBillModel.Doctor,
                                ContactNumber = echoBillModel.PhoneNumber
                            };
                            _context.Tb_NonHospitalPatient.Add(nonHospitalPatient);
                            _context.SaveChanges();
                            echoBillModel.PatientRegistrationId = nonHospitalPatient.NonPatientId;
                        }
                        // Create a new ECG bill
                        obj = new Tb_EcgBill
                        {
                            PatientRegistrationId = echoBillModel.PatientRegistrationId,
                            BillDate = DateTime.Now,
                            BillNo = "", // Placeholder for BillNo
                            DueAmount = echoBillModel.DueAmount,
                            TotalAmount = echoBillModel.TotalAmount,
                            DiscountAmount = echoBillModel.DiscountAmount,
                            GrandTotalAmount = echoBillModel.GrandTotal,
                            IsAdvancePayment = echoBillModel.IsAdvancePayment,
                            UserId = loginUserId,
                            //EditedUserId = loginUserId,
                            ReceivedAmount = echoBillModel.ReceivedAmount,
                            PaymentMode = echoBillModel.PaymentMode,
                            cardno= echoBillModel.CardNo,
                            
                            Tb_EcgBill_Items = echoBillModel.EcgBillItems.Select(m => new Tb_EcgBill_Items
                            {
                                EcgDataId = m.EcgDataId,
                                Amount = m.Amount,
                                Quantity = m.Quantity,
                                DiscountAmount = m.DiscountAmount,
                                ReceivedAmount = m.ReceivedAmount,
                                DueAmount = m.DueAmount,
                                CreatedDate = DateTime.Now
                            }).ToList()
                        };
                        if (echoBillModel.ReceivedAmount > 0)
                        {
                            obj.SettledBy = loginUserId;
                        }
                        obj.DepartmentId = (int)_context.Tb_HospitalVisit
                            .Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId)
                            .Select(x => x.DepartmentId)
                            .FirstOrDefault();

                        obj.HospitalVisitId = _context.Tb_HospitalVisit
                            .Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId)
                            .Select(x => x.Id)
                            .FirstOrDefault();

                        _context.Tb_EcgBill.Add(obj);
                        _context.SaveChanges();

                        // Set BillNo after saving to ensure the Id is set
                        obj.BillNo = "ECG-" + obj.EcgBillId;
                        _context.Tb_EcgBill.Update(obj);
                        _context.SaveChanges(); // Save changes to update BillNo
                    }
                    else
                    {
                        // Update existing ECG bill
                        obj = _context.Tb_EcgBill.FirstOrDefault(e => e.EcgBillId == echoBillModel.EcgBillId);
                        bool isRefundSuccess = true;
                        if (echoBillModel.EcgBillItems.Any(x => x.refundItem == true))
                        {
                            isRefundSuccess = SaveRefundBill(echoBillModel, Convert.ToDecimal(obj.ReceivedAmount), obj.BillNo);
                        }

                        if (!isRefundSuccess)
                        {
                            return Json("Refund failed. ECG bill not Updated.");
                        }

                        if (obj != null)
                        {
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
                            // Remove existing items and add updated ones
                            var existingItems = _context.Tb_EcgBill_Items.Where(e => e.EcgBillId == echoBillModel.EcgBillId).ToList();
                            _context.Tb_EcgBill_Items.RemoveRange(existingItems);

                            obj.Tb_EcgBill_Items = echoBillModel.EcgBillItems.Where(x=>x.refundItem==false).Select(m => new Tb_EcgBill_Items
                            {
                                EcgDataId = m.EcgDataId,
                                Amount = m.Amount,
                                Quantity = m.Quantity,
                                DiscountAmount = m.DiscountAmount,
                                ReceivedAmount = m.ReceivedAmount,
                                DueAmount = m.DueAmount,
                                CreatedDate = DateTime.Now
                            }).ToList();

                            _context.Tb_EcgBill.Update(obj);
                            _context.SaveChanges();
                        }
                        else
                        {
                            return Json(new { Success = false, Message = "Bill not found." });
                        }
                    }

                    // Handle advance summary if the patient is not a non-hospital patient
                    if (!echoBillModel.NonHospiatalPatient)
                    {
                        var objAdv = new Tb_AdvanceSummary
                        {
                            PatientRegistrationId = echoBillModel.PatientRegistrationId,
                            AdvanceAmount = echoBillModel.AdvanceSummary.AdvanceAmount,
                            PharmacyAmount = echoBillModel.AdvanceSummary.PharmacyAmount,
                            CreatedDate = DateTime.Now,
                            CreatedBy = loginUserId
                        };
                        _context.Tb_AdvanceSummary.Add(objAdv);
                        _context.SaveChanges();

                        var patientreg = _context.Tb_PatientRegistration
                            .FirstOrDefault(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId);

                        if (patientreg != null)
                        {
                            patientreg.InPatient = echoBillModel.InPatient;
                            _context.Tb_PatientRegistration.Update(patientreg);
                            _context.SaveChanges();
                        }
                    }

                    return Json(new { Id = obj.EcgBillId, Message = "Records successfully saved!!" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception details (consider using a logging framework here)
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                // Return a generic error message
                return Json(new { Success = false, Message = "Something went wrong..." });
            }

            return Json(new { Success = false, Message = "Invalid data provided." });
        }

        //public JsonResult SaveData(EcgBillItemModel echoBillModel)
        //{
        //    try
        //    {
        //        var loginUserId = GetCurrentUserId(_userManager);

        //        if (echoBillModel.NonHospiatalPatient)
        //        {
        //            Tb_NonHospitalPatient nonHospitalPatient = new Tb_NonHospitalPatient();
        //            nonHospitalPatient.UHID = echoBillModel.CardNo;
        //            nonHospitalPatient.Name = echoBillModel.PatientName;
        //            nonHospitalPatient.Sex = echoBillModel.Sex;
        //            nonHospitalPatient.Age = echoBillModel.Age;
        //            nonHospitalPatient.Date = DateTime.Now;
        //            nonHospitalPatient.Doctor = echoBillModel.Doctor;
        //            nonHospitalPatient.ContactNumber = echoBillModel.PhoneNumber;
        //            _context.Tb_NonHospitalPatient.Add(nonHospitalPatient);
        //            _context.SaveChanges();
        //            echoBillModel.PatientRegistrationId = nonHospitalPatient.NonPatientId;

        //        }

        //        if (echoBillModel != null)
        //        {
        //            var obj = new Tb_EcgBill();
        //            if (echoBillModel.EcgBillId <= 0 || echoBillModel.EcgBillId == null)
        //            {

        //                obj.PatientRegistrationId = echoBillModel.PatientRegistrationId;
        //                if (echoBillModel.NonHospiatalPatient)
        //                {
        //                    obj.HospitalVisitId = echoBillModel.PatientRegistrationId;
        //                    obj.DepartmentId = echoBillModel.DepartmentId;
        //                }
        //                else
        //                {
        //                    obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).Select(x => x.Id).First();
        //                    obj.DepartmentId = (int)_context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).Select(x => x.DepartmentId).First();
        //                }
        //                obj.BillDate = DateTime.Now;
        //                obj.BillNo = "";
        //                obj.DueAmount = echoBillModel.DueAmount;
        //                obj.TotalAmount = echoBillModel.TotalAmount;
        //                obj.DiscountAmount = echoBillModel.DiscountAmount;
        //                obj.GrandTotalAmount = echoBillModel.GrandTotal;
        //                obj.IsAdvancePayment = echoBillModel.IsAdvancePayment;
        //                obj.UserId = loginUserId;
        //                obj.EditedUserId = loginUserId;
        //                obj.ReceivedAmount = echoBillModel.ReceivedAmount;
        //                obj.PaymentMode = echoBillModel.PaymentMode;

        //                obj.Tb_EcgBill_Items = new List<Tb_EcgBill_Items>();

        //                var item = (from m in echoBillModel.EcgBillItems
        //                            select new Tb_EcgBill_Items
        //                            {
        //                                EcgDataId = m.EcgDataId,
        //                                Amount = m.Amount,
        //                                DiscountAmount = m.DiscountAmount,
        //                                ReceivedAmount = m.ReceivedAmount,
        //                                DueAmount = m.DueAmount,
        //                                Quantity = m.Quantity,
        //                                CreatedDate = DateTime.Now
        //                            }).ToList();

        //                obj.Tb_EcgBill_Items.AddRange(item);
        //                _context.Tb_EcgBill.Add(obj);
        //            }
        //            else
        //            {
        //                obj = _context.Tb_EcgBill.FirstOrDefault(e => e.EcgBillId == echoBillModel.EcgBillId);
        //                obj.DueAmount = echoBillModel.DueAmount;
        //                obj.TotalAmount = echoBillModel.TotalAmount;
        //                obj.DiscountAmount = echoBillModel.DiscountAmount;
        //                obj.GrandTotalAmount = echoBillModel.GrandTotal;
        //                obj.IsAdvancePayment = echoBillModel.IsAdvancePayment;
        //                obj.UserId = loginUserId;
        //                obj.EditedUserId = loginUserId;
        //                obj.ReceivedAmount = echoBillModel.ReceivedAmount;
        //                obj.PaymentMode = echoBillModel.PaymentMode;
        //                var itsem = _context.Tb_EcgBill_Items.Where(e => e.EcgBillId == echoBillModel.EcgBillId).ToList();
        //                _context.Tb_EcgBill_Items.RemoveRange(itsem);
        //                var item = (from m in echoBillModel.EcgBillItems
        //                            select new Tb_EcgBill_Items
        //                            {
        //                                EcgDataId = m.EcgDataId,
        //                                Amount = m.Amount,
        //                                DiscountAmount = m.DiscountAmount,
        //                                ReceivedAmount = m.ReceivedAmount,
        //                                DueAmount = m.DueAmount,
        //                                Quantity = m.Quantity,
        //                                CreatedDate = DateTime.Now
        //                            }).ToList();

        //                obj.Tb_EcgBill_Items.AddRange(item);
        //                _context.Tb_EcgBill.Update(obj);
        //            }

        //            _context.SaveChanges();

        //            obj.BillNo = "ECG-" + obj.EcgBillId;
        //            _context.SaveChanges();



        //            if (!echoBillModel.NonHospiatalPatient)
        //            {

        //                var objAdv = new Tb_AdvanceSummary();
        //                objAdv.PatientRegistrationId = echoBillModel.PatientRegistrationId;
        //                objAdv.AdvanceAmount = echoBillModel.AdvanceSummary.AdvanceAmount;
        //                objAdv.PharmacyAmount = echoBillModel.AdvanceSummary.PharmacyAmount;
        //                objAdv.CreatedDate = DateTime.Now;
        //                objAdv.CreatedBy = loginUserId;
        //                _context.Tb_AdvanceSummary.Add(objAdv);
        //                _context.SaveChanges();
        //                var patientreg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == echoBillModel.PatientRegistrationId).First();
        //                patientreg.InPatient = echoBillModel.InPatient;
        //                _context.Tb_PatientRegistration.Update(patientreg);
        //                _context.SaveChanges();
        //            }

        //            return Json(new { EcgBillId = obj.EcgBillId, Message = "Records Successfully saved!!" });

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("Some thing went wrong...");
        //    }

        //    return Json("");

        //}

        //public JsonResult SaveData(EcgBillItemModel ecgBillModel)
        //{
        //    try
        //    {
        //        var loginUserId = GetCurrentUserId(_userManager);

        //        if (ecgBillModel.NonHospiatalPatient)
        //        {
        //            Tb_NonHospitalPatient nonHospitalPatient = new Tb_NonHospitalPatient();
        //            nonHospitalPatient.UHID = ecgBillModel.CardNo;
        //            nonHospitalPatient.Name = ecgBillModel.PatientName;
        //            nonHospitalPatient.Sex = ecgBillModel.Sex;
        //            nonHospitalPatient.Age = ecgBillModel.Age;
        //            nonHospitalPatient.Date = DateTime.Now;
        //            nonHospitalPatient.Doctor = ecgBillModel.Doctor;
        //            nonHospitalPatient.ContactNumber = ecgBillModel.PhoneNumber;
        //            _context.Tb_NonHospitalPatient.Add(nonHospitalPatient);
        //            _context.SaveChanges();
        //            ecgBillModel.PatientRegistrationId = nonHospitalPatient.NonPatientId;

        //        }

        //        if (ecgBillModel != null)
        //        {
        //            var obj = new Tb_EcgBill();

        //            if (ecgBillModel.EcgBillId <= 0 || ecgBillModel.EcgBillId == null)
        //            {


        //                obj.PatientRegistrationId = ecgBillModel.PatientRegistrationId;
        //                if (ecgBillModel.NonHospiatalPatient)
        //                {
        //                    obj.HospitalVisitId = ecgBillModel.PatientRegistrationId;
        //                    obj.DepartmentId = ecgBillModel.DepartmentId;
        //                }
        //                else
        //                {
        //                    obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == ecgBillModel.PatientRegistrationId).Select(x => x.Id).First();
        //                    obj.DepartmentId = (int)_context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == ecgBillModel.PatientRegistrationId).Select(x => x.DepartmentId).First();
        //                }

        //                obj.BillDate = DateTime.Now;
        //                obj.BillNo = "";
        //                obj.DueAmount = ecgBillModel.DueAmount;
        //                obj.TotalAmount = ecgBillModel.TotalAmount;
        //                obj.DiscountAmount = ecgBillModel.DiscountAmount;
        //                obj.GrandTotalAmount = ecgBillModel.GrandTotal;
        //                obj.IsAdvancePayment = ecgBillModel.IsAdvancePayment;
        //                obj.UserId = loginUserId;
        //                obj.EditedUserId = loginUserId;
        //                obj.ReceivedAmount = ecgBillModel.ReceivedAmount;
        //                obj.PaymentMode = ecgBillModel.PaymentMode;
        //                obj.Tb_EcgBill_Items = new List<Tb_EcgBill_Items>();


        //                var items = (from m in ecgBillModel.EcgBillItems
        //                             select new Tb_EcgBill_Items
        //                             {
        //                                 EcgDataId = m.EcgDataId,
        //                                 Amount = m.Amount,
        //                                 Quantity = m.Quantity,
        //                                 DiscountAmount = m.DiscountAmount,
        //                                 ReceivedAmount = m.ReceivedAmount,
        //                                 DueAmount = m.DueAmount,
        //                                 CreatedDate = DateTime.Now
        //                             }).ToList();

        //                obj.Tb_EcgBill_Items.AddRange(items);
        //                _context.Tb_EcgBill.Add(obj);
        //            }
        //            else
        //            {
        //                obj = _context.Tb_EcgBill.FirstOrDefault(e => e.EcgBillId == ecgBillModel.EcgBillId);                        
        //                obj.DueAmount = ecgBillModel.DueAmount;
        //                obj.TotalAmount = ecgBillModel.TotalAmount;
        //                obj.DiscountAmount = ecgBillModel.DiscountAmount;
        //                obj.GrandTotalAmount = ecgBillModel.GrandTotal;
        //                obj.IsAdvancePayment = ecgBillModel.IsAdvancePayment;
        //                obj.UserId = loginUserId;
        //                obj.EditedUserId = loginUserId;
        //                obj.ReceivedAmount = ecgBillModel.ReceivedAmount;
        //                obj.PaymentMode = ecgBillModel.PaymentMode;

        //                var existingItems = _context.Tb_EcgBill_Items.Where(e => e.EcgBillId == ecgBillModel.EcgBillId).ToList();
        //                _context.Tb_EcgBill_Items.RemoveRange(existingItems);

        //                var newItems = (from m in ecgBillModel.EcgBillItems
        //                                select new Tb_EcgBill_Items
        //                                {
        //                                    EcgDataId = m.EcgDataId,
        //                                    Amount = m.Amount,
        //                                    Quantity = m.Quantity,
        //                                    DiscountAmount = m.DiscountAmount,
        //                                    ReceivedAmount = m.ReceivedAmount,
        //                                    DueAmount = m.DueAmount,
        //                                    CreatedDate = DateTime.Now
        //                                }).ToList();

        //                obj.Tb_EcgBill_Items.AddRange(newItems);
        //                _context.Tb_EcgBill.Update(obj);
        //            }

        //            _context.SaveChanges();

        //            obj.BillNo = "Ecg-" + obj.EcgBillId;

        //            _context.SaveChanges();



        //            if (!ecgBillModel.NonHospiatalPatient)
        //            {

        //                var objAdv = new Tb_AdvanceSummary();
        //                objAdv.PatientRegistrationId = ecgBillModel.PatientRegistrationId;
        //                objAdv.AdvanceAmount = ecgBillModel.AdvanceSummary.AdvanceAmount;
        //                objAdv.PharmacyAmount = ecgBillModel.AdvanceSummary.PharmacyAmount;
        //                objAdv.CreatedDate = DateTime.Now;
        //                objAdv.CreatedBy = loginUserId;
        //                _context.Tb_AdvanceSummary.Add(objAdv);
        //                _context.SaveChanges();


        //                var patientreg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == ecgBillModel.PatientRegistrationId).First();
        //                patientreg.InPatient = ecgBillModel.InPatient;
        //                _context.Tb_PatientRegistration.Update(patientreg);
        //                _context.SaveChanges();
        //            }

        //            return Json(new { EcgBillId = obj.EcgBillId, Message = "Records Successfully saved!!" });
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { Success = false, Message = "Something went wrong..." });
        //    }

        //    return Json(new { Success = false, Message = "Invalid model data." });
        //}



        //public JsonResult SaveData(EcgBillItemModel ecgBillModel)
        //{
        //    try
        //    {
        //        var loginUserId = GetCurrentUserId(_userManager);

        //        if (ecgBillModel.NonHospiatalPatient)
        //        {
        //            Tb_NonHospitalPatient nonHospitalPatient = new Tb_NonHospitalPatient();
        //            nonHospitalPatient.UHID = ecgBillModel.CardNo;
        //            nonHospitalPatient.Name = ecgBillModel.PatientName;
        //            nonHospitalPatient.Sex = ecgBillModel.Sex;
        //            nonHospitalPatient.Age = ecgBillModel.Age;
        //            nonHospitalPatient.Date = DateTime.Now;
        //            nonHospitalPatient.Doctor = ecgBillModel.Doctor;
        //            nonHospitalPatient.ContactNumber = ecgBillModel.PhoneNumber;
        //            _context.Tb_NonHospitalPatient.Add(nonHospitalPatient);
        //            _context.SaveChanges();
        //            ecgBillModel.PatientRegistrationId = nonHospitalPatient.NonPatientId;

        //        }

        //        if (ecgBillModel != null)
        //        {
        //            var obj = new Tb_EcgBill();
        //            if (ecgBillModel.EcgBillId <= 0 || ecgBillModel.EcgBillId == null)
        //            {

        //                obj.PatientRegistrationId = ecgBillModel.PatientRegistrationId;
        //                if (ecgBillModel.NonHospiatalPatient)
        //                {
        //                    obj.HospitalVisitId = ecgBillModel.PatientRegistrationId;
        //                    obj.DepartmentId = ecgBillModel.DepartmentId;
        //                }
        //                else
        //                {
        //                    obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == ecgBillModel.PatientRegistrationId).Select(x => x.Id).First();
        //                    obj.DepartmentId = (int)_context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == ecgBillModel.PatientRegistrationId).Select(x => x.DepartmentId).First();
        //                }
        //                obj.BillDate = DateTime.Now;
        //                obj.BillNo = "";
        //                obj.DueAmount = ecgBillModel.DueAmount;
        //                obj.TotalAmount = ecgBillModel.TotalAmount;
        //                obj.DiscountAmount = ecgBillModel.DiscountAmount;
        //                obj.GrandTotalAmount = ecgBillModel.GrandTotal;
        //                obj.IsAdvancePayment = ecgBillModel.IsAdvancePayment;
        //                obj.UserId = loginUserId;
        //                obj.EditedUserId = loginUserId;
        //                obj.ReceivedAmount = ecgBillModel.ReceivedAmount;
        //                obj.PaymentMode = ecgBillModel.PaymentMode;
        //                obj.Tb_EcgBill_Items = new List<Tb_EcgBill_Items>();

        //                var newItems = (from m in ecgBillModel.EcgBillItems
        //                                select new Tb_EcgBill_Items
        //                                {
        //                                    EcgDataId = m.EcgDataId,
        //                                    Amount = m.Amount,
        //                                    Quantity = m.Quantity,
        //                                    DiscountAmount = m.DiscountAmount,
        //                                    ReceivedAmount = m.ReceivedAmount,
        //                                    DueAmount = m.DueAmount,
        //                                    CreatedDate = DateTime.Now
        //                                }).ToList();

        //                obj.Tb_EcgBill_Items.AddRange(newItems);
        //                _context.Tb_EcgBill.Update(obj);
        //            }
        //            else
        //            {
        //                //  obj = _context.Tb_XrayBill.FirstOrDefault(e => e.XrayBillId == ecgBillModel.EcgBillId);
        //                obj = _context.Tb_EcgBill.FirstOrDefault(e => e.EcgBillId == ecgBillModel.EcgBillId);
        //                obj.DueAmount = ecgBillModel.DueAmount;
        //                obj.TotalAmount = ecgBillModel.TotalAmount;
        //                obj.DiscountAmount = ecgBillModel.DiscountAmount;
        //                obj.GrandTotalAmount = ecgBillModel.GrandTotal;
        //                obj.IsAdvancePayment = ecgBillModel.IsAdvancePayment;
        //                obj.UserId = loginUserId;
        //                obj.EditedUserId = loginUserId;
        //                obj.ReceivedAmount = ecgBillModel.ReceivedAmount;
        //                obj.PaymentMode = ecgBillModel.PaymentMode;
        //                var itsem = _context.Tb_XrayBill_Items.Where(e => e.XrayBillId == ecgBillModel.EcgBillId).ToList();
        //                _context.Tb_XrayBill_Items.RemoveRange(itsem);
        //                var item = (from m in ecgBillModel.EcgBillItems
        //                            select new Tb_EcgBill_Items
        //                            {
        //                                EcgBillItemId = m.EcgBillItemId,
        //                                Amount = m.Amount,
        //                                DiscountAmount = m.DiscountAmount,
        //                                ReceivedAmount = m.ReceivedAmount,
        //                                DueAmount = m.DueAmount,
        //                                Quantity = m.Quantity,
        //                                CreatedDate = DateTime.Now
        //                            }).ToList();

        //                // obj.Tb_XrayBill_Items.AddRange(item);
        //                obj.Tb_EcgBill_Items.AddRange(item);
        //                // _context.Tb_XrayBill.Update(obj);
        //                _context.Tb_EcgBill.Update(obj);
        //            }

        //            _context.SaveChanges();

        //            obj.BillNo = "ECG-" + obj.EcgBillId;
        //            _context.SaveChanges();



        //            if (!ecgBillModel.NonHospiatalPatient)
        //            {

        //                var objAdv = new Tb_AdvanceSummary();
        //                objAdv.PatientRegistrationId = ecgBillModel.PatientRegistrationId;
        //                objAdv.AdvanceAmount = ecgBillModel.AdvanceSummary.AdvanceAmount;
        //                objAdv.PharmacyAmount = ecgBillModel.AdvanceSummary.PharmacyAmount;
        //                objAdv.CreatedDate = DateTime.Now;
        //                objAdv.CreatedBy = loginUserId;
        //                _context.Tb_AdvanceSummary.Add(objAdv);
        //                _context.SaveChanges();


        //                var patientreg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == ecgBillModel.PatientRegistrationId).First();
        //                patientreg.InPatient = ecgBillModel.InPatient;
        //                _context.Tb_PatientRegistration.Update(patientreg);
        //                _context.SaveChanges();
        //            }

        //            return Json(new { XrayBillId = obj.EcgBillId, Message = "Records Successfully saved!!" });

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("Some thing went wrong...");
        //    }

        //    return Json("");

        //}
        public bool SaveRefundBill(EcgBillItemModel echoBillModel, decimal PreviousReceivedAmount, string BillCode)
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
                    obj.BillNo = BillCode;
                    obj.TotalAmount = PreviousReceivedAmount;//Convert.ToDecimal(echoBillModel.TotalAmount);
                    obj.RefundAmount = Convert.ToDecimal(echoBillModel.GrandTotal);
                    obj.RefundBy = loginUserId;
                    obj.SettledBy = loginUserId.ToString();
                    obj.RefundAmount = PreviousReceivedAmount - Convert.ToDecimal(echoBillModel.ReceivedAmount);
                    obj.PaymentMode = echoBillModel.PaymentMode;
                    obj.BillCode = "ECG";
                    obj.CardNo = echoBillModel.CardNo;
                    obj.Tb_RefundBill_Items = new List<Tb_RefundBill_Items>();

                    var item = (from m in echoBillModel.EcgBillItems.Where(x => x.refundItem == true)
                                select new Tb_RefundBill_Items
                                {
                                    DataId = m.EcgDataId,
                                    Amount = m.Amount,
                                    Quantity = m.Quantity,
                                    ReceivedAmount = Convert.ToDecimal(m.ReceivedAmount),
                                    RefundAmount = Convert.ToDecimal(m.ReceivedAmount),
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

        public IActionResult PrintBillReport(int id, bool NonHospiatalPatient, string createdBy)
        {
            var loginUserId = GetCurrentUserId(_userManager);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_EcgBill.Where(x => x.EcgBillId == id).SingleOrDefault();
            var result = new List<EchoBIllItemModel>();
            if (NonHospiatalPatient)
            {
                var nonPatient = _context.Tb_NonHospitalPatient.Where(x => x.NonPatientId == patientDetails.PatientRegistrationId).FirstOrDefault();
                summaryAll.CardNo = nonPatient?.UHID ?? string.Empty;
                summaryAll.BillNo = patientDetails?.BillNo ?? string.Empty;
                summaryAll.PatientName = nonPatient?.Name ?? string.Empty;
                summaryAll.ContactNumber = nonPatient?.ContactNumber ?? string.Empty;
                summaryAll.DoctorName = nonPatient?.Doctor ?? string.Empty;
                summaryAll.PatientRegDate = nonPatient.Date;
                summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");



                result = (from a in _context.Tb_EcgBill
                          join b in _context.Tb_NonHospitalPatient on a.PatientRegistrationId equals b.NonPatientId
                          join c in _context.Tb_EcgBill_Items on a.EcgBillId equals c.EcgBillId
                          join d in _context.Tb_EcgBillData on c.EcgDataId equals d.EcgDataId
                          where a.EcgBillId == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = c.EcgDataId,
                              EchoBillItemId = c.EcgBillItemId,
                              EchoBillId = a.EcgBillId,
                              PatientName = b.Name,
                              Item = d.EcgDataName,
                              BillNo = a.BillNo,
                              BillDate = a.BillDate,
                              Amount = ((decimal)c.Amount).ToString("N"),
                              ReceivedAmount = ((decimal)c.ReceivedAmount).ToString("N"),
                              DiscountAmount = ((decimal)c.DiscountAmount).ToString("N"),
                              ReturnAmount = a.ReturnAmount.ToString(),
                              DueAmount = ((decimal)c.DueAmount).ToString("N"),
                              Quantity = c.Quantity

                          }).ToList();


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
                summaryAll.BillNo = patientDetails?.BillNo ?? string.Empty;
                summaryAll.PatientName = patientRegDetails?.Name ?? string.Empty;
                summaryAll.ContactNumber = patientRegDetails?.ContactNumber ?? string.Empty;
                summaryAll.DoctorName = hospitalVisit?.Doctor ?? string.Empty;
                summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
                summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");

                result = (from a in _context.Tb_EcgBill
                          join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                          join c in _context.Tb_EcgBill_Items on a.EcgBillId equals c.EcgBillId
                          join d in _context.Tb_EcgBillData on c.EcgDataId equals d.EcgDataId
                          where a.EcgBillId == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = c.EcgDataId,
                              EchoBillItemId = c.EcgBillItemId,
                              EchoBillId = a.EcgBillId,
                              PatientName = b.Name,
                              Item = d.EcgDataName,
                              BillNo = a.BillNo,
                              BillDate = a.BillDate,
                              Amount = ((decimal)c.Amount).ToString("N"),
                              ReceivedAmount = ((decimal)c.ReceivedAmount).ToString("N"),
                              DiscountAmount = ((decimal)c.DiscountAmount).ToString("N"),
                              ReturnAmount = a.ReturnAmount.ToString(),
                              DueAmount = ((decimal)c.DueAmount).ToString("N"),
                              Quantity = c.Quantity
                          }).ToList();
            }

                var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

                decimal? totalamount = 0;

                for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
                {
                    totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
                }

                summaryAll.ReturnItemTotalAmount = "00.00";
                summaryAll.CreatedBy = (from u in _context.Users where u.Id == patientDetails.UserId select u.UserName).FirstOrDefault() ?? "";
                summaryAll.SettledBy = (from u in _context.Users where u.Id == patientDetails.SettledBy select u.UserName).FirstOrDefault() ?? "";
                summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount - (decimal)patientDetails.DiscountAmount).ToString("N");
                summaryAll.AmountInWords = MoneyConvFn(summaryAll.NetPayable);
                summaryAll.ReceivedAmount = ((decimal)patientDetails.ReceivedAmount).ToString("N");
                summaryAll.DiscountAmount = ((decimal)patientDetails.DiscountAmount).ToString("N");
                summaryAll.DueAmount = ((decimal)patientDetails.DueAmount).ToString("N");
                summaryAll.EchoBIllItemModel = result;
                return Json(summaryAll);
                //return new Rotativa.AspNetCore.ViewAsPdf("PrintBillReport", summaryAll);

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
            var tb_EcgBillData = await _context.Tb_EcgBillData.FindAsync(id);
            _context.Tb_EcgBillData.Remove(tb_EcgBillData);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private bool Tb_EcgBillDataExists(int id)
        {
            return _context.Tb_EcgBillData.Any(e => e.EcgDataId == id);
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
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Ecg Report.xlsx");
                    }
                }
            }
            catch (Exception e)
            {
                return Json("Something went wrong...");
            }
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
    }
}