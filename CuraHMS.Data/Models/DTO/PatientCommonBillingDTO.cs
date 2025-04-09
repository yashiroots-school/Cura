using CuraHMS.Data.Models.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
   public class PatientCommonBillingDTO
    {
        public string Name { get; set; }
        public long BillNo { get; set; }
        public float? AdvanceAmount { get; set; } = 0;
        public string CardNo { get; set; }
        public string PatientType { get; set; }
        public long PatientRegistrationId { get; set; }
        public string Address { get; set; }
        public string Village { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ContactNumber { get; set; }
        public string ItemName { get; set; }
        public long Qty { get; set; }
        public List<CommonBillDataEdit> CommonBillDataEdit { get; set; }
       
        public string addressFull
        {
            get
            {
                return $"{Address}, {Village}, {City}, {State}, {Country}";
            }
        }
        public List<CommonBillDataEdit> GetPharmacySaleDetails { get; set; }
        public List<CommonBillDataEdit> GetEchoBill { get; set; }
        public List<CommonBillDataEdit> GetLabBills { get; set; }
        public List<CommonBillDataEdit> GetXrayBill { get; set; }
        public List<CommonBillDataEdit> GetAmbulanceBill { get; set; }
        public List<CommonBillDataEdit> GetSonographyBill { get; set; }
        public List<CommonBillDataEdit> GeInPatientBilling { get; set; }
        public List<CommonBillDataEdit> GetDentalBill { get; set; }
        public List<CommonBillDataEdit> GetMortuaryBill { get; set; }
        public List<CommonBillDataEdit> GetBloodBankBill { get; set; }
        public List<CommonBillDataEdit> GetPhysiotherapyBill { get; set; }
        public List<CommonBillDataEdit> GetOPDBill { get; set; }
        public List<CommonBillDataEdit> GetEcgBill { get; set; }
        public List<int> getEnum { get; set; }
    }

  
}
