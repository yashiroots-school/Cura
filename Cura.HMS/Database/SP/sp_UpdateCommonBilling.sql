IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'sp_UpdateCommonBilling')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE sp_UpdateCommonBilling

GO

CREATE PROCEDURE sp_UpdateCommonBilling 
@patientRegistrationId BIGINT,
@isAdvanceAmount BIT,
@advanceAmount FLOAT,
@userid INT,
@paymentMode nvarchar(20),
@udtBillingData AS udtCommonBilling  READONLY
AS
BEGIN


	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	DECLARE @patientRegistrationId_DPV BIGINT = @patientRegistrationId

	 BEGIN TRY
     BEGIN TRANSACTION


	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,LastModifiedBy=@userid,LastModifiedDate=Getdate(),ReceivedDueDate=GETDATE(),
	PyamentMode = @paymentMode  
	FROM   Tb_PharmacySaleDetails t
	JOIN @udtBillingData ub on t.PharmacySaleId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='PharmacySaleDetails'

    UPDATE t SET ReceivedAmount=receiveAmount,  DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount, paymentMode = @paymentMode  FROM   Tb_EchoBill t
	JOIN @udtBillingData ub on t.EchoBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='EchoBill'

	UPDATE t SET ReceivedAmount=receiveAmount,  DueAmount=ub.dueamount,EditedUserId=@userid,ReceivedDueDate=GETDATE(), paymentMode = @paymentMode  FROM   Tb_LabBills t
	JOIN @udtBillingData ub on t.LabBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='LabBills'

	UPDATE t SET ReceivedAmount=receiveAmount,  DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount ,EditedUserId=@userid,ReceivedDueDate=GETDATE(), paymentMode = @paymentMode 
	FROM   Tb_XrayBill t
	JOIN @udtBillingData ub on t.XrayBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='XrayBill'

	UPDATE t SET ReceivedAmount=receiveAmount,  DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE() , paymentMode = @paymentMode 
	FROM   Tb_AmbulanceBill t
	JOIN @udtBillingData ub on t.AmbulanceBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='AmbulanceBill'

	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE() , paymentMode = @paymentMode 
	FROM   Tb_SonographyBill t
	JOIN @udtBillingData ub on t.SonographyBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='SonographyBill'

	UPDATE t SET TotalCharges=receiveAmount, TotalAmountDue=ub.dueamount, paymentMode = @paymentMode  FROM   Tb_InPatientBilling t
	JOIN @udtBillingData ub on t.InvoiceNo=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='InPatientBilling'

	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE() , paymentMode = @paymentMode 
	FROM   Tb_DentalBill t
	JOIN @udtBillingData ub on t.DentalBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='DentalBill'
	
	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE(), paymentMode = @paymentMode  
	FROM   Tb_MortuaryBill t
	JOIN @udtBillingData ub on t.MortuaryBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='MortuaryBill'
	
	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE()  , paymentMode = @paymentMode
	FROM   Tb_BloodBankBill t
	JOIN @udtBillingData ub on t.BloodBankBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='BloodBankBill'
	
	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE()  , paymentMode = @paymentMode
	FROM   Tb_PhysiotherapyBill t
	JOIN @udtBillingData ub on t.PhysiotherapyBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='PhysiotherapyBill'
	
	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE()  , paymentMode = @paymentMode
	FROM   Tb_OPDBill t
	JOIN @udtBillingData ub on t.OPDBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='OPDBill'
	
	UPDATE t SET ReceivedAmount=receiveAmount, DueAmount=ub.dueamount,DiscountAmount=ub.discountAmount,EditedUserId=@userid,ReceivedDueDate=GETDATE()  , paymentMode = @paymentMode
	FROM   Tb_EcgBill t
	JOIN @udtBillingData ub on t.EcgBillId=ub.Id AND ub.PatinetRegistrationId = PatientRegistrationId
	WHERE PatientRegistrationId = @patientRegistrationId_DPV and billType='EcgBill'
	
	IF @isAdvanceAmount = 1 
	BEGIN
	    	UPDATE dbo.Tb_AdvanceAmount SET Amount = Amount - ISNULL(@advanceAmount,0)  WHERE PatientRegistrationId = @patientRegistrationId_DPV 
	END
	SELECT 'Success' AS Message,  CAST('1' AS BIT) AS IsSuccess

COMMIT

	  END TRY

      BEGIN CATCH
          ROLLBACK
		   DECLARE @Message varchar(MAX) = ERROR_MESSAGE(),@Severity int = ERROR_SEVERITY(), @State smallint = ERROR_STATE();
					RAISERROR (@Message, @Severity, @State)
			SELECT @Message AS Message , CAST('0' AS BIT) AS IsSuccess
      END CATCH

 END