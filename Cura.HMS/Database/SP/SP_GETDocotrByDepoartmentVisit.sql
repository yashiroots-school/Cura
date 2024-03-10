
--SP_GETDocotrByDepoartmentVisit 185,75739

IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GETDocotrByDepoartmentVisit')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GETDocotrByDepoartmentVisit

GO
CREATE  PROCEDURE SP_GETDocotrByDepoartmentVisit
@department int,@patientId bigint
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @department_DPV int=@department,@patientId_DPV bigint=@patientId


SELECT top 1 DoctorId doctorId,Doctor doctorName,[Date]  visitDate,Id,DepartmentId,PatientRegistrationId FROM Tb_HospitalVisit
where PatientRegistrationId =@patientId_DPV and DepartmentId=@department_DPV
ORDER BY [Date]  DESC


END