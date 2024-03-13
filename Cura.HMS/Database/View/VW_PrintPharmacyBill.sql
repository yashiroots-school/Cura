
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'VW_PrintPharmacyBill')
                    AND type IN ( N'V') ) 
DROP View VW_PrintPharmacyBill

Go
CREATE View VW_PrintPharmacyBill    
AS    
SELECT PharmacySaleId as pharmacySaleId,PatientName as patientName,p.CardNo as uhid,BillNo as BillNo,CAST('0' as bit) bReturn, (    
    SELECT top 1 Doctor    
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleDetails ps     
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DoctorId=hv.DoctorId and ps.PharmacySaleId = p.PharmacySaleId     
   --and cast(ps.Createddate as date) =Cast(hv.Date as Date)    
   )    
    Order by hv.Id desc) as Doctor,(    
    SELECT top 1 Department    
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleDetails ps     
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DepartmentId=hv.DepartmentId and ps.PharmacySaleId = p.PharmacySaleId --and cast(ps.Createddate as date) =Cast(hv.Date as Date)    
   )    
    Order by hv.Id desc) as dept ,p.PatientRegistrationId,p.DepartmentId,p.DoctorId,prr.ContactNumber,AdmissionDate,TotalAmount ,
	(select top 1 case when isActive=1 then 'In Patient' ELSE 'Out Patient' END as PatientType  from Tb_AdmitPatient
	WHERE PatientRegistrationId=prr.PatientRegistrationId order by id desc) as PatientType,u.UserName,p.CreatedDate
	
	from Tb_PharmacySaleDetails p    
 JOIN Tb_PatientRegistration prr on p.PatientRegistrationId =prr.PatientRegistrationId 
 LEFT JOIN AspNetUsers u on u.Id=p.CreatedBy
Union    
Select PharmacySaleReturnId as pharmacySaleId,PatientName as patientName,pr.CardNo,BillNo as BillNo,CAST('1' as bit) bReturn,(    
    SELECT top 1 Doctor    
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleReturnDetails ps     
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DoctorId=hv.DoctorId and ps.PharmacySaleReturnId = pr.PharmacySaleReturnId --and cast(ps.Createddate as date) =Cast(hv.Date as Date)  
   )    
    Order by hv.Id desc) as Doctor,(    
    SELECT top 1 Department    
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleReturnDetails ps     
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DepartmentId=hv.DepartmentId and ps.PharmacySaleReturnId = pr.PharmacySaleReturnId --and cast(ps.Createddate as date) =Cast(hv.Date as Date)  
   )    
    Order by hv.Id desc) as dept,pr.PatientRegistrationId,pr.DepartmentId,pr.DoctorId,prr.ContactNumber,AdmissionDate,TotalAmount,
	(select top 1 case when isActive=1 then 'In Patient' ELSE 'Out Patient' END as PatientType  from Tb_AdmitPatient
	WHERE PatientRegistrationId=prr.PatientRegistrationId order by id desc) as PatientType,u.UserName,pr.CreatedDate from Tb_PharmacySaleReturnDetails pr    
 JOIN Tb_PatientRegistration prr on pr.PatientRegistrationId =prr.PatientRegistrationId 
 LEFT JOIN AspNetUsers u on u.Id=pr.CreatedBy