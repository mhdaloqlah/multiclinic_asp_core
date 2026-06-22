IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Branches] (
    [BranchId] int NOT NULL IDENTITY,
    [Number] int NOT NULL,
    [BranchName] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Branches] PRIMARY KEY ([BranchId])
);
GO

CREATE TABLE [ClinicInfos] (
    [ClinicId] int NOT NULL IDENTITY,
    [ClinicName] nvarchar(max) NOT NULL,
    [Mobile1] nvarchar(max) NULL,
    [Mobile2] nvarchar(max) NULL,
    [Telephone1] nvarchar(max) NULL,
    [Telephone2] nvarchar(max) NULL,
    [Fax1] nvarchar(max) NULL,
    [Fax2] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [FacilityId] nvarchar(max) NULL,
    [DataBackup] nvarchar(max) NULL,
    [InvoicePrefix] nvarchar(max) NULL,
    [ReceiptPrefix] nvarchar(max) NULL,
    [VatregNo] nvarchar(max) NULL,
    [Header] nvarchar(max) NULL,
    [Footer] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_ClinicInfos] PRIMARY KEY ([ClinicId])
);
GO

CREATE TABLE [Countries] (
    [CountryId] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [NatCode] nvarchar(max) NOT NULL,
    [Edesc] nvarchar(max) NOT NULL,
    [Adesc] nvarchar(max) NOT NULL,
    [EnatDesc] nvarchar(max) NOT NULL,
    [AnatDesc] nvarchar(max) NOT NULL,
    [Gmt] nvarchar(max) NOT NULL,
    [Isocode] nvarchar(max) NOT NULL,
    [TelecomCode] nvarchar(max) NOT NULL,
    [VoiceFile] nvarchar(max) NOT NULL,
    [Enabled] bit NOT NULL,
    CONSTRAINT [PK_Countries] PRIMARY KEY ([CountryId])
);
GO

CREATE TABLE [Departments] (
    [DeptId] int NOT NULL IDENTITY,
    [DeptName] nvarchar(max) NOT NULL,
    [DeptNum] int NOT NULL,
    [Status] bit NOT NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([DeptId])
);
GO

CREATE TABLE [Designations] (
    [DesignationId] int NOT NULL IDENTITY,
    [DesignationName] nvarchar(max) NOT NULL,
    [Status] bit NOT NULL,
    CONSTRAINT [PK_Designations] PRIMARY KEY ([DesignationId])
);
GO

CREATE TABLE [Diagnoses] (
    [DiagnoseId] int NOT NULL IDENTITY,
    [DiagnoseName] nvarchar(max) NOT NULL,
    [IcdType] int NULL,
    [DeptId] int NOT NULL,
    [Code] nvarchar(max) NULL,
    CONSTRAINT [PK_Diagnoses] PRIMARY KEY ([DiagnoseId])
);
GO

CREATE TABLE [Occupations] (
    [Id] int NOT NULL IDENTITY,
    [RegionCode] nvarchar(max) NOT NULL,
    [OccupId] nvarchar(max) NOT NULL,
    [Edesc] nvarchar(max) NOT NULL,
    [Adesc] nvarchar(max) NOT NULL,
    [Enabled] bit NOT NULL,
    CONSTRAINT [PK_Occupations] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Referals] (
    [ReferalId] int NOT NULL IDENTITY,
    [Code] int NULL,
    [ReferalName] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Referals] PRIMARY KEY ([ReferalId])
);
GO

CREATE TABLE [Regions] (
    [Id] int NOT NULL IDENTITY,
    [RegionCode] nvarchar(max) NOT NULL,
    [Edesc] nvarchar(max) NOT NULL,
    [Adesc] nvarchar(max) NOT NULL,
    [Originator] nvarchar(max) NOT NULL,
    [TimeZone] nvarchar(max) NOT NULL,
    [AccShortcut] nvarchar(max) NOT NULL,
    [MarketingFlag] bit NOT NULL,
    [Default] bit NOT NULL,
    [Enabled] bit NOT NULL,
    CONSTRAINT [PK_Regions] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Settings] (
    [SettingId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Value] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Settings] PRIMARY KEY ([SettingId])
);
GO

CREATE TABLE [TestTables] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TestTables] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Patients] (
    [PatientId] int NOT NULL IDENTITY,
    [FirstEname] nvarchar(max) NOT NULL,
    [LastEname] nvarchar(max) NOT NULL,
    [FirstAname] nvarchar(max) NULL,
    [LastAname] nvarchar(max) NULL,
    [PatientClass] int NOT NULL,
    [BranchId] int NOT NULL,
    [MobileCode] decimal(18,2) NOT NULL,
    [MobileNum] decimal(18,2) NOT NULL,
    [Telephone] decimal(18,2) NULL,
    [MaritalStatus] int NOT NULL,
    [POBox] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [EmiratesId] nvarchar(max) NULL,
    [Referal] nvarchar(max) NULL,
    [PatientBal] decimal(18,2) NOT NULL,
    [DebitOrCredit] nvarchar(max) NOT NULL,
    [RegFileNum] nvarchar(max) NOT NULL,
    [NextFileNum] nvarchar(max) NULL,
    [Dob] datetime2 NULL,
    [Gender] bit NOT NULL,
    [Nationality] int NULL,
    [Country] int NOT NULL,
    [City] int NOT NULL,
    [Notes] nvarchar(max) NULL,
    [Passport] nvarchar(max) NULL,
    [OtherIdentityType] int NULL,
    [Citizen] int NULL,
    [PatientFrom] int NOT NULL,
    [Race] int NULL,
    [Religion] int NULL,
    [Email] nvarchar(max) NULL,
    [Occupation] int NOT NULL,
    [Language] int NULL,
    [ContactPersonName1] nvarchar(max) NULL,
    [ContactPersonName2] nvarchar(max) NULL,
    [ContactPersonName3] nvarchar(max) NULL,
    [ContactPersonRelation1] nvarchar(max) NULL,
    [ContactPersonRelation2] nvarchar(max) NULL,
    [ContactPersonRelation3] nvarchar(max) NULL,
    [ContactPersonPhone1] nvarchar(max) NULL,
    [ContactPersonPhone2] nvarchar(max) NULL,
    [ContactPersonPhone3] nvarchar(max) NULL,
    [TpaName] int NULL,
    [PayerName] int NULL,
    [NetworkName] int NULL,
    [IssueDate] datetime2 NULL,
    [ExpiryDate] datetime2 NOT NULL,
    [InsuranceCardNo] nvarchar(max) NULL,
    [PolicyNo] nvarchar(max) NOT NULL,
    [NationalityNavigationCountryId] int NULL,
    CONSTRAINT [PK_Patients] PRIMARY KEY ([PatientId]),
    CONSTRAINT [FK_Patients_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([BranchId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Patients_Countries_NationalityNavigationCountryId] FOREIGN KEY ([NationalityNavigationCountryId]) REFERENCES [Countries] ([CountryId])
);
GO

CREATE TABLE [TreatCosts] (
    [TreatId] int NOT NULL IDENTITY,
    [Treatname] nvarchar(max) NOT NULL,
    [DeptId] int NOT NULL,
    [treatCost] decimal(18,2) NULL,
    [TaxValue] decimal(18,2) NULL,
    [TaxRatio] decimal(18,2) NULL,
    CONSTRAINT [PK_TreatCosts] PRIMARY KEY ([TreatId]),
    CONSTRAINT [FK_TreatCosts_Departments_DeptId] FOREIGN KEY ([DeptId]) REFERENCES [Departments] ([DeptId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [UserName] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [DisplayName] nvarchar(max) NOT NULL,
    [BranchId] int NOT NULL,
    [DesignationId] int NOT NULL,
    [IsAdmin] bit NOT NULL,
    [CreationDate] datetime2 NULL,
    [Email] nvarchar(max) NULL,
    [MobileNo] nvarchar(max) NULL,
    [Photo] nvarchar(max) NULL,
    [AppointmentStatus] bit NULL,
    [RoomNo] int NULL,
    [FullTime] bit NULL,
    [Status] nvarchar(max) NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([BranchId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Users_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [Designations] ([DesignationId]) ON DELETE CASCADE
);
GO

CREATE TABLE [AppointmentPatients] (
    [AppPatientId] int NOT NULL IDENTITY,
    [PatientId] int NOT NULL,
    [AppointmentDate] datetime2 NOT NULL,
    [AppointmentTime] time NOT NULL,
    [Status] int NULL,
    [DoctorNotes] nvarchar(max) NULL,
    [Photo1] nvarchar(max) NULL,
    [Photo2] nvarchar(max) NULL,
    CONSTRAINT [PK_AppointmentPatients] PRIMARY KEY ([AppPatientId]),
    CONSTRAINT [FK_AppointmentPatients_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([PatientId]) ON DELETE CASCADE
);
GO

CREATE TABLE [AppointmentDoctors] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [AppointmentDate] datetime2 NOT NULL,
    [AppointmentTime] time NOT NULL,
    [Waiting] bit NOT NULL,
    CONSTRAINT [PK_AppointmentDoctors] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AppointmentDoctors_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [AppTreatPatients] (
    [TreatPatId] int NOT NULL IDENTITY,
    [AppPatientId] int NOT NULL,
    [TreatId] int NOT NULL,
    [TreatTotalCost] decimal(18,2) NULL,
    [TreatDiscountValue] decimal(18,2) NULL,
    [TreatDiscountRatio] decimal(18,2) NULL,
    CONSTRAINT [PK_AppTreatPatients] PRIMARY KEY ([TreatPatId]),
    CONSTRAINT [FK_AppTreatPatients_AppointmentPatients_AppPatientId] FOREIGN KEY ([AppPatientId]) REFERENCES [AppointmentPatients] ([AppPatientId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AppointmentDoctors_UserId] ON [AppointmentDoctors] ([UserId]);
GO

CREATE INDEX [IX_AppointmentPatients_PatientId] ON [AppointmentPatients] ([PatientId]);
GO

CREATE INDEX [IX_AppTreatPatients_AppPatientId] ON [AppTreatPatients] ([AppPatientId]);
GO

CREATE INDEX [IX_Patients_BranchId] ON [Patients] ([BranchId]);
GO

CREATE INDEX [IX_Patients_NationalityNavigationCountryId] ON [Patients] ([NationalityNavigationCountryId]);
GO

CREATE INDEX [IX_TreatCosts_DeptId] ON [TreatCosts] ([DeptId]);
GO

CREATE INDEX [IX_Users_BranchId] ON [Users] ([BranchId]);
GO

CREATE INDEX [IX_Users_DesignationId] ON [Users] ([DesignationId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230125181136_InitialMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [TestTables];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230125181353_secondMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Patients] DROP CONSTRAINT [FK_Patients_Branches_BranchId];
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Address');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [Patients] DROP COLUMN [Address];
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Citizen');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [Patients] DROP COLUMN [Citizen];
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'City');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [Patients] DROP COLUMN [City];
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonName1');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonName1];
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonName2');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonName2];
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonName3');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonName3];
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonPhone1');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonPhone1];
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonPhone2');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonPhone2];
GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonPhone3');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonPhone3];
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonRelation1');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonRelation1];
GO

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonRelation2');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonRelation2];
GO

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ContactPersonRelation3');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [Patients] DROP COLUMN [ContactPersonRelation3];
GO

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Country');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [Patients] DROP COLUMN [Country];
GO

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Dob');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [Patients] DROP COLUMN [Dob];
GO

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'EmiratesId');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [Patients] DROP COLUMN [EmiratesId];
GO

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'ExpiryDate');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [Patients] DROP COLUMN [ExpiryDate];
GO

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'FirstAname');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [Patients] DROP COLUMN [FirstAname];
GO

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'InsuranceCardNo');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var17 + '];');
ALTER TABLE [Patients] DROP COLUMN [InsuranceCardNo];
GO

DECLARE @var18 sysname;
SELECT @var18 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Language');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var18 + '];');
ALTER TABLE [Patients] DROP COLUMN [Language];
GO

DECLARE @var19 sysname;
SELECT @var19 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'LastAname');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var19 + '];');
ALTER TABLE [Patients] DROP COLUMN [LastAname];
GO

DECLARE @var20 sysname;
SELECT @var20 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'MaritalStatus');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var20 + '];');
ALTER TABLE [Patients] DROP COLUMN [MaritalStatus];
GO

DECLARE @var21 sysname;
SELECT @var21 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'MobileCode');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var21 + '];');
ALTER TABLE [Patients] DROP COLUMN [MobileCode];
GO

DECLARE @var22 sysname;
SELECT @var22 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'MobileNum');
IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var22 + '];');
ALTER TABLE [Patients] DROP COLUMN [MobileNum];
GO

DECLARE @var23 sysname;
SELECT @var23 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'NetworkName');
IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var23 + '];');
ALTER TABLE [Patients] DROP COLUMN [NetworkName];
GO

DECLARE @var24 sysname;
SELECT @var24 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'NextFileNum');
IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var24 + '];');
ALTER TABLE [Patients] DROP COLUMN [NextFileNum];
GO

DECLARE @var25 sysname;
SELECT @var25 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Notes');
IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var25 + '];');
ALTER TABLE [Patients] DROP COLUMN [Notes];
GO

DECLARE @var26 sysname;
SELECT @var26 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Occupation');
IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var26 + '];');
ALTER TABLE [Patients] DROP COLUMN [Occupation];
GO

DECLARE @var27 sysname;
SELECT @var27 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'OtherIdentityType');
IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var27 + '];');
ALTER TABLE [Patients] DROP COLUMN [OtherIdentityType];
GO

DECLARE @var28 sysname;
SELECT @var28 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'POBox');
IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var28 + '];');
ALTER TABLE [Patients] DROP COLUMN [POBox];
GO

DECLARE @var29 sysname;
SELECT @var29 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Passport');
IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var29 + '];');
ALTER TABLE [Patients] DROP COLUMN [Passport];
GO

DECLARE @var30 sysname;
SELECT @var30 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'PatientBal');
IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var30 + '];');
ALTER TABLE [Patients] DROP COLUMN [PatientBal];
GO

DECLARE @var31 sysname;
SELECT @var31 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'PatientClass');
IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var31 + '];');
ALTER TABLE [Patients] DROP COLUMN [PatientClass];
GO

DECLARE @var32 sysname;
SELECT @var32 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'PatientFrom');
IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var32 + '];');
ALTER TABLE [Patients] DROP COLUMN [PatientFrom];
GO

DECLARE @var33 sysname;
SELECT @var33 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'PayerName');
IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var33 + '];');
ALTER TABLE [Patients] DROP COLUMN [PayerName];
GO

DECLARE @var34 sysname;
SELECT @var34 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Race');
IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var34 + '];');
ALTER TABLE [Patients] DROP COLUMN [Race];
GO

DECLARE @var35 sysname;
SELECT @var35 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Religion');
IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var35 + '];');
ALTER TABLE [Patients] DROP COLUMN [Religion];
GO

DECLARE @var36 sysname;
SELECT @var36 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Telephone');
IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var36 + '];');
ALTER TABLE [Patients] DROP COLUMN [Telephone];
GO

DECLARE @var37 sysname;
SELECT @var37 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'TpaName');
IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var37 + '];');
ALTER TABLE [Patients] DROP COLUMN [TpaName];
GO

EXEC sp_rename N'[Patients].[RegFileNum]', N'Username', N'COLUMN';
GO

EXEC sp_rename N'[Patients].[Referal]', N'MiddleName', N'COLUMN';
GO

EXEC sp_rename N'[Patients].[PolicyNo]', N'Status', N'COLUMN';
GO

EXEC sp_rename N'[Patients].[IssueDate]', N'BirthDate', N'COLUMN';
GO

EXEC sp_rename N'[Patients].[DebitOrCredit]', N'Specialization', N'COLUMN';
GO

DECLARE @var38 sysname;
SELECT @var38 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Nationality');
IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var38 + '];');
UPDATE [Patients] SET [Nationality] = N'' WHERE [Nationality] IS NULL;
ALTER TABLE [Patients] ALTER COLUMN [Nationality] nvarchar(max) NOT NULL;
ALTER TABLE [Patients] ADD DEFAULT N'' FOR [Nationality];
GO

DECLARE @var39 sysname;
SELECT @var39 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Gender');
IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var39 + '];');
ALTER TABLE [Patients] ALTER COLUMN [Gender] nvarchar(max) NOT NULL;
GO

DECLARE @var40 sysname;
SELECT @var40 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'BranchId');
IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var40 + '];');
ALTER TABLE [Patients] ALTER COLUMN [BranchId] int NULL;
GO

ALTER TABLE [Patients] ADD [CompleteAddress] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Patients] ADD [ContactNumber1] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Patients] ADD [ContactNumber2] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Patients] ADD [Password] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Patients] ADD [Proof_of_identity] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE TABLE [Doctors] (
    [DoctorId] int NOT NULL IDENTITY,
    [FirstEname] nvarchar(max) NOT NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastEname] nvarchar(max) NOT NULL,
    [BirthDate] datetime2 NULL,
    [Gender] nvarchar(max) NOT NULL,
    [Nationality] nvarchar(max) NOT NULL,
    [Proof_of_identity] nvarchar(max) NOT NULL,
    [Specialization] nvarchar(max) NOT NULL,
    [CompleteAddress] nvarchar(max) NOT NULL,
    [ContactNumber1] nvarchar(max) NOT NULL,
    [ContactNumber2] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NULL,
    [Username] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Doctors] PRIMARY KEY ([DoctorId])
);
GO

ALTER TABLE [Patients] ADD CONSTRAINT [FK_Patients_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([BranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230126082709_thirdMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Doctors] ADD [Photo] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230126083005_FourthMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var41 sysname;
SELECT @var41 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'Status');
IF @var41 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var41 + '];');
ALTER TABLE [Patients] ALTER COLUMN [Status] bit NOT NULL;
GO

DECLARE @var42 sysname;
SELECT @var42 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Doctors]') AND [c].[name] = N'Status');
IF @var42 IS NOT NULL EXEC(N'ALTER TABLE [Doctors] DROP CONSTRAINT [' + @var42 + '];');
ALTER TABLE [Doctors] ALTER COLUMN [Status] bit NOT NULL;
GO

CREATE TABLE [AdminAccounts] (
    [adminId] int NOT NULL IDENTITY,
    [Complete_name] nvarchar(100) NOT NULL,
    [Email] nvarchar(50) NOT NULL,
    [Contact] nvarchar(50) NOT NULL,
    [Username] nvarchar(50) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_AdminAccounts] PRIMARY KEY ([adminId])
);
GO

CREATE TABLE [ClinicSchedules] (
    [ScheduleId] int NOT NULL IDENTITY,
    [ClinicId] int NOT NULL,
    [WorkDate] Date NOT NULL,
    [SlotAvailable] int NOT NULL,
    CONSTRAINT [PK_ClinicSchedules] PRIMARY KEY ([ScheduleId])
);
GO

CREATE TABLE [ClinicServices] (
    [ServiceId] int NOT NULL IDENTITY,
    [ClinicId] int NOT NULL,
    [DoctorId] int NOT NULL,
    [ServiceName] nvarchar(max) NOT NULL,
    [ServiceDescription] nvarchar(max) NULL,
    [Amount] real NOT NULL,
    CONSTRAINT [PK_ClinicServices] PRIMARY KEY ([ServiceId])
);
GO

CREATE TABLE [Reservations] (
    [ReservationId] int NOT NULL IDENTITY,
    [Appointment_code] nvarchar(50) NOT NULL,
    [Appointment_type] nvarchar(50) NOT NULL,
    [patient_id] int NOT NULL,
    [service_id] int NOT NULL,
    [schedule_id] int NOT NULL,
    [doctor_id] int NOT NULL,
    [amount] real NOT NULL,
    [remarks] nvarchar(200) NULL,
    [Status] bit NOT NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY ([ReservationId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230127133614_fifthMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Consultations] (
    [ConsultationId] int NOT NULL IDENTITY,
    [appointment_code] nvarchar(15) NOT NULL,
    [Diagnosis] nvarchar(100) NOT NULL,
    [Treatment] nvarchar(100) NOT NULL,
    [Upload_Prescription] nvarchar(max) NOT NULL,
    [Date_of_consultation] datetime2 NOT NULL,
    CONSTRAINT [PK_Consultations] PRIMARY KEY ([ConsultationId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230127134108_SixMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var43 sysname;
SELECT @var43 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Consultations]') AND [c].[name] = N'Date_of_consultation');
IF @var43 IS NOT NULL EXEC(N'ALTER TABLE [Consultations] DROP CONSTRAINT [' + @var43 + '];');
ALTER TABLE [Consultations] ALTER COLUMN [Date_of_consultation] Date NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230127134236_SevenMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Patients] DROP CONSTRAINT [FK_Patients_Branches_BranchId];
GO

DROP TABLE [AppointmentDoctors];
GO

DROP TABLE [AppTreatPatients];
GO

DROP TABLE [ClinicInfos];
GO

DROP TABLE [Diagnoses];
GO

DROP TABLE [Occupations];
GO

DROP TABLE [Referals];
GO

DROP TABLE [Regions];
GO

DROP TABLE [Settings];
GO

DROP TABLE [TreatCosts];
GO

DROP TABLE [Users];
GO

DROP TABLE [AppointmentPatients];
GO

DROP TABLE [Departments];
GO

DROP TABLE [Branches];
GO

DROP TABLE [Designations];
GO

DROP INDEX [IX_Patients_BranchId] ON [Patients];
GO

DECLARE @var44 sysname;
SELECT @var44 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patients]') AND [c].[name] = N'BranchId');
IF @var44 IS NOT NULL EXEC(N'ALTER TABLE [Patients] DROP CONSTRAINT [' + @var44 + '];');
ALTER TABLE [Patients] DROP COLUMN [BranchId];
GO

DECLARE @var45 sysname;
SELECT @var45 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ClinicServices]') AND [c].[name] = N'DoctorId');
IF @var45 IS NOT NULL EXEC(N'ALTER TABLE [ClinicServices] DROP CONSTRAINT [' + @var45 + '];');
ALTER TABLE [ClinicServices] DROP COLUMN [DoctorId];
GO

ALTER TABLE [Reservations] ADD [ClinicScheduleScheduleId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [Reservations] ADD [PatientId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [AdminAccounts] ADD [Photo] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE TABLE [Clinics] (
    [ClinicId] int NOT NULL IDENTITY,
    [ClinicName] nvarchar(max) NOT NULL,
    [DoctorId] int NOT NULL,
    [ClinicPermit] nvarchar(max) NULL,
    [CompleteAddress] nvarchar(max) NULL,
    [Latitude] nvarchar(max) NULL,
    [Longitude] nvarchar(max) NULL,
    [Status] bit NOT NULL,
    CONSTRAINT [PK_Clinics] PRIMARY KEY ([ClinicId]),
    CONSTRAINT [FK_Clinics_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([DoctorId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Reservations_ClinicScheduleScheduleId] ON [Reservations] ([ClinicScheduleScheduleId]);
GO

CREATE INDEX [IX_Reservations_PatientId] ON [Reservations] ([PatientId]);
GO

CREATE INDEX [IX_ClinicServices_ClinicId] ON [ClinicServices] ([ClinicId]);
GO

CREATE INDEX [IX_ClinicSchedules_ClinicId] ON [ClinicSchedules] ([ClinicId]);
GO

CREATE INDEX [IX_Clinics_DoctorId] ON [Clinics] ([DoctorId]);
GO

ALTER TABLE [ClinicSchedules] ADD CONSTRAINT [FK_ClinicSchedules_Clinics_ClinicId] FOREIGN KEY ([ClinicId]) REFERENCES [Clinics] ([ClinicId]) ON DELETE CASCADE;
GO

ALTER TABLE [ClinicServices] ADD CONSTRAINT [FK_ClinicServices_Clinics_ClinicId] FOREIGN KEY ([ClinicId]) REFERENCES [Clinics] ([ClinicId]) ON DELETE CASCADE;
GO

ALTER TABLE [Reservations] ADD CONSTRAINT [FK_Reservations_ClinicSchedules_ClinicScheduleScheduleId] FOREIGN KEY ([ClinicScheduleScheduleId]) REFERENCES [ClinicSchedules] ([ScheduleId]) ON DELETE CASCADE;
GO

ALTER TABLE [Reservations] ADD CONSTRAINT [FK_Reservations_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([PatientId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230129192103_eightMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var46 sysname;
SELECT @var46 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AdminAccounts]') AND [c].[name] = N'Photo');
IF @var46 IS NOT NULL EXEC(N'ALTER TABLE [AdminAccounts] DROP CONSTRAINT [' + @var46 + '];');
ALTER TABLE [AdminAccounts] ALTER COLUMN [Photo] nvarchar(max) NULL;
GO

CREATE UNIQUE INDEX [IX_AdminAccounts_Email] ON [AdminAccounts] ([Email]);
GO

CREATE UNIQUE INDEX [IX_AdminAccounts_Username] ON [AdminAccounts] ([Username]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230130105018_nineMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var47 sysname;
SELECT @var47 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Doctors]') AND [c].[name] = N'Username');
IF @var47 IS NOT NULL EXEC(N'ALTER TABLE [Doctors] DROP CONSTRAINT [' + @var47 + '];');
ALTER TABLE [Doctors] ALTER COLUMN [Username] nvarchar(450) NOT NULL;
GO

DECLARE @var48 sysname;
SELECT @var48 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Doctors]') AND [c].[name] = N'Email');
IF @var48 IS NOT NULL EXEC(N'ALTER TABLE [Doctors] DROP CONSTRAINT [' + @var48 + '];');
ALTER TABLE [Doctors] ALTER COLUMN [Email] nvarchar(450) NULL;
GO

CREATE UNIQUE INDEX [IX_Doctors_Email] ON [Doctors] ([Email]) WHERE [Email] IS NOT NULL;
GO

CREATE UNIQUE INDEX [IX_Doctors_Username] ON [Doctors] ([Username]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230130112748_tenMigration', N'7.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Clinics] ADD [testColumn] nvarchar(40) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230131081435_elevenMigration', N'7.0.2');
GO

COMMIT;
GO

