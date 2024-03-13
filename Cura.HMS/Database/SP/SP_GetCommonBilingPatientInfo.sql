
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetCommonBilingPatientInfo')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetCommonBilingPatientInfo

GO
CREATE  PROCEDURE SP_GetCommonBilingPatientInfo
@patientRegistrationId BIGINT
As
BEGIN

	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	select PatientRegistrationId, Name, ContactNumber, DataListItem as PatientType, CardNo, Address, City, State, Village, Country, ContactNumber
	from Tb_PatientRegistration 
	LEFT JOIN dbo.Tb_DataListItem ON DataListItemId = PatientType
	where PatientRegistrationId = @patientRegistrationId
END


