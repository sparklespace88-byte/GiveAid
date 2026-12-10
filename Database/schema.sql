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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [AboutSections] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(120) NOT NULL,
        [Subtitle] nvarchar(160) NULL,
        [Content] nvarchar(4000) NOT NULL,
        [Icon] nvarchar(60) NULL,
        [DisplayOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_AboutSections] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NULL,
        [UserEmail] nvarchar(160) NULL,
        [Action] nvarchar(120) NOT NULL,
        [EntityName] nvarchar(80) NOT NULL,
        [EntityId] nvarchar(40) NULL,
        [Details] nvarchar(1000) NULL,
        [IpAddress] nvarchar(60) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [ContactMessages] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(120) NOT NULL,
        [Email] nvarchar(160) NOT NULL,
        [Subject] nvarchar(150) NOT NULL,
        [Message] nvarchar(2000) NOT NULL,
        [IsRead] bit NOT NULL,
        [AdminNotes] nvarchar(1000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ContactMessages] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [DonationCauses] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [ShortDescription] nvarchar(1000) NOT NULL,
        [Description] nvarchar(4000) NOT NULL,
        [Category] nvarchar(40) NOT NULL,
        [ImagePath] nvarchar(300) NULL,
        [TargetAmount] decimal(18,2) NOT NULL,
        [RaisedAmount] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL,
        [IsFeatured] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_DonationCauses] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [GalleryItems] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(120) NOT NULL,
        [Caption] nvarchar(300) NULL,
        [ImagePath] nvarchar(300) NOT NULL,
        [Category] nvarchar(60) NULL,
        [DisplayOrder] int NOT NULL,
        [IsPublished] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_GalleryItems] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Ngos] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(150) NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [LogoPath] nvarchar(300) NULL,
        [Email] nvarchar(160) NULL,
        [Phone] nvarchar(30) NULL,
        [Address] nvarchar(250) NULL,
        [WebsiteUrl] nvarchar(250) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Ngos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Partners] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(150) NOT NULL,
        [LogoPath] nvarchar(300) NULL,
        [Description] nvarchar(1000) NOT NULL,
        [WebsiteUrl] nvarchar(250) NULL,
        [IsActive] bit NOT NULL,
        [DisplayOrder] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Partners] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [ProgrammeCategories] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(80) NOT NULL,
        [Description] nvarchar(300) NULL,
        CONSTRAINT [PK_ProgrammeCategories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(30) NOT NULL,
        [Description] nvarchar(200) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Programmes] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [Description] nvarchar(4000) NOT NULL,
        [CategoryId] int NOT NULL,
        [NgoId] int NULL,
        [StartDate] datetime2 NOT NULL,
        [EndDate] datetime2 NOT NULL,
        [Location] nvarchar(200) NOT NULL,
        [ImagePath] nvarchar(300) NULL,
        [Status] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Programmes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Programmes_Ngos_NgoId] FOREIGN KEY ([NgoId]) REFERENCES [Ngos] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Programmes_ProgrammeCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [ProgrammeCategories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(120) NOT NULL,
        [Email] nvarchar(160) NOT NULL,
        [PasswordHash] nvarchar(500) NOT NULL,
        [PhoneNumber] nvarchar(30) NULL,
        [Address] nvarchar(250) NULL,
        [ProfileImagePath] nvarchar(300) NULL,
        [RoleId] int NOT NULL,
        [IsActive] bit NOT NULL,
        [TermsAccepted] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [LastLoginAt] datetime2 NULL,
        [PasswordResetTokenHash] nvarchar(128) NULL,
        [PasswordResetExpiresAt] datetime2 NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Donations] (
        [Id] int NOT NULL IDENTITY,
        [DonorName] nvarchar(120) NOT NULL,
        [DonorEmail] nvarchar(160) NOT NULL,
        [UserId] int NULL,
        [CauseId] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Message] nvarchar(500) NULL,
        [IsAnonymous] bit NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [Reference] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Donations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Donations_DonationCauses_CauseId] FOREIGN KEY ([CauseId]) REFERENCES [DonationCauses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Donations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Invitations] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [EventDate] datetime2 NOT NULL,
        [Location] nvarchar(200) NULL,
        [UserId] int NULL,
        [Status] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [RespondedAt] datetime2 NULL,
        CONSTRAINT [PK_Invitations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invitations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [ProgrammeInterests] (
        [Id] int NOT NULL IDENTITY,
        [ProgrammeId] int NOT NULL,
        [UserId] int NOT NULL,
        [Message] nvarchar(500) NULL,
        [Status] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_ProgrammeInterests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProgrammeInterests_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ProgrammeInterests_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [Queries] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Subject] nvarchar(150) NOT NULL,
        [Message] nvarchar(2000) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Queries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Queries_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [DonationTransactions] (
        [Id] int NOT NULL IDENTITY,
        [DonationId] int NOT NULL,
        [ProviderReference] nvarchar(60) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [PaymentMethod] nvarchar(60) NOT NULL,
        [FailureReason] nvarchar(250) NULL,
        [ProcessedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_DonationTransactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DonationTransactions_Donations_DonationId] FOREIGN KEY ([DonationId]) REFERENCES [Donations] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE TABLE [QueryReplies] (
        [Id] int NOT NULL IDENTITY,
        [QueryId] int NOT NULL,
        [AdminUserId] int NOT NULL,
        [Message] nvarchar(2000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_QueryReplies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_QueryReplies_Queries_QueryId] FOREIGN KEY ([QueryId]) REFERENCES [Queries] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_QueryReplies_Users_AdminUserId] FOREIGN KEY ([AdminUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AboutSections_DisplayOrder] ON [AboutSections] ([DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_CreatedAt] ON [AuditLogs] ([CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_EntityName] ON [AuditLogs] ([EntityName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DonationCauses_Category] ON [DonationCauses] ([Category]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DonationCauses_IsActive_IsFeatured] ON [DonationCauses] ([IsActive], [IsFeatured]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Donations_CauseId] ON [Donations] ([CauseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Donations_CreatedAt] ON [Donations] ([CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Donations_Reference] ON [Donations] ([Reference]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Donations_Status] ON [Donations] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Donations_UserId] ON [Donations] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DonationTransactions_DonationId] ON [DonationTransactions] ([DonationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DonationTransactions_ProviderReference] ON [DonationTransactions] ([ProviderReference]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GalleryItems_IsPublished_DisplayOrder] ON [GalleryItems] ([IsPublished], [DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Invitations_UserId_Status] ON [Invitations] ([UserId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Ngos_Name] ON [Ngos] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProgrammeCategories_Name] ON [ProgrammeCategories] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProgrammeInterests_ProgrammeId] ON [ProgrammeInterests] ([ProgrammeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProgrammeInterests_UserId_ProgrammeId] ON [ProgrammeInterests] ([UserId], [ProgrammeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Programmes_CategoryId] ON [Programmes] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Programmes_NgoId] ON [Programmes] ([NgoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Programmes_Status] ON [Programmes] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Queries_Status] ON [Queries] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Queries_UserId] ON [Queries] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QueryReplies_AdminUserId] ON [QueryReplies] ([AdminUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QueryReplies_QueryId] ON [QueryReplies] ([QueryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Name] ON [Roles] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_RoleId] ON [Users] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126160748_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126160748_InitialCreate', N'10.0.0');
END;

COMMIT;
GO

