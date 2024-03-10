
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetSalesReturnBillNo')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetSalesReturnBillNo

GO
CREATE  PROCEDURE SP_GetSalesReturnBillNo
@search nvarchar(max)
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @date datetime , @currentDate DATETIME, @search_DPV nvarchar(MAX) = @search
	SET @currentDate = GETDATE()
	SET @date = dateadd(DAY, -30,@currentDate)
	
	SELECT BillNo,PharmacySaleId, PatientRegistrationId
	FROM Tb_PharmacySaleDetails WHERE CreatedDate between @date and @currentDate and BillNo LIKE ''+@search_DPV+'%'
	
END
