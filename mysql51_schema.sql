CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `AdminUsers` (
    `Id` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `FirstName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `LastName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `CreatedAt` datetime NOT NULL,
    `LastLoginAt` datetime NULL,
    `IsActive` tinyint(1) NOT NULL,
    `UserName` varchar(191) CHARACTER SET utf8mb4 NULL,
    `NormalizedUserName` varchar(191) CHARACTER SET utf8mb4 NULL,
    `Email` varchar(191) CHARACTER SET utf8mb4 NULL,
    `NormalizedEmail` varchar(191) CHARACTER SET utf8mb4 NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` text CHARACTER SET utf8 NULL,
    `SecurityStamp` text CHARACTER SET utf8 NULL,
    `ConcurrencyStamp` text CHARACTER SET utf8 NULL,
    `PhoneNumber` varchar(191) CHARACTER SET utf8mb4 NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_AdminUsers` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetRoles` (
    `Id` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(191) CHARACTER SET utf8mb4 NULL,
    `NormalizedName` varchar(191) CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` text CHARACTER SET utf8 NULL,
    CONSTRAINT `PK_AspNetRoles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Categories` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `Slug` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `Description` text CHARACTER SET utf8 NULL,
    `DisplayOrder` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    CONSTRAINT `PK_Categories` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` text CHARACTER SET utf8 NULL,
    `ClaimValue` text CHARACTER SET utf8 NULL,
    CONSTRAINT `PK_AspNetUserClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetUserClaims_AdminUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AdminUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserLogins` (
    `LoginProvider` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderKey` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderDisplayName` text CHARACTER SET utf8 NULL,
    `UserId` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_AspNetUserLogins_AdminUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AdminUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserTokens` (
    `UserId` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `LoginProvider` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `Value` text CHARACTER SET utf8 NULL,
    CONSTRAINT `PK_AspNetUserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_AspNetUserTokens_AdminUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AdminUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetRoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` text CHARACTER SET utf8 NULL,
    `ClaimValue` text CHARACTER SET utf8 NULL,
    CONSTRAINT `PK_AspNetRoleClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserRoles` (
    `UserId` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `RoleId` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserRoles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_AspNetUserRoles_AdminUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AdminUsers` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `SubCategories` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `Slug` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `Description` text CHARACTER SET utf8 NULL,
    `DisplayOrder` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    `CategoryId` int NOT NULL,
    CONSTRAINT `PK_SubCategories` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SubCategories_Categories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Categories` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `Products` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `ShortDescription` text CHARACTER SET utf8 NOT NULL,
    `Description` text CHARACTER SET utf8 NOT NULL,
    `ProductCode` varchar(100) CHARACTER SET utf8mb4 NULL,
    `DisplayOrder` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    `IsFeatured` tinyint(1) NOT NULL,
    `CategoryId` int NOT NULL,
    `SubCategoryId` int NULL,
    CONSTRAINT `PK_Products` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Products_Categories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Categories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Products_SubCategories_SubCategoryId` FOREIGN KEY (`SubCategoryId`) REFERENCES `SubCategories` (`Id`) ON DELETE SET NULL
) CHARACTER SET=utf8mb4;

CREATE TABLE `ProductImages` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `FilePath` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `AltText` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `DisplayOrder` int NOT NULL,
    `IsPrimary` tinyint(1) NOT NULL,
    `ProductId` int NOT NULL,
    CONSTRAINT `PK_ProductImages` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_ProductImages_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Products` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `EmailIndex` ON `AdminUsers` (`NormalizedEmail`);

CREATE UNIQUE INDEX `IX_AdminUsers_Email` ON `AdminUsers` (`Email`);

CREATE UNIQUE INDEX `UserNameIndex` ON `AdminUsers` (`NormalizedUserName`);

CREATE INDEX `IX_AspNetRoleClaims_RoleId` ON `AspNetRoleClaims` (`RoleId`);

CREATE UNIQUE INDEX `RoleNameIndex` ON `AspNetRoles` (`NormalizedName`);

CREATE INDEX `IX_AspNetUserClaims_UserId` ON `AspNetUserClaims` (`UserId`);

CREATE INDEX `IX_AspNetUserLogins_UserId` ON `AspNetUserLogins` (`UserId`);

CREATE INDEX `IX_AspNetUserRoles_RoleId` ON `AspNetUserRoles` (`RoleId`);

CREATE UNIQUE INDEX `IX_Categories_Name` ON `Categories` (`Name`);

CREATE UNIQUE INDEX `IX_Categories_Slug` ON `Categories` (`Slug`);

CREATE INDEX `IX_ProductImages_ProductId` ON `ProductImages` (`ProductId`);

CREATE INDEX `IX_Products_CategoryId` ON `Products` (`CategoryId`);

CREATE INDEX `IX_Products_SubCategoryId` ON `Products` (`SubCategoryId`);

CREATE UNIQUE INDEX `IX_SubCategories_CategoryId_Name` ON `SubCategories` (`CategoryId`, `Name`);

CREATE UNIQUE INDEX `IX_SubCategories_Slug` ON `SubCategories` (`Slug`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20251105082624_InitialMySQL51', '8.0.0');

COMMIT;

