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

CREATE TABLE [AdminAccounts] (
    [adminId] int NOT NULL IDENTITY,
    [Complete_name] nvarchar(100) NOT NULL,
    [Email] nvarchar(50) NOT NULL,
    [Contact] nvarchar(50) NOT NULL,
    [Username] nvarchar(50) NOT NULL,
    [Password] nvarchar(50) NOT NULL,
    [Photo] nvarchar(max) NULL,
    CONSTRAINT [PK_AdminAccounts] PRIMARY KEY ([adminId])
);
GO

CREATE TABLE [Clinics] (
    [ClinicId] int NOT NULL IDENTITY,
    [ClinicName] nvarchar(200) NOT NULL,
    [OwnerName] nvarchar(100) NULL,
    [ClinicPermit] nvarchar(50) NULL,
    [CompleteAddress] nvarchar(max) NULL,
    [Latitude] nvarchar(20) NULL,
    [Longitude] nvarchar(20) NULL,
    [Email] nvarchar(50) NULL,
    [Phone1] nvarchar(25) NULL,
    [Phone2] nvarchar(25) NULL,
    [Status] bit NOT NULL,
    CONSTRAINT [PK_Clinics] PRIMARY KEY ([ClinicId])
);
GO

CREATE TABLE [Consultations] (
    [ConsultationId] int NOT NULL IDENTITY,
    [appointment_code] nvarchar(15) NOT NULL,
    [Diagnosis] nvarchar(100) NOT NULL,
    [Treatment] nvarchar(100) NOT NULL,
    [Upload_Prescription] nvarchar(max) NOT NULL,
    [Date_of_consultation] Date NOT NULL,
    CONSTRAINT [PK_Consultations] PRIMARY KEY ([ConsultationId])
);
GO

CREATE TABLE [Countries] (
    [CountryId] int NOT NULL IDENTITY,
    [Code] nvarchar(10) NOT NULL,
    [NatCode] nvarchar(10) NOT NULL,
    [Edesc] nvarchar(50) NOT NULL,
    [Adesc] nvarchar(50) NOT NULL,
    [EnatDesc] nvarchar(50) NOT NULL,
    [AnatDesc] nvarchar(50) NOT NULL,
    [Gmt] nvarchar(10) NOT NULL,
    [Isocode] nvarchar(10) NOT NULL,
    [TelecomCode] nvarchar(10) NOT NULL,
    [VoiceFile] nvarchar(10) NOT NULL,
    [Enabled] bit NOT NULL,
    CONSTRAINT [PK_Countries] PRIMARY KEY ([CountryId])
);
GO

CREATE TABLE [ClinicSchedules] (
    [ScheduleId] int NOT NULL IDENTITY,
    [ClinicId] int NOT NULL,
    [WorkDate] Date NOT NULL,
    [SlotAvailable] int NOT NULL,
    CONSTRAINT [PK_ClinicSchedules] PRIMARY KEY ([ScheduleId]),
    CONSTRAINT [FK_ClinicSchedules_Clinics_ClinicId] FOREIGN KEY ([ClinicId]) REFERENCES [Clinics] ([ClinicId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ClinicServices] (
    [ServiceId] int NOT NULL IDENTITY,
    [ClinicId] int NOT NULL,
    [ServiceName] nvarchar(100) NOT NULL,
    [ServiceDescription] nvarchar(200) NULL,
    [Amount] real NOT NULL,
    [DoctorId] int NOT NULL,
    CONSTRAINT [PK_ClinicServices] PRIMARY KEY ([ServiceId]),
    CONSTRAINT [FK_ClinicServices_Clinics_ClinicId] FOREIGN KEY ([ClinicId]) REFERENCES [Clinics] ([ClinicId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Departments] (
    [DepartmentId] int NOT NULL IDENTITY,
    [DeptName] nvarchar(50) NOT NULL,
    [DeptNum] nvarchar(10) NULL,
    [Status] bit NOT NULL,
    [Notes] nvarchar(200) NULL,
    [ClinicId] int NOT NULL,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([DepartmentId]),
    CONSTRAINT [FK_Departments_Clinics_ClinicId] FOREIGN KEY ([ClinicId]) REFERENCES [Clinics] ([ClinicId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Designations] (
    [DesignationId] int NOT NULL IDENTITY,
    [DesignationName] nvarchar(100) NOT NULL,
    [Status] bit NOT NULL,
    [ClinicId] int NOT NULL,
    CONSTRAINT [PK_Designations] PRIMARY KEY ([DesignationId]),
    CONSTRAINT [FK_Designations_Clinics_ClinicId] FOREIGN KEY ([ClinicId]) REFERENCES [Clinics] ([ClinicId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Patients] (
    [PatientId] int NOT NULL IDENTITY,
    [FirstEname] nvarchar(50) NOT NULL,
    [MiddleName] nvarchar(50) NULL,
    [LastEname] nvarchar(50) NOT NULL,
    [BirthDate] Date NULL,
    [Gender] nvarchar(10) NOT NULL,
    [Nationality] nvarchar(50) NOT NULL,
    [Proof_of_identity] nvarchar(50) NOT NULL,
    [Specialization] nvarchar(50) NOT NULL,
    [CompleteAddress] nvarchar(250) NOT NULL,
    [ContactNumber1] nvarchar(50) NOT NULL,
    [ContactNumber2] nvarchar(50) NOT NULL,
    [Email] nvarchar(50) NULL,
    [Username] nvarchar(50) NOT NULL,
    [Password] nvarchar(50) NOT NULL,
    [Status] bit NOT NULL,
    [NationalityNavigationCountryId] int NULL,
    CONSTRAINT [PK_Patients] PRIMARY KEY ([PatientId]),
    CONSTRAINT [FK_Patients_Countries_NationalityNavigationCountryId] FOREIGN KEY ([NationalityNavigationCountryId]) REFERENCES [Countries] ([CountryId])
);
GO

CREATE TABLE [Rights] (
    [RightId] int NOT NULL IDENTITY,
    [Screen] nvarchar(50) NOT NULL,
    [View] bit NOT NULL,
    [Edit] bit NOT NULL,
    [Delete] bit NOT NULL,
    [Add] bit NOT NULL,
    [Print] bit NOT NULL,
    [Detail] bit NOT NULL,
    [Export] bit NOT NULL,
    [DesignationId] int NOT NULL,
    CONSTRAINT [PK_Rights] PRIMARY KEY ([RightId]),
    CONSTRAINT [FK_Rights_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [Designations] ([DesignationId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [DepartmentId] int NOT NULL,
    [DesignationId] int NULL,
    [Firstname] nvarchar(50) NOT NULL,
    [MiddleName] nvarchar(50) NULL,
    [LastEname] nvarchar(50) NOT NULL,
    [BirthDate] Date NULL,
    [Gender] nvarchar(10) NOT NULL,
    [Nationality] nvarchar(50) NOT NULL,
    [Proof_of_identity] nvarchar(50) NOT NULL,
    [Specialization] nvarchar(50) NOT NULL,
    [CompleteAddress] nvarchar(250) NOT NULL,
    [ContactNumber1] nvarchar(50) NOT NULL,
    [ContactNumber2] nvarchar(50) NOT NULL,
    [Email] nvarchar(50) NOT NULL,
    [Username] nvarchar(50) NOT NULL,
    [Password] nvarchar(50) NOT NULL,
    [Status] bit NOT NULL,
    [Photo] nvarchar(max) NULL,
    [PhotoSignture] nvarchar(max) NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([DepartmentId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Users_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [Designations] ([DesignationId])
);
GO

CREATE TABLE [Reservations] (
    [ReservationId] int NOT NULL IDENTITY,
    [Appointment_code] nvarchar(50) NOT NULL,
    [Appointment_type] nvarchar(50) NOT NULL,
    [PatientId] int NOT NULL,
    [ScheduleId] int NOT NULL,
    [UserId] int NOT NULL,
    [ServiceId] int NOT NULL,
    [amount] real NOT NULL,
    [remarks] nvarchar(200) NULL,
    [Status] bit NOT NULL,
    [ClinicScheduleScheduleId] int NULL,
    [ClinicServiceServiceId] int NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY ([ReservationId]),
    CONSTRAINT [FK_Reservations_ClinicSchedules_ClinicScheduleScheduleId] FOREIGN KEY ([ClinicScheduleScheduleId]) REFERENCES [ClinicSchedules] ([ScheduleId]),
    CONSTRAINT [FK_Reservations_ClinicServices_ClinicServiceServiceId] FOREIGN KEY ([ClinicServiceServiceId]) REFERENCES [ClinicServices] ([ServiceId]),
    CONSTRAINT [FK_Reservations_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([PatientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Reservations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_AdminAccounts_Email] ON [AdminAccounts] ([Email]);
GO

CREATE UNIQUE INDEX [IX_AdminAccounts_Username] ON [AdminAccounts] ([Username]);
GO

CREATE UNIQUE INDEX [IX_Clinics_ClinicName] ON [Clinics] ([ClinicName]);
GO

CREATE INDEX [IX_ClinicSchedules_ClinicId] ON [ClinicSchedules] ([ClinicId]);
GO

CREATE INDEX [IX_ClinicServices_ClinicId] ON [ClinicServices] ([ClinicId]);
GO

CREATE UNIQUE INDEX [IX_Countries_Code] ON [Countries] ([Code]);
GO

CREATE INDEX [IX_Departments_ClinicId] ON [Departments] ([ClinicId]);
GO

CREATE INDEX [IX_Designations_ClinicId] ON [Designations] ([ClinicId]);
GO

CREATE INDEX [IX_Patients_NationalityNavigationCountryId] ON [Patients] ([NationalityNavigationCountryId]);
GO

CREATE INDEX [IX_Reservations_ClinicScheduleScheduleId] ON [Reservations] ([ClinicScheduleScheduleId]);
GO

CREATE INDEX [IX_Reservations_ClinicServiceServiceId] ON [Reservations] ([ClinicServiceServiceId]);
GO

CREATE INDEX [IX_Reservations_PatientId] ON [Reservations] ([PatientId]);
GO

CREATE INDEX [IX_Reservations_UserId] ON [Reservations] ([UserId]);
GO

CREATE INDEX [IX_Rights_DesignationId] ON [Rights] ([DesignationId]);
GO

CREATE INDEX [IX_Users_DepartmentId] ON [Users] ([DepartmentId]);
GO

CREATE INDEX [IX_Users_DesignationId] ON [Users] ([DesignationId]);
GO

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO

CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230206110429_initialMigration', N'7.0.2');
GO

COMMIT;
GO

