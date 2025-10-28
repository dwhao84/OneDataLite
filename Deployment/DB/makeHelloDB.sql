--Create table
CREATE TABLE Hello (
    Id int,
	Data varchar(128)
);

--Insert
insert into Hello values (1, 'hello HLCSchool')
insert into Hello values (2, 'hi HLCSchool')
insert into Hello values (3, 'welcome HLCSchool')

--Select
SELECT * FROM Hello

--Create SP
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE uspHello_GetById 
	@Id int,
	@OutMsg varchar(128) OUTPUT  
AS
BEGIN
	SET NOCOUNT ON;

	SELECT * FROM Hello WHERE id = @id

	IF @@ROWCOUNT = 0 BEGIN
		SET @OutMsg = 'No data Found!'
	END ELSE BEGIN
		SET @OutMsg = 'good and excellent'
	END

END
GO

--Exec SP
DECLARE @OutMsg varchar(128);
EXEC uspHello_GetById @id = 3, @OutMsg = @OutMsg OUTPUT
PRINT @OutMsg

