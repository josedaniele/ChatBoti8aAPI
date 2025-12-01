START TRANSACTION;
CREATE TABLE `Properties` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Address` longtext CHARACTER SET utf8mb4 NOT NULL,
    `TgiAccountNumber` longtext CHARACTER SET utf8mb4 NULL,
    `TgiManagementCode` longtext CHARACTER SET utf8mb4 NULL,
    `WspUserId` char(36) COLLATE ascii_general_ci NULL,
    `EnterpriseId` char(36) COLLATE ascii_general_ci NOT NULL,
    CONSTRAINT `PK_Properties` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Properties_Enterprises_EnterpriseId` FOREIGN KEY (`EnterpriseId`) REFERENCES `Enterprises` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_Properties_WspUsers_WspUserId` FOREIGN KEY (`WspUserId`) REFERENCES `WspUsers` (`Id`) ON DELETE SET NULL
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_Properties_EnterpriseId` ON `Properties` (`EnterpriseId`);

CREATE INDEX `IX_Properties_WspUserId` ON `Properties` (`WspUserId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251125185957_AddPropertyModel', '9.0.9');

COMMIT;

