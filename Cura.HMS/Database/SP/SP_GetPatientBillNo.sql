-- SP_GetPatientBillNo 'PMH/2023-2024/3'
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetPatientBillNo')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetPatientBillNo

GO
CREATE  PROCEDURE SP_GetPatientBillNo
@PatientRegistrationId bigint
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @date datetime , @currentDate DATETIME, @PatientRegistrationId_DPV bigint = @PatientRegistrationId
	
	SET @currentDate = GETDATE()
	SET @date = dateadd(DAY, -30,@currentDate)
	
	SELECT BillNo,PharmacySaleId, PatientRegistrationId
	FROM Tb_PharmacySaleDetails WHERE CreatedDate between @date and @currentDate and 
	PatientRegistrationId = @PatientRegistrationId_DPV 
	
END
