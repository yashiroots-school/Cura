USE [HSM]
GO

/****** Object:  UserDefinedTableType [dbo].[udtBilling]    Script Date: 3/3/2024 5:52:57 AM ******/
CREATE TYPE [dbo].[udtBilling] AS TABLE(
	[productId] [BIGINT] NULL,
	[productName] [NVARCHAR](200) NULL,
	[expiryDate] [DATETIME] NULL,
	[batch] [NVARCHAR](200) NULL,
	[quantity] [INT] NULL,
	[saleUnit] [INT] NULL,
	[totalAmt] [FLOAT] NULL,
	[totalAmtWithGst] [FLOAT] NULL,
	[gstPercentage] [FLOAT] NULL,
	[gstAmt] [FLOAT] NULL
)
GO


