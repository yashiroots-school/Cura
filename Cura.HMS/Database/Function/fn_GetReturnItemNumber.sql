CREATE FUNCTION fn_GetReturnItemNumber()
RETURNS NVARCHAR(50) 
AS
BEGIN

	DECLARE @returnNumber  NVARCHAR(50),
			@lastReturnNumber NVARCHAR(50),
			@financialYear	 NVARCHAR(20);

			SELECT @financialYear = (CASE WHEN (MONTH(GETDATE())) <= 3 THEN convert(varchar(4), YEAR(GETDATE())-1) + '-' + convert(varchar(4), YEAR(GETDATE()))    
                        ELSE convert(varchar(4),YEAR(GETDATE()))+ '-' + convert(varchar(4),(YEAR(GETDATE()))+1)END) 

		SET @returnNumber = 'RI/' + @financialYear + '/'

		SELECT TOP 1 @lastReturnNumber = ReturnItemNo FROM Tb_PharmacySaleItemReturnDetails where ISNULL(ReturnItemNo,'')<>'' AND ReturnItemNo LIKE '%/%' ORDER BY PharmacySaleReturnId DESC

        IF ISNULL(@lastReturnNumber,'') <>''
		BEGIN
		    SELECT @lastReturnNumber = CASE
				WHEN @lastReturnNumber LIKE '%/%' THEN RIGHT(@lastReturnNumber, Charindex('/', Reverse(@lastReturnNumber)) - 1)

			END
			select @lastReturnNumber =CAST(CAST(@lastReturnNumber as int)+1 as NVARCHAR(50))
			
		END
		ELSE
		BEGIN
		    SET @lastReturnNumber = '1'
		END
		RETURN  @returnNumber +@lastReturnNumber
    
END
GO