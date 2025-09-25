CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `Users` (
    `Email` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `LastName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Password` longtext CHARACTER SET utf8mb4 NOT NULL,
    `UserType` varchar(5) CHARACTER SET utf8mb4 NOT NULL,
    `IsDeleted` tinyint(1) NOT NULL,
    `TokenRecover` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_Users` PRIMARY KEY (`Email`)
) CHARACTER SET=utf8mb4;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20250911183435_InitialCreate', '9.0.9');

ALTER TABLE `Users` MODIFY COLUMN `UserType` varchar(13) CHARACTER SET utf8mb4 NOT NULL;

ALTER TABLE `Users` ADD `EnterpriseId` char(36) COLLATE ascii_general_ci NULL;

CREATE TABLE `Enterprises` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `TaxIdentifier` varchar(255) CHARACTER SET utf8mb4 NULL,
    `TaxIdentifierType` longtext CHARACTER SET utf8mb4 NULL,
    `CountryCode` longtext CHARACTER SET utf8mb4 NULL,
    `Address` longtext CHARACTER SET utf8mb4 NULL,
    `Industry` longtext CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NOT NULL,
    CONSTRAINT `PK_Enterprises` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `WspUsers` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PhoneNumber` varchar(15) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(100) CHARACTER SET utf8mb4 NULL,
    `LastName` varchar(100) CHARACTER SET utf8mb4 NULL,
    `EnterpriseId` char(36) COLLATE ascii_general_ci NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NOT NULL,
    CONSTRAINT `PK_WspUsers` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WspUsers_Enterprises_EnterpriseId` FOREIGN KEY (`EnterpriseId`) REFERENCES `Enterprises` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_Users_EnterpriseId` ON `Users` (`EnterpriseId`);

CREATE UNIQUE INDEX `IX_Enterprises_TaxIdentifier` ON `Enterprises` (`TaxIdentifier`);

CREATE INDEX `IX_WspUsers_EnterpriseId` ON `WspUsers` (`EnterpriseId`);

ALTER TABLE `Users` ADD CONSTRAINT `FK_Users_Enterprises_EnterpriseId` FOREIGN KEY (`EnterpriseId`) REFERENCES `Enterprises` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20250912142528_RolesUserSaEntWsp', '9.0.9');

ALTER TABLE `WspUsers` ADD `HasGlobalAccess` tinyint(1) NOT NULL DEFAULT FALSE;

CREATE UNIQUE INDEX `IX_WspUsers_PhoneNumber` ON `WspUsers` (`PhoneNumber`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20250923113134_AddHasGlobalAccessToWspUser', '9.0.9');

COMMIT;

