using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.DAL.Interface;
using CuraHMS.Data.Models.DTO;
using CuraHMS.Data.Models.Enum;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Cura.HMS.Controllers.Master
{
    public class PatientCommonBillingPrintController : Controller
    {
        private readonly CuraDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _uow;

        public PatientCommonBillingPrintController(CuraDbContext context, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
        {
            _context = context;
            _userManager = userManager;
            _uow = uow;
        }


        public long GetbillNumber()
        {
            var getbillnumber = _context.Tb_BillNumber.First();

            getbillnumber.Id = 1;
            getbillnumber.BillNumber = getbillnumber.BillNumber + 1;

            _context.SaveChanges();

            return getbillnumber.BillNumber;
        }

        public IActionResult Index(long Id, string billDate,string cardNo=null)
        {
            var pateintRepo = _uow.GetSpRepository<CommonBillPatientWithBill>();
            var billRepo = _uow.GetSpRepository<CommonBillDataEdit>();
            var result = new PatientCommonBillingDTO();
            var patient = pateintRepo.ExecuteProcedure("SP_GetCommonBilingPatientInfo", new Dictionary<string, string> { { "patientRegistrationId", Id.ToString() }, { "cardNo", cardNo.ToString() } }).FirstOrDefault();
            if (patient != null)
            {

                var billNumber = GetbillNumber();
                result.BillNo = billNumber;
                result.CardNo = patient.CardNo;
                result.Name = patient.Name;
                result.ContactNumber = patient.ContactNumber;
                result.PatientType = patient.PatientType;
                result.Address = patient.Address;
                result.City = patient.City;
                result.Village = patient.Village;
                result.State = patient.State;
                result.Country = patient.Country;

                var report = billRepo.ExecuteProcedure("GetPatientCommonBillingPrint",
                    new Dictionary<string, string> { { "patientRegistrationId", Id.ToString() } }).ToList();
                if (report.Count > 0)
                {
                    result.CommonBillDataEdit = report.Where(x => x.BillDate == billDate).ToList();
                }

                //var getBillings = new PatientCommonBillingDTO();

                //result.GetPharmacySaleDetails = result.CommonBillDataEdit.Where(x => x.billItem == "PharmacySaleDetails").ToList();
                //result.GetEchoBill = result.CommonBillDataEdit.Where(x => x.billItem == "EchoBill").ToList();
                //result.GetLabBills = result.CommonBillDataEdit.Where(x => x.billItem == "LabBills").ToList();
                //result.GetXrayBill = result.CommonBillDataEdit.Where(x => x.billItem == "XrayBill").ToList();
                //result.GetAmbulanceBill = result.CommonBillDataEdit.Where(x => x.billItem == "AmbulanceBill").ToList();
                //result.GetSonographyBill = result.CommonBillDataEdit.Where(x => x.billItem == "SonographyBill").ToList();
                //result.GeInPatientBilling = result.CommonBillDataEdit.Where(x => x.billItem == "InPatientBilling").ToList();
                //result.GetDentalBill = result.CommonBillDataEdit.Where(x => x.billItem == "DentalBill").ToList();
                //result.GetMortuaryBill = result.CommonBillDataEdit.Where(x => x.billItem == "MortuaryBill").ToList();
                //result.GetBloodBankBill = result.CommonBillDataEdit.Where(x => x.billItem == "BloodBankBill").ToList();
                //result.GetPhysiotherapyBill = result.CommonBillDataEdit.Where(x => x.billItem == "PhysiotherapyBill").ToList();
                //result.GetOPDBill = result.CommonBillDataEdit.Where(x => x.billItem == "OPDBill").ToList();
                //result.GetEcgBill = result.CommonBillDataEdit.Where(x => x.billItem == "EcgBill").ToList();

            }
            var hospitalNames = _context.Tb_HospitalName.OrderBy(h => h.HospitalName).ToList();
            ViewBag.HospitalNames = hospitalNames;
            return View(result);
            //return new Rotativa.AspNetCore.ViewAsPdf("PrintCommonBill", new CommonBillPatientWithBill());
        }
    }
}