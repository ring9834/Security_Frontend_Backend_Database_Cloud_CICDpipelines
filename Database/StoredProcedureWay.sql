-- The stored procedures use parameters (@Email, @Name), ensuring input is treated as data
-- The SQL code is predefined and doesn’t dynamically incorporate user input, preventing injection.
CREATE PROCEDURE sp_GetProfileByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Email, Name
    FROM Profiles
    WHERE Email = @Email;
END

CREATE PROCEDURE sp_CreateProfile
    @Email NVARCHAR(100),
    @Name NVARCHAR(100),
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Profiles (Email, Name)
    VALUES (@Email, @Name);
    SET @NewId = SCOPE_IDENTITY();
END