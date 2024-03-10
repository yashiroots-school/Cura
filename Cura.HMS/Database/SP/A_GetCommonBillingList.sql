if OBJECT_ID(N'A_GetCommonBillingList',N'PROCEDURE') IS NOT NULL
DROP PROCEDURE A_GetCommonBillingList
GO

--[dbo].[A_GetCommonBillingList] 1,20,'',0,'','','','','',0,''
CREATE PROCEDURE [dbo].A_GetCommonBillingList @CurrentPageNo BIGINT = 1,
                                           @PageSize      BIGINT = 10,
                                           @Search        VARCHAR(100)='',
                                           @SearchType    INT = 0,
                                           --1 = Exact Search, 2 = All Wolrds, 3 = Any Word, 4 ShowAll
                                           @sortType      INT,
                                           @SortColumn    VARCHAR(100),
										   @startDate date=null,
										   @endDate date=null,
										   @departId int=null,
										   @patientType int =null,
										   @categoryId int =null
AS
BEGIN

	CREATE TABLE #filteredCommonBilling (rowId BIGINT,PatientRegistrationId BIGINT)
	DECLARE @whereClause VARCHAR(400)
	DECLARE @fromClause VARCHAR(MAX)
	DECLARE @orderByClause VARCHAR(MAX)
	DECLARE @query VARCHAR(MAX)
	DECLARE @maxRow int
	DECLARE @startIndex BIGINT
	DECLARE @totalRowQuery NVARCHAR(MAX)
	DECLARE @TotalRowCount INT
	if(@endDate is null or @endDate='')
	BEGIN
	SET @endDate=getdate()
	END
	
	SELECT t.* INTO #tbBillingData FROM(
	select tb.PatientRegistrationId,tb.CardNo,tb.Name ,SUM(totalAmount)totalAmount ,SUM(DueAmount) as DueAmount,SUM(DiscountAmount) as DiscountAmount,SUM(ReceivedAmount) as ReceivedAmount
    from VW_CommonBillingTableData t 
    JOIN Tb_PatientRegistration tb on t.PatientRegistrationId=tb.PatientRegistrationId
    WHERE 
   (isnull(@categoryId,'')=''  OR PatientType=isnull(@categoryId,PatientType) )AND
    ( (isnull(@startDate,'')='' or isnull(@endDate,'')=''  or CAST(Date as date) between @startDate and @endDate) 
        AND(isnull(@departId,'')='' or DepartmentId =isnull(@departId,DepartmentId)
        AND(isnull(@patientType,0)=0 OR (@patientType=1 and isactive=1) OR(@patientType=2 AND isactive=0) )
 
    ) )
   GROUP BY tb.PatientRegistrationId,tb.CardNo,tb.Name) t



		SET @startIndex = ((@PageSize * @CurrentPageNo) - @PageSize) + 1
		SET @maxRow = (@startIndex + @PageSize) - 1
	
		SET @fromClause = '#tbBillingData tb'
		
		IF( isnull(@Search,'') <> '')
		BEGIN
		SET @whereClause = 'tb.Name like''%' + REPLACE(@Search,' ','%') + '%'' ' 
		END
		ELSE
		BEGIN

		SET @whereClause = '1=1'

		END

		SET @orderByClause = CASE
		                         WHEN @SortColumn = 'Name' THEN CASE WHEN @sortType = 1 THEN 'Name ASC' ELSE 'Name DESC' END
								 WHEN @SortColumn = 'CardNo' THEN CASE WHEN @sortType = 1 THEN 'CardNo ASC' ELSE 'CardNo DESC' END
								 WHEN @SortColumn = 'TotalAmount' THEN CASE WHEN @sortType = 1 THEN 'totalAmount ASC' ELSE 'totalAmount DESC' END
								 WHEN @SortColumn = 'DueAmount' THEN CASE WHEN @sortType = 1 THEN 'DueAmount ASC' ELSE 'DueAmount DESC' END
								 WHEN @SortColumn = 'DiscountAmount' THEN CASE WHEN @sortType = 1 THEN 'DiscountAmount ASC' ELSE 'DiscountAmount DESC' END
								 WHEN @SortColumn = 'ReceivedAmount' THEN CASE WHEN @sortType = 1 THEN 'ReceivedAmount ASC' ELSE 'ReceivedAmount DESC' END
					         ELSE
						         CASE WHEN @sortType = 1 THEN '[PatientRegistrationId] ASC' ELSE '[PatientRegistrationId] DESC' END
	                         END		

		IF (@TotalRowCount IS NULL OR @TotalRowCount = 0)
		BEGIN
			
				SET @totalRowQuery = 'SELECT @totalRowCount = COUNT(*) OVER ()
				FROM  ' + @fromClause +
					' WHERE ' + @whereClause + '  ORDER BY ' + @orderByClause
				exec sp_executesql @totalRowQuery, N'@totalRowCount INT OUTPUT', @totalRowCount = @TotalRowCount OUTPUT
			
		END

	
		SET @query = 'SELECT ROW_NUMBER() OVER(ORDER BY ' + @orderByClause + ') AS Id,
			tb.PatientRegistrationId
			FROM  ' + @fromClause +
					' WHERE ' + @whereClause + '  ORDER BY ' + @orderByClause
		 print @query
		SET ROWCOUNT @maxRow   

		INSERT INTO #filteredCommonBilling execute (@query)

		BEGIN

		   SET ROWCOUNT @PageSize

	SELECT #filteredCommonBilling.rowId as Id,
	       #filteredCommonBilling.rowId as SrNo,
		   tb.PatientRegistrationId as PaitentId,
		   tb.Name,
		   tb.CardNo,
		   tb.TotalAmount,
		   tb.ReceivedAmount,
		   tb.DiscountAmount,
		   tb.DueAmount,
		   @TotalRowCount as TotalRowCount
    FROM   #tbBillingData tb
		   INNER JOIN #filteredCommonBilling ON tb.PatientRegistrationId = #filteredCommonBilling.PatientRegistrationId

		   WHERE rowId >= @startIndex 
	END
		SET ROWCOUNT 0

	DROP TABLE #filteredCommonBilling 
END

GO


