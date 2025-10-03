START TRANSACTION;
CREATE TABLE `FileRecords` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `FileName` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `EnterpriseId` char(36) COLLATE ascii_general_ci NOT NULL,
    `UploadedAt` datetime(6) NOT NULL,
    CONSTRAINT `PK_FileRecords` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_FileRecords_Enterprises_EnterpriseId` FOREIGN KEY (`EnterpriseId`) REFERENCES `Enterprises` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_FileRecords_EnterpriseId` ON `FileRecords` (`EnterpriseId`);

CREATE UNIQUE INDEX `IX_FileRecords_FileName_EnterpriseId` ON `FileRecords` (`FileName`, `EnterpriseId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251002140038_AddFileRecord', '9.0.9');

COMMIT;

