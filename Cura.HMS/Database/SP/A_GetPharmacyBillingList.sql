if OBJECT_ID(N'A_GetPharmacyBillingList',N'PROCEDURE') IS NOT NULL
DROP PROCEDURE A_GetPharmacyBillingList
GO

--[dbo].[A_GetPharmacyBillingList] 1,10,'',0,'',null
CREATE PROCEDURE [dbo].A_GetPharmacyBillingList @CurrentPageNo BIGINT = 1,
                                           @PageSize      BIGINT = 10,
                                           @Search        VARCHAR(100)='',
                                           @sortType      INT,
                                           @SortColumn    VARCHAR(100),
										   @userId		 INT = NULL
AS
BEGIN

	CREATE TABLE #filteredPharmacyBilling (rowId BIGINT,billingId BIGINT)
	DECLARE @whereClause VARCHAR(400)
	DECLARE @fromClause VARCHAR(MAX)
	DECLARE @orderByClause VARCHAR(MAX)
	DECLARE @query VARCHAR(MAX)
	DECLARE @maxRow int
	DECLARE @startIndex BIGINT
	DECLARE @totalRowQuery NVARCHAR(MAX)
	DECLARE @TotalRowCount INT


		SET @startIndex = ((@PageSize * @CurrentPageNo) - @PageSize) + 1
		SET @maxRow = (@startIndex + @PageSize) - 1
	
		SET @fromClause = '[dbo].[VW_PharmacyBill] ph'
		
		IF( isnull(@Search,'') <> '')
		BEGIN
			IF ISNULL(@userId,0) <> 0
				SET @whereClause = 'ph.patientName like''%' + REPLACE(@Search,' ','%') + '%''  AND ( ISNULL(''' + CAST(@userId AS NVARCHAR(20)) + ''',0)= 0 OR ph.CreatedBy = '''+ CAST(@userId AS NVARCHAR(10)) +''' )' 
			ELSE
				SET @whereClause = 'ph.patientName like''%' + REPLACE(@Search,' ','%') + '%'''
		END
		ELSE
		BEGIN

		IF ISNULL(@userId,0) <> 0
			SET @whereClause = '1=1 AND ( ISNULL(''' + CAST(@userId AS NVARCHAR(20)) + ''',0)= 0 OR ph.CreatedBy = '''+ CAST(@userId AS NVARCHAR(10)) +''' ) '
		ELSE
			SET @whereClause = '1=1'

		END

		SET @orderByClause = CASE
		                         WHEN @SortColumn = 'patientName' THEN CASE WHEN @sortType = 1 THEN 'patientName ASC' ELSE 'patientName DESC' END
								 WHEN @SortColumn = 'uhid' THEN CASE WHEN @sortType = 1 THEN 'uhid ASC' ELSE 'uhid DESC' END
								 WHEN @SortColumn = 'BillNo' THEN CASE WHEN @sortType = 1 THEN 'BillNo ASC' ELSE 'BillNo DESC' END
								 WHEN @SortColumn = 'Doctor' THEN CASE WHEN @sortType = 1 THEN 'Doctor ASC' ELSE 'Doctor DESC' END
								 WHEN @SortColumn = 'dept' THEN CASE WHEN @sortType = 1 THEN 'dept ASC' ELSE 'dept DESC' END
					         ELSE
						         CASE WHEN @sortType = 1 THEN '[pharmacySaleId] ASC' ELSE '[pharmacySaleId] DESC' END
	                         END		

		SET @totalRowQuery = 'SELECT @totalRowCount = COUNT(*) OVER()
				FROM  ' + @fromClause +
					' WHERE ' + @whereClause 

				PRINT @totalRowQuery
	    EXEC sp_executesql @totalRowQuery, N'@totalRowCount INT OUTPUT', @totalRowCount = @TotalRowCount OUTPUT


	
		SET @query = 'SELECT ROW_NUMBER() OVER(ORDER BY ' + @orderByClause + ') AS Id,
			 ph.pharmacySaleId
			FROM  ' + @fromClause +
					' WHERE ' + @whereClause + '  ORDER BY ' + @orderByClause
		 print @query
		SET ROWCOUNT @maxRow   

		INSERT INTO #filteredPharmacyBilling execute (@query)

		BEGIN

		   SET ROWCOUNT @PageSize

	SELECT #filteredPharmacyBilling.rowId as srno, pharmacySaleId, patientName, uhid, BillNo, dept, Docter AS doctor, ph.bReturn AS IsReturn
		   ,@TotalRowCount as TotalRowCount
    FROM   VW_PharmacyBill ph
		   INNER JOIN #filteredPharmacyBilling ON ph.pharmacySaleId = #filteredPharmacyBilling.billingId 

		   WHERE rowId >= @startIndex 
	END
		SET ROWCOUNT 0

	DROP TABLE #filteredPharmacyBilling 
END

GO


