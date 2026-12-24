USE [warehouse];
GO

IF DATABASE_PRINCIPAL_ID(N'role_user') IS NULL
    EXEC(N'CREATE ROLE [role_user]');
IF DATABASE_PRINCIPAL_ID(N'role_admin') IS NULL
    EXEC(N'CREATE ROLE [role_admin]');
IF DATABASE_PRINCIPAL_ID(N'role_developer') IS NULL
    EXEC(N'CREATE ROLE [role_developer]');
GO
IF SUSER_ID(N'app_user') IS NULL
    EXEC(N'CREATE LOGIN [app_user] WITH PASSWORD = N'123!', CHECK_POLICY = ON');
IF SUSER_ID(N'app_admin') IS NULL
    EXEC(N'CREATE LOGIN [app_admin] WITH PASSWORD = N'123', CHECK_POLICY = ON');
IF SUSER_ID(N'app_developer') IS NULL
    EXEC(N'CREATE LOGIN [app_developer] WITH PASSWORD = N'123!', CHECK_POLICY = ON');
GO
IF USER_ID(N'app_user') IS NULL
    EXEC(N'CREATE USER [app_user] FOR LOGIN [app_user]');
IF USER_ID(N'app_admin') IS NULL
    EXEC(N'CREATE USER [app_admin] FOR LOGIN [app_admin]');
IF USER_ID(N'app_developer') IS NULL
    EXEC(N'CREATE USER [app_developer] FOR LOGIN [app_developer]');
GO

ALTER ROLE [role_user] ADD MEMBER [app_user];
ALTER ROLE [role_admin] ADD MEMBER [app_admin];
ALTER ROLE [role_developer] ADD MEMBER [app_developer];
GO

GRANT SELECT ON SCHEMA::dbo TO [role_user], [role_admin], [role_developer];
DENY ALTER, CREATE, DROP ON SCHEMA::dbo TO [role_user], [role_admin], [role_developer];
GO


DENY INSERT, UPDATE, DELETE ON dbo.MATERIAL_TYPE TO [role_user];
DENY INSERT, UPDATE, DELETE ON dbo.VENDOR_CODE TO [role_user];
DENY INSERT, UPDATE, DELETE ON dbo.QUANTITY_TYPE TO [role_user];
DENY INSERT, UPDATE, DELETE ON dbo.STATE_TYPE TO [role_user];
DENY INSERT, UPDATE, DELETE ON dbo.DUTY_ROSTER_TYPE TO [role_user];
DENY INSERT, UPDATE, DELETE ON dbo.TYPE_PRINTOUT_GLOSSARY TO [role_user];

DENY INSERT, UPDATE, DELETE ON dbo.MATERIAL_TYPE TO [role_admin];
DENY INSERT, UPDATE, DELETE ON dbo.VENDOR_CODE TO [role_admin];
DENY INSERT, UPDATE, DELETE ON dbo.QUANTITY_TYPE TO [role_admin];
DENY INSERT, UPDATE, DELETE ON dbo.STATE_TYPE TO [role_admin];
DENY INSERT, UPDATE, DELETE ON dbo.DUTY_ROSTER_TYPE TO [role_admin];
DENY INSERT, UPDATE, DELETE ON dbo.TYPE_PRINTOUT_GLOSSARY TO [role_admin];


GRANT INSERT, UPDATE, DELETE ON dbo.MATERIAL_TYPE TO [role_developer];
GRANT INSERT, UPDATE, DELETE ON dbo.VENDOR_CODE TO [role_developer];
GRANT INSERT, UPDATE, DELETE ON dbo.QUANTITY_TYPE TO [role_developer];
GRANT INSERT, UPDATE, DELETE ON dbo.STATE_TYPE TO [role_developer];
GRANT INSERT, UPDATE, DELETE ON dbo.DUTY_ROSTER_TYPE TO [role_developer];
GRANT INSERT, UPDATE, DELETE ON dbo.TYPE_PRINTOUT_GLOSSARY TO [role_developer];
GO

GRANT INSERT, UPDATE ON dbo.Raw_material TO [role_user];
GRANT INSERT, UPDATE ON dbo.Product TO [role_user];
GRANT INSERT, UPDATE ON dbo.Product_components TO [role_user];
GRANT INSERT, UPDATE ON dbo.VENDOR_CODE TO [role_user];
DENY DELETE ON dbo.Raw_material TO [role_user];
DENY DELETE ON dbo.Product TO [role_user];
DENY DELETE ON dbo.Product_components TO [role_user];

GRANT INSERT, UPDATE, DELETE ON dbo.Raw_material TO [role_admin];
GRANT INSERT, UPDATE, DELETE ON dbo.Product TO [role_admin];
GRANT INSERT, UPDATE, DELETE ON dbo.Product_components TO [role_admin];
GRANT INSERT, UPDATE ON dbo.VENDOR_CODE TO [role_admin];

GRANT INSERT, UPDATE ON dbo.Raw_material TO [role_developer];
GRANT INSERT, UPDATE ON dbo.Product TO [role_developer];
GRANT INSERT, UPDATE ON dbo.Product_components TO [role_developer];
GRANT INSERT, UPDATE ON dbo.VENDOR_CODE TO [role_developer];
GO

GRANT SELECT ON dbo.Logs TO [role_user], [role_admin], [role_developer];
DENY INSERT, UPDATE, DELETE ON dbo.Logs TO [role_user], [role_admin], [role_developer];
GO

GRANT SELECT ON SCHEMA::dbo TO [role_user], [role_admin], [role_developer];