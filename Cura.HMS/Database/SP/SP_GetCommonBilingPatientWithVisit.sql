

IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetCommonBilingPatientWithVisit')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetCommonBilingPatientWithVisit

GO
CREATE  PROCEDURE SP_GetCommonBilingPatientWithVisit
@patientRegistrationId BIGINT
As
BEGIN
 
		SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
		DECLARE @patientRegistrationId_DPV BIGINT = @patientRegistrationId

		SELECT * FROM  (SELECT TokenNo, Id  FROM Tb_PatientRegistration AS pr JOIN Tb_HospitalVisit AS hp ON hp.PatientRegistrationId = pr.PatientRegistrationId WHERE 
		 pr.PatientRegistrationId = @patientRegistrationId_DPV) AS PatientVisitToken

	 	SELECT * FROM( SELECT Name,Advance.Amount as AdvanceAmount,CardNo,Case WHEN at.isActive=1 then 'In Patient' ELSE 'Out Patient' END as PatientType, at.PatientRegistrationId FROM Tb_PatientRegistration pt
	    LEFT JOIN(select top 1 isActive,PatientRegistrationId from Tb_AdmitPatient
               ORDER by id desc) at on pt.PatientRegistrationId=at.PatientRegistrationId 
		LEFT JOIN (SELECT TOP 1 AdvanceAmountID, Amount, PatientRegistrationId FROM dbo.Tb_AdvanceAmount WHERE PatientRegistrationId = @patientRegistrationId) AS Advance
		ON Advance.PatientRegistrationId = pt.PatientRegistrationId
	    WHERE pt.PatientRegistrationId=@patientRegistrationId_DPV) AS PatientDetails

END