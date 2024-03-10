IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GETPatientDetailsByCardNo')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GETPatientDetailsByCardNo

--SP_GETPatientDetailsByCardNo 'PMH/2023-2024/3'
GO
CREATE  PROCEDURE SP_GETPatientDetailsByCardNo
@cardNo nvarchar(100)
As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	DECLARE @cardNo_Dpv  nvarchar(100)=@cardNo



select pt.Name,pt.PatientRegistrationId,Title,CareOf,CardNo,ISNULL(Surname,'')Surname,Age,ISNULL(ContactNumber,'') ContactNumber,Sex, Address,
AadhaarNumber,Case WHEN at.isActive=1 then 'In Patient' ELSE 'Out Patient' END as PatientType,DataListItem as PatientCategory,CompanyName,Institution,PolicyNumber,
ISNULL(AdvanceAmountBalance,0)AdvAmount INTO #t
from Tb_PatientRegistration pt
LEFT JOIN(select  isActive,PatientRegistrationId from Tb_AdmitPatient
GROUP BY isActive,PatientRegistrationId) at on pt.PatientRegistrationId=at.PatientRegistrationId
LEFT JOIN Tb_DataListItem dl on dl.DataListItemId = pt.PatientType
WHERE CardNo=@cardNo_Dpv
ORDER BY pt.PatientRegistrationId desc


select p.*,Department,DATEDIFF(DAY,ISNULL([Date],GETDATE()),GETDATE()) as totalDays,[Date] lastVisit,DoctorId,DepartmentId,hv.Doctor,

(select top 1 ReturnAmount from Tb_ConsultancyBill cb where cb.PatientRegistrationId =p.PatientRegistrationId) as lastReturnAmt
 from  #t p
LEFT JOIN Tb_HospitalVisit hv on p.PatientRegistrationId = hv.PatientRegistrationId


drop table #t

END