CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `AspNetRoles` (
    `Id` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedName` varchar(191) CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUsers` (
    `Id` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Prenom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `ConsentementRgpd` tinyint(1) NOT NULL,
    `DateInscription` datetime(6) NOT NULL,
    `UserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedUserName` varchar(191) CHARACTER SET utf8mb4 NULL,
    `Email` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedEmail` varchar(191) CHARACTER SET utf8mb4 NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext CHARACTER SET utf8mb4 NULL,
    `SecurityStamp` longtext CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumber` varchar(256) CHARACTER SET utf8mb4 NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_AspNetUsers` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Competences` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Competences` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `JournauxSysteme` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Niveau` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `Source` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Message` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    `Horodatage` datetime(6) NOT NULL,
    CONSTRAINT `PK_JournauxSysteme` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `LieuxReference` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Ville` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_LieuxReference` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetRoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoleClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserLogins` (
    `LoginProvider` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderKey` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderDisplayName` longtext CHARACTER SET utf8mb4 NULL,
    `UserId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserRoles` (
    `UserId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `RoleId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserRoles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserTokens` (
    `UserId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `LoginProvider` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Value` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `OffresEmploi` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Titre` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
    `Departement` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Lieu` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `TypeContrat` int NOT NULL,
    `Description` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Prerequis` longtext CHARACTER SET utf8mb4 NOT NULL,
    `NombrePostes` int NOT NULL,
    `DateLimite` datetime(6) NOT NULL,
    `DateCreation` datetime(6) NOT NULL,
    `EstOuverte` tinyint(1) NOT NULL,
    `RecruteurId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_OffresEmploi` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_OffresEmploi_AspNetUsers_RecruteurId` FOREIGN KEY (`RecruteurId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `Candidatures` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `OffreEmploiId` int NOT NULL,
    `CandidatId` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `LettreMotivation` longtext CHARACTER SET utf8mb4 NOT NULL,
    `CvNomOriginal` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `CvNomStockageGuid` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `CvTailleOctets` bigint NOT NULL,
    `Statut` int NOT NULL,
    `DateDepot` datetime(6) NOT NULL,
    CONSTRAINT `PK_Candidatures` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Candidatures_AspNetUsers_CandidatId` FOREIGN KEY (`CandidatId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Candidatures_OffresEmploi_OffreEmploiId` FOREIGN KEY (`OffreEmploiId`) REFERENCES `OffresEmploi` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `Entretiens` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CandidatureId` int NOT NULL,
    `DateHeure` datetime(6) NOT NULL,
    `Mode` int NOT NULL,
    `LieuOuLien` varchar(300) CHARACTER SET utf8mb4 NOT NULL,
    `Statut` int NOT NULL,
    `Commentaire` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `DateCreation` datetime(6) NOT NULL,
    CONSTRAINT `PK_Entretiens` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Entretiens_Candidatures_CandidatureId` FOREIGN KEY (`CandidatureId`) REFERENCES `Candidatures` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_AspNetRoleClaims_RoleId` ON `AspNetRoleClaims` (`RoleId`);

CREATE UNIQUE INDEX `RoleNameIndex` ON `AspNetRoles` (`NormalizedName`);

CREATE INDEX `IX_AspNetUserClaims_UserId` ON `AspNetUserClaims` (`UserId`);

CREATE INDEX `IX_AspNetUserLogins_UserId` ON `AspNetUserLogins` (`UserId`);

CREATE INDEX `IX_AspNetUserRoles_RoleId` ON `AspNetUserRoles` (`RoleId`);

CREATE INDEX `EmailIndex` ON `AspNetUsers` (`NormalizedEmail`);

CREATE UNIQUE INDEX `UserNameIndex` ON `AspNetUsers` (`NormalizedUserName`);

CREATE INDEX `IX_Candidatures_CandidatId` ON `Candidatures` (`CandidatId`);

CREATE UNIQUE INDEX `IX_Candidatures_OffreEmploiId_CandidatId` ON `Candidatures` (`OffreEmploiId`, `CandidatId`);

CREATE UNIQUE INDEX `IX_Competences_Nom` ON `Competences` (`Nom`);

CREATE INDEX `IX_Entretiens_CandidatureId` ON `Entretiens` (`CandidatureId`);

CREATE UNIQUE INDEX `IX_LieuxReference_Ville` ON `LieuxReference` (`Ville`);

CREATE INDEX `IX_OffresEmploi_RecruteurId` ON `OffresEmploi` (`RecruteurId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261214203238_InitialMySql', '8.0.13');

COMMIT;

START TRANSACTION;

ALTER TABLE `__EFMigrationsHistory` ENGINE=InnoDB;

ALTER TABLE `AspNetRoles` ENGINE=InnoDB;

ALTER TABLE `AspNetUsers` ENGINE=InnoDB;

ALTER TABLE `AspNetRoleClaims` ENGINE=InnoDB;

ALTER TABLE `AspNetUserClaims` ENGINE=InnoDB;

ALTER TABLE `AspNetUserLogins` ENGINE=InnoDB;

ALTER TABLE `AspNetUserRoles` ENGINE=InnoDB;

ALTER TABLE `AspNetUserTokens` ENGINE=InnoDB;

ALTER TABLE `OffresEmploi` ENGINE=InnoDB;

ALTER TABLE `Candidatures` ENGINE=InnoDB;

ALTER TABLE `Entretiens` ENGINE=InnoDB;

ALTER TABLE `Competences` ENGINE=InnoDB;

ALTER TABLE `LieuxReference` ENGINE=InnoDB;

ALTER TABLE `JournauxSysteme` ENGINE=InnoDB;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_AspNetRoleClaims_AspNetRoles_RoleId') = 0, 'ALTER TABLE `AspNetRoleClaims` ADD CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_AspNetUserClaims_AspNetUsers_UserId') = 0, 'ALTER TABLE `AspNetUserClaims` ADD CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_AspNetUserLogins_AspNetUsers_UserId') = 0, 'ALTER TABLE `AspNetUserLogins` ADD CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_AspNetUserRoles_AspNetRoles_RoleId') = 0, 'ALTER TABLE `AspNetUserRoles` ADD CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_AspNetUserRoles_AspNetUsers_UserId') = 0, 'ALTER TABLE `AspNetUserRoles` ADD CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_AspNetUserTokens_AspNetUsers_UserId') = 0, 'ALTER TABLE `AspNetUserTokens` ADD CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_OffresEmploi_AspNetUsers_RecruteurId') = 0, 'ALTER TABLE `OffresEmploi` ADD CONSTRAINT `FK_OffresEmploi_AspNetUsers_RecruteurId` FOREIGN KEY (`RecruteurId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_Candidatures_AspNetUsers_CandidatId') = 0, 'ALTER TABLE `Candidatures` ADD CONSTRAINT `FK_Candidatures_AspNetUsers_CandidatId` FOREIGN KEY (`CandidatId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_Candidatures_OffresEmploi_OffreEmploiId') = 0, 'ALTER TABLE `Candidatures` ADD CONSTRAINT `FK_Candidatures_OffresEmploi_OffreEmploiId` FOREIGN KEY (`OffreEmploiId`) REFERENCES `OffresEmploi` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'FK_Entretiens_Candidatures_CandidatureId') = 0, 'ALTER TABLE `Entretiens` ADD CONSTRAINT `FK_Entretiens_Candidatures_CandidatureId` FOREIGN KEY (`CandidatureId`) REFERENCES `Candidatures` (`Id`) ON DELETE CASCADE', 'DO 0');

PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;

EXECUTE recruitment_fk_statement;

DEALLOCATE PREPARE recruitment_fk_statement;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261214205543_EnforceInnoDbRelations', '8.0.13');

COMMIT;

START TRANSACTION;

ALTER TABLE `OffresEmploi` ADD `LieuReferenceId` int NULL;

CREATE TABLE `OffresEmploiCompetences` (
    `OffreEmploiId` int NOT NULL,
    `CompetenceId` int NOT NULL,
    CONSTRAINT `PK_OffresEmploiCompetences` PRIMARY KEY (`OffreEmploiId`, `CompetenceId`)
) CHARACTER SET=utf8mb4;

ALTER TABLE `OffresEmploiCompetences` ENGINE=InnoDB;

UPDATE `OffresEmploi` o INNER JOIN `LieuxReference` l ON LOWER(TRIM(o.`Lieu`)) = LOWER(TRIM(l.`Ville`)) SET o.`LieuReferenceId` = l.`Id` WHERE o.`LieuReferenceId` IS NULL;

CREATE INDEX `IX_OffresEmploi_LieuReferenceId` ON `OffresEmploi` (`LieuReferenceId`);

CREATE INDEX `IX_OffresEmploiCompetences_CompetenceId` ON `OffresEmploiCompetences` (`CompetenceId`);

ALTER TABLE `OffresEmploi` ADD CONSTRAINT `FK_OffresEmploi_LieuxReference_LieuReferenceId` FOREIGN KEY (`LieuReferenceId`) REFERENCES `LieuxReference` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `OffresEmploiCompetences` ADD CONSTRAINT `FK_OffresEmploiCompetences_Competences_CompetenceId` FOREIGN KEY (`CompetenceId`) REFERENCES `Competences` (`Id`) ON DELETE CASCADE;

ALTER TABLE `OffresEmploiCompetences` ADD CONSTRAINT `FK_OffresEmploiCompetences_OffresEmploi_OffreEmploiId` FOREIGN KEY (`OffreEmploiId`) REFERENCES `OffresEmploi` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261214211957_LinkOffersToReferenceData', '8.0.13');

COMMIT;

