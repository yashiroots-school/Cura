IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_CREATESALERETURNPharmacy')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_CREATESALERETURNPharmacy

Go
CREATE PROCEDURE SP_CREATESALERETURNPharmacy
    @udtBillingData AS udtBilling READONLY,
    @patientRegistrationId BIGINT,
    @registrationNumber NVARCHAR(100),
    @isReturnBill BIT,
    @billNumber NVARCHAR(100),
    @billId BIGINT,
    @storeId INT,
    @departmentId INT,
    @isAdvanceAmount BIT,
    @advanceAmount FLOAT,
    @doctorId INT,
    @discountAmount FLOAT,
    @receivedAmount FLOAT,
    @userid BIGINT,
	@paymentMode NVARCHAR(20),
	@dueAmount FLOAT 
AS
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	 BEGIN TRY
     BEGIN TRANSACTION

    DECLARE @pharmacyId      BIGINT,
            @saleStoreID     INT,
            @totalAmt        FLOAT,
            @totalAmtWithGst FLOAT,
            @gstAmt          FLOAT,
            @quantity        INT,
			@StartOfMonth	 DATETIME,
			@monthBillCount  INT,
			@HospitalVisitId BIGINT;


	SELECT TOP (1) @HospitalVisitId = Id FROM dbo.Tb_HospitalVisit WHERE PatientRegistrationId = @patientRegistrationId ORDER BY Date DESC
	SET @StartOfMonth = DATEADD(month, DATEDIFF(month, 0, getdate()), 0)
    SELECT @totalAmt = SUM(totalAmt),
           @totalAmtWithGst = SUM(totalAmtWithGst),
           @gstAmt = SUM(gstAmt),
           @quantity = SUM(quantity)
      FROM @udtBillingData;

    IF (ISNULL(@isReturnBill, 0) = 0)
    BEGIN
        INSERT INTO Tb_PharmacySaleDetails (PatientRegistrationId, PatientName, CardNo, Age, Sex, Address, Company, Insurance, PolicyNumber, BillNo, TotalAmount, DiscountAmount, GSTAmount,
                                            GrandTotal,ReceivedAmount,DueAmount,CreatedBy, CreatedDate, DepartmentId, ReceivedDueAmount,ReceivedDueDate, DoctorId, PatientType, storeId, PyamentMode, HospitalVisitId)
     SELECT pt.PatientRegistrationId, pt.Name, CardNo, Age, Sex, Address, CompanyName, Institution, PolicyNumber, '', @totalAmt, @discountAmount, @gstAmt, 
											@totalAmtWithGst, @receivedAmount, @dueAmount, @userid, GETDATE(), @departmentId, 0, NULL, @doctorId, pt.InPatient, @storeId, @paymentMode, @HospitalVisitId
          FROM      Tb_PatientRegistration pt
          LEFT JOIN (   SELECT isActive,
                               PatientRegistrationId
                          FROM Tb_AdmitPatient
                         GROUP BY isActive,
                                  PatientRegistrationId) at
            ON pt.PatientRegistrationId = at.PatientRegistrationId
         WHERE      pt.PatientRegistrationId = @patientRegistrationId;

        SELECT @pharmacyId = SCOPE_IDENTITY();

        SELECT @monthBillCount=count(1)+1 from Tb_PharmacySaleDetails where CreatedDate>@StartOfMonth AND PharmacySaleId<@pharmacyId
		UPDATE Tb_PharmacySaleDetails set BillNo='PH-'+ CAST(MONTH(GetDate()) AS NVARCHAR(10))+'-'+CAST(YEAR(GETDATE()) AS NVARCHAR(10))+'-'+cast(@monthBillCount as nvarchar(10)) where PharmacySaleId=@pharmacyId

      INSERT INTO Tb_PharmacySaleItemDetails(PharmacySaleId, ProductInformationId, ProductName, SalePrice, Quantity, GST, SGST, CGST, Amount, TaxwithAmount, Batch)
	  SELECT @pharmacyId, productId, productName, totalAmt / quantity, quantity, GST, SGST, CGST, totalAmt, totalAmtWithGst, batch
          FROM @udtBillingData i
          JOIN Tb_StockDetails sd
            ON i.productId = sd.ProductInformationId
           AND i.batch     = sd.BatchDes;

        UPDATE t
           SET TransferQuantity = TransferQuantity - ISNULL(quantity, 0)
          FROM Tb_StoreDetails t
          JOIN @udtBillingData tb
            ON t.BatchDes             = tb.batch
           AND t.ProductInformationId = tb.productId
         WHERE t.DepartmentStoreId = @storeId;

    END;
    ELSE
    BEGIN

		

       INSERT INTO Tb_PharmacySaleReturnDetails(PatientRegistrationId, PatientName, CardNo, Age, Sex, Address, Company, Insurance, PolicyNumber, BillNo, TotalAmount, DiscountAmount, GSTAmount,
												GrandTotal, ReceivedAmount, DueAmount, CreatedBy, CreatedDate, DepartmentId, PatientType, DoctorId, PyamentMode)
	   SELECT PatientRegistrationId, PatientName, CardNo, Age, Sex, Address, Company, Insurance, PolicyNumber, BillNo, @totalAmt, @discountAmount, @gstAmt, 
												@totalAmtWithGst, @receivedAmount, @dueAmount, @userid, GETDATE(), @departmentId, PatientType, @doctorId, @paymentMode
          FROM Tb_PharmacySaleDetails
         WHERE PharmacySaleId = @billId;
        SELECT @pharmacyId = SCOPE_IDENTITY();

       INSERT INTO Tb_PharmacySaleItemReturnDetails(PharmacySaleReturnId, ProductInformationId, ProductName, SalePrice, Quantity, GST, SGST, CGST, Amount, TaxwithAmount, Batch, ReturnItemNo)
	   SELECT @pharmacyId, productId, productName, totalAmt / quantity, quantity, GST, SGST, CGST, totalAmt, totalAmtWithGst, batch, 
	   DBO.fn_GetReturnItemNumber()
          FROM @udtBillingData i
          JOIN Tb_StockDetails sd
            ON i.productId = sd.ProductInformationId
           AND i.batch     = sd.BatchDes;

        UPDATE t
           SET TransferQuantity = TransferQuantity + ISNULL(quantity, 0)
          FROM Tb_StoreDetails t
          JOIN @udtBillingData tb
            ON t.BatchDes             = tb.batch
           AND t.ProductInformationId = tb.productId
         WHERE t.DepartmentStoreId = @storeId;

        SELECT @saleStoreID = storeId
          FROM Tb_PharmacySaleDetails
         WHERE PharmacySaleId = @billId;

        INSERT INTO Tb_StoreDetails(StoreName, StoreNo, StockId, PurchaseOrderItemId, ProductInformationId, BatchDes, IsMultiBatch, BatchStock, ExpiryDate, SalePrice, MRP, SaleUnit, 
								   PurchasePrice, PurchaseUnit, GRNNumber, LastSupplier, SupplyInformationId, LastReceivedDate, LastSoldDate, OfferDes, RetailPrice, Tanar, Margin, 
								   IsLocked, ItemCost, ExciseDuty, MarginOnCost, MarginOnSale, MarginWithoutFreeCost, MarginWithoutFreeOnSale, InvoiceDate, InvoiceNumber, Offer, UOM, 
								   BatchLock, GST, SGST, CGST, StoreType, CreatedDate, CreatedBy, LastModifiedDate, LastModifiedBy, TransferQuantity, DepartmentId, 
								   DepartmentStoreId, StorePositionId)
		SELECT StoreName, StoreNo, StockId, PurchaseOrderItemId, ProductInformationId, BatchDes, IsMultiBatch, BatchStock, t.ExpiryDate, SalePrice, MRP, t.SaleUnit, 
			PurchasePrice, PurchaseUnit, GRNNumber, LastSupplier, SupplyInformationId, LastReceivedDate, LastSoldDate, OfferDes, RetailPrice, Tanar, Margin, 
			IsLocked, ItemCost, ExciseDuty, MarginOnCost, MarginOnSale, MarginWithoutFreeCost, MarginWithoutFreeOnSale, InvoiceDate, InvoiceNumber, Offer, UOM, 
			BatchLock, GST, SGST, CGST, StoreType, CreatedDate, CreatedBy, LastModifiedDate, LastModifiedBy, ISNULL(quantity, 0), DepartmentId, @storeId, StorePositionId
          FROM Tb_StoreDetails t
          JOIN @udtBillingData tb
            ON t.BatchDes             = tb.batch
           AND t.ProductInformationId = tb.productId
         WHERE NOT EXISTS (   SELECT TOP 1 1
                                FROM Tb_StoreDetails t1
                                JOIN @udtBillingData tb1
                                  ON t.BatchDes             = tb.batch
                                 AND t.ProductInformationId = tb.productId
                               WHERE t.DepartmentStoreId = @storeId
                                 AND t.StoreId = t1.StoreId)
           AND t.StoreId = @saleStoreID;


    END;

	SELECT 'Success' AS Message , CAST('1' AS BIT) AS IsSuccess, @pharmacyId as billid, @isReturnBill as isRetrun

	COMMIT

	  END TRY

      BEGIN CATCH
          ROLLBACK
		   DECLARE @Message varchar(MAX) = ERROR_MESSAGE(),@Severity int = ERROR_SEVERITY(), @State smallint = ERROR_STATE();
					RAISERROR (@Message, @Severity, @State)
			SELECT @Message AS Message , CAST('0' AS BIT) AS IsSuccess
      END CATCH
END;