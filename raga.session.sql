-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 26, 2026 at 03:43 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `raga`
--

-- --------------------------------------------------------

--
-- Table structure for table `aspnetroleclaims`
--

CREATE TABLE `aspnetroleclaims` (
  `Id` int(11) NOT NULL,
  `RoleId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetroles`
--

CREATE TABLE `aspnetroles` (
  `Id` varchar(255) NOT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetroles`
--

INSERT INTO `aspnetroles` (`Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`) VALUES
('410c7407-1cf3-4717-8e21-ee635aa31c8a', 'AdminTổng', 'ADMINTỔNG', 'cf89abf2-00b1-4c34-9d3a-a45254c27d65'),
('6360bc47-8dad-45ab-8207-df29085911c5', 'Admin', 'ADMIN', NULL),
('dbdb073c-16f9-44e0-b922-df15c3e2ebea', 'Customer(User)', 'CUSTOMER(USER)', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserclaims`
--

CREATE TABLE `aspnetuserclaims` (
  `Id` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetuserclaims`
--

INSERT INTO `aspnetuserclaims` (`Id`, `UserId`, `ClaimType`, `ClaimValue`) VALUES
(7, '0ccf90c7-b567-4161-94ec-968dc948827a', 'Create Role', 'Create Role'),
(8, '0ccf90c7-b567-4161-94ec-968dc948827a', 'Edit Role', 'Edit Role'),
(9, '0ccf90c7-b567-4161-94ec-968dc948827a', 'Delete Role', 'Delete Role');

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserlogins`
--

CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(255) NOT NULL,
  `ProviderKey` varchar(255) NOT NULL,
  `ProviderDisplayName` longtext DEFAULT NULL,
  `UserId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserroles`
--

CREATE TABLE `aspnetuserroles` (
  `UserId` varchar(255) NOT NULL,
  `RoleId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetuserroles`
--

INSERT INTO `aspnetuserroles` (`UserId`, `RoleId`) VALUES
('0ccf90c7-b567-4161-94ec-968dc948827a', '410c7407-1cf3-4717-8e21-ee635aa31c8a'),
('0ccf90c7-b567-4161-94ec-968dc948827a', '6360bc47-8dad-45ab-8207-df29085911c5'),
('0ccf90c7-b567-4161-94ec-968dc948827a', 'dbdb073c-16f9-44e0-b922-df15c3e2ebea'),
('b677673a-9efe-4b14-a162-c9d21da9ac95', 'dbdb073c-16f9-44e0-b922-df15c3e2ebea');

-- --------------------------------------------------------

--
-- Table structure for table `aspnetusers`
--

CREATE TABLE `aspnetusers` (
  `Id` varchar(255) NOT NULL,
  `FullName` longtext DEFAULT NULL,
  `Address` longtext DEFAULT NULL,
  `Phone` longtext DEFAULT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `HireDate` datetime(6) NOT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext DEFAULT NULL,
  `SecurityStamp` longtext DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL,
  `PhoneNumber` longtext DEFAULT NULL,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetusers`
--

INSERT INTO `aspnetusers` (`Id`, `FullName`, `Address`, `Phone`, `CreatedAt`, `HireDate`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`) VALUES
('0ccf90c7-b567-4161-94ec-968dc948827a', NULL, NULL, NULL, '2024-10-06 21:31:28.669823', '2024-10-06 21:31:28.669824', 'trih1304@gmail.com', 'TRIH1304@GMAIL.COM', 'trih1304@gmail.com', 'TRIH1304@GMAIL.COM', 0, 'AQAAAAIAAYagAAAAEAjGmskgsjYhXEYkNH9C9+VS6bNUSmvDegcNqwHiiDJ443EuC2Kg9OnEEL/OcHrt/g==', '5T74FJSRNRPO4NOZ6ZQ5QQZRGITHW3LG', '456e0b8e-b2e1-49b0-87b3-096cbf17e7ca', NULL, 0, 0, NULL, 1, 0),
('b677673a-9efe-4b14-a162-c9d21da9ac95', NULL, NULL, NULL, '2024-10-08 21:25:37.292661', '2024-10-08 21:25:37.292670', 'trih17012004@gmail.com', 'TRIH17012004@GMAIL.COM', 'trih17012004@gmail.com', 'TRIH17012004@GMAIL.COM', 0, 'AQAAAAIAAYagAAAAEACR82AfDRCJYmriE+PNUm9aRonecnQTGHBnJklA16K+p8ged5rzzRZOGRQdM2uj3w==', '5Y5MGU3ZBFADUQXZVSIGKAEXVGP7BZTH', 'bc7512b3-4a0e-4439-8633-430321f5f638', NULL, 0, 0, NULL, 1, 0);

-- --------------------------------------------------------

--
-- Table structure for table `aspnetusertokens`
--

CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(255) NOT NULL,
  `LoginProvider` varchar(255) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Value` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `brand`
--

CREATE TABLE `brand` (
  `BrandId` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `brand`
--

INSERT INTO `brand` (`BrandId`, `Name`) VALUES
(1, 'Razer');

-- --------------------------------------------------------

--
-- Table structure for table `carts`
--

CREATE TABLE `carts` (
  `CartId` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `categories`
--

CREATE TABLE `categories` (
  `CategoryId` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `Description` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `categories`
--

INSERT INTO `categories` (`CategoryId`, `Name`, `Description`) VALUES
(1, 'Gaming Mouse', '123'),
(2, 'Gaming Headset', ''),
(3, 'Webcam', '');

-- --------------------------------------------------------

--
-- Table structure for table `coupons`
--

CREATE TABLE `coupons` (
  `CouponId` int(11) NOT NULL,
  `Code` varchar(50) NOT NULL,
  `DiscountAmount` decimal(10,2) NOT NULL,
  `ExpiryDate` datetime NOT NULL,
  `IsActive` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `coupons`
--

INSERT INTO `coupons` (`CouponId`, `Code`, `DiscountAmount`, `ExpiryDate`, `IsActive`) VALUES
(8, '12345', 50000.00, '2025-04-19 00:00:00', 1),
(9, 'ht', 40000.00, '2025-04-24 00:00:00', 1),
(12, '333', 30000.00, '2026-03-21 00:00:00', 1);

-- --------------------------------------------------------

--
-- Table structure for table `orderitems`
--

CREATE TABLE `orderitems` (
  `OrderItemId` int(11) NOT NULL,
  `OrderId` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `Quantity` int(11) NOT NULL,
  `Price` decimal(18,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orderitems`
--

INSERT INTO `orderitems` (`OrderItemId`, `OrderId`, `ProductId`, `Quantity`, `Price`) VALUES
(124, 119, 8, 2, 50000.00),
(132, 127, 7, 1, 50000.00),
(134, 129, 7, 3, 50000.00),
(135, 130, 7, 2, 50000.00),
(136, 130, 8, 1, 50000.00),
(137, 131, 7, 1, 50000.00),
(138, 131, 8, 2, 50000.00),
(139, 131, 15, 2, 50000.00),
(140, 131, 14, 2, 150000.00),
(141, 133, 7, 1, 50000.00),
(142, 132, 7, 1, 50000.00),
(143, 133, 8, 2, 50000.00),
(144, 132, 8, 2, 50000.00),
(145, 133, 15, 2, 50000.00),
(146, 132, 15, 2, 50000.00),
(147, 134, 7, 1, 50000.00),
(148, 134, 8, 2, 50000.00),
(149, 134, 15, 2, 50000.00),
(150, 135, 8, 1, 50000.00),
(151, 136, 7, 1, 50000.00),
(152, 136, 8, 1, 50000.00);

-- --------------------------------------------------------

--
-- Table structure for table `orders`
--

CREATE TABLE `orders` (
  `OrderId` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `OrderDate` datetime(6) NOT NULL,
  `TotalAmount` decimal(18,2) NOT NULL,
  `Status` enum('Chờ xác nhận','Đang giao','Đã giao','Đã hủy','Đã thanh toán','Chưa thanh toán') NOT NULL DEFAULT 'Chờ xác nhận',
  `DeliveryAddress` varchar(255) NOT NULL,
  `PhoneNumber` varchar(15) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orders`
--

INSERT INTO `orders` (`OrderId`, `UserId`, `OrderDate`, `TotalAmount`, `Status`, `DeliveryAddress`, `PhoneNumber`) VALUES
(119, '0ccf90c7-b567-4161-94ec-968dc948827a', '2025-04-03 18:51:40.797358', 70000.00, 'Đã giao', '189 Cống Quỳnh, Phường Nguyễn Cư Trinh, Quận 1, Hồ Chí Minh 700000, Việt Nam', '0879727462'),
(127, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-03-19 10:10:07.196204', 50000.00, '', '', ''),
(129, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-03-19 10:13:11.164431', 150000.00, '', '', ''),
(130, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-03-20 15:09:51.523962', 140355.00, 'Đã hủy', 'Chung cư Bộ Công An, Hẻm 189C Cống Quỳnh, Khu phố 1, Phường Cầu Ông Lãnh, Thủ Đức, Ho Chi Minh City, 70200, Vietnam', '0879727468'),
(131, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-03-20 15:31:58.305941', 540355.00, 'Chờ xác nhận', 'Chung cư Bộ Công An, Hẻm 189C Cống Quỳnh, Khu phố 1, Phường Cầu Ông Lãnh, Thủ Đức, Ho Chi Minh City, 70200, Vietnam', '0879727468'),
(132, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-03-27 16:48:22.249458', 270355.00, 'Chờ xác nhận', 'Chung cư Bộ Công An, Hẻm 189C Cống Quỳnh, Khu phố 1, Phường Cầu Ông Lãnh, Thủ Đức, Ho Chi Minh City, 70200, Vietnam', '0879727468'),
(133, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-03-27 16:48:22.133095', 270355.00, 'Chờ xác nhận', 'Chung cư Bộ Công An, Hẻm 189C Cống Quỳnh, Khu phố 1, Phường Cầu Ông Lãnh, Thủ Đức, Ho Chi Minh City, 70200, Vietnam', '0879727468'),
(134, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-03-27 16:48:22.914006', 270355.00, 'Chờ xác nhận', 'Chung cư Bộ Công An, Hẻm 189C Cống Quỳnh, Khu phố 1, Phường Cầu Ông Lãnh, Thủ Đức, Ho Chi Minh City, 70200, Vietnam', '0879727468'),
(135, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-11-09 18:06:52.062205', 50000.00, 'Chờ xác nhận', 'Chung cư Bộ Công An, Hẻm 189C Cống Quỳnh, Khu phố 1, Phường Cầu Ông Lãnh, Thủ Đức, Ho Chi Minh City, 70200, Vietnam', '0879727468'),
(136, '0ccf90c7-b567-4161-94ec-968dc948827a', '2026-11-10 09:25:57.083369', 100000.00, 'Chờ xác nhận', 'Chung cư Bộ Công An, Hẻm 189C Cống Quỳnh, Khu phố 1, Phường Cầu Ông Lãnh, Thủ Đức, Ho Chi Minh City, 70200, Vietnam', '0879727468');

-- --------------------------------------------------------

--
-- Table structure for table `products`
--

CREATE TABLE `products` (
  `ProductId` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `Price` decimal(18,2) NOT NULL,
  `Description` longtext NOT NULL,
  `Stock` int(11) NOT NULL,
  `CategoryId` int(11) NOT NULL,
  `BrandId` int(11) NOT NULL DEFAULT 0,
  `ImageUrl` longtext NOT NULL,
  `ShortDescription` varchar(200) NOT NULL DEFAULT ''
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `products`
--

INSERT INTO `products` (`ProductId`, `Name`, `Price`, `Description`, `Stock`, `CategoryId`, `BrandId`, `ImageUrl`, `ShortDescription`) VALUES
(7, 'Razer Viper V3 Pro - White', 50000.00, 'Ultra-lightweight wireless symmetrical esports mouse.', 21, 1, 1, '/uploads/products/f84142c2-295a-449d-a5ae-513e754fb1e3_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_h57_h60_10039373201438_viper-v4-pro-white-2-500x500.png', 'High-performance gaming mouse with ultra-lightweight design.'),
(8, 'Razer Barracuda X Chroma - White', 50000.00, 'Comfortable gaming headset with wireless connectivity.', 33, 2, 1, 'https://assets3.razerzone.com/86Kw_Nd8qUZ9p9RPM9kfzMFl2kE=/300x300/https%3A%2F%2Fmedias-p1.phoenix.razer.com%2Fsys-master-phoenix-images-container%2Fhf9%2Fh29%2F9833324970014%2Fbarracuda-x-chroma-white-500x500.png', 'Wireless Multi-Platform Gaming Headset'),
(9, 'Razer Kiyo X', 150000.00, 'Full HD USB webcam with adjustable settings for streaming.', 26, 3, 1, 'https://assets3.razerzone.com/3TwY8VjzGLcWKpWDoLyrp39RjC4=/300x300/https%3A%2F%2Fmedias-p1.phoenix.razer.com%2Fsys-master-phoenix-images-container%2Fh02%2Fhf1%2F9488900849694%2Fkiyo-x-2-500x500.png', 'USB Webcam for Full HD Streaming'),
(10, 'Razer Basilisk V3 Pro 35K', 250000.00, 'Fully Customizable Wireless Ergonomic RGB Gaming Mouse', 20, 1, 1, '/uploads/products/9758a6e8-f4b0-401c-9235-bc57eadfd3bb_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_heb_h5a_9822063231006_basilisk-v3-pro-35k-white-500x500.png', 'Fully Customizable Wireless Ergonomic RGB Gaming Mouse'),
(11, 'Razer Kraken Kitty V2', 400000.00, 'Wired RGB Headset with Gengar Spikes', 20, 2, 1, '/uploads/products/9b0487ad-eb68-47ae-9d27-dd97fcdc1f25_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_h61_h5f_9879047733278_kraken-kitty-v2-bt-black-500x500.png', 'Wired RGB Headset with Gengar Spikes'),
(12, 'Customize your Razer Blade 16', 25000000.00, 'Ultra-thin 16-inch AMD gaming laptop with NVIDIA GeForce RTX 50 Series graphics', 20, 3, 1, '/uploads/products/d8c2e892-343f-4360-9bf1-41594a949955_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_h31_h27_10040018731038_blade16-s12-black-500x500.png', 'Ultra-thin 16-inch AMD gaming laptop with NVIDIA GeForce RTX 50 Series graphics'),
(13, 'Razer BlackWidow V4', 120000.00, 'Hot-swappable Mechanical Gaming Keyboard', 20, 1, 1, '/uploads/products/69c66f43-4bb7-42a2-b37d-7e0178a6b851_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_h40_hf4_9923675586590_bw-v4-tkl-hyperspeed-500x500.png', 'Hot-swappable Mechanical Gaming Keyboard'),
(14, 'Razer Iskur V2 X', 150000.00, 'Essential Gaming Chair with Built-in Lumbar Support', 20, 2, 1, '/uploads/products/1f371c87-30da-4937-9280-2733f7a924d8_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_h84_h2f_9861121245214_iskur-v2-x-500x500.png', 'Essential Gaming Chair with Built-in Lumbar Support'),
(15, 'Razer Gigantus V2 - Faker Edition', 50000.00, 'Soft gaming mouse mat for speed and control', 20, 1, 1, '/uploads/products/65f428cc-6fcf-4b5a-8beb-981547474418_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_hca_h9b_9974706864158_251013-gigantus-v2-large-faker-2-1500x1000-2.jpg', 'Soft gaming mouse mat for speed and control'),
(16, 'Razer Sneki Snek Plushie', 100000.00, 'Optimized for cuddles and Razer fans of all ages', 20, 3, 1, '/uploads/products/19431ac5-e3df-4065-ae04-0eae12406bd9_https___medias-p1.phoenix.razer.com_sys-master-phoenix-images-container_h58_h9b_9090910715934_sneki-snek-plushie-500x500.png', 'Optimized for cuddles and Razer fans of all ages');

-- --------------------------------------------------------

--
-- Table structure for table `transactionhistories`
--

CREATE TABLE `transactionhistories` (
  `TransactionId` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `Amount` decimal(18,2) NOT NULL,
  `TransactionDate` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20241006141849_UpdateIdentitySchema', '8.0.8'),
('20241105155919_NewMigrationName', '8.0.8');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`);

--
-- Indexes for table `aspnetroles`
--
ALTER TABLE `aspnetroles`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `RoleNameIndex` (`NormalizedName`);

--
-- Indexes for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetUserClaims_UserId` (`UserId`);

--
-- Indexes for table `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD PRIMARY KEY (`LoginProvider`,`ProviderKey`),
  ADD KEY `IX_AspNetUserLogins_UserId` (`UserId`);

--
-- Indexes for table `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD PRIMARY KEY (`UserId`,`RoleId`),
  ADD KEY `IX_AspNetUserRoles_RoleId` (`RoleId`);

--
-- Indexes for table `aspnetusers`
--
ALTER TABLE `aspnetusers`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
  ADD KEY `EmailIndex` (`NormalizedEmail`);

--
-- Indexes for table `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD PRIMARY KEY (`UserId`,`LoginProvider`,`Name`);

--
-- Indexes for table `brand`
--
ALTER TABLE `brand`
  ADD PRIMARY KEY (`BrandId`);

--
-- Indexes for table `carts`
--
ALTER TABLE `carts`
  ADD PRIMARY KEY (`CartId`),
  ADD KEY `IX_Carts_UserId` (`UserId`);

--
-- Indexes for table `categories`
--
ALTER TABLE `categories`
  ADD PRIMARY KEY (`CategoryId`);

--
-- Indexes for table `coupons`
--
ALTER TABLE `coupons`
  ADD PRIMARY KEY (`CouponId`),
  ADD UNIQUE KEY `Code` (`Code`);

--
-- Indexes for table `orderitems`
--
ALTER TABLE `orderitems`
  ADD PRIMARY KEY (`OrderItemId`),
  ADD KEY `IX_OrderItems_OrderId` (`OrderId`),
  ADD KEY `IX_OrderItems_ProductId` (`ProductId`);

--
-- Indexes for table `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`OrderId`),
  ADD KEY `IX_Orders_UserId` (`UserId`);

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`ProductId`),
  ADD KEY `IX_Products_CategoryId` (`CategoryId`),
  ADD KEY `IX_Products_BrandId` (`BrandId`);

--
-- Indexes for table `transactionhistories`
--
ALTER TABLE `transactionhistories`
  ADD PRIMARY KEY (`TransactionId`),
  ADD KEY `IX_TransactionHistories_UserId` (`UserId`);

--
-- Indexes for table `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `brand`
--
ALTER TABLE `brand`
  MODIFY `BrandId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `carts`
--
ALTER TABLE `carts`
  MODIFY `CartId` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `categories`
--
ALTER TABLE `categories`
  MODIFY `CategoryId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `coupons`
--
ALTER TABLE `coupons`
  MODIFY `CouponId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `orderitems`
--
ALTER TABLE `orderitems`
  MODIFY `OrderItemId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=153;

--
-- AUTO_INCREMENT for table `orders`
--
ALTER TABLE `orders`
  MODIFY `OrderId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=137;

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `ProductId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `transactionhistories`
--
ALTER TABLE `transactionhistories`
  MODIFY `TransactionId` int(11) NOT NULL AUTO_INCREMENT;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`),
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `carts`
--
ALTER TABLE `carts`
  ADD CONSTRAINT `FK_Carts_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `orderitems`
--
ALTER TABLE `orderitems`
  ADD CONSTRAINT `FK_OrderItems_Orders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_OrderItems_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `products` (`ProductId`) ON DELETE CASCADE;

--
-- Constraints for table `orders`
--
ALTER TABLE `orders`
  ADD CONSTRAINT `FK_Orders_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `products`
--
ALTER TABLE `products`
  ADD CONSTRAINT `FK_Products_Brand_BrandId` FOREIGN KEY (`BrandId`) REFERENCES `brand` (`BrandId`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_Products_Categories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `categories` (`CategoryId`) ON DELETE CASCADE;

--
-- Constraints for table `transactionhistories`
--
ALTER TABLE `transactionhistories`
  ADD CONSTRAINT `FK_TransactionHistories_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
