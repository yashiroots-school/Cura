CREATE View VW_CommonBillingTableData
AS    
select t.PatientRegistrationId,Sum(TotalAmount) as totalAmount,Sum(ReceivedAmount) as ReceivedAmount,sum(DueAmount) as DueAmount,SUM(DiscountAmount) as DiscountAmount,HospitalVisitId,'p' as tableLookup,h.Date,h.DepartmentId,h.IsActive from Tb_PharmacySaleDetails t
LEFT JOIN Tb_HospitalVisit h on t.HospitalVisitId = h.Id
where TotalAmount >ReceivedAmount
GROUP BY t.PatientRegistrationId,HospitalVisitId,h.Date,h.DepartmentId,h.IsActive
UNION 
select t.PatientRegistrationId,Sum(TotalAmount) as totalAmount,Sum(ReceivedAmount) as ReceivedAmount,sum(DueAmount) as DueAmount,SUM(DiscountAmount) as DiscountAmount,HospitalVisitId,'e' as tableLookup,h.Date,h.DepartmentId,h.IsActive
from Tb_EchoBill t
LEFT JOIN Tb_HospitalVisit h on t.HospitalVisitId = h.Id
where TotalAmount >ReceivedAmount
GROUP BY t.PatientRegistrationId,HospitalVisitId,h.Date,h.DepartmentId,h.IsActive
UNION 
select t.PatientRegistrationId,Sum(TotalAmount) as totalAmount,Sum(ReceivedAmount) as ReceivedAmount,sum(DueAmount) as DueAmount,0 as DiscountAmount,HospitalVisitId,'l' as tableLookup,h.Date,h.DepartmentId,h.IsActive
from Tb_LabBills t
LEFT JOIN Tb_HospitalVisit h on t.HospitalVisitId = h.Id
where TotalAmount >ReceivedAmount
GROUP BY t.PatientRegistrationId,HospitalVisitId,h.Date,h.DepartmentId,h.IsActive
UNION 
select t.PatientRegistrationId,Sum(TotalAmount) as totalAmount,Sum(ReceivedAmount) as ReceivedAmount,sum(DueAmount) as DueAmount,0 as DiscountAmount,HospitalVisitId,'x' as tableLookup,h.Date,h.DepartmentId,h.IsActive 
from Tb_XrayBill t
LEFT JOIN Tb_HospitalVisit h on t.HospitalVisitId = h.Id
where TotalAmount >ReceivedAmount
GROUP BY t.PatientRegistrationId,HospitalVisitId,h.Date,h.DepartmentId,h.IsActive
UNION 
select t.PatientRegistrationId,Sum(TotalAmount) as totalAmount,Sum(ReceivedAmount) as ReceivedAmount,sum(DueAmount) as DueAmount,0 as DiscountAmount,HospitalVisitId,'a',h.Date,h.DepartmentId,h.IsActive as tableLookup
from Tb_AmbulanceBill t 
LEFT JOIN Tb_HospitalVisit h on t.HospitalVisitId = h.Id
where TotalAmount >ReceivedAmount
GROUP BY t.PatientRegistrationId,HospitalVisitId,h.Date,h.DepartmentId,h.IsActive
UNION 
select t.PatientRegistrationId,Sum(TotalAmount) as totalAmount,Sum(ReceivedAmount) as ReceivedAmount,sum(DueAmount) as DueAmount,0 as DiscountAmount,HospitalVisitId,'s',h.Date,h.DepartmentId,h.IsActive  as tableLookup 
from Tb_SonographyBill t
LEFT JOIN Tb_HospitalVisit h on t.HospitalVisitId = h.Id
where TotalAmount >ReceivedAmount
GROUP BY t.PatientRegistrationId,HospitalVisitId,h.Date,h.DepartmentId,h.IsActive
UNION 
select t.PatientRegistrationId,SUM(TotalCharges) as totalAmount,SUM(TotalCharges) as ReceivedAmount,SUM(TotalAmountDue)  as DueAmount ,0 as DiscountAmount,HospitalVisitId,'i' as tableLookup ,h.Date,h.DepartmentId,h.IsActive
from Tb_InPatientBilling t
LEFT JOIN Tb_HospitalVisit h on t.HospitalVisitId = h.Id
where TotalAmountDue<>0
GROUP BY t.PatientRegistrationId,HospitalVisitId,h.Date,h.DepartmentId,h.IsActive