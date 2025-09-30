using CuraHMS.Data.Models.Tables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Controllers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using CuraHMS.Data.Models.ViewModels;

namespace Cura.HMS.Models.Context
{
    public class CuraDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
    {
        public CuraDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Tb_FinalSettelment> Tb_FinalSettelment { get; set; }
        public DbSet<Tb_ProductTypeQty> Tb_ProductTypeQty { get; set; }
        public DbSet<Tb_StoreDataList> Tb_StoreDataList { get; set; }
        public DbSet<DepartmentStore> DepartmentStore { get; set; }
        public DbSet<Tb_Modules> Tb_Modules { get; set; }
        public DbSet<Tb_ModuleItems> Tb_ModuleItems { get; set; }
        public DbSet<Tb_LeftMenus> Tb_LeftMenus { get; set; }
        public DbSet<Tb_LeftSideMenusSubItems> Tb_LeftSideMenusSubItems { get; set; }
        public DbSet<Tb_RolePermissions> Tb_RolePermissions { get; set; }

        public DbSet<Tb_DataList> Tb_DataList { get; set; }
        public DbSet<Tb_DataListItem> Tb_DataListItem { get; set; }
        public DbSet<Tb_AuthorizedUser> Tb_AuthorizedUser { get; set; }
        public DbSet<Tb_ModulAllocation> Tb_ModulAllocation { get; set; }
        public DbSet<Tb_Permission> Tb_Permission { get; set; }
        public DbSet<Tb_Staff> Tb_Staff { get; set; }
        public DbSet<Tb_StaffBillConcession> Tb_StaffBillConcession { get; set; }

        public DbSet<Tb_Institution> Tb_Institution { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Tb_Insurance> Tb_Insurance { get; set; }
        public DbSet<Tb_PatientRegistration> Tb_PatientRegistration { get; set; }
        public DbSet<Tb_Insurance> Tb_Insurances { get; set; }
        public DbSet<Tb_InvestigationData> Tb_InvestigationData { get; set; }
        public DbSet<Tb_InvestigationCategory> Tb_InvestigationCategory { get; set; }
        public DbSet<Tb_InvestigationDataList> Tb_InvestigationDataList { get; set; }
        public DbSet<Tb_InvestigationDataRemark> Tb_InvestigationDataRemark { get; set; }
        public DbSet<Tb_SonographyData> Tb_SonographyData { get; set; }
        public DbSet<Tb_SonographyDataList> Tb_SonographyDataList { get; set; }
        public DbSet<Tb_InPatientBillData> Tb_InPatientBillData { get; set; }
        public DbSet<Tb_InPatientBillDataList> Tb_InPatientBillDataList { get; set; }
        public DbSet<Tb_OutPatientBillData> Tb_OutPatientBillData { get; set; }
        public DbSet<Tb_OutPatientBillDataList> Tb_OutPatientBillDataList { get; set; }
        public DbSet<Tb_ConsultancyBillData> Tb_ConsultancyBillData { get; set; }
        public DbSet<Tb_ConsultancyBillDataList> Tb_ConsultancyBillDataList { get; set; }
        public DbSet<Tb_XrayBillData> Tb_XrayBillData { get; set; }
        public DbSet<Tb_EcgBill> Tb_EcgBill { get; set; }
        public DbSet<Tb_EcgBill_Items> Tb_EcgBill_Items { get; set; }
        public DbSet<Tb_EcgBillData> Tb_EcgBillData { get; set; }
        public DbSet<Tb_EcgBillDataList> Tb_EcgBillDataList { get; set; }
        public DbSet<Tb_OPDBill> Tb_OPDBill { get; set; }
        public DbSet<Tb_OPDBill_Items> Tb_OPDBill_Items { get; set; }
        public DbSet<Tb_OPDBillData> Tb_OPDBillData { get; set; }
        public DbSet<Tb_OPDBillDataList> Tb_OPDBillDataList { get; set; }
        public DbSet<Tb_BloodBankBill> Tb_BloodBankBill { get; set; }
        public DbSet<Tb_BloodBankBill_Items> Tb_BloodBankBill_Items { get; set; }
        public DbSet<Tb_BloodBankBillData> Tb_BloodBankBillData { get; set; }
        public DbSet<Tb_BloodBankBillDataList> Tb_BloodBankBillDataList { get; set; }
        public DbSet<Tb_PhysiotherapyBill> Tb_PhysiotherapyBill { get; set; }
        public DbSet<Tb_PhysiotherapyBill_Items> Tb_PhysiotherapyBill_Items { get; set; }
        public DbSet<Tb_PhysiotherapyBillData> Tb_PhysiotherapyBillData { get; set; }
        public DbSet<Tb_PhysiotherapyBillDataList> Tb_PhysiotherapyBillDataList { get; set; }
        public DbSet<Tb_MortuaryBill> Tb_MortuaryBill { get; set; }
        public DbSet<Tb_MortuaryBill_Items> Tb_MortuaryBill_Items { get; set; }
        public DbSet<Tb_MortuaryBillData> Tb_MortuaryBillData { get; set; }
        public DbSet<Tb_MortuaryBillDataList> Tb_MortuaryBillDataList { get; set; }
        public DbSet<Tb_DentalBill> Tb_DentalBill { get; set; }
        public DbSet<Tb_DentalBill_Items> Tb_DentalBill_Items { get; set; }
        public DbSet<Tb_DentalBillData> Tb_DentalBillData { get; set; }
        public DbSet<Tb_DentalBillDataList> Tb_DentalBillDataList { get; set; }
        public DbSet<Tb_XrayBillDataList> Tb_XrayBillDataList { get; set; }
        public DbSet<Tb_EchoBillData> Tb_EchoBillData { get; set; }
        public DbSet<Tb_EchoBillDataList> Tb_EchoBillDataList { get; set; }
        public DbSet<Tb_EchoBill> Tb_EchoBill { get; set; }
        public DbSet<Tb_Schedules> Tb_Schedules { get; set; }
        public DbSet<Tb_LabBills> Tb_LabBills { get; set; }
        public DbSet<Tb_LabBillItem> Tb_LabBillItem { get; set; }
        public DbSet<Tb_EchoBill_Items> Tb_EchoBill_Items { get; set; }
        public DbSet<Tb_HospitalVisit> Tb_HospitalVisit { get; set; }
        public DbSet<Tb_UserLogins> Tb_UserLogins { get; set; }
        public DbSet<Tb_DepartmentConfigure> Tb_DepartmentConfigure { get; set; }
        public DbSet<Tb_ConsultancyBill> Tb_ConsultancyBill { get; set; }
        //public DbSet<Tb_ConsultancyTotalBill> Tb_ConsultancyTotalBill { get; set; }
        //public DbSet<Cura.HMS.Controllers.Staff> Staff { get; set; }
        public DbSet<Tb_BuildingRoomDetails> Tb_BuildingRoonDetails { get; set; }
        public DbSet<Tb_BuildingTypes> Tb_BuildingTypes { get; set; }
        public DbSet<DichargeSummeryDataList> DichargeSummeryDataList { get; set; }
        public DbSet<DichargeSummeryDataItemList> DichargeSummeryDataItemList { get; set; }
        public DbSet<Tb_RoomAndBedSetup> Tb_RoomAndBedSetup { get; set; }
        public DbSet<Tb_HospitalBed> Tb_HospitalBed { get; set; }
        public DbSet<Tb_AdmitPatient> Tb_AdmitPatient { get; set; }
        public DbSet<Tb_SurgeryUpdate> Tb_SurgeryUpdate { get; set; }
        public DbSet<Tb_DischargeSummary> Tb_DischargeSummary { get; set; }
        public DbSet<Tb_AdviceOnDischarge> Tb_AdviceOnDischarge { get; set; }
        public DbSet<Tb_LabInvestigation> Tb_LabInvestigation { get; set; }
        public DbSet<Tb_LabInvestigationDetails> Tb_LabInvestigationDetails { get; set; }
        public DbSet<Tb_NonHospitalPatient> Tb_NonHospitalPatient { get; set; }
        public DbSet<Tb_StaffEducation> Tb_StaffEducation { get; set; }
        public DbSet<Tb_StaffWorkExperience> Tb_StaffWorkExperience { get; set; }
        public DbSet<Tb_Document> Tb_Document { get; set; }
        public DbSet<Tb_UserNotification> Tb_UserNotification { get; set; }
        public DbSet<Tb_InvestigationDisease> Tb_InvestigationDisease { get; set; }
        public DbSet<Tb_BedPriceSetup> Tb_BedPriceSetup { get; set; }
        public DbSet<Tb_DayChargeConfiguration> Tb_DayChargeConfiguration { get; set; }
        public DbSet<Tb_AdvanceAmount> Tb_AdvanceAmount { get; set; }
        public DbSet<Tb_InPatientDataList> Tb_InPatientDataList { get; set; }
        public DbSet<Tb_InPatientDataListItem> Tb_InPatientDataListItem { get; set; }
        public DbSet<Tb_PatientBedMovementTracking> Tb_PatientBedMovementTracking { get; set; }
        public DbSet<Tb_InPatientBilling> Tb_InPatientBilling { get; set; }
        public DbSet<Tb_Manufacture> Tb_Manufacture { get; set; }
        public DbSet<Tb_SupplyInformation> Tb_SupplyInformation { get; set; }
        public DbSet<Tb_TaxDetails> Tb_TaxDetails { get; set; }
        public DbSet<Tb_ProductInformation> Tb_ProductInformation { get; set; }
        public DbSet<Tb_DepartmentPurchaseOrderDetails> Tb_DepartmentPurchaseOrderDetails { get; set; }
        public DbSet<Tb_DepartmentPurchaseOrderItemDetails> Tb_DepartmentPurchaseOrderItemDetails { get; set; }
        public DbSet<Tb_PurchaseOrderDetails> Tb_PurchaseOrderDetails { get; set; }
        public DbSet<Tb_PurchaseOrderItemDetails> Tb_PurchaseOrderItemDetails { get; set; }
        public DbSet<Tb_StockDetails> Tb_StockDetails { get; set; }
        public DbSet<Tb_DepartmentStockDetails> Tb_DepartmentStockDetails { get; set; }
        public DbSet<Tb_TestCharges> Tb_TestCharges { get; set; }

        public DbSet<Tb_StoreDetails> Tb_StoreDetails { get; set; }
        public DbSet<Tb_DepartmentStoreDetails> Tb_DepartmentStoreDetails { get; set; }
        public DbSet<Tb_PharmacySaleDetails> Tb_PharmacySaleDetails { get; set; }
        public DbSet<Tb_PharmacySaleItemDetails> Tb_PharmacySaleItemDetails { get; set; }
        public DbSet<Tb_DepartmentSaleItemDetails> Tb_DepartmentSaleItemDetails { get; set; }
        
        //public DbSet<Tb_AdvanceInfoDetails> Tb_AdvanceInfoDetails { get; set; }
        public DbSet<Tb_AdvanceSummary> Tb_AdvanceSummary { get; set; }


        public DbSet<Tb_PharmacySaleReturnDetails> Tb_PharmacySaleReturnDetails { get; set; }
        public DbSet<Tb_PharmacySaleItemReturnDetails> Tb_PharmacySaleItemReturnDetails { get; set; }
        public DbSet<Tb_DepartmentSaleItemReturnDetails> Tb_DepartmentSaleItemReturnDetails { get; set; }

        public DbSet<Tb_DepartmentStore> Tb_DepartmentStore { get; set; }
        public DbSet<Tb_ProductType> Tb_ProductType { get; set; }
        public DbSet<Tb_SonographyBill_Items> Tb_SonographyBill_Items { get; set; }
        public DbSet<Tb_XrayBill_Items> Tb_XrayBill_Items { get; set; }
        public DbSet<Tb_XrayBill> Tb_XrayBill { get; set; }
        public DbSet<Tb_RefundBill> Tb_RefundBill { get; set; }
        public DbSet<Tb_RefundBill_Items> Tb_RefundBill_Items { get; set; }
        public DbSet<Tb_SonographyBill> Tb_SonographyBill { get; set; }
        public DbSet<Tb_AmbulanceData> Tb_AmbulanceData { get; set; }
        public DbSet<Tb_AmbulanceDataList> Tb_AmbulanceDataLists { get; set; }
        public DbSet<Tb_AmbulanceBill> Tb_AmbulanceBill { get; set; }
        public DbSet<Tb_AmbulanceBill_Items> Tb_AmbulanceBill_Items { get; set; }
        public DbSet<Tb_AmbulanceDataList> Tb_AmbulanceDataList { get; set; }

        public DbSet<Tb_ProductBillData> Tb_ProductBillData { get; set; }
        public DbSet<Tb_ProductBillDataList> Tb_ProductBillDataList { get; set; }
        public DbSet<CuraHMS.Data.Models.ViewModels.MortuaryBillItem> MortuaryBillItem { get; set; }
        public DbSet<WastageTransaction> WastageTransaction { get; set; }




        public DbSet<Tb_GastroBillData> Tb_GastroBillData { get; set; }
        public DbSet<Tb_GastroBillDataList> Tb_GastroBillDataList { get; set; }
        public DbSet<Tb_ENTBillData> Tb_ENTBillData { get; set; }
        public DbSet<Tb_ENTBillDataList> Tb_ENTBillDataList { get; set; }
        public DbSet<Tb_RespiBillData> Tb_RespiBillData { get; set; }
        public DbSet<Tb_RespiBillDataList> Tb_RespiBillDataList { get; set; }

        public DbSet<GastroBillItems> GastroBillItems { get; set; }
        public DbSet<Tb_GastroBill> Tb_GastroBill { get; set; }
        public DbSet<Tb_GastroBill_Items> Tb_GastroBill_Items { get; set; }


        public DbSet<Tb_ENTBill> Tb_ENTBill { get; set; }
        public DbSet<Tb_ENTBill_Items> Tb_ENTBill_Items { get; set; }
        public DbSet<ENTBillItems> ENTBillItems { get; set; }


        public DbSet<Tb_RespiBill> Tb_RespiBill { get; set; }
        public DbSet<Tb_RespiBill_Items> Tb_RespiBill_Items { get; set; }
        public DbSet<RespiBillItem> RespiBillItems { get; set; }

        public DbSet<Tb_BillNumber> Tb_BillNumber { get; set; }

        public DbSet<Tb_HospitalName> Tb_HospitalName { get; set; }
        public DbSet<AspNetUser> AspNetUser { get; set; }
        public DbSet<BillNameCode> BillNameCode { get; set; }
        //public DbSet<AspNetUsers> AspNetUsers { get; set; }
    }


}
