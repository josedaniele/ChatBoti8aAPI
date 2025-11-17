START TRANSACTION;
ALTER TABLE `FileRecords` ADD `PhoneNumber` longtext CHARACTER SET utf8mb4 NULL;

ALTER TABLE `FileRecords` ADD `WspUserId` char(36) COLLATE ascii_general_ci NULL;

CREATE INDEX `IX_FileRecords_WspUserId` ON `FileRecords` (`WspUserId`);

ALTER TABLE `FileRecords` ADD CONSTRAINT `FK_FileRecords_WspUsers_WspUserId` FOREIGN KEY (`WspUserId`) REFERENCES `WspUsers` (`Id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251114181531_AddWspUserPhoneNumberToFileRecords', '9.0.9');

ALTER TABLE `FileRecords` DROP FOREIGN KEY `FK_FileRecords_WspUsers_WspUserId`;

ALTER TABLE `FileRecords` DROP INDEX `IX_FileRecords_WspUserId`;

ALTER TABLE `FileRecords` DROP COLUMN `WspUserId`;

ALTER TABLE `FileRecords` MODIFY COLUMN `PhoneNumber` varchar(15) CHARACTER SET utf8mb4 NULL;

ALTER TABLE `WspUsers` ADD CONSTRAINT `AK_WspUsers_PhoneNumber` UNIQUE (`PhoneNumber`);

CREATE INDEX `IX_FileRecords_PhoneNumber` ON `FileRecords` (`PhoneNumber`);

ALTER TABLE `FileRecords` ADD CONSTRAINT `FK_FileRecords_WspUsers_PhoneNumber` FOREIGN KEY (`PhoneNumber`) REFERENCES `WspUsers` (`PhoneNumber`) ON DELETE SET NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251114182416_FixFKWspUserPhoneNumberToFileRecords', '9.0.9');

ALTER TABLE `FileRecords` DROP FOREIGN KEY `FK_FileRecords_WspUsers_PhoneNumber`;

ALTER TABLE `FileRecords` ADD CONSTRAINT `FK_FileRecords_WspUsers_PhoneNumber` FOREIGN KEY (`PhoneNumber`) REFERENCES `WspUsers` (`PhoneNumber`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251117124742_SetFileRecordUserRelationToCascadeDelete', '9.0.9');

COMMIT;

