
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'VW_PharmacyBill')
                    AND type IN ( N'V') ) 
DROP View VW_PharmacyBill

Go
CREATE View VW_PharmacyBill
AS
SELECT PharmacySaleId as pharmacySaleId,PatientName as patientName,CardNo as uhid,BillNo as BillNo,CAST('0' as bit) bReturn, p.CreatedBy, (
    SELECT top 1 Doctor
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleDetails ps 
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DoctorId=hv.DoctorId and ps.PharmacySaleId = p.PharmacySaleId)
    Order by hv.Id desc) as Docter,(
    SELECT top 1 Department
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleDetails ps 
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DoctorId=hv.DoctorId and ps.PharmacySaleId = p.PharmacySaleId)
    Order by hv.Id desc) as dept  from Tb_PharmacySaleDetails p
Union
Select PharmacySaleReturnId as pharmacySaleId,PatientName as patientName,CardNo,BillNo as BillNo,CAST('1' as bit) bReturn, pr.CreatedBy,(
    SELECT top 1 Doctor
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleReturnDetails ps 
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DoctorId=hv.DoctorId and ps.PharmacySaleReturnId = pr.PharmacySaleReturnId)
    Order by hv.Id desc) as Docter,(
    SELECT top 1 Department
   from Tb_HospitalVisit hv WHERE exists(select top 1 1 from Tb_PharmacySaleReturnDetails ps 
   where ps.PatientRegistrationId=hv.PatientRegistrationId and ps.DoctorId=hv.DoctorId and ps.PharmacySaleReturnId = pr.PharmacySaleReturnId)
    Order by hv.Id desc) as dept from Tb_PharmacySaleReturnDetails pr
