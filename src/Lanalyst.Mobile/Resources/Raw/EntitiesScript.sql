PRAGMA foreign_keys = ON;

-- ==========================================
-- PERSONS
-- ==========================================

DROP TABLE IF EXISTS Persons;

CREATE TABLE Persons (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    TaxId TEXT NULL,
    Email TEXT NULL,
    CreatedAt TEXT NOT NULL
);

CREATE INDEX IX_Persons_TaxId
ON Persons(TaxId);

-- ==========================================
-- INSTITUTIONS
-- ==========================================

DROP TABLE IF EXISTS Institutions;

CREATE TABLE Institutions (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    Type INTEGER NOT NULL,
    CreatedAt TEXT NOT NULL
);

CREATE UNIQUE INDEX UX_Institutions_Name
ON Institutions(Name);

-- ==========================================
-- FINANCIAL ACCOUNTS
-- ==========================================

DROP TABLE IF EXISTS FinancialAccounts;

CREATE TABLE FinancialAccounts (
    Id TEXT PRIMARY KEY,

    PersonId TEXT NOT NULL,
    InstitutionId TEXT NOT NULL,

    Type INTEGER NOT NULL,

    AccountIdentifier TEXT NOT NULL,
    Clabe TEXT NULL,

    Currency TEXT NOT NULL,

    IsActive INTEGER NOT NULL DEFAULT 1,

    CreatedAt TEXT NOT NULL,

    FOREIGN KEY(PersonId)
        REFERENCES Persons(Id),

    FOREIGN KEY(InstitutionId)
        REFERENCES Institutions(Id)
);

CREATE UNIQUE INDEX UX_FinancialAccounts_Institution_Identifier
ON FinancialAccounts(
    InstitutionId,
    AccountIdentifier
);

CREATE INDEX IX_FinancialAccounts_PersonId
ON FinancialAccounts(PersonId);

CREATE INDEX IX_FinancialAccounts_InstitutionId
ON FinancialAccounts(InstitutionId);

-- ==========================================
-- STATEMENTS
-- ==========================================

DROP TABLE IF EXISTS Statements;

CREATE TABLE Statements (
    Id TEXT PRIMARY KEY,

    FinancialAccountId TEXT NOT NULL,

    Type INTEGER NOT NULL,

    PeriodStart TEXT NOT NULL,
    PeriodEnd TEXT NOT NULL,

    OpeningBalance NUMERIC NOT NULL,
    ClosingBalance NUMERIC NOT NULL,

    OriginalFileName TEXT NOT NULL,

    FileHash TEXT NOT NULL,

    ImportedAt TEXT NOT NULL,

    FOREIGN KEY(FinancialAccountId)
        REFERENCES FinancialAccounts(Id)
);

CREATE UNIQUE INDEX UX_Statements_FileHash_Account
ON Statements(
    FinancialAccountId,
    FileHash
);

CREATE INDEX IX_Statements_Account_Period
ON Statements(
    FinancialAccountId,
    PeriodStart,
    PeriodEnd
);

-- ==========================================
-- TRANSACTIONS
-- ==========================================

DROP TABLE IF EXISTS Transaction;

CREATE TABLE Transaction (
    Id TEXT PRIMARY KEY,

    StatementId TEXT NOT NULL,

    TransactionDate TEXT NOT NULL,

    Description TEXT NOT NULL,

    Amount NUMERIC NOT NULL,

    Direction INTEGER NOT NULL,

    Category INTEGER NOT NULL,

    Counterparty TEXT NULL,

    ReferenceNumber TEXT NULL,

    FOREIGN KEY(StatementId)
        REFERENCES Statements(Id)
);

CREATE INDEX IX_Transactions_StatementId
ON Transactions(StatementId);

CREATE INDEX IX_Transactions_Date
ON Transactions(TransactionDate);

CREATE INDEX IX_Transactions_Category
ON Transactions(Category);

CREATE INDEX IX_Transactions_Counterparty
ON Transactions(Counterparty);

-- ==========================================
-- StatementFile
-- ==========================================

DROP TABLE IF EXISTS StatementFile;

CREATE TABLE StatementFile (
    Id TEXT PRIMARY KEY,

    StatementId TEXT NOT NULL,

    FileName TEXT NOT NULL,

    FileHash TEXT NOT NULL,

    FileSize INTEGER NOT NULL,

    FileContent BLOB NOT NULL,

    UploadedAt TEXT NOT NULL,

    FOREIGN KEY(StatementId)
        REFERENCES Statements(Id)
);