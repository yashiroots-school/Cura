
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetCommonBilingReport')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetCommonBilingReport

GO
CREATE  PROCEDURE SP_GetCommonBilingReport
@patientRegistrationId BIGINT
As
BEGIN

	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	DECLARE @patientRegistrationId_DPV BIGINT = @patientRegistrationId

	DECLARE @commonBillData AS TABLE(BillNo NVARCHAR(200), CreatedDate DATETIME, Id BIGINT, PatientName NVARCHAR(500), ReceivedAmount DECIMAL(18,2),
									TotalAmount DECIMAL(18,2), DueAmount DECIMAL(18,2), DiscountAmount DECIMAL(18,2), GrandTotal DECIMAL(18,2), BillingItemEnum INT, visitNumber BIGINT)

	--echo
	INSERT INTO @commonBillData
	SELECT eBill.BillNo, eBill.BillDate, eBill.EchoBillId, p.Name AS PatientName, eBill.ReceivedAmount, ISNULL(eBill.TotalAmount,0) , eBill.DueAmount, eBill.DiscountAmount, eBill.GrandTotalAmount,2, hp.Id
	FROM dbo.Tb_EchoBill AS eBill JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = eBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND eBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE    eBill.PatientRegistrationId = @patientRegistrationId_DPV AND ISNULL(eBill.DueAmount,0) = 0
	--lab
	INSERT INTO @commonBillData
	SELECT labBill.BillNumber, labBill.BillDate, labBill.LabBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, 0, TotalAmount,3, hp.Id FROM dbo.Tb_LabBills  AS labBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = labBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND labBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE   labBill.PatientRegistrationId = @patientRegistrationId_DPV AND ISNULL(DueAmount,0) = 0

	--xray
	INSERT INTO @commonBillData
	SELECT xbill.BillNo, xbill.BillDate, xbill.XrayBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,4, hp.Id FROM dbo.Tb_XrayBill AS xbill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = xbill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND xbill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE  ISNULL(DueAmount,0) = 0 AND  xbill.PatientRegistrationId = @patientRegistrationId_DPV  
	

	--ambulance
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate, AmbulanceBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,5, hp.Id FROM dbo.Tb_AmbulanceBill AS abill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = abill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND abill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE  abill.PatientRegistrationId = @patientRegistrationId_DPV AND ISNULL(DueAmount,0) = 0

	--sono
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate, SonographyBillId,  p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,6, hp.Id FROM dbo.Tb_SonographyBill  AS sono
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = sono.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND sono.PatientRegistrationId = hp.PatientRegistrationId
	WHERE  sono.PatientRegistrationId = @patientRegistrationId_DPV
	AND ISNULL(DueAmount,0) = 0
	
	--patientbill
	INSERT INTO @commonBillData
	SELECT InvoiceNo, BillDate,InvoiceNo, p.Name AS PatientName, TotalCharges, TotalCharges, TotalAmountDue, 0, TotalCharges,7, hp.Id FROM dbo.Tb_InPatientBilling AS pBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = pBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND pBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE pBill.PatientRegistrationId = @patientRegistrationId_DPV 
	AND ISNULL(TotalAmountDue,0) = 0

--Tb_DentalBill
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate,DentalBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,8, hp.Id FROM dbo.Tb_DentalBill AS pBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = pBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND pBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE pBill.PatientRegistrationId = @patientRegistrationId_DPV 
	AND ISNULL(DueAmount,0) = 0
	
	
	--Tb_MortuaryBill
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate,MortuaryBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,9, hp.Id FROM dbo.Tb_MortuaryBill AS pBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = pBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND pBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE pBill.PatientRegistrationId = @patientRegistrationId_DPV 
	AND ISNULL(DueAmount,0) = 0
	
		--patientbill
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate,BloodBankBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,10, hp.Id FROM dbo.Tb_BloodBankBill AS pBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = pBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND pBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE pBill.PatientRegistrationId = @patientRegistrationId_DPV 
	AND ISNULL(DueAmount,0) = 0
	
			--Tb_PhysiotherapyBill
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate,PhysiotherapyBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,11, hp.Id FROM dbo.Tb_PhysiotherapyBill AS pBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = pBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND pBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE pBill.PatientRegistrationId = @patientRegistrationId_DPV 
	AND ISNULL(DueAmount,0) = 0
	
		
			--Tb_OPDBill
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate,OPDBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,12, hp.Id FROM dbo.Tb_OPDBill AS pBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = pBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND pBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE pBill.PatientRegistrationId = @patientRegistrationId_DPV 
	AND ISNULL(DueAmount,0) = 0
	
			--Tb_EcgBill
	INSERT INTO @commonBillData
	SELECT BillNo, BillDate,EcgBillId, p.Name AS PatientName, ReceivedAmount, TotalAmount, DueAmount, DiscountAmount, GrandTotalAmount,12, hp.Id FROM dbo.Tb_EcgBill AS pBill
	JOIN dbo.Tb_PatientRegistration AS P ON P.PatientRegistrationId = pBill.PatientRegistrationId
	JOIN dbo.Tb_HospitalVisit AS hp ON hp.Id = HospitalVisitId AND pBill.PatientRegistrationId = hp.PatientRegistrationId
	WHERE pBill.PatientRegistrationId = @patientRegistrationId_DPV 
	AND ISNULL(DueAmount,0) = 0
	
	
	
	
	SELECT * FROM (SELECT ROW_NUMBER() OVER(ORDER BY CreatedDate DESC) AS SrNo ,* FROM @commonBillData)  AS CommonBillData ORDER BY CreatedDate DESC

END

 