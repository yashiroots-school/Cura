
GO

/****** Object:  UserDefinedTableType [dbo].[udtCommonBilling]    Script Date: 3/3/2024 5:52:57 AM ******/
CREATE TYPE [dbo].[udtCommonBilling] AS TABLE(
	ID INT,
	OrderId int,
	PatinetRegistrationId BIGINT,
	billType NVARCHAR(50),
	discountAmount FLOAT,
	dueamount FLOAT,
	receiveAmount FLOAT,
	totalAmount FLOAT
)
GO