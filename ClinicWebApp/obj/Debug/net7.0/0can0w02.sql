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
VALUES (N'20230125175454_MyFirstMigration', N'7.0.2');
GO

COMMIT;
GO

