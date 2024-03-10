if OBJECT_ID(N'A_GetPrintPharmacyBill',N'PROCEDURE') IS NOT NULL
DROP PROCEDURE A_GetPrintPharmacyBill
GO
--A_GetPrintPharmacyBill 2,1
CREATE PROCEDURE [dbo].A_GetPrintPharmacyBill
(@pharmacySaleId bigint,@bReturn bit)
AS
BEGIN

DECLARE @ReturnItemTotalAmount float=0

SELECT @ReturnItemTotalAmount= sum(TotalAmount) from Tb_PharmacySaleReturnDetails pr where exists( select top 1 1 from VW_PrintPharmacyBill ppb where pharmacySaleId =@pharmacySaleId 
and bReturn=isnull(@bReturn,0) AND pr.BillNo=ppb.BillNo)

SELECT BillNo,AdmissionDate,PatientRegistrationId,ContactNumber,PatientName,Doctor,TotalAmount,@ReturnItemTotalAmount as ReturnItemTotalAmount,
isnull(TotalAmount,0)-isnull(@ReturnItemTotalAmount,0) as NetPayable,dept,ISNULL(PatientType,'Out Patient') PatientType,UserName Into #pharmacyDetails
FROM VW_PrintPharmacyBill  where pharmacySaleId =@pharmacySaleId 
and bReturn=isnull(@bReturn,0) 


SELECT ProductName,HNSCode as HSNCode,DiscountAmount,Quantity,SalePrice,Amount,ExpiryDate INTO #ProductBill from VW_PrintPharmacyBillDetails
WHERE PharmacySaleId=@pharmacySaleId and bReturn=isnull(@bReturn,0) 

SELECT ProductName,HNSCode as HSNCode,DiscountAmount,Quantity,SalePrice,Amount,ExpiryDate,ReturnItemNo, CreatedDate INTO #ProductReturnBill from VW_PrintPharmacyBillDetails pbd
WHERE bReturn=1 and exists(select top 1 1 from #pharmacyDetails pd where pd.BillNo =pbd.BillNo)

SELECT * FROM #pharmacyDetails AS pharmacyDetails
SELECT * FROM #ProductBill AS ProductBill
SELECT * FROM #ProductReturnBill AS ProductReturnBill

DROP TABLE #pharmacyDetails
DROP TABLE #ProductBill
DROP TABLE #ProductReturnBill





END
