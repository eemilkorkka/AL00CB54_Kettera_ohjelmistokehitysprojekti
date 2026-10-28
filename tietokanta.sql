CREATE DATABASE sopimus_db;

CREATE TABLE IF NOT EXISTS `users` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `username` VARCHAR(255) NOT NULL,
  `password` VARCHAR(255) NOT NULL,
  `role` ENUM('admin', 'member', 'stakeholder') NOT NULL,
  `type` ENUM('internal', 'external') NOT NULL DEFAULT 'internal',
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
);

CREATE TABLE IF NOT EXISTS `contract` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `title` VARCHAR(255) NOT NULL,
  `body` TEXT COMMENT 'Content of the post',
  `user_id` INT NOT NULL,
  `status` ENUM('completed', 'pending', 'rejected') NOT NULL DEFAULT 'pending',
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`user_id`) REFERENCES `users` (`id`)
);

CREATE TABLE IF NOT EXISTS `contract_block` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `contract_id` INT NOT NULL,
  `title` VARCHAR(255) NOT NULL,
  `body` TEXT COMMENT 'Content of the block',
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`contract_id`) REFERENCES `contract` (`id`)
);

CREATE TABLE IF NOT EXISTS `contract_invitations` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `contract_id` INT NOT NULL,
  `user_id` INT NOT NULL,
  `status` ENUM('pending', 'accepted', 'rejected') NOT NULL DEFAULT 'pending',
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`contract_id`) REFERENCES `contract` (`id`),
  FOREIGN KEY (`user_id`) REFERENCES `users` (`id`)
);

CREATE TABLE IF NOT EXISTS `comment` (
  `id` INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
  `body` TEXT COMMENT 'Content of the comment',
  `user_id` INT NOT NULL,
  `contract_id` INT NOT NULL,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`user_id`) REFERENCES `users` (`id`),
  FOREIGN KEY (`contract_id`) REFERENCES `contract` (`id`)
);
