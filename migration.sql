START TRANSACTION;
CREATE TABLE `GoogleUserTokens` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `EnterpriseID` char(36) COLLATE ascii_general_ci NOT NULL,
    `AccessToken` longtext CHARACTER SET utf8mb4 NOT NULL,
    `RefreshToken` longtext CHARACTER SET utf8mb4 NOT NULL,
    `AccessTokenExpiresAt` datetime(6) NOT NULL,
    CONSTRAINT `PK_GoogleUserTokens` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_GoogleUserTokens_Enterprises_EnterpriseID` FOREIGN KEY (`EnterpriseID`) REFERENCES `Enterprises` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE UNIQUE INDEX `IX_GoogleUserTokens_EnterpriseID` ON `GoogleUserTokens` (`EnterpriseID`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251022144426_AddGoogleUserToken', '9.0.9');

CREATE TABLE `GoogleDriveFolders` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `EnterpriseID` char(36) COLLATE ascii_general_ci NOT NULL,
    `FolderId` longtext CHARACTER SET utf8mb4 NOT NULL,
    `FolderName` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_GoogleDriveFolders` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_GoogleDriveFolders_Enterprises_EnterpriseID` FOREIGN KEY (`EnterpriseID`) REFERENCES `Enterprises` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE UNIQUE INDEX `IX_GoogleDriveFolders_EnterpriseID` ON `GoogleDriveFolders` (`EnterpriseID`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251022183820_AddGoogleDriveFolder', '9.0.9');

ALTER TABLE `FileRecords` ADD `Md5Checksum` longtext CHARACTER SET utf8mb4 NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251024125935_AddMd5ChecksumToFileRecord', '9.0.9');

COMMIT;

