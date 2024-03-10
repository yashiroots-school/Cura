IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_UpdateStockQuantity')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_UpdateStockQuantity

GO
CREATE  PROCEDURE SP_UpdateStockQuantity
@stockPositionId int,
@productInformationId bigint,
@quantity int
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @stockPositionId_DPV int = @stockPositionId, @productInformationId_DPV bigint= @productInformationId, @quantity_DPV int =@quantity 
	
	UPDATE Tb_StockDetails SET BatchStock = @quantity_DPV
	WHERE StockPositionId = @stockPositionId_DPV AND ProductInformationId = @productInformationId_DPV
	
END