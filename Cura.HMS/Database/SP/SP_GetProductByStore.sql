IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetProductByStore')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetProductByStore
--SP_GetProductByStore 3

GO
CREATE  PROCEDURE SP_GetProductByStore 
@StoreId bigint
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @StoreId_Dpv bigint=@StoreId
	

	select SDL.StoreId,stk.ProductInformationId, stk.BatchDes,p.ProductName,sd.TransferQuantity,stk.ExpiryDate,
	CASE WHEN stk.ExpiryDate > GETDATE() AND  stk.ExpiryDate < DATEADD(MONTH, 3, GETDATE()) THEN 'red'
		 WHEN stk.ExpiryDate > DATEADD(MONTH, 3, GETDATE()) AND  stk.ExpiryDate < DATEADD(MONTH, 6, GETDATE()) THEN 'darkgreen'
		 ELSE 'black' END as Color
	
    from Tb_ProductInformation p
    JOIN Tb_StockDetails stk on p. ProductInformationId =stk.ProductInformationId
    JOIN Tb_StoreDetails sd on stk.StockId = sd.StockId
    JOIN Tb_StoreDataList as SDL on SD.DepartmentStoreId = SDL.StoreId
    WHERE SDL.StoreId = @StoreId_Dpv AND ISNULL(sd.TransferQuantity,0) > 0  AND CAST(stk.ExpiryDate AS DATETIME) > GETDATE()
    order by p.ProductName
    
    
	
	
	
END


