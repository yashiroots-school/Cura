using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using CuraHMS.Data.Models.ViewModels.Views;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace Cura.HMS.Controllers.Master
{
    public class ENTBillDataController : Controller
    {


        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;
        public ENTBillDataController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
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
        public int GetCurrentUserId(UserManager<ApplicationUser> _userManager)
        {
            int userId = int.Parse(_userManager.GetUserId(User));

            return userId;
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
            return View();
        }

        public IActionResult Create()
        {
            ViewBag.IsTopMenu = "false";
            var result = (from a in _context.Tb_ENTBillData.OrderBy(x => x.ENTDataName)
                          join b in _context.Tb_ENTBillDataList on a.ENTDataId equals b.ENTDataId
                          select new Tb_ENTBillData
                          {
                              ENTDataId = a.ENTDataId,
                              ENTDataName = a.ENTDataName
                          }).ToList();
            ViewBag.EchoList = result;
            ViewBag.EchoListName = _context.Tb_ENTBillDataList.ToList();

            ViewBag.UserName = User.FindFirst(ClaimTypes.Name)?.Value;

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


            // Store the department items in the ViewBag.Department property
            ViewBag.Department = departmentItems;

            var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
            ViewBag.HospitalNames = hospitalNames;


            return View();
        }


        public JsonResult SaveData(ENTBillItemModel entBillModel)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);

                if (entBillModel.NonHospiatalPatient)
                {
                    Tb_NonHospitalPatient nonHospitalPatient = new Tb_NonHospitalPatient();
                    nonHospitalPatient.UHID = entBillModel.CardNo;
                    nonHospitalPatient.Name = entBillModel.PatientName;
                    nonHospitalPatient.Sex = entBillModel.Sex;
                    nonHospitalPatient.Age = entBillModel.Age;
                    nonHospitalPatient.Date = DateTime.Now;
                    nonHospitalPatient.Doctor = entBillModel.Doctor;
                    nonHospitalPatient.ContactNumber = entBillModel.PhoneNumber;
                    _context.Tb_NonHospitalPatient.Add(nonHospitalPatient);
                    _context.SaveChanges();
                    entBillModel.PatientRegistrationId = nonHospitalPatient.NonPatientId;

                }

                if (entBillModel != null)
                {
                    var obj = new Tb_ENTBill();
                    if (entBillModel.ENTBillId <= 0 || entBillModel.ENTBillId == null)
                    {

                        obj.PatientRegistrationId = entBillModel.PatientRegistrationId;
                        if (entBillModel.NonHospiatalPatient)
                        {
                            obj.HospitalVisitId = entBillModel.PatientRegistrationId;
                            obj.DepartmentId = entBillModel.DepartmentId;
                        }
                        else
                        {
                            obj.HospitalVisitId = _context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == entBillModel.PatientRegistrationId).Select(x => x.Id).First();
                            obj.DepartmentId = (int)_context.Tb_HospitalVisit.Where(x => x.PatientRegistrationId == entBillModel.PatientRegistrationId).Select(x => x.DepartmentId).First();
                        }
                        obj.BillDate = DateTime.Now;
                        obj.BillNo = "";
                        obj.DueAmount = entBillModel.DueAmount;
                        obj.TotalAmount = entBillModel.TotalAmount;
                        obj.DiscountAmount = entBillModel.DiscountAmount;
                        obj.GrandTotalAmount = entBillModel.GrandTotal;
                        obj.IsAdvancePayment = entBillModel.IsAdvancePayment;
                        obj.UserId = loginUserId;
                        obj.EditedUserId = loginUserId;
                        obj.ReceivedAmount = entBillModel.ReceivedAmount;
                        obj.PaymentMode = entBillModel.PaymentMode;
                        obj.Tb_ENTBill_Items = new List<Tb_ENTBill_Items>();

                        var item = entBillModel.ENTBillItems != null
                           ? (from m in entBillModel.ENTBillItems
                              select new Tb_ENTBill_Items
                              {
                                  ENTDataId = m.ENTDataId,
                                  Amount = m.Amount,
                                  DiscountAmount = m.DiscountAmount,
                                  ReceivedAmount = m.ReceivedAmount,
                                  DueAmount = m.DueAmount,
                                  Quantity = m.Quantity,
                                  CreatedDate = DateTime.Now
                              }).ToList()
                          : new List<Tb_ENTBill_Items>();

                        obj.Tb_ENTBill_Items.AddRange(item);
                        _context.Tb_ENTBill.Add(obj);
                    }
                    else
                    {
                        obj = _context.Tb_ENTBill.FirstOrDefault(e => e.ENTBillId == entBillModel.ENTBillId);
                        obj.DueAmount = entBillModel.DueAmount;
                        obj.TotalAmount = entBillModel.TotalAmount;
                        obj.DiscountAmount = entBillModel.DiscountAmount;
                        obj.GrandTotalAmount = entBillModel.GrandTotal;
                        obj.IsAdvancePayment = entBillModel.IsAdvancePayment;
                        obj.UserId = loginUserId;
                        obj.EditedUserId = loginUserId;
                        obj.ReceivedAmount = entBillModel.ReceivedAmount;
                        obj.PaymentMode = entBillModel.PaymentMode;
                        var itsem = _context.Tb_ENTBill_Items.Where(e => e.ENTBillId == entBillModel.ENTBillId).ToList();
                        _context.Tb_ENTBill_Items.RemoveRange(itsem);
                        var item = entBillModel.ENTBillItems != null
    ? (from m in entBillModel.ENTBillItems
       select new Tb_ENTBill_Items
       {
           ENTDataId = m.ENTDataId,
           Amount = m.Amount,
           DiscountAmount = m.DiscountAmount,
           ReceivedAmount = m.ReceivedAmount,
           DueAmount = m.DueAmount,
           Quantity = m.Quantity,
           CreatedDate = DateTime.Now
       }).ToList()
    : new List<Tb_ENTBill_Items>();


                        obj.Tb_ENTBill_Items.AddRange(item);
                        _context.Tb_ENTBill.Update(obj);
                    }

                    _context.SaveChanges();

                    obj.BillNo = "ENT-" + obj.ENTBillId;
                    _context.SaveChanges();


                    if (!entBillModel.NonHospiatalPatient)
                    {

                        var objAdv = new Tb_AdvanceSummary();
                        objAdv.PatientRegistrationId = entBillModel.PatientRegistrationId;
                        objAdv.AdvanceAmount = entBillModel.AdvanceSummary.AdvanceAmount;
                        objAdv.PharmacyAmount = entBillModel.AdvanceSummary.PharmacyAmount;
                        objAdv.CreatedDate = DateTime.Now;
                        objAdv.CreatedBy = loginUserId;
                        _context.Tb_AdvanceSummary.Add(objAdv);
                        _context.SaveChanges();


                        var patientreg = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == entBillModel.PatientRegistrationId).First();
                        patientreg.InPatient = entBillModel.InPatient;
                        _context.Tb_PatientRegistration.Update(patientreg);
                        _context.SaveChanges();
                    }

                    return Json(new { ENTBillId = obj.ENTBillId, Message = "Records Successfully saved!!" });

                }
            }
            catch (Exception ex)
            {
                return Json("Some thing went wrong...");
            }

            return Json("");

        }


        public async Task<JsonResult> CommonDataNew([FromBody] DtParameters dtParameters, string id, string fromDates, string todates)
        {
            if (id == null)
            {
                id = "";
            }
            if (fromDates == null && todates == null)
            {
                fromDates = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                todates = DateTime.Now.ToString("yyyy-MM-dd");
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
            List<ENTBillItems> result = new List<ENTBillItems>();
            var count = 0;
            var userParam = new Dictionary<string, string>();
            userParam.Add("@id", id?.ToString());
            userParam.Add("@fromDates", frmDate.ToString("MM/dd/yyyy"));
            userParam.Add("@toDates", toDate.ToString("MM/dd/yyyy"));
            userParam.Add("@pageindex", dtParameters.Start.ToString());
            userParam.Add("@pagesize", dtParameters.Length.ToString());
            userParam.Add("@search", dtParameters.Search.Value.ToString());
            userParam.Add("@userId", loginUserId.ToString());
            try
            {
                var _xrayBill = _uow.GetSpRepository<ENTBillItems>();
                await _xrayBill.GetMultiResultSetDataAsync("SP_GetENTBill", userParam, (multiResult) =>
                {
                    if (multiResult is GridReader multiResultReader)
                    {
                        result = multiResultReader.Read<ENTBillItems>().ToList();
                        count = multiResultReader.Read<ItemTotalRecord>().First().TotalRecord;
                    }
                });
                var filteredResultsCount = result.Count();
                var totalResultsCount = result.Count();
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


        public JsonResult GetXrayBills(int id)
        {
            var result = from a in _context.Tb_ENTBillData.OrderBy(x => x.ENTDataName)
                         join b in _context.Tb_ENTBillDataList on a.ENTDataId equals b.ENTDataId
                         where a.ENTDataId == id
                         select new
                         {
                             Id = a.ENTDataId,
                             Name = a.ENTDataName,
                             Value = Convert.ToDecimal(b.ENTListName)
                         };
            return Json(result);

        }


        public JsonResult PrintBillReport(int id, string createdBy)
        {
            var loginUserId = GetCurrentUserId(_userManager);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_ENTBill.Where(x => x.ENTBillId == id).SingleOrDefault();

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

            var result = (from a in _context.Tb_ENTBill
                          join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                          join c in _context.Tb_ENTBill_Items on a.ENTBillId equals c.ENTBillId
                          join d in _context.Tb_ENTBillData on c.ENTDataId equals d.ENTDataId
                          where a.ENTBillId == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = c.ENTDataId,
                              EchoBillItemId = c.ENTBillItemId,
                              EchoBillId = a.ENTBillId,
                              PatientName = b.Name,
                              Item = d.ENTDataName,
                              BillNo = a.BillNo,
                              BillDate = a.BillDate,
                              Amount = ((decimal)c.Amount).ToString("N"),
                              ReceivedAmount = ((decimal)c.ReceivedAmount).ToString("N"),
                              DiscountAmount = ((decimal)c.DiscountAmount).ToString("N"),
                              ReturnAmount = a.ReturnAmount.ToString(),
                              DueAmount = ((decimal)c.DueAmount).ToString("N"),
                              Quantity = c.Quantity
                          }).ToList();

            var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

            decimal? totalamount = 0;

            for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            {
                totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            }

            summaryAll.ReturnItemTotalAmount = "00.00";
            summaryAll.CreatedBy = createdBy;
            summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount - (decimal)patientDetails.DiscountAmount).ToString("N");
            summaryAll.AmountInWords = MoneyConvFn(summaryAll.NetPayable);
            summaryAll.ReceivedAmount = ((decimal)patientDetails.ReceivedAmount).ToString("N");
            summaryAll.DiscountAmount = ((decimal)patientDetails.DiscountAmount).ToString("N");

            summaryAll.EchoBIllItemModel = result;
            return Json(summaryAll);
            //return new Rotativa.AspNetCore.ViewAsPdf("PrintBillReport", summaryAll);
            //return View(summaryAll);
        }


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
    }
}
