DROP DATABASE IF EXISTS sopimus_db;
CREATE DATABASE sopimus_db;
USE sopimus_db;

CREATE TABLE IF NOT EXISTS `users` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `firstName` VARCHAR(255) NOT NULL,
  `lastName` VARCHAR(255) NOT NULL,
  `email` VARCHAR(255),
  `username` VARCHAR(255) UNIQUE NOT NULL,
  `password` VARCHAR(60) NOT NULL,
  `role` ENUM('Admin', 'Member', 'Stakeholder') NOT NULL,
  `type` ENUM('Internal', 'External') NOT NULL DEFAULT 'internal',
  `createdAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE `contract` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `title` VARCHAR(255) NOT NULL,
  `body` TEXT COMMENT 'Content of the post',
  `userId` INT NOT NULL COMMENT 'Creator',
  `status` ENUM('draft', 'inReview', 'approved', 'rejected') NOT NULL DEFAULT 'draft',
  `createdAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updatedAt` TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  CONSTRAINT fk_contract_user FOREIGN KEY (`userId`) REFERENCES `users` (`id`)
);

CREATE TABLE IF NOT EXISTS `contract_block_category` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `name` VARCHAR(255) NOT NULL,
  `createdAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Palikka templatet
CREATE TABLE IF NOT EXISTS `block` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `categoryId` INT NOT NULL,
  `title` VARCHAR(255) NOT NULL,
  `body` TEXT COMMENT 'Content of the block',
  `originalBlockId` INT NULL,
  `createdAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updatedAt` TIMESTAMP,
  CONSTRAINT fk_block_category FOREIGN KEY (`categoryId`)
    REFERENCES `contract_block_category` (`id`),
  CONSTRAINT fk_block_original FOREIGN KEY (`originalBlockId`)
    REFERENCES `block` (`id`) ON DELETE SET NULL
);

-- Palikat, jotka kuuluvat johonkin tiettyyn sopimukseen
CREATE TABLE `contract_block` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `contractId` INT NOT NULL,
  `position` INT NOT NULL,
  `sourceBlockId` INT NULL,
  `title` VARCHAR(255) NOT NULL,
  `body` TEXT COMMENT 'Content of the block',
  `createdAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updatedAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_contract_block_id_contract (`id`, `contractId`),
  INDEX idx_contract_block_order (`contractId`, `position`),
  CONSTRAINT fk_contract_block_contract FOREIGN KEY (`contractId`)
    REFERENCES `contract` (`id`) ON DELETE CASCADE,
  CONSTRAINT fk_contract_block_source FOREIGN KEY (`sourceBlockId`)
    REFERENCES `block` (`id`) ON DELETE SET NULL
);

CREATE TABLE `contract_invitations` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `contractId` INT NOT NULL,
  `userId` INT NOT NULL,
  `status` ENUM('pending', 'accepted', 'rejected') NOT NULL DEFAULT 'pending',
  `isApprover` BOOLEAN NOT NULL DEFAULT FALSE,
  `isReviewer` BOOLEAN NOT NULL DEFAULT FALSE,
  `isRenter` BOOLEAN NOT NULL DEFAULT FALSE,
  `approval` ENUM('pending', 'approved', 'rejected') NOT NULL DEFAULT 'pending',
  `approvalDecidedAt` TIMESTAMP NULL,
  `createdAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_invitation (`contractId`, `userId`),
  CONSTRAINT fk_invitations_contract FOREIGN KEY (`contractId`)
    REFERENCES `contract` (`id`) ON DELETE CASCADE,
  CONSTRAINT fk_invitations_user FOREIGN KEY (`userId`) REFERENCES `users` (`id`)
);

CREATE TABLE `comment` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `body` TEXT NOT NULL COMMENT 'Content of the comment',
  `userId` INT NOT NULL,
  `contractId` INT NOT NULL,
  `contractBlockId` INT NULL,
  `createdAt` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_comment_user FOREIGN KEY (`userId`) REFERENCES `users` (`id`),
  CONSTRAINT fk_comment_contract FOREIGN KEY (`contractId`)
    REFERENCES `contract` (`id`) ON DELETE CASCADE,
  -- guarantees the block belongs to the same contract (skipped when contractBlockId is NULL)
  CONSTRAINT fk_comment_block FOREIGN KEY (`contractBlockId`, `contractId`)
    REFERENCES `contract_block` (`id`, `contractId`) ON DELETE CASCADE
);

-- Luodaan testi käyttäjä, jonka käyttäjänimi on test_admin ja salasana on admin123. Raakatekstin sijaan salasanat kirjataan hash-arvoina, jotka generoidaan
-- Bcrypt algoritmia käyttäen
INSERT INTO users (firstName, lastName, username, password, role, type) VALUES ("Matti", "Meikäläinen", "test_admin", "$2a$12$2v4CeAzUERBxFPpHKkzQX.Swrw8UKF2kPj.5VWPD4J3Xlo4wT5CMW", "admin", "internal");

