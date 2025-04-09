using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Tables;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Cura.HMS.Models;
using CuraHMS.Data.Models;
using Cura.HMS.Viewmodels;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.Transactions;
using CuraHMS.Data.Models.Tables;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models.DTO;
using static Dapper.SqlMapper;
using CuraHMS.Data.Models.Entities;

namespace Cura.HMS.Controllers
{
    public class CommonBillingController : Controller
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;

        public CommonBillingController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
        {
            _context = context;
            _userManager = userManager;
            _uow = uow;
        }
        public IActionResult Index()
        {
            //GetPermissionsForCurrentUser();
            ViewBag.IsTopMenu = "false";
            PharmacySaleReportModel pharmacySaleReportModel = new PharmacySaleReportModel();
            var _userDepartmentsRepo = _uow.GetSpRepository<Departments>();
            pharmacySaleReportModel.Department = _userDepartmentsRepo.ExecuteProcedure("SP_GetDepartmentByUser", new Dictionary<string, string> { }).ToList();
            int patientTypeId = _context.Tb_DataList.Where(x => x.DataListName.ToLower() == "PatientType".ToLower()).Select(x => x.DataListId).FirstOrDefault();
            pharmacySaleReportModel.DataListItem = _context.Tb_DataListItem.Where(x => x.DataListId == patientTypeId && x.DataListItem.ToLower() != "Ayushman card").OrderBy(x => x.DataListItem).ToList();

            return View(pharmacySaleReportModel);
        }
        public JsonResult GetPermissions()
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoles = (from u in _context.Users
                                      join ur in _context.UserRoles on u.Id equals ur.UserId
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where u.Id == loginUserId
                                      select new { ur.RoleId, role = r.Name, isactive = u.IsActive }).FirstOrDefault();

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
                return Json(Permission);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
        public JsonResult SaveData(CommonBillData items)
        {
            try
            {
                foreach (var item in items.CommonBillModel)
                {
                    if (item.BillNo.ToLower().StartsWith("PH".ToLower()))
                    {
                        var data = _context.Tb_PharmacySaleDetails.Where(x => x.BillNo == item.BillNo && x.PharmacySaleId == item.Id).FirstOrDefault();
                        data.ReceivedAmount = Convert.ToDecimal(item.ReceivedAmount);
                        data.DueAmount = Convert.ToDecimal(data.TotalAmount) - Convert.ToDecimal(item.ReceivedAmount);
                        _context.Tb_PharmacySaleDetails.Update(data);
                        _context.SaveChanges();
                    }
                    if (item.BillNo.ToLower().StartsWith("ECO".ToLower()))
                    {
                        var data = _context.Tb_EchoBill.Where(x => x.BillNo == item.BillNo && x.EchoBillId == item.Id).FirstOrDefault();
                        data.ReceivedAmount = Convert.ToDouble(item.ReceivedAmount);
                        data.DueAmount = Convert.ToDouble(data.TotalAmount) - Convert.ToDouble(item.ReceivedAmount);
                        _context.Tb_EchoBill.Update(data);
                        _context.SaveChanges();
                    }
                    if (item.BillNo.ToLower().StartsWith("Lab".ToLower()))
                    {
                        var data = _context.Tb_LabBills.Where(x => x.BillNumber == item.BillNo && x.LabBillId == item.Id).FirstOrDefault();
                        data.ReceivedAmount = Convert.ToDouble(item.ReceivedAmount);
                        data.DueAmount = Convert.ToDouble(data.TotalAmount) - Convert.ToDouble(item.ReceivedAmount);
                        _context.Tb_LabBills.Update(data);
                        _context.SaveChanges();
                    }
                    if (item.BillNo.ToLower().StartsWith("XR".ToLower()))
                    {
                        var data = _context.Tb_XrayBill.Where(x => x.BillNo == item.BillNo && x.XrayBillId == item.Id).FirstOrDefault();
                        data.ReceivedAmount = Convert.ToDouble(item.ReceivedAmount);
                        data.DueAmount = Convert.ToDouble(data.TotalAmount) - Convert.ToDouble(item.ReceivedAmount);
                        _context.Tb_XrayBill.Update(data);
                        _context.SaveChanges();
                    }
                    if (item.BillNo.ToLower().StartsWith("SN".ToLower()))
                    {
                        var data = _context.Tb_SonographyBill.Where(x => x.BillNo == item.BillNo && x.SonographyBillId == item.Id).FirstOrDefault();
                        data.ReceivedAmount = Convert.ToDouble(item.ReceivedAmount);
                        data.DueAmount = Convert.ToDouble(data.TotalAmount) - Convert.ToDouble(item.ReceivedAmount);
                        _context.Tb_SonographyBill.Update(data);
                        _context.SaveChanges();
                    }
                    if (item.BillNo.ToLower().StartsWith("AMB".ToLower()))
                    {
                        var data = _context.Tb_AmbulanceBill.Where(x => x.BillNo == item.BillNo && x.AmbulanceBillId == item.Id).FirstOrDefault();
                        data.ReceivedAmount = Convert.ToDouble(item.ReceivedAmount);
                        data.DueAmount = Convert.ToDouble(data.TotalAmount) - Convert.ToDouble(item.ReceivedAmount);
                        _context.Tb_AmbulanceBill.Update(data);
                        _context.SaveChanges();
                    }
                    if (item.BillNo != "0" && !String.IsNullOrEmpty(item.BillNo)
                        && !item.BillNo.ToLower().StartsWith("PH".ToLower())
                        && !item.BillNo.ToLower().StartsWith("ECO".ToLower())
                        && !item.BillNo.ToLower().StartsWith("Lab".ToLower())
                        && !item.BillNo.ToLower().StartsWith("XR".ToLower())
                        && !item.BillNo.ToLower().StartsWith("SN".ToLower())
                        && !item.BillNo.ToLower().StartsWith("AMB".ToLower())
                        )
                    {
                        var data = _context.Tb_InPatientBilling.Where(x => x.InvoiceNo == Convert.ToInt64(item.BillNo)).FirstOrDefault();
                        data.TotalCharges = Convert.ToDecimal(item.TotalAmount);
                        data.TotalAmountDue = Convert.ToDecimal(data.TotalCharges) - Convert.ToDecimal(item.ReceivedAmount);
                        _context.Tb_InPatientBilling.Update(data);
                        _context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                return Json("Something went wrong!");
            }
            return Json("Bill Paid Successfully");
        }

        public IActionResult PostCommonBill(PostCommonBillDTO postData)
        {
            if (postData != null)
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var _billRepo = _uow.GetUdtSpRepository<ResponseDTO, PostCommonBillData>();
                var response = _billRepo.RunTableValuedProcedure("sp_UpdateCommonBilling", new Dictionary<string, string>
                            {
                                {"patientRegistrationId", postData.patientRegistrationId.ToString() },
                                {"isAdvanceAmount", postData.isAdvanceCheck?.ToString() },
                                {"advanceAmount", postData.advanceAmount?.ToString() },
                                {"userid", loginUserId.ToString() },
                                {"paymentMode", postData.paymentMode.ToString()},
                                {"TransactionNo", postData.TransactionNo.ToString()},
                                {"BankName", postData.BankName.ToString() },
                               {"PayeeName", postData.PayeeName.ToString() },
                               {"TransactionDate", postData.TransactionDate.ToString() },
                               {"TransactionAmount", postData.TransactionAmount?.ToString() ?? "0"  },

                            },
                                "udtCommonBilling", "@udtBillingData", postData.billItem).FirstOrDefault();

                return Json(response);
            }
            else
            {
                return Json(new ResponseDTO { IsSuccess = false, Message = "Data required." });
            }
        }

        public async Task<IActionResult> Edititems(Int64 Id, string CardNo)
        {
            ViewBag.IsTopMenu = "false";
            var spRepo = _uow.GetSpRepository<CommonBillDataDTO>();
            var result = new CommonBillDataDTO();
            var userParam = new Dictionary<string, string>();
            userParam.Add("@patientRegistrationId", Id.ToString());
            userParam.Add("@CardNo", CardNo.Replace("/", "//"));
            // var userParam = new Dictionary<string, string>
            //{
            //    { "@patientRegistrationId", Id.ToString() },
            //    { "@CardNo", CardNo.ToString() }
            //};
            spRepo.GetMultiResultSetData("SP_GetCommonBilingPatientWithVisit",
             userParam,
             (multiResulset) =>
             {
                 if (multiResulset is GridReader multResultReader)
                 {
                     result.PatientVisitToken = multResultReader.Read<PatientVisitToken>().ToList();
                     result.PatientDetails = multResultReader.Read<PatientDetailsCommonBill>().FirstOrDefault();
                 }
             });

            result.PatientDetails.PatientRegistrationId = Id;
            ViewBag.Token = result.PatientVisitToken;
            return View(result);
        }

        public IActionResult GetCommonBillingItems(Int64 Id, string cardNo, long visitId = 0, long billType = 0)
        {
            ViewBag.role = User.FindFirst(ClaimTypes.Role).Value; ;
            var spRepo = _uow.GetSpRepository<CommonBillDataEdit>();
            var result = spRepo.ExecuteProcedure("SP_GetCommonBilingDataItemsByPatient", new Dictionary<string, string>
            { { "patientRegistrationId", Id.ToString() }, {"visitId", visitId.ToString() }, {"billType", billType.ToString() },{"cardNo", cardNo.ToString() } }).ToList();
            if (result.Count > 0)
            {
                result[0].PatientId = Id;
            }
            var paymentmode=_context.Tb_DataList.Where(x=>x.DataListName== "PaymentMode").Select(x=>x.DataListId).FirstOrDefault();
            ViewBag.PaymentMode=_context.Tb_DataListItem.Where(x=>x.DataListId==paymentmode).ToList();
            return PartialView("_BillDetailsList", result);
        }
        public JsonResult CancelBill(string name, string billid)
        {
            var loginUserId = GetCurrentUserId(_userManager);

            _context.Database.ExecuteSqlCommand("EXEC SP_CancelBill @p0, @p1, @p2", name, billid, loginUserId);

            return Json("Bill Canceled Sucessfully");
        }


        public JsonResult SaveFinalSettelment(int HospitalVistId, double Amt, int Dis, int Id)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var reslut = Commomlogic(Id);
                var BillNo = string.Join("|", reslut.Select(x => x.BillNo));

                using (TransactionScope sp = new TransactionScope())
                {
                    foreach (var item in reslut)
                    {
                        if (item.BillNo.Contains("PH"))
                        {
                            var pharmacy = _context.Tb_PharmacySaleDetails.Where(x => x.BillNo.Equals(item.BillNo)).FirstOrDefault();
                            pharmacy.ReceivedAmount = pharmacy.TotalAmount;
                            pharmacy.DueAmount = 0;
                            _context.Tb_PharmacySaleDetails.Update(pharmacy);
                        }
                        else if (item.BillNo.Contains("ECO"))
                        {
                            var pharmacy = _context.Tb_EchoBill.Where(x => x.BillNo.Equals(item.BillNo)).FirstOrDefault();
                            pharmacy.ReceivedAmount = pharmacy.TotalAmount;
                            pharmacy.DueAmount = 0;
                            _context.Tb_EchoBill.Update(pharmacy);
                        }
                        else if (item.BillNo.Contains("Lab"))
                        {
                            var pharmacy = _context.Tb_LabBills.Where(x => x.BillNumber.Equals(item.BillNo)).FirstOrDefault();
                            pharmacy.ReceivedAmount = pharmacy.TotalAmount;
                            pharmacy.DueAmount = 0;
                            _context.Tb_LabBills.Update(pharmacy);
                        }
                        else if (item.BillNo.Contains("XR"))
                        {
                            var pharmacy = _context.Tb_XrayBill.Where(x => x.BillNo.Equals(item.BillNo)).FirstOrDefault();
                            pharmacy.ReceivedAmount = pharmacy.TotalAmount;
                            pharmacy.DueAmount = 0;
                            _context.Tb_XrayBill.Update(pharmacy);
                        }
                        else if (item.BillNo.Contains("AMB"))
                        {
                            var pharmacy = _context.Tb_AmbulanceBill.Where(x => x.BillNo.Equals(item.BillNo)).FirstOrDefault();
                            pharmacy.ReceivedAmount = pharmacy.TotalAmount;
                            pharmacy.DueAmount = 0;
                            _context.Tb_AmbulanceBill.Update(pharmacy);
                        }
                        else if (item.BillNo.Contains("SN"))
                        {
                            var pharmacy = _context.Tb_SonographyBill.Where(x => x.BillNo.Equals(item.BillNo)).FirstOrDefault();
                            pharmacy.ReceivedAmount = pharmacy.TotalAmount;
                            pharmacy.DueAmount = 0;
                            _context.Tb_SonographyBill.Update(pharmacy);
                        }
                        else
                        {
                            if (item.BillNo.All(char.IsDigit) && item.BillNo != "0")
                            {
                                var pharmacy = _context.Tb_InPatientBilling.Where(x => x.InvoiceNo == Convert.ToInt64(item.BillNo)).FirstOrDefault();
                                pharmacy.TotalAdvancePaid = pharmacy.TotalCharges;
                                pharmacy.TotalAmountDue = 0;
                                _context.Tb_InPatientBilling.Update(pharmacy);
                            }
                        }
                    }
                    _context.SaveChanges();
                    sp.Complete();
                }

                var Final = new Tb_FinalSettelment();
                Final.BillNo = BillNo;
                Final.Discount = Dis;
                Final.HospitalVisitId = HospitalVistId;
                Final.SettelmentAmount = Amt;
                Final.SettelmentDate = DateTime.Now;
                Final.SettelmentBy = loginUserId;
                _context.Tb_FinalSettelment.Add(Final);
                _context.SaveChanges();
            }
            catch (Exception)
            {
                return Json("Something went wrong!.");
            }

            return Json("Final Settelment successfully Completed.");
        }

        public List<CommonBillModel> Commomlogic(Int64 Id)
        {
            var result = new List<CommonBillModel>();
            int i = 0;

            var p = (_context.Tb_PharmacySaleDetails.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
            var e = (_context.Tb_EchoBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
            var l = (_context.Tb_LabBills.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
            var xr = (_context.Tb_XrayBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
            var a = (_context.Tb_AmbulanceBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
            var s = (_context.Tb_SonographyBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
            var ip = (_context.Tb_InPatientBilling.Where(x => x.TotalAmountDue != 0 && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
            var patients = p.Concat(e).Concat(l).Distinct();

            foreach (var item in patients)
            {

                var pharma = (_context.Tb_PharmacySaleDetails.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == item)).ToList();
                var Echo = (_context.Tb_EchoBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == item)).ToList();
                var lab = (_context.Tb_LabBills.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == item)).ToList();
                var xray = (_context.Tb_XrayBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == item)).ToList();
                var amb = (_context.Tb_AmbulanceBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == item)).ToList();
                var sono = (_context.Tb_SonographyBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == item)).ToList();
                var InPat = (_context.Tb_InPatientBilling.Where(x => x.TotalAmountDue != 0 && x.PatientRegistrationId == item)).ToList();


                var Name = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == item).Select(x => x.Name).FirstOrDefault();

                if (pharma.Count() != 0 || Echo.Count() != 0 || lab.Count() != 0 || xray.Count() != 0 || amb.Count() != 0 || sono.Count() != 0 || InPat.Count() != 0)
                {

                    if (pharma.Count() != 0)
                    {
                        var pItems = (from m in _context.Tb_PharmacySaleDetails
                                      where m.PatientRegistrationId == item
                                      select new
                                      {
                                          BillNo = m.BillNo,
                                          CreatedDate = m.CreatedDate,
                                          PharmacySaleId = m.PharmacySaleId,
                                          PatientName = m.PatientName,
                                          ReceivedAmount = m.ReceivedAmount,
                                          TotalAmount = m.TotalAmount,
                                          DueAmount = m.DueAmount,
                                          DiscountAmount = m.DiscountAmount,
                                          GrandTotal = m.GrandTotal
                                      }).ToList();

                        foreach (var temp in pItems)
                        {
                            i++;
                            var common = new CommonBillModel();
                            common.SrNo = i;
                            common.Id = temp.PharmacySaleId;
                            common.BillNo = temp.BillNo;
                            common.BillDate = Convert.ToDateTime(temp.CreatedDate).ToShortDateString();
                            common.PaitentId = item;
                            common.Name = Name;
                            common.TotalAmount = Convert.ToDouble(temp.TotalAmount);
                            common.ReceivedAmount = Convert.ToDouble(temp.ReceivedAmount);
                            common.DiscountAmount = Convert.ToDouble(temp.DiscountAmount);
                            common.DueAmount = Convert.ToDouble(temp.DueAmount);
                            common.dtBillDate = temp.CreatedDate;
                            result.Add(common);
                        }
                    }
                    if (Echo.Count() != 0)
                    {

                        var pItems = (from m in _context.Tb_EchoBill
                                      where m.PatientRegistrationId == item
                                      select new
                                      {
                                          BillNo = m.BillNo,
                                          BillDate = m.BillDate,
                                          EchoBillId = m.EchoBillId,
                                          PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                          ReceivedAmount = m.ReceivedAmount,
                                          TotalAmount = m.TotalAmount,
                                          DueAmount = m.DueAmount,
                                          DiscountAmount = m.DiscountAmount,
                                          GrandTotal = m.GrandTotalAmount
                                      }).ToList();

                        foreach (var temp in pItems)
                        {
                            i++;
                            var common = new CommonBillModel();
                            common.SrNo = i;
                            common.Id = temp.EchoBillId;
                            common.BillNo = temp.BillNo;
                            common.BillDate = Convert.ToDateTime(temp.BillDate).ToShortDateString();
                            common.PaitentId = item;
                            common.Name = Name;
                            common.TotalAmount = Convert.ToDouble(temp.TotalAmount);
                            common.ReceivedAmount = Convert.ToDouble(temp.ReceivedAmount);
                            common.DiscountAmount = Convert.ToDouble(temp.DiscountAmount);
                            common.DueAmount = Convert.ToDouble(temp.DueAmount);
                            common.dtBillDate = temp.BillDate;
                            result.Add(common);
                        }

                    }
                    if (lab.Count() != 0)
                    {
                        if (lab.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_LabBills
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.BillNumber,
                                              BillDate = m.BillDate,
                                              LabBillId = m.LabBillId,
                                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                              ReceivedAmount = m.ReceivedAmount,
                                              TotalAmount = m.TotalAmount,
                                              DueAmount = m.DueAmount,
                                              DiscountAmount = 0,
                                              GrandTotal = m.TotalAmount
                                          }).ToList();

                            foreach (var temp in pItems)
                            {
                                i++;
                                var common = new CommonBillModel();
                                common.SrNo = i;
                                common.Id = temp.LabBillId;
                                common.BillNo = temp.BillNo;
                                common.BillDate = Convert.ToDateTime(temp.BillDate).ToShortDateString();
                                common.PaitentId = item;
                                common.Name = Name;
                                common.TotalAmount = Convert.ToDouble(temp.TotalAmount);
                                common.ReceivedAmount = Convert.ToDouble(temp.ReceivedAmount);
                                common.DiscountAmount = Convert.ToDouble(temp.DiscountAmount);
                                common.DueAmount = Convert.ToDouble(temp.DueAmount);
                                common.dtBillDate = temp.BillDate;
                                result.Add(common);
                            }
                        }
                    }
                    if (xray.Count() != 0)
                    {
                        var pItems = (from m in _context.Tb_XrayBill
                                      where m.PatientRegistrationId == item
                                      select new
                                      {
                                          BillNo = m.BillNo,
                                          CreatedDate = m.BillDate,
                                          PharmacySaleId = m.XrayBillId,
                                          PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                          ReceivedAmount = m.ReceivedAmount,
                                          TotalAmount = m.TotalAmount,
                                          DueAmount = m.DueAmount,
                                          DiscountAmount = m.DiscountAmount,
                                          GrandTotal = m.GrandTotalAmount
                                      }).ToList();
                        foreach (var temp in pItems)
                        {
                            i++;
                            var common = new CommonBillModel();
                            common.SrNo = i;
                            common.Id = temp.PharmacySaleId;
                            common.BillNo = temp.BillNo;
                            common.BillDate = Convert.ToDateTime(temp.CreatedDate).ToShortDateString();
                            common.PaitentId = item;
                            common.Name = Name;
                            common.TotalAmount = Convert.ToDouble(temp.TotalAmount);
                            common.ReceivedAmount = Convert.ToDouble(temp.ReceivedAmount);
                            common.DiscountAmount = Convert.ToDouble(temp.DiscountAmount);
                            common.DueAmount = Convert.ToDouble(temp.DueAmount);
                            common.dtBillDate = temp.CreatedDate;
                            result.Add(common);
                        }
                    }
                    if (amb.Count() != 0)
                    {
                        var pItems = (from m in _context.Tb_AmbulanceBill
                                      where m.PatientRegistrationId == item
                                      select new
                                      {
                                          BillNo = m.BillNo,
                                          CreatedDate = m.BillDate,
                                          PharmacySaleId = m.AmbulanceBillId,
                                          PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                          ReceivedAmount = m.ReceivedAmount,
                                          TotalAmount = m.TotalAmount,
                                          DueAmount = m.DueAmount,
                                          DiscountAmount = m.DiscountAmount,
                                          GrandTotal = m.GrandTotalAmount
                                      }).ToList();
                        foreach (var temp in pItems)
                        {
                            i++;
                            var common = new CommonBillModel();
                            common.SrNo = i;
                            common.Id = temp.PharmacySaleId;
                            common.BillNo = temp.BillNo;
                            common.BillDate = Convert.ToDateTime(temp.CreatedDate).ToShortDateString();
                            common.PaitentId = item;
                            common.Name = Name;
                            common.TotalAmount = Convert.ToDouble(temp.TotalAmount);
                            common.ReceivedAmount = Convert.ToDouble(temp.ReceivedAmount);
                            common.DiscountAmount = Convert.ToDouble(temp.DiscountAmount);
                            common.DueAmount = Convert.ToDouble(temp.DueAmount);
                            common.dtBillDate = temp.CreatedDate;
                            result.Add(common);
                        }
                    }
                    if (sono.Count() != 0)
                    {
                        var pItems = (from m in _context.Tb_SonographyBill
                                      where m.PatientRegistrationId == item
                                      select new
                                      {
                                          BillNo = m.BillNo,
                                          CreatedDate = m.BillDate,
                                          PharmacySaleId = m.SonographyBillId,
                                          PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                          ReceivedAmount = m.ReceivedAmount,
                                          TotalAmount = m.TotalAmount,
                                          DueAmount = m.DueAmount,
                                          DiscountAmount = m.DiscountAmount,
                                          GrandTotal = m.GrandTotalAmount
                                      }).ToList();

                        foreach (var temp in pItems)
                        {
                            i++;
                            var common = new CommonBillModel();
                            common.SrNo = i;
                            common.Id = temp.PharmacySaleId;
                            common.BillNo = temp.BillNo;
                            common.BillDate = Convert.ToDateTime(temp.CreatedDate).ToShortDateString();
                            common.PaitentId = item;
                            common.Name = Name;
                            common.TotalAmount = Convert.ToDouble(temp.TotalAmount);
                            common.ReceivedAmount = Convert.ToDouble(temp.ReceivedAmount);
                            common.DiscountAmount = Convert.ToDouble(temp.DiscountAmount);
                            common.DueAmount = Convert.ToDouble(temp.DueAmount);
                            common.dtBillDate = temp.CreatedDate;
                            result.Add(common);
                        }
                    }
                    if (InPat.Count() != 0)
                    {
                        var pItems = (from m in _context.Tb_InPatientBilling
                                      where m.PatientRegistrationId == item
                                      select new
                                      {
                                          BillNo = m.InvoiceNo.ToString(),
                                          CreatedDate = m.BillDate,
                                          PharmacySaleId = m.InvoiceNo,
                                          PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                          ReceivedAmount = m.TotalCharges,
                                          TotalAmount = m.TotalCharges,
                                          DueAmount = m.TotalAmountDue,
                                          DiscountAmount = 0,
                                          GrandTotal = m.TotalCharges
                                      }).ToList();
                        foreach (var temp in pItems)
                        {
                            i++;
                            var common = new CommonBillModel();
                            common.SrNo = i;
                            common.Id = temp.PharmacySaleId;
                            common.BillNo = temp.BillNo;
                            common.BillDate = Convert.ToDateTime(temp.CreatedDate).ToShortDateString();
                            common.PaitentId = item;
                            common.Name = Name;
                            common.TotalAmount = Convert.ToDouble(temp.TotalAmount);
                            common.ReceivedAmount = Convert.ToDouble(temp.ReceivedAmount);
                            common.DiscountAmount = Convert.ToDouble(temp.DiscountAmount);
                            common.DueAmount = Convert.ToDouble(temp.DueAmount);
                            common.dtBillDate = temp.CreatedDate;
                            result.Add(common);
                        }
                    }
                }
            }
            return result;
        }
        public PatientDeatilsCommonBill GetPatientDetails(int id)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PatientDeatilsCommonBill();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == id).SingleOrDefault();

            summaryAll.RegId = patientRegDetails.PatientRegistrationId;
            // summaryAll.BillNo = patientRegDetails.BillNo;
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            // summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");
            return summaryAll;
        }
        public IActionResult PrintCommonBill(int Id)
        {
            var FinalResult = new PatientDeatilsCommonBill();
            var result = new List<PrintBillReportModel>();
            var patientDetails = GetPatientDetails(Id);
            FinalResult.RegId = patientDetails.RegId;
            FinalResult.PatientName = patientDetails.PatientName;
            FinalResult.ContactNumber = patientDetails.ContactNumber;
            FinalResult.DoctorName = patientDetails.DoctorName;
            FinalResult.PatientRegDate = patientDetails.PatientRegDate;
            try
            {
                var p = (_context.Tb_PharmacySaleDetails.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
                var e = (_context.Tb_EchoBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
                var l = (_context.Tb_LabBills.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
                var xr = (_context.Tb_XrayBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
                var a = (_context.Tb_AmbulanceBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
                var s = (_context.Tb_SonographyBill.Where(x => x.TotalAmount != x.ReceivedAmount && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
                var ip = (_context.Tb_InPatientBilling.Where(x => x.TotalAmountDue != 0 && x.PatientRegistrationId == Id).Select(x => x.PatientRegistrationId)).ToList();
                var patients = p.Concat(e).Concat(l).Concat(xr).Concat(a).Concat(s).Concat(ip).Distinct();

                var TotalAmount = 0.0;
                var ReturnItemTotalAmount = 0.0;

                foreach (var item in patients)
                {

                    var pharma = (_context.Tb_PharmacySaleDetails.Where(x => x.PatientRegistrationId == item).Select(x => x.PharmacySaleId)).ToList();

                    foreach (var PharmacySaleId in pharma)
                    {
                        var PhrmacyBill = PrintBillPharmacy(Convert.ToInt16(PharmacySaleId));
                        TotalAmount = TotalAmount + PhrmacyBill.ProductBill.Sum(x => Convert.ToDouble(x.Amount));
                        ReturnItemTotalAmount = ReturnItemTotalAmount + PhrmacyBill.ProductReturnBill.Sum(x => Convert.ToDouble(x.SalePrice));
                        result.Add(PhrmacyBill);
                    }
                }
                foreach (var item in patients)
                {
                    var echo = (_context.Tb_EchoBill.Where(x => x.PatientRegistrationId == item).Select(x => x.EchoBillId)).ToList();

                    foreach (var EchoBillId in echo)
                    {
                        var PhrmacyBill = PrintBillEcho(Convert.ToInt16(EchoBillId));
                        TotalAmount = TotalAmount + PhrmacyBill.EchoBIllItemModel.Sum(x => Convert.ToDouble(x.Amount));
                        result.Add(PhrmacyBill);
                    }
                }
                foreach (var item in patients)
                {
                    var lab = (_context.Tb_LabBills.Where(x => x.PatientRegistrationId == item).Select(x => x.BillNumber)).ToList();

                    foreach (var BillNumber in lab)
                    {
                        var PhrmacyBill = PrintBillLab(BillNumber);
                        TotalAmount = TotalAmount + PhrmacyBill.LabItems.Sum(x => Convert.ToDouble(x.Amount));
                        result.Add(PhrmacyBill);
                    }
                }
                foreach (var item in patients)
                {
                    var lab = (_context.Tb_XrayBill.Where(x => x.PatientRegistrationId == item).Select(x => x.XrayBillId)).ToList();

                    foreach (var BillNumber in lab)
                    {
                        var PhrmacyBill = PrintBillXray(BillNumber);
                        TotalAmount = TotalAmount + PhrmacyBill.EchoBIllItemModel.Sum(x => Convert.ToDouble(x.Amount));
                        result.Add(PhrmacyBill);
                    }
                }
                foreach (var item in patients)
                {
                    var lab = (_context.Tb_AmbulanceBill.Where(x => x.PatientRegistrationId == item).Select(x => x.AmbulanceBillId)).ToList();

                    foreach (var BillNumber in lab)
                    {
                        var PhrmacyBill = PrintBillAmb(BillNumber);
                        TotalAmount = TotalAmount + PhrmacyBill.EchoBIllItemModel.Sum(x => Convert.ToDouble(x.Amount));
                        result.Add(PhrmacyBill);
                    }
                }
                foreach (var item in patients)
                {
                    var lab = (_context.Tb_SonographyBill.Where(x => x.PatientRegistrationId == item).Select(x => x.SonographyBillId)).ToList();

                    foreach (var BillNumber in lab)
                    {
                        var PhrmacyBill = PrintBillSono(BillNumber);
                        TotalAmount = TotalAmount + PhrmacyBill.EchoBIllItemModel.Sum(x => Convert.ToDouble(x.Amount));
                        result.Add(PhrmacyBill);
                    }
                }
                foreach (var item in patients)
                {
                    var lab = (_context.Tb_InPatientBilling.Where(x => x.PatientRegistrationId == item).Select(x => x.InvoiceNo)).ToList();

                    foreach (var BillNumber in lab)
                    {
                        var PhrmacyBill = PrintBillAIn(BillNumber);
                        TotalAmount = TotalAmount + PhrmacyBill.EchoBIllItemModel.Sum(x => Convert.ToDouble(x.Amount));
                        result.Add(PhrmacyBill);
                    }
                }
                if (ReturnItemTotalAmount > 0)
                {
                    var calculate = TotalAmount - ReturnItemTotalAmount;
                    FinalResult.TotalAmount = ((double)calculate).ToString("N");
                }
                else
                {
                    FinalResult.TotalAmount = ((double)TotalAmount).ToString("N");
                }
                FinalResult.ReturnItemTotalAmount = ((double)ReturnItemTotalAmount).ToString("N");

                FinalResult.PrintBillReportModel = result;
                return new Rotativa.AspNetCore.ViewAsPdf("PrintCommonBill", FinalResult);
            }
            catch (Exception ex)
            {
                return Json("Something went wrong. Please contact with IT department.");
            }
        }
        public PrintBillReportModel PrintBillAIn(long id)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_InPatientBilling.Where(x => x.InvoiceNo == id).SingleOrDefault();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

            summaryAll.CardNo = hospitalVisit.CardNo;
            summaryAll.BillNo = patientDetails.InvoiceNo.ToString();
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            summaryAll.TotalAmount = ((decimal)patientDetails.TotalCharges).ToString("N");

            var result = (from a in _context.Tb_InPatientBilling
                          join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                          where a.InvoiceNo == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = 0,
                              EchoBillItemId = 0,
                              EchoBillId = a.InvoiceNo,
                              PatientName = b.Name,
                              Item = "",
                              BillNo = a.InvoiceNo.ToString(),
                              BillDate = Convert.ToDateTime(a.BillDate),
                              Amount = ((decimal)a.TotalAdvancePaid).ToString("N"),
                              ReceivedAmount = ((decimal)a.TotalCharges).ToString("N"),


                          }).ToList();

            //var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

            //decimal? totalamount = 0;

            //for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            //{
            //    totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            //}

            summaryAll.ReturnItemTotalAmount = "00.00";
            summaryAll.NetPayable = ((decimal)patientDetails.TotalCharges).ToString("N");

            summaryAll.EchoBIllItemModel = result;
            return summaryAll;
        }
        public PrintBillReportModel PrintBillAmb(long id)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_AmbulanceBill.Where(x => x.AmbulanceBillId == id).SingleOrDefault();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

            summaryAll.CardNo = hospitalVisit.CardNo;
            summaryAll.BillNo = patientDetails.BillNo;
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");

            var result = (from a in _context.Tb_AmbulanceBill
                          join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                          join c in _context.Tb_AmbulanceBill_Items on a.AmbulanceBillId equals c.AmbulanceBillId
                          join d in _context.Tb_AmbulanceData on c.AmbulanceDataId equals d.AmbulanceDataId
                          where a.AmbulanceBillId == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = c.AmbulanceDataId,
                              EchoBillItemId = c.AmbulanceBillItemId,
                              EchoBillId = a.AmbulanceBillId,
                              PatientName = b.Name,
                              Item = d.AmbulanceDataName,
                              BillNo = a.BillNo,
                              BillDate = a.BillDate,
                              Amount = ((decimal)c.Amount).ToString("N"),
                              ReceivedAmount = ((decimal)a.ReceivedAmount).ToString("N"),


                          }).ToList();

            //var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

            //decimal? totalamount = 0;

            //for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            //{
            //    totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            //}

            summaryAll.ReturnItemTotalAmount = "00.00";
            summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");

            summaryAll.EchoBIllItemModel = result;
            return summaryAll;
        }
        public PrintBillReportModel PrintBillSono(long id)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_SonographyBill.Where(x => x.SonographyBillId == id).SingleOrDefault();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

            summaryAll.CardNo = hospitalVisit.CardNo;
            summaryAll.BillNo = patientDetails.BillNo;
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");

            var result = (from a in _context.Tb_SonographyBill
                          join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                          join c in _context.Tb_SonographyBill_Items on a.SonographyBillId equals c.SonographyBillId
                          join d in _context.Tb_SonographyData on c.SonographyDataId equals d.SonographyDataId
                          where a.SonographyBillId == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = c.SonographyDataId,
                              EchoBillItemId = c.SonographyBillItemId,
                              EchoBillId = a.SonographyBillId,
                              PatientName = b.Name,
                              Item = d.SonographyDataName,
                              BillNo = a.BillNo,
                              BillDate = a.BillDate,
                              Amount = ((decimal)c.Amount).ToString("N"),
                              ReceivedAmount = ((decimal)a.ReceivedAmount).ToString("N"),


                          }).ToList();

            //var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

            //decimal? totalamount = 0;

            //for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            //{
            //    totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            //}

            summaryAll.ReturnItemTotalAmount = "00.00";
            summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");

            summaryAll.EchoBIllItemModel = result;
            return summaryAll;
        }
        public PrintBillReportModel PrintBillXray(long id)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_XrayBill.Where(x => x.XrayBillId == id).SingleOrDefault();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

            summaryAll.CardNo = hospitalVisit.CardNo;
            summaryAll.BillNo = patientDetails.BillNo;
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");

            var result = (from a in _context.Tb_XrayBill
                          join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                          join c in _context.Tb_XrayBill_Items on a.XrayBillId equals c.XrayBillId
                          join d in _context.Tb_XrayBillData on c.XrayDataId equals d.XrayDataId
                          where a.XrayBillId == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = c.XrayDataId,
                              EchoBillItemId = c.XrayBillItemId,
                              EchoBillId = a.XrayBillId,
                              PatientName = b.Name,
                              Item = d.XrayDataName,
                              BillNo = a.BillNo,
                              BillDate = a.BillDate,
                              Amount = ((decimal)c.Amount).ToString("N"),
                              ReceivedAmount = ((decimal)a.ReceivedAmount).ToString("N"),


                          }).ToList();

            //var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

            //decimal? totalamount = 0;

            //for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            //{
            //    totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            //}

            summaryAll.ReturnItemTotalAmount = "00.00";
            summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");

            summaryAll.EchoBIllItemModel = result;
            return summaryAll;
        }
        public PrintBillReportModel PrintBillPharmacy(int pharmacySaleId)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_PharmacySaleDetails.Where(x => x.PharmacySaleId == pharmacySaleId).SingleOrDefault();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

            summaryAll.CardNo = hospitalVisit.CardNo;
            summaryAll.BillNo = patientDetails.BillNo;
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");

            var productBill = (from a in _context.Tb_PharmacySaleItemDetails
                               join b in _context.Tb_ProductInformation on a.ProductInformationId equals b.ProductInformationId
                               join c in _context.Tb_PharmacySaleDetails on a.PharmacySaleId equals c.PharmacySaleId
                               join d in _context.Tb_StockDetails on a.ProductInformationId equals d.ProductInformationId
                               where a.Batch == d.BatchDes && a.PharmacySaleId == pharmacySaleId
                               select new ProductBillModel()
                               {
                                   BillNo = c.BillNo,
                                   ProductName = a.ProductName,
                                   HSNCode = b.HSNCode,
                                   DiscountAmount = ((decimal)c.DiscountAmount).ToString("N"),
                                   Quantity = ((decimal)a.Quantity).ToString("N"),
                                   SalePrice = ((decimal)a.SalePrice).ToString("N"),
                                   Amount = ((decimal)a.Amount).ToString("N"),
                                   ExpiryDate = Convert.ToDateTime(d.ExpiryDate).ToString("MMM-yy")
                               }).ToList();

            var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

            decimal? totalamount = 0;

            for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            {
                totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            }


            if (ReturnItemTotalAmount != null)
            {
                summaryAll.ReturnItemTotalAmount = ((decimal)totalamount).ToString("N");
                summaryAll.NetPayable = ((decimal)(patientDetails.TotalAmount - totalamount)).ToString("N");
            }
            else
            {
                summaryAll.ReturnItemTotalAmount = "00.00";
                summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");
            }
            var productReturnBill = (from a in _context.Tb_PharmacySaleItemReturnDetails
                                     join b in _context.Tb_ProductInformation on a.ProductInformationId equals b.ProductInformationId
                                     join c in _context.Tb_PharmacySaleReturnDetails on a.PharmacySaleReturnId equals c.PharmacySaleReturnId
                                     where c.BillNo == patientDetails.BillNo
                                     select new ProductReturnBillModel()
                                     {
                                         ProductName = a.ProductName,
                                         HNSCode = b.HNSCode,
                                         Quantity = ((decimal)a.Quantity).ToString("N"),
                                         SalePrice = ((decimal)a.SalePrice).ToString("N"),
                                         Amount = ((decimal)a.Amount).ToString("N"),
                                         ReturnItemNo = a.ReturnItemNo
                                     }).ToList();
            summaryAll.ProductReturnBill = productReturnBill;
            summaryAll.ProductBill = productBill;

            return summaryAll;
        }
        public PrintBillReportModel PrintBillEcho(int id)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_EchoBill.Where(x => x.EchoBillId == id).SingleOrDefault();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

            summaryAll.CardNo = hospitalVisit.CardNo;
            summaryAll.BillNo = patientDetails.BillNo;
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");

            var result = (from a in _context.Tb_EchoBill
                          join b in _context.Tb_PatientRegistration on a.PatientRegistrationId equals b.PatientRegistrationId
                          join c in _context.Tb_EchoBill_Items on a.EchoBillId equals c.EchoBillId
                          join d in _context.Tb_EchoBillData on c.EchoDataId equals d.EchoDataId
                          where a.EchoBillId == id
                          select new EchoBIllItemModel()
                          {
                              EchoDataId = c.EchoDataId,
                              EchoBillItemId = c.EchoBillItemId,
                              EchoBillId = a.EchoBillId,
                              PatientName = b.Name,
                              Item = d.EchoDataName,
                              BillNo = a.BillNo,
                              BillDate = a.BillDate,
                              Amount = ((decimal)c.Amount).ToString("N"),
                              ReceivedAmount = ((decimal)a.ReceivedAmount).ToString("N"),


                          }).ToList();

            var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNo).ToList();

            decimal? totalamount = 0;

            for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            {
                totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            }

            summaryAll.ReturnItemTotalAmount = "00.00";
            summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");

            summaryAll.EchoBIllItemModel = result;
            return summaryAll;
        }
        public PrintBillReportModel PrintBillLab(string BillNo)
        {
            var loginUserId = GetCurrentUserId(_userManager);
            var loginUserRoll = GetCurrentUserRole(User);

            var summaryAll = new PrintBillReportModel();

            var patientDetails = _context.Tb_LabBills.Where(x => x.BillNumber == BillNo).SingleOrDefault();

            var hospitalVisit = _context.Tb_HospitalVisit.Include(x => x.Tb_PatientRegistration)
                .Where(x => x.UserId == loginUserId || x.UserId == null).Select(x => new HospitalVisitModel
                {
                    TokenNo = Convert.ToInt32(x.TokenNo),
                    Department = x.Department,
                    Id = x.Id,
                    Doctor = x.Doctor,
                    PatientName = x.Tb_PatientRegistration.Name,
                    PatientRegistrationId = x.Tb_PatientRegistration.PatientRegistrationId,
                    Date = x.Date,
                    CardNo = x.Tb_PatientRegistration.CardNo
                }).OrderByDescending(x => x.Id).FirstOrDefault();

            var patientRegDetails = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == patientDetails.PatientRegistrationId).SingleOrDefault();

            summaryAll.CardNo = hospitalVisit.CardNo;
            summaryAll.BillNo = patientDetails.BillNumber;
            summaryAll.PatientName = patientRegDetails.Name;
            summaryAll.ContactNumber = patientRegDetails.ContactNumber;
            summaryAll.DoctorName = hospitalVisit.Doctor;
            summaryAll.PatientRegDate = patientRegDetails.AdmissionDate;
            summaryAll.TotalAmount = ((decimal)patientDetails.TotalAmount).ToString("N");

            List<LabBillingModels> tb_LabBillItem = (from a in _context.Tb_LabBillItem
                                                     join b in _context.Tb_InvestigationData on a.TestId equals b.InvestigationListId
                                                     where a.LabBillId == patientDetails.LabBillId
                                                     select new LabBillingModels
                                                     {
                                                         BillNo = BillNo,
                                                         Id = b.InvestigationListId,
                                                         Name = b.InvestigationListName,
                                                         Amount = ((decimal)a.TestAmount).ToString("N"),
                                                         LabBillItemId = a.LabBillItemId,
                                                         LabBillId = a.LabBillId
                                                     }).ToList();

            var ReturnItemTotalAmount = _context.Tb_PharmacySaleReturnDetails.Where(x => x.BillNo == patientDetails.BillNumber).ToList();

            decimal? totalamount = 0;

            for (int i = 0; i < ReturnItemTotalAmount.Count() - 1; i++)
            {
                totalamount = totalamount + ReturnItemTotalAmount[i].TotalAmount;
            }

            summaryAll.ReturnItemTotalAmount = "00.00";
            summaryAll.NetPayable = ((decimal)patientDetails.TotalAmount).ToString("N");

            summaryAll.LabItems = tb_LabBillItem;
            return summaryAll;
        }
        public JsonResult GetSearchDetails(Int64 id, string searchText)
        {
            try
            {
                var result = Commomlogic(id);
                if (!string.IsNullOrEmpty(searchText))
                {
                    result = result.Where(x => x.BillNo.ToLower().StartsWith(searchText.ToLower())).ToList();
                }
                return Json(result);
            }
            catch (Exception)
            {
                return Json("Something is wrong! Please contact to IT department.");
            }
        }
        public string GetCurrentUserRole(ClaimsPrincipal currentUser)
        {
            return currentUser.IsInRole("Admin") ? "Admin" : currentUser.IsInRole("HR") ? "HR" : "User";
        }
        public int GetCurrentUserId(UserManager<ApplicationUser> _userManager)
        {
            int userId = int.Parse(_userManager.GetUserId(User));

            return userId;
        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] DtParameters dtParameters)
        {
            var result = new List<CommonBillModel>();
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

                var ph = (_context.Tb_PharmacySaleDetails.Where(x => x.TotalAmount != x.ReceivedAmount).Select(x => x.PatientRegistrationId)).ToList();
                var Echo1 = (_context.Tb_EchoBill.Where(x => x.TotalAmount != x.ReceivedAmount).Select(x => x.PatientRegistrationId)).ToList();
                var lab1 = (_context.Tb_LabBills.Where(x => x.TotalAmount != x.ReceivedAmount).Select(x => x.PatientRegistrationId)).ToList();
                var xray1 = (_context.Tb_XrayBill.Where(x => x.TotalAmount != x.ReceivedAmount).Select(x => x.PatientRegistrationId)).ToList();
                var amb1 = (_context.Tb_AmbulanceBill.Where(x => x.TotalAmount != x.ReceivedAmount).Select(x => x.PatientRegistrationId)).ToList();
                var sono1 = (_context.Tb_SonographyBill.Where(x => x.TotalAmount != x.ReceivedAmount).Select(x => x.PatientRegistrationId)).ToList();
                var InPat1 = (_context.Tb_InPatientBilling.Where(x => x.TotalAmountDue != 0).Select(x => x.PatientRegistrationId)).ToList();
                var patients = ph.Concat(Echo1).Concat(lab1).Concat(xray1).Concat(amb1).Concat(sono1).Concat(InPat1).Distinct();


                int p = 0;
                foreach (var item in patients)
                {
                    p++;
                    var pharma = (_context.Tb_PharmacySaleDetails.Where(x => x.PatientRegistrationId == item)).ToList();
                    var Echo = (_context.Tb_EchoBill.Where(x => x.PatientRegistrationId == item)).ToList();
                    var lab = (_context.Tb_LabBills.Where(x => x.PatientRegistrationId == item)).ToList();
                    var xray = (_context.Tb_XrayBill.Where(x => x.PatientRegistrationId == item)).ToList();
                    var amb = (_context.Tb_AmbulanceBill.Where(x => x.PatientRegistrationId == item)).ToList();
                    var sono = (_context.Tb_SonographyBill.Where(x => x.PatientRegistrationId == item)).ToList();
                    var InPat = (_context.Tb_InPatientBilling.Where(x => x.PatientRegistrationId == item)).ToList();

                    var Name = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == item).Select(x => x.Name).FirstOrDefault();

                    var TotalAmount = 0.0;
                    var ReceivedAmount = 0.0;
                    var DiscountAmount = 0.0;
                    var DueAmount = 0.0;

                    var common = new CommonBillModel();
                    common.SrNo = p;
                    common.PaitentId = item;
                    common.Name = Name;
                    if (pharma.Count() != 0 || Echo.Count() != 0 || lab.Count() != 0)
                    {
                        if (pharma.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_PharmacySaleDetails
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.BillNo,
                                              CreatedDate = m.CreatedDate,
                                              PharmacySaleId = m.PharmacySaleId,
                                              PatientName = m.PatientName,
                                              ReceivedAmount = m.ReceivedAmount,
                                              TotalAmount = m.TotalAmount,
                                              DueAmount = m.DueAmount,
                                              DiscountAmount = m.DiscountAmount,
                                              GrandTotal = m.GrandTotal
                                          }).ToList();


                            TotalAmount = Convert.ToDouble(TotalAmount) + Convert.ToDouble(pItems.Sum(i => i.TotalAmount));
                            ReceivedAmount = Convert.ToDouble(ReceivedAmount) + Convert.ToDouble(pItems.Sum(i => i.ReceivedAmount));
                            DiscountAmount = Convert.ToDouble(DiscountAmount) + Convert.ToDouble(pItems.Sum(i => i.DiscountAmount));
                            DueAmount = Convert.ToDouble(DueAmount) + Convert.ToDouble(pItems.Sum(i => i.DueAmount));
                        }
                        if (Echo.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_EchoBill
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.BillNo,
                                              BillDate = m.BillDate,
                                              EchoBillId = m.EchoBillId,
                                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                              ReceivedAmount = m.ReceivedAmount,
                                              TotalAmount = m.TotalAmount,
                                              DueAmount = m.DueAmount,
                                              DiscountAmount = m.DiscountAmount,
                                              GrandTotal = m.GrandTotalAmount
                                          }).ToList();
                            TotalAmount = Convert.ToDouble(TotalAmount) + Convert.ToDouble(pItems.Sum(i => i.TotalAmount));
                            ReceivedAmount = Convert.ToDouble(ReceivedAmount) + Convert.ToDouble(pItems.Sum(i => i.ReceivedAmount));
                            DiscountAmount = Convert.ToDouble(DiscountAmount) + Convert.ToDouble(pItems.Sum(i => i.DiscountAmount));
                            DueAmount = Convert.ToDouble(DueAmount) + Convert.ToDouble(pItems.Sum(i => i.DueAmount));
                        }
                        if (lab.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_LabBills
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.BillNumber,
                                              BillDate = m.BillDate,
                                              LabBillId = m.LabBillId,
                                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                              ReceivedAmount = m.ReceivedAmount,
                                              TotalAmount = m.TotalAmount,
                                              DueAmount = m.DueAmount,
                                              DiscountAmount = 0,
                                              GrandTotal = m.TotalAmount
                                          }).ToList();

                            TotalAmount = Convert.ToDouble(TotalAmount) + Convert.ToDouble(pItems.Sum(i => i.TotalAmount));
                            ReceivedAmount = Convert.ToDouble(ReceivedAmount) + Convert.ToDouble(pItems.Sum(i => i.ReceivedAmount));
                            DiscountAmount = Convert.ToDouble(DiscountAmount) + Convert.ToDouble(pItems.Sum(i => i.DiscountAmount));
                            DueAmount = Convert.ToDouble(DueAmount) + Convert.ToDouble(pItems.Sum(i => i.DueAmount));
                        }
                        if (xray.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_XrayBill
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.BillNo,
                                              BillDate = m.BillDate,
                                              LabBillId = m.XrayBillId,
                                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                              ReceivedAmount = m.ReceivedAmount,
                                              TotalAmount = m.TotalAmount,
                                              DueAmount = m.DueAmount,
                                              DiscountAmount = 0,
                                              GrandTotal = m.TotalAmount
                                          }).ToList();

                            TotalAmount = Convert.ToDouble(TotalAmount) + Convert.ToDouble(pItems.Sum(i => i.TotalAmount));
                            ReceivedAmount = Convert.ToDouble(ReceivedAmount) + Convert.ToDouble(pItems.Sum(i => i.ReceivedAmount));
                            DiscountAmount = Convert.ToDouble(DiscountAmount) + Convert.ToDouble(pItems.Sum(i => i.DiscountAmount));
                            DueAmount = Convert.ToDouble(DueAmount) + Convert.ToDouble(pItems.Sum(i => i.DueAmount));
                        }
                        if (amb.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_AmbulanceBill
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.BillNo,
                                              BillDate = m.BillDate,
                                              LabBillId = m.AmbulanceBillId,
                                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                              ReceivedAmount = m.ReceivedAmount,
                                              TotalAmount = m.TotalAmount,
                                              DueAmount = m.DueAmount,
                                              DiscountAmount = 0,
                                              GrandTotal = m.TotalAmount
                                          }).ToList();

                            TotalAmount = Convert.ToDouble(TotalAmount) + Convert.ToDouble(pItems.Sum(i => i.TotalAmount));
                            ReceivedAmount = Convert.ToDouble(ReceivedAmount) + Convert.ToDouble(pItems.Sum(i => i.ReceivedAmount));
                            DiscountAmount = Convert.ToDouble(DiscountAmount) + Convert.ToDouble(pItems.Sum(i => i.DiscountAmount));
                            DueAmount = Convert.ToDouble(DueAmount) + Convert.ToDouble(pItems.Sum(i => i.DueAmount));
                        }
                        if (sono.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_SonographyBill
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.BillNo,
                                              BillDate = m.BillDate,
                                              LabBillId = m.SonographyBillId,
                                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                              ReceivedAmount = m.ReceivedAmount,
                                              TotalAmount = m.TotalAmount,
                                              DueAmount = m.DueAmount,
                                              DiscountAmount = 0,
                                              GrandTotal = m.TotalAmount
                                          }).ToList();

                            TotalAmount = Convert.ToDouble(TotalAmount) + Convert.ToDouble(pItems.Sum(i => i.TotalAmount));
                            ReceivedAmount = Convert.ToDouble(ReceivedAmount) + Convert.ToDouble(pItems.Sum(i => i.ReceivedAmount));
                            DiscountAmount = Convert.ToDouble(DiscountAmount) + Convert.ToDouble(pItems.Sum(i => i.DiscountAmount));
                            DueAmount = Convert.ToDouble(DueAmount) + Convert.ToDouble(pItems.Sum(i => i.DueAmount));
                        }
                        if (InPat.Count() != 0)
                        {
                            var pItems = (from m in _context.Tb_InPatientBilling
                                          where m.PatientRegistrationId == item
                                          select new
                                          {
                                              BillNo = m.InvoiceNo,
                                              BillDate = m.BillDate,
                                              LabBillId = m.InvoiceNo,
                                              PatientName = _context.Tb_PatientRegistration.Where(x => x.PatientRegistrationId == m.PatientRegistrationId).Select(x => x.Name).FirstOrDefault(),
                                              ReceivedAmount = m.TotalCharges,
                                              TotalAmount = m.TotalCharges,
                                              DueAmount = m.TotalAmountDue,
                                              DiscountAmount = 0,
                                              GrandTotal = m.TotalCharges
                                          }).ToList();

                            TotalAmount = Convert.ToDouble(TotalAmount) + Convert.ToDouble(pItems.Sum(i => i.TotalAmount));
                            ReceivedAmount = Convert.ToDouble(ReceivedAmount) + Convert.ToDouble(pItems.Sum(i => i.ReceivedAmount));
                            DiscountAmount = Convert.ToDouble(DiscountAmount) + Convert.ToDouble(pItems.Sum(i => i.DiscountAmount));
                            DueAmount = Convert.ToDouble(DueAmount) + Convert.ToDouble(pItems.Sum(i => i.DueAmount));
                        }
                        common.TotalAmount = TotalAmount;
                        common.ReceivedAmount = ReceivedAmount;
                        common.DiscountAmount = DiscountAmount;
                        common.DueAmount = DueAmount;
                        result.Add(common);
                    }
                }
                if (!string.IsNullOrEmpty(searchBy))
                {
                    //var isNumeric = int.TryParse(searchBy, out int n);
                    //if (isNumeric) {
                    result = result.Where(r => (r.Name != null && r.Name.ToUpper().Contains(searchBy.ToUpper())) || (r.DueAmount != null && (r.DueAmount.ToString()).Contains(searchBy)) || (r.DiscountAmount.ToString()).Contains(searchBy) || (r.TotalAmount.ToString()).Contains(searchBy) || (r.ReceivedAmount.ToString()).Contains(searchBy)

               ).ToList();
                    //}
                    //else
                    //result = result.Where(r => (r.Name != null && r.Name.ToUpper().Contains(searchBy.ToUpper()))
                    //).ToList();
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
            }
        }
        [HttpPost]
        public async Task<IActionResult> LoadDataTable([FromBody] DtParameters dtParameters)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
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
                string aayshman = string.Empty;
                if (dtParameters.bAayushman != null)
                {
                    if (dtParameters.bAayushman == true)
                        aayshman = "1";
                    else
                        aayshman = "0";
                }
                else
                {
                    aayshman = "0";
                }

                var currentPage = (dtParameters.Start / dtParameters.Length) + 1;
                var spRepo = _uow.GetSpRepository<CommonBillListModel>();
                var output = spRepo.ExecuteProcedure("A_GetCommonBillingList", new Dictionary<string, string>
                {
                    {"CurrentPageNo",  currentPage.ToString()},
                    {"PageSize", dtParameters.Length.ToString() },
                    {"Search", searchBy },
                    {"SearchType", "0" },

                    {"sortType", orderAscendingDirection ? "1" : "0" },
                    {"SortColumn", "" },
                    {"startDate", dtParameters.startDate != null? dtParameters.startDate?.ToString("MM/dd/yyyy"):null},
                    {"endDate", dtParameters.endDate != null? dtParameters.endDate?.ToString("MM/dd/yyyy"):null},
                    {"departId", dtParameters.Deptid != null? dtParameters.Deptid.ToString():null},
                    {"patientType", dtParameters.patientType != null? dtParameters.patientType.ToString():null},
                    {"categoryId", dtParameters.categoryId != null? dtParameters.categoryId.ToString():null},
                    {"bAayushman", aayshman}
                });

                var totalResultsCount = output.Count() > 0 ? output.FirstOrDefault().TotalRowCount : 0;
                var filteredResultsCount = totalResultsCount;
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = totalResultsCount,
                    data = output.ToList()
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> ListTable([FromBody] DtParameters dtParameters)
        {
            try
            {
                var loginUserId = GetCurrentUserId(_userManager);
                var loginUserRoll = GetCurrentUserRole(User);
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

                var currentPage = (dtParameters.Start / dtParameters.Length) + 1;
                var spRepo = _uow.GetSpRepository<PharmacyBillModel>();
                var output = spRepo.ExecuteProcedure("A_GetPharmacyBillingList", new Dictionary<string, string>
                {
                    {"CurrentPageNo",  currentPage.ToString()},
                    {"PageSize", dtParameters.Length.ToString() },
                    {"Search", searchBy },
                    {"sortType", orderAscendingDirection ? "1" : "0" },
                    {"SortColumn", "" },
                    {"userId", (loginUserRoll.Equals("SuperAdmin") || loginUserRoll.Equals("Admin")) ? "" :  loginUserId.ToString() }
                });

                var totalResultsCount = output.Count() > 0 ? output.FirstOrDefault().TotalRowCount : 0;
                var filteredResultsCount = totalResultsCount;
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = totalResultsCount,
                    data = output.ToList()
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        public IActionResult PrintCommonBillReport(long PatientId,string cardNo)
        {
            var pateintRepo = _uow.GetSpRepository<CommonBillPatientWithBill>();
            var billRepo = _uow.GetSpRepository<CommonBillDataEdit>();
            var result = new CommonBillPatientWithBill();
            var patient = pateintRepo.ExecuteProcedure("SP_GetCommonBilingPatientInfo", new Dictionary<string, string> { { "patientRegistrationId", PatientId.ToString() }, { "cardNo", cardNo.ToString() } }).FirstOrDefault();
            if (patient != null)
            {
                result.CardNo = patient.CardNo;
                result.Name = patient.Name;
                result.ContactNumber = patient.ContactNumber;
                result.PatientType = patient.PatientType;
                result.Address = patient.Address;
                result.City = patient.City;
                result.Village = patient.Village;
                result.State = patient.State;
                result.Country = patient.Country;

                var report = billRepo.ExecuteProcedure("SP_GetCommonBilingReport", new Dictionary<string, string> { { "patientRegistrationId", PatientId.ToString() }, { "cardNo", cardNo.ToString() } }).ToList();
                if (report.Count > 0)
                {
                    result.CommonBillDataEdit = report;
                }
                return new Rotativa.AspNetCore.ViewAsPdf("PrintCommonBill", result);
            }
            return new Rotativa.AspNetCore.ViewAsPdf("PrintCommonBill", new CommonBillPatientWithBill());
        }

        public IActionResult PrintCommonBillReportAll(long PatientId, List<string> billIds,string cardNo)
        {
            var pateintRepo = _uow.GetSpRepository<CommonBillPatientWithBill>();
            var billRepo = _uow.GetSpRepository<CommonBillDataEdit>();
            var result = new CommonBillPatientWithBill();
            var patient = pateintRepo.ExecuteProcedure("SP_GetCommonBilingPatientInfo", new Dictionary<string, string> { { "patientRegistrationId", PatientId.ToString() }, { "cardNo", cardNo.ToString() } }).FirstOrDefault();
            if (patient != null)
            {
                result.CardNo = patient.CardNo;
                result.Name = patient.Name;
                result.ContactNumber = patient.ContactNumber;
                result.PatientType = patient.PatientType;
                result.Address = patient.Address;
                result.City = patient.City;
                result.Village = patient.Village;
                result.State = patient.State;
                result.Country = patient.Country;

                var report = billRepo.ExecuteProcedure("GetPatientBillingSummaryPrintAll",
                    new Dictionary<string, string> { { "patientRegistrationId", PatientId.ToString() }, { "InvoiceNo", String.Join(",", billIds) }, { "cardNo", cardNo.ToString() } }).ToList();
                if (report.Count > 0)
                {
                    result.CommonBillDataEdit = report;
                }
                return new Rotativa.AspNetCore.ViewAsPdf("PrintCommonBill", result);
            }
            return new Rotativa.AspNetCore.ViewAsPdf("PrintCommonBill", new CommonBillPatientWithBill());
        }
    }
}