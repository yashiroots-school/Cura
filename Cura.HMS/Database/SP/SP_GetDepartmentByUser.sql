
IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'SP_GetDepartmentByUser')
                    AND type IN ( N'P', N'PC' ) ) 
DROP PROCEDURE SP_GetDepartmentByUser
--SP_GetDepartmentByUser 

GO
CREATE  PROCEDURE SP_GetDepartmentByUser

As
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
	
	 select dli.DataListItemId  as DeptId, DataListItem as DeptName  from  Tb_DataList as dl JOIN
	 Tb_DataListItem as dli  on dl.DataListId = dli.DataListId
	 where DataListName = 'Department' order by dli.DataListItem asc
	 
	----DECLARE @userID_Dpv bigint=@userID,@userRole nvarchar(100)
	
	----SELECT @userRole = (select r.Name from  AspNetRoles r
	----JOIN AspNetUserRoles ur on r.Id =ur.RoleId
	----JOIN AspNetUsers u  on u.Id = ur.UserId
	---- WHERE u.Id=@userID_Dpv )
	
	----SELECT  IdNumber as DeptId, Department as DeptName, Name as DoctorName   FROM Tb_DepartmentConfigure dept
	----WHERE  (@userRole='SuperAdmin' OR @userRole='Admin'  OR EXISTS(select top 1 1 FROM AspNetUsers u 
 ----   JOIN Tb_Staff st on st.StaffId=u.StaffId
 ----   WHERE u.Id=@userID_Dpv and dept.StaffId = st.StaffId ))
	
	
END


