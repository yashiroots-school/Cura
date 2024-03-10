IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetProductByBillNo')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetProductByBillNo
--SP_GetProductByBillNo 76

GO
CREATE  PROCEDURE SP_GetProductByBillNo
@BillId bigint
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @BillId_Dpv bigint =@BillId,@docterName nvarchar(500),@department nvarchar(100), @departmentId int
	
  
  SELECT top 1 @docterName=Doctor,@department=Department, @departmentId = hv.DepartmentId
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleDetails ps 
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DoctorId=hv.DoctorId and ps.PharmacySaleId = @BillId_Dpv)
    Order by hv.Id desc
    
	select SDL.StoreId,stk.ProductInformationId, stk.BatchDes,p.ProductName,Quantity as TransferQuantity,stk.ExpiryDate,
	CASE WHEN stk.ExpiryDate > GETDATE() AND  stk.ExpiryDate < DATEADD(MONTH, 3, GETDATE()) THEN 'R'
		 WHEN stk.ExpiryDate > DATEADD(MONTH, 3, GETDATE()) AND  stk.ExpiryDate < DATEADD(MONTH, 6, GETDATE()) THEN 'G'
		 ELSE 'W' END as Color,@docterName as Doctor,@department as Department,ps.DoctorId, @departmentId as DepartmentId
	
    from Tb_ProductInformation p
    JOIN Tb_StockDetails stk on p. ProductInformationId =stk.ProductInformationId
    JOIN Tb_StoreDetails sd on stk.StockId = sd.StockId 
    JOIN Tb_StoreDataList as SDL on SD.DepartmentStoreId = SDL.StoreId
    JOIN Tb_PharmacySaleDetails ps ON SD.DepartmentStoreId =ps.StoreId 
    JOIN Tb_PharmacySaleItemDetails psi on ps.PharmacySaleId =psi.PharmacySaleId
    WHERE psi.ProductInformationId = stk.ProductInformationId and psi.Batch =stk.BatchDes and ps.PharmacySaleId = @BillId_Dpv
    order by p.ProductName
    
    
	
	
	
END


