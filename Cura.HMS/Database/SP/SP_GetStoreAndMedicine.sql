--SP_GetStoreAndMedicine 67
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetStoreAndMedicine')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetStoreAndMedicine

GO
CREATE  PROCEDURE SP_GetStoreAndMedicine
@userID bigint
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @userID_Dpv bigint=@userID
	
	select SDL.StoreId,SDL.StoreDataName,SDL.LicenceNumber, stk.ProductInformationId, stk.BatchDes,p.ProductName,sd.TransferQuantity,stk.ExpiryDate,
	CASE WHEN stk.ExpiryDate > GETDATE() AND  stk.ExpiryDate < DATEADD(MONTH, 3, GETDATE()) THEN 'red'
		 WHEN stk.ExpiryDate > DATEADD(MONTH, 3, GETDATE()) AND  stk.ExpiryDate < DATEADD(MONTH, 6, GETDATE()) THEN 'darkgreen'
		 ELSE 'black' END as Color
	
    from Tb_StoreDetails as  SD JOIN  
    Tb_StoreDataList as SDL on SD.DepartmentStoreId = SDL.StoreId
    JOIN Tb_StockDetails stk on stk.StockId = sd.StockId
    JOIN Tb_ProductInformation p on p. ProductInformationId =stk.ProductInformationId
    where EXISTS(select top 1 1 FROM AspNetUsers u 
    JOIN AspNetUserRoles ur on u.Id = ur.UserId
    JOIN AspNetRoles r on r.Id =ur.RoleId
    JOIN Tb_Staff st on st.StaffId=u.StaffId
    JOIN Tb_DepartmentConfigure dept on dept.StaffId = st.StaffId
    WHERE u.Id=@userID_Dpv and(r.Name='SuperAdmin' OR r.Name='Admin' OR dept.Department =SDL.StoreDataName) 
    ) AND  isnull(SD.TransferQuantity,0)<>0
    order by p.ProductName
	
	
	
END


