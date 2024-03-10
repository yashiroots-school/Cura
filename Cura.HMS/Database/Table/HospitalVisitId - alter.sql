ALTER TABLE dbo.Tb_InPatientBilling
ADD HospitalVisitId BIGINT NULL
GO
ALTER TABLE dbo.Tb_PharmacySaleDetails
ADD HospitalVisitId BIGINT NULL
GO
