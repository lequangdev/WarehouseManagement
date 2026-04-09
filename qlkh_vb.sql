-- MySQL dump 10.13  Distrib 8.0.45, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: qlkh_vb
-- ------------------------------------------------------
-- Server version	8.0.45

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `customers`
--

DROP TABLE IF EXISTS `customers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customers` (
  `id` char(36) NOT NULL,
  `name` varchar(255) NOT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `email` varchar(255) DEFAULT NULL,
  `address` varchar(500) DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `is_deleted` tinyint DEFAULT '0',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `customers`
--

LOCK TABLES `customers` WRITE;
/*!40000 ALTER TABLE `customers` DISABLE KEYS */;
INSERT INTO `customers` VALUES ('071adc98-214d-11f1-bc74-00155d480fff','Bình','0900000001','binh1@gmail.com','Hà Nội','2026-03-16 22:30:14',0),('071aeac3-214d-11f1-bc74-00155d480fff','Chi','0900000002','chi2@gmail.com','Hà Nội','2026-03-16 22:30:14',0),('071aec22-214d-11f1-bc74-00155d480fff','Dũng','0900000003','dung3@gmail.com','Hải Phòng','2026-03-16 22:30:14',0),('071aece8-214d-11f1-bc74-00155d480fff','Hà','0900000004','ha4@gmail.com','Đà Nẵng','2026-03-16 22:30:14',0),('071aedb7-214d-11f1-bc74-00155d480fff','Hải','0900000005','hai5@gmail.com','Huế','2026-03-16 22:30:14',0),('071aee43-214d-11f1-bc74-00155d480fff','Hùng','0900000006','hung6@gmail.com','Quảng Ninh','2026-03-16 22:30:14',0),('071aeec8-214d-11f1-bc74-00155d480fff','Lan','0900000007','lan7@gmail.com','Hà Nội','2026-03-16 22:30:14',0),('071aef59-214d-11f1-bc74-00155d480fff','Linh','0900000008','linh8@gmail.com','TP HCM','2026-03-16 22:30:14',0),('071aefe8-214d-11f1-bc74-00155d480fff','Mai','0900000009','mai9@gmail.com','Bình Dương','2026-03-16 22:30:14',0),('071af075-214d-11f1-bc74-00155d480fff','Minh','0900000010','minh10@gmail.com','TP HCM','2026-03-16 22:30:14',0),('071af102-214d-11f1-bc74-00155d480fff','Nam','0900000011','nam11@gmail.com','Đồng Nai','2026-03-16 22:30:14',0),('071af18a-214d-11f1-bc74-00155d480fff','Nga','0900000012','nga12@gmail.com','Cần Thơ','2026-03-16 22:30:14',0),('071af23f-214d-11f1-bc74-00155d480fff','Ngọc','0900000013','ngoc13@gmail.com','An Giang','2026-03-16 22:30:14',0),('071af496-214d-11f1-bc74-00155d480fff','Phong','0900000014','phong14@gmail.com','Nha Trang','2026-03-16 22:30:14',0),('071af582-214d-11f1-bc74-00155d480fff','Quân','0900000015','quan15@gmail.com','Hà Nội','2026-03-16 22:30:14',0),('071af614-214d-11f1-bc74-00155d480fff','Trang','0900000016','trang16@gmail.com','Đà Nẵng','2026-03-16 22:30:14',0),('071af6a4-214d-11f1-bc74-00155d480fff','Tuấn','0900000017','tuan17@gmail.com','Hải Dương','2026-03-16 22:30:14',0),('071af744-214d-11f1-bc74-00155d480fff','Việt','0900000018','viet18@gmail.com','Bắc Ninh','2026-03-16 22:30:14',0),('071af7d5-214d-11f1-bc74-00155d480fff','Yến','0900000019','yen19@gmail.com','Hà Nam','2026-03-16 22:30:14',0),('68732f90-101e-45b8-80f8-bb0cf78f2088','Anh','2558544445','toanle92293@gmail.com','Nghệ An','2026-03-16 21:42:24',0);
/*!40000 ALTER TABLE `customers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `export_order_details`
--

DROP TABLE IF EXISTS `export_order_details`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `export_order_details` (
  `id` char(36) NOT NULL,
  `export_order_id` char(36) DEFAULT NULL,
  `product_id` char(36) DEFAULT NULL,
  `quantity` int DEFAULT NULL,
  `unit_price` decimal(15,2) DEFAULT NULL,
  `total_price` decimal(15,2) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `export_order_details_ibfk_1` (`export_order_id`),
  KEY `export_order_details_ibfk_2` (`product_id`),
  CONSTRAINT `export_order_details_ibfk_1` FOREIGN KEY (`export_order_id`) REFERENCES `export_orders` (`id`),
  CONSTRAINT `export_order_details_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `export_order_details`
--

LOCK TABLES `export_order_details` WRITE;
/*!40000 ALTER TABLE `export_order_details` DISABLE KEYS */;
INSERT INTO `export_order_details` VALUES ('26b59230-c167-4037-9f78-c8564fa272af','d7e90054-264e-497f-bb93-2d417e688d9c','407323a2-214d-11f1-bc74-00155d480fff',50,250.00,12500.00),('2b521e35-0e2a-4d27-bc21-fae4cb772709','dedb3010-ff26-446d-a17c-fdb1c9956800','40731b31-214d-11f1-bc74-00155d480fff',5,250.00,1250.00),('46e79389-1ada-4220-bba1-fa023f663a3c','ba47d3b8-e4ed-4daf-a739-a8888f1d6d80','40731b31-214d-11f1-bc74-00155d480fff',5,250.00,1250.00),('6808ce4e-b675-4b28-a42e-e85384ca004f','eb2b7e5b-199b-4b1c-972e-4c5afd7928fe','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',5,200.00,1000.00),('9b65bb20-c3b2-48b6-833f-1a8354da3a24','4b591df5-cd82-4cc9-bd3d-2a05c45df409','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',5,250.00,1250.00),('a8933220-eb38-43dd-a8e4-741db3ea7648','7b6bf845-fb82-4f01-941e-08562eb9c787','40730eae-214d-11f1-bc74-00155d480fff',15,250.00,3750.00),('b606686d-f171-47c4-bcd0-beeeda801cba','1be93c76-247f-4b17-a5a3-cb957b5e7025','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',65,250.00,16250.00),('c5339f46-5140-4c98-8315-af475d1f05c5','ae3b0f70-ecd6-47dd-a2c5-2bd28d0164d3','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',5,25000.00,125000.00),('c81beac1-3bfc-4f1b-b1aa-7ef9b57eed77','a6404ef2-c813-49f8-99b7-09f4a5a2cb58','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',10,250.00,2500.00),('c9e21f0e-02d1-4c05-bc0b-9be957622fab','24a3b803-5636-43cb-bc93-f297f29a581b','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',10,200.00,2000.00);
/*!40000 ALTER TABLE `export_order_details` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `export_orders`
--

DROP TABLE IF EXISTS `export_orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `export_orders` (
  `id` char(36) NOT NULL,
  `code` varchar(50) DEFAULT NULL,
  `customer_id` char(36) DEFAULT NULL,
  `export_date` datetime DEFAULT NULL,
  `total_amount` decimal(15,2) DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `user_id` char(36) DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `code` (`code`),
  KEY `export_orders_ibfk_1` (`customer_id`),
  KEY `fk_export_users` (`user_id`),
  CONSTRAINT `export_orders_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`),
  CONSTRAINT `fk_export_users` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `export_orders`
--

LOCK TABLES `export_orders` WRITE;
/*!40000 ALTER TABLE `export_orders` DISABLE KEYS */;
INSERT INTO `export_orders` VALUES ('1be93c76-247f-4b17-a5a3-cb957b5e7025','EXP-20260317141338','071aece8-214d-11f1-bc74-00155d480fff','2026-03-18 14:10:44',16250.00,'2026-03-17 14:13:39',NULL),('24a3b803-5636-43cb-bc93-f297f29a581b','EXP-20260316214825','68732f90-101e-45b8-80f8-bb0cf78f2088','2026-03-16 21:42:35',2000.00,'2026-03-16 21:48:26',NULL),('4b591df5-cd82-4cc9-bd3d-2a05c45df409','EXP-20260317141146','071aedb7-214d-11f1-bc74-00155d480fff','2026-03-17 14:10:44',1250.00,'2026-03-17 14:11:47',NULL),('7b6bf845-fb82-4f01-941e-08562eb9c787','EXP-20260317141434','071aefe8-214d-11f1-bc74-00155d480fff','2026-03-18 14:10:44',3750.00,'2026-03-17 14:14:34',NULL),('a6404ef2-c813-49f8-99b7-09f4a5a2cb58','EXP-20260317141207','071aedb7-214d-11f1-bc74-00155d480fff','2026-03-19 14:10:44',2500.00,'2026-03-17 14:12:08',NULL),('ae3b0f70-ecd6-47dd-a2c5-2bd28d0164d3','EXP-20260316223921','071adc98-214d-11f1-bc74-00155d480fff','2026-03-16 22:37:30',125000.00,'2026-03-16 22:39:21',NULL),('ba47d3b8-e4ed-4daf-a739-a8888f1d6d80','EXP-20260317141226','071aedb7-214d-11f1-bc74-00155d480fff','2026-03-19 14:10:44',1250.00,'2026-03-17 14:12:26',NULL),('d7e90054-264e-497f-bb93-2d417e688d9c','EXP-20260317141501','071aefe8-214d-11f1-bc74-00155d480fff','2026-03-19 14:10:44',12500.00,'2026-03-17 14:15:01',NULL),('dedb3010-ff26-446d-a17c-fdb1c9956800','EXP-20260317101638','071aec22-214d-11f1-bc74-00155d480fff','2026-03-17 08:43:35',1250.00,'2026-03-17 10:16:39',NULL),('eb2b7e5b-199b-4b1c-972e-4c5afd7928fe','EXP-20260316214543','68732f90-101e-45b8-80f8-bb0cf78f2088','2026-03-16 21:42:35',1000.00,'2026-03-16 21:45:43',NULL);
/*!40000 ALTER TABLE `export_orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `import_order_details`
--

DROP TABLE IF EXISTS `import_order_details`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `import_order_details` (
  `id` char(36) NOT NULL,
  `import_order_id` char(36) DEFAULT NULL,
  `product_id` char(36) DEFAULT NULL,
  `quantity` int DEFAULT NULL,
  `unit_price` decimal(15,2) DEFAULT NULL,
  `total_price` decimal(15,2) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `import_order_details_ibfk_1` (`import_order_id`),
  KEY `import_order_details_ibfk_2` (`product_id`),
  CONSTRAINT `import_order_details_ibfk_1` FOREIGN KEY (`import_order_id`) REFERENCES `import_orders` (`id`),
  CONSTRAINT `import_order_details_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `import_order_details`
--

LOCK TABLES `import_order_details` WRITE;
/*!40000 ALTER TABLE `import_order_details` DISABLE KEYS */;
INSERT INTO `import_order_details` VALUES ('37a7402a-0440-40b6-9c94-1d2fb01c4339','0e0d4e50-ad17-4ce6-8ac2-f76f551bec63','407323a2-214d-11f1-bc74-00155d480fff',100,250.00,25000.00),('384c36ef-93ee-490e-a42b-22e698d1e8a3','129632f0-6018-42c5-a044-ca52058582a9','40730eae-214d-11f1-bc74-00155d480fff',15,120.00,1800.00),('545b37db-8ea0-43b9-bc02-0ae8a247dcf9','7c58db61-f2ee-499f-85a4-25ca387247d8','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',5,150.00,750.00),('6c55d488-09d6-416c-99f2-49245e3eb2da','e7c1f986-d4f1-44c1-8d2e-8e9d344077c5','40731b31-214d-11f1-bc74-00155d480fff',100,250.00,25000.00),('6eba9494-75dd-4f3c-8fc5-9d88c61e6b80','35b5e535-ba9e-439c-ba6e-b67a1a6318d5','40732b52-214d-11f1-bc74-00155d480fff',15,125.00,1875.00),('c6e5daa6-da50-44b2-a1d4-d1f4b3bdb63e','235be4c3-8320-4b71-a319-67ee02287609','40731b31-214d-11f1-bc74-00155d480fff',5,2500.00,12500.00),('e74a4ad6-bd35-4ce4-ac6e-54fb3bfeabdd','77d7ddbf-a3a7-4ad6-82b6-e2ce7c4a60db','4073269a-214d-11f1-bc74-00155d480fff',100,250.00,25000.00);
/*!40000 ALTER TABLE `import_order_details` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `import_orders`
--

DROP TABLE IF EXISTS `import_orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `import_orders` (
  `id` char(36) NOT NULL,
  `code` varchar(50) DEFAULT NULL,
  `supplier_id` char(36) DEFAULT NULL,
  `import_date` datetime DEFAULT NULL,
  `total_amount` decimal(15,2) DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `user_id` char(36) DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `code` (`code`),
  KEY `import_orders_ibfk_1` (`supplier_id`),
  KEY `fk_import_orders_users` (`user_id`),
  CONSTRAINT `fk_import_orders_users` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`),
  CONSTRAINT `import_orders_ibfk_1` FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `import_orders`
--

LOCK TABLES `import_orders` WRITE;
/*!40000 ALTER TABLE `import_orders` DISABLE KEYS */;
INSERT INTO `import_orders` VALUES ('0e0d4e50-ad17-4ce6-8ac2-f76f551bec63','IMP-20260317141404','6225f27e-214d-11f1-bc74-00155d480fff','2026-03-17 14:13:13',25000.00,'2026-03-17 14:14:04',NULL),('129632f0-6018-42c5-a044-ca52058582a9','IMP-20260317101540','6225eed2-214d-11f1-bc74-00155d480fff','2026-03-17 08:41:41',1800.00,'2026-03-17 10:15:41',NULL),('235be4c3-8320-4b71-a319-67ee02287609','IMP-20260316223742','6225eed2-214d-11f1-bc74-00155d480fff','2026-03-16 22:37:29',12500.00,'2026-03-16 22:37:42',NULL),('35b5e535-ba9e-439c-ba6e-b67a1a6318d5','IMP-20260317101615','6225f27e-214d-11f1-bc74-00155d480fff','2026-03-17 08:41:41',1875.00,'2026-03-17 10:16:16',NULL),('77d7ddbf-a3a7-4ad6-82b6-e2ce7c4a60db','IMP-20260317141422','6225f6c2-214d-11f1-bc74-00155d480fff','2026-03-17 14:13:13',25000.00,'2026-03-17 14:14:22',NULL),('7c58db61-f2ee-499f-85a4-25ca387247d8','IMP-20260316214522','1b6c31b1-80f1-48ea-b349-9ede73797d40','2026-03-16 21:42:42',750.00,'2026-03-16 21:45:22',NULL),('e7c1f986-d4f1-44c1-8d2e-8e9d344077c5','IMP-20260317141411','6225f094-214d-11f1-bc74-00155d480fff','2026-03-17 14:13:13',25000.00,'2026-03-17 14:14:12',NULL);
/*!40000 ALTER TABLE `import_orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inventories`
--

DROP TABLE IF EXISTS `inventories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inventories` (
  `id` char(36) NOT NULL,
  `product_id` char(36) NOT NULL,
  `quantity` int DEFAULT '0',
  `last_updated` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `inventories_ibfk_1` (`product_id`),
  CONSTRAINT `inventories_ibfk_1` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inventories`
--

LOCK TABLES `inventories` WRITE;
/*!40000 ALTER TABLE `inventories` DISABLE KEYS */;
INSERT INTO `inventories` VALUES ('1836d26e-a921-4afa-a0d0-df24648b2f46','4073269a-214d-11f1-bc74-00155d480fff',100,'2026-03-17 14:14:22'),('3b68cea3-2ad3-4515-819e-63f9aa716ff8','5eed3f4b-ff8a-4480-9e8d-016207cadbbb',5,'2026-03-17 14:13:39'),('45621a6d-d7b3-4c39-89cc-d6f831685735','40730eae-214d-11f1-bc74-00155d480fff',0,'2026-03-17 14:14:34'),('60f546f3-6552-4b20-a95e-f6a70d1c4f7a','40732b52-214d-11f1-bc74-00155d480fff',15,'2026-03-17 10:16:16'),('946075f6-ae3e-4ba8-a233-ba349a9dc23a','407323a2-214d-11f1-bc74-00155d480fff',50,'2026-03-17 14:15:01'),('b73c7003-a05b-465e-ac7f-49facd4b31ab','40731b31-214d-11f1-bc74-00155d480fff',100,'2026-03-17 14:14:12');
/*!40000 ALTER TABLE `inventories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inventory_transactions`
--

DROP TABLE IF EXISTS `inventory_transactions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inventory_transactions` (
  `id` char(36) NOT NULL,
  `product_id` char(36) DEFAULT NULL,
  `transaction_type` varchar(20) DEFAULT NULL,
  `quantity` int DEFAULT NULL,
  `reference_id` char(36) DEFAULT NULL,
  `note` varchar(500) DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `inventory_transactions_ibfk_1` (`product_id`),
  CONSTRAINT `inventory_transactions_ibfk_1` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inventory_transactions`
--

LOCK TABLES `inventory_transactions` WRITE;
/*!40000 ALTER TABLE `inventory_transactions` DISABLE KEYS */;
INSERT INTO `inventory_transactions` VALUES ('1b498292-eee9-4953-bfae-b6a0b84ef4aa','407323a2-214d-11f1-bc74-00155d480fff','OUT',50,'946075f6-ae3e-4ba8-a233-ba349a9dc23a','Xuất kho','2026-03-17 14:15:01'),('324cd20f-6438-42d4-8f2b-bc57dc587e80','40732b52-214d-11f1-bc74-00155d480fff','IN',15,'60f546f3-6552-4b20-a95e-f6a70d1c4f7a','Nhập kho','2026-03-17 10:16:16'),('384bd35f-0d18-4543-a207-b0d09f44df6b','40730eae-214d-11f1-bc74-00155d480fff','IN',15,'45621a6d-d7b3-4c39-89cc-d6f831685735','Nhập kho','2026-03-17 10:15:41'),('39638630-e831-4550-a709-9f0856c8b6fb','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','OUT',5,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Xuất kho','2026-03-16 22:39:21'),('40d16fe7-193a-4b9e-bd0e-23504cda0b77','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','OUT',5,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Xuất kho','2026-03-16 21:45:43'),('516f24fc-9837-4c2f-ad09-994c6f36c6b3','40731b31-214d-11f1-bc74-00155d480fff','OUT',5,'b73c7003-a05b-465e-ac7f-49facd4b31ab','Xuất kho','2026-03-17 10:16:39'),('5cc693ea-7a2c-4213-90fb-dc299ed56e4a','40731b31-214d-11f1-bc74-00155d480fff','IN',5,'b73c7003-a05b-465e-ac7f-49facd4b31ab','Nhập kho','2026-03-16 22:37:42'),('63768e34-d546-404f-a117-25281ce67999','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','OUT',10,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Xuất kho','2026-03-16 21:48:26'),('63b1465a-be0b-4bdc-8924-56ee42839af8','40730eae-214d-11f1-bc74-00155d480fff','OUT',15,'45621a6d-d7b3-4c39-89cc-d6f831685735','Xuất kho','2026-03-17 14:14:34'),('668ae06a-255e-47f5-bb0c-bdea7778cfc3','40731b31-214d-11f1-bc74-00155d480fff','IN',5,'b73c7003-a05b-465e-ac7f-49facd4b31ab','123456','2026-03-16 22:39:00'),('82af5fa0-69d8-4ce2-83eb-9f0e13408403','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','OUT',10,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Xuất kho','2026-03-17 14:12:08'),('95f68c76-ea32-45b7-8f2c-8a9de40893b8','407323a2-214d-11f1-bc74-00155d480fff','IN',100,'946075f6-ae3e-4ba8-a233-ba349a9dc23a','Nhập kho','2026-03-17 14:14:04'),('99f4241e-ecd4-4739-afbe-39d22a946c7b','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','IN',100,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Thiếu','2026-03-16 21:48:04'),('ae97493a-b51c-4982-ae3d-db0a0c6598e7','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','OUT',5,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Xuất kho','2026-03-17 14:11:47'),('bd82b0d5-e254-4295-a8ff-5ed836ddb28d','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','OUT',65,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Xuất kho','2026-03-17 14:13:39'),('da132f81-b76d-47cb-8a14-88195bed3ba3','40731b31-214d-11f1-bc74-00155d480fff','OUT',5,'b73c7003-a05b-465e-ac7f-49facd4b31ab','Xuất kho','2026-03-17 14:12:26'),('e536e6e2-d9b9-45f2-a2f7-3139eeaf528d','40731b31-214d-11f1-bc74-00155d480fff','IN',100,'b73c7003-a05b-465e-ac7f-49facd4b31ab','Nhập kho','2026-03-17 14:14:12'),('fbb3e69d-f266-4fe9-b6d1-29af7ae6f05d','4073269a-214d-11f1-bc74-00155d480fff','IN',100,'1836d26e-a921-4afa-a0d0-df24648b2f46','Nhập kho','2026-03-17 14:14:22'),('fe90f6b9-dbf4-4418-aa57-6843d348e86b','5eed3f4b-ff8a-4480-9e8d-016207cadbbb','IN',5,'3b68cea3-2ad3-4515-819e-63f9aa716ff8','Nhập kho','2026-03-16 21:45:22');
/*!40000 ALTER TABLE `inventory_transactions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `product_categories`
--

DROP TABLE IF EXISTS `product_categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `product_categories` (
  `id` char(36) NOT NULL,
  `name` varchar(255) NOT NULL,
  `description` text,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `product_categories`
--

LOCK TABLES `product_categories` WRITE;
/*!40000 ALTER TABLE `product_categories` DISABLE KEYS */;
INSERT INTO `product_categories` VALUES ('89d8c4df-4c67-49a9-b407-ae9523427520','Thực phẩm','','2026-03-16 21:41:45'),('a6f3fd2c-214d-11f1-bc74-00155d480fff','Đồ uống','Các loại nước uống','2026-03-16 22:34:42'),('a6f40844-214d-11f1-bc74-00155d480fff','Rau củ','Rau và củ tươi','2026-03-16 22:34:42'),('a6f4096f-214d-11f1-bc74-00155d480fff','Trái cây','Các loại trái cây','2026-03-16 22:34:42'),('a6f409fa-214d-11f1-bc74-00155d480fff','Hải sản','Cá tôm cua','2026-03-16 22:34:42'),('a6f40a76-214d-11f1-bc74-00155d480fff','Thịt','Các loại thịt','2026-03-16 22:34:42'),('a6f40aec-214d-11f1-bc74-00155d480fff','Đồ đông lạnh','Thực phẩm đông lạnh','2026-03-16 22:34:42'),('a6f40b72-214d-11f1-bc74-00155d480fff','Gia vị','Muối, đường, tiêu...','2026-03-16 22:34:42'),('a6f40bf1-214d-11f1-bc74-00155d480fff','Đồ hộp','Thực phẩm đóng hộp','2026-03-16 22:34:42'),('a6f40c6d-214d-11f1-bc74-00155d480fff','Bánh kẹo','Snack và bánh','2026-03-16 22:34:42'),('a6f40ce5-214d-11f1-bc74-00155d480fff','Sữa','Sữa và sản phẩm từ sữa','2026-03-16 22:34:42'),('a6f40efa-214d-11f1-bc74-00155d480fff','Đồ khô','Mì, miến, bún khô','2026-03-16 22:34:42'),('a6f40f86-214d-11f1-bc74-00155d480fff','Ngũ cốc','Gạo, đậu, hạt','2026-03-16 22:34:42'),('a6f41003-214d-11f1-bc74-00155d480fff','Thực phẩm chay','Đồ ăn chay','2026-03-16 22:34:42'),('a6f41096-214d-11f1-bc74-00155d480fff','Đồ ăn nhanh','Fast food','2026-03-16 22:34:42'),('a6f4111d-214d-11f1-bc74-00155d480fff','Đồ nhập khẩu','Hàng nhập khẩu','2026-03-16 22:34:42'),('a6f411a3-214d-11f1-bc74-00155d480fff','Đồ hữu cơ','Thực phẩm organic','2026-03-16 22:34:42'),('a6f4122d-214d-11f1-bc74-00155d480fff','Nước giải khát','Soda, nước ngọt','2026-03-16 22:34:42'),('a6f412a6-214d-11f1-bc74-00155d480fff','Trà cà phê','Trà và cà phê','2026-03-16 22:34:42'),('a6f4131c-214d-11f1-bc74-00155d480fff','Đồ gia dụng','Vật dụng gia đình','2026-03-16 22:34:42'),('c3fc183f-214d-11f1-bc74-00155d480fff','Đồ uống','Các loại nước uống','2026-03-16 22:35:30'),('c3fc2359-214d-11f1-bc74-00155d480fff','Rau củ','Rau và củ tươi','2026-03-16 22:35:30'),('c3fc24ca-214d-11f1-bc74-00155d480fff','Trái cây','Các loại trái cây','2026-03-16 22:35:30'),('c3fc254f-214d-11f1-bc74-00155d480fff','Hải sản','Cá tôm cua','2026-03-16 22:35:30'),('c3fc2608-214d-11f1-bc74-00155d480fff','Thịt','Các loại thịt','2026-03-16 22:35:30'),('c3fc2682-214d-11f1-bc74-00155d480fff','Đồ đông lạnh','Thực phẩm đông lạnh','2026-03-16 22:35:30'),('c3fc270f-214d-11f1-bc74-00155d480fff','Gia vị','Muối, đường, tiêu...','2026-03-16 22:35:30'),('c3fc278a-214d-11f1-bc74-00155d480fff','Đồ hộp','Thực phẩm đóng hộp','2026-03-16 22:35:30'),('c3fc280d-214d-11f1-bc74-00155d480fff','Bánh kẹo','Snack và bánh','2026-03-16 22:35:30'),('c3fc2888-214d-11f1-bc74-00155d480fff','Sữa','Sữa và sản phẩm từ sữa','2026-03-16 22:35:30'),('c3fc2a4c-214d-11f1-bc74-00155d480fff','Đồ khô','Mì, miến, bún khô','2026-03-16 22:35:30'),('c3fc2b04-214d-11f1-bc74-00155d480fff','Ngũ cốc','Gạo, đậu, hạt','2026-03-16 22:35:30'),('c3fc2b71-214d-11f1-bc74-00155d480fff','Thực phẩm chay','Đồ ăn chay','2026-03-16 22:35:30'),('c3fc2c23-214d-11f1-bc74-00155d480fff','Đồ ăn nhanh','Fast food','2026-03-16 22:35:30'),('c3fc2ca4-214d-11f1-bc74-00155d480fff','Đồ nhập khẩu','Hàng nhập khẩu','2026-03-16 22:35:30'),('c3fc2d83-214d-11f1-bc74-00155d480fff','Đồ hữu cơ','Thực phẩm organic','2026-03-16 22:35:30'),('c3fc2e05-214d-11f1-bc74-00155d480fff','Nước giải khát','Soda, nước ngọt','2026-03-16 22:35:30'),('c3fc2e8e-214d-11f1-bc74-00155d480fff','Trà cà phê','Trà và cà phê','2026-03-16 22:35:30'),('c3fc2fb3-214d-11f1-bc74-00155d480fff','Đồ gia dụng','Vật dụng gia đình','2026-03-16 22:35:30'),('c6f2dfd2-214d-11f1-bc74-00155d480fff','Đồ uống','Các loại nước uống','2026-03-16 22:35:35'),('c6f2e756-214d-11f1-bc74-00155d480fff','Rau củ','Rau và củ tươi','2026-03-16 22:35:35'),('c6f2e850-214d-11f1-bc74-00155d480fff','Trái cây','Các loại trái cây','2026-03-16 22:35:35'),('c6f2e8d9-214d-11f1-bc74-00155d480fff','Hải sản','Cá tôm cua','2026-03-16 22:35:35'),('c6f2e957-214d-11f1-bc74-00155d480fff','Thịt','Các loại thịt','2026-03-16 22:35:35'),('c6f2e9dc-214d-11f1-bc74-00155d480fff','Đồ đông lạnh','Thực phẩm đông lạnh','2026-03-16 22:35:35'),('c6f2ea61-214d-11f1-bc74-00155d480fff','Gia vị','Muối, đường, tiêu...','2026-03-16 22:35:35'),('c6f2eadc-214d-11f1-bc74-00155d480fff','Đồ hộp','Thực phẩm đóng hộp','2026-03-16 22:35:35'),('c6f2eb56-214d-11f1-bc74-00155d480fff','Bánh kẹo','Snack và bánh','2026-03-16 22:35:35'),('c6f2ec28-214d-11f1-bc74-00155d480fff','Sữa','Sữa và sản phẩm từ sữa','2026-03-16 22:35:35'),('c6f2eca9-214d-11f1-bc74-00155d480fff','Đồ khô','Mì, miến, bún khô','2026-03-16 22:35:35'),('c6f2ed29-214d-11f1-bc74-00155d480fff','Ngũ cốc','Gạo, đậu, hạt','2026-03-16 22:35:35'),('c6f2f236-214d-11f1-bc74-00155d480fff','Thực phẩm chay','Đồ ăn chay','2026-03-16 22:35:35'),('c6f2f330-214d-11f1-bc74-00155d480fff','Đồ ăn nhanh','Fast food','2026-03-16 22:35:35'),('c6f2f3c9-214d-11f1-bc74-00155d480fff','Đồ nhập khẩu','Hàng nhập khẩu','2026-03-16 22:35:35'),('c6f2f466-214d-11f1-bc74-00155d480fff','Đồ hữu cơ','Thực phẩm organic','2026-03-16 22:35:35'),('c6f2f4de-214d-11f1-bc74-00155d480fff','Nước giải khát','Soda, nước ngọt','2026-03-16 22:35:35'),('c6f2f554-214d-11f1-bc74-00155d480fff','Trà cà phê','Trà và cà phê','2026-03-16 22:35:35'),('c6f2f5d0-214d-11f1-bc74-00155d480fff','Đồ gia dụng','Vật dụng gia đình','2026-03-16 22:35:35');
/*!40000 ALTER TABLE `product_categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `id` char(36) NOT NULL,
  `product_code` varchar(50) NOT NULL,
  `name` varchar(255) NOT NULL,
  `category_id` char(36) DEFAULT NULL,
  `unit` varchar(50) DEFAULT NULL,
  `import_price` decimal(15,2) DEFAULT NULL,
  `export_price` decimal(15,2) DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `is_deleted` tinyint DEFAULT '0',
  PRIMARY KEY (`id`),
  UNIQUE KEY `product_code` (`product_code`),
  KEY `products_ibfk_1` (`category_id`),
  CONSTRAINT `products_ibfk_1` FOREIGN KEY (`category_id`) REFERENCES `product_categories` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES ('4073020a-214d-11f1-bc74-00155d480fff','2','Cá','a6f40aec-214d-11f1-bc74-00155d480fff','Kg',80000.00,100000.00,'2026-03-16 22:36:37',0),('40730cb5-214d-11f1-bc74-00155d480fff','3','Tôm','89d8c4df-4c67-49a9-b407-ae9523427520','kg',150000.00,180000.00,'2026-03-16 22:31:50',0),('40730eae-214d-11f1-bc74-00155d480fff','4','Cua','89d8c4df-4c67-49a9-b407-ae9523427520','kg',200000.00,230000.00,'2026-03-16 22:31:50',0),('40731b31-214d-11f1-bc74-00155d480fff','5','Gà','c3fc2608-214d-11f1-bc74-00155d480fff','Kg',90000.00,120000.00,'2026-03-16 22:37:05',0),('40731d61-214d-11f1-bc74-00155d480fff','6','Trứng','89d8c4df-4c67-49a9-b407-ae9523427520','vỉ',25000.00,35000.00,'2026-03-16 22:31:50',0),('40731ec9-214d-11f1-bc74-00155d480fff','7','Sữa','89d8c4df-4c67-49a9-b407-ae9523427520','hộp',20000.00,30000.00,'2026-03-16 22:31:50',0),('40732197-214d-11f1-bc74-00155d480fff','8','Bơ','89d8c4df-4c67-49a9-b407-ae9523427520','kg',70000.00,90000.00,'2026-03-16 22:31:50',0),('407323a2-214d-11f1-bc74-00155d480fff','9','Phô mai','89d8c4df-4c67-49a9-b407-ae9523427520','hộp',40000.00,55000.00,'2026-03-16 22:31:50',0),('4073252d-214d-11f1-bc74-00155d480fff','10','Táo','89d8c4df-4c67-49a9-b407-ae9523427520','kg',50000.00,70000.00,'2026-03-16 22:31:50',0),('4073269a-214d-11f1-bc74-00155d480fff','11','Cam','89d8c4df-4c67-49a9-b407-ae9523427520','kg',40000.00,60000.00,'2026-03-16 22:31:50',0),('407327e8-214d-11f1-bc74-00155d480fff','12','Chuối','89d8c4df-4c67-49a9-b407-ae9523427520','Kg',20000.00,30000.00,'2026-03-16 22:37:25',0),('407329ac-214d-11f1-bc74-00155d480fff','13','Dưa hấu','89d8c4df-4c67-49a9-b407-ae9523427520','kg',15000.00,25000.00,'2026-03-16 22:31:50',0),('40732b52-214d-11f1-bc74-00155d480fff','14','Khoai tây','89d8c4df-4c67-49a9-b407-ae9523427520','kg',20000.00,30000.00,'2026-03-16 22:31:50',0),('40732c7a-214d-11f1-bc74-00155d480fff','15','Cà rốt','89d8c4df-4c67-49a9-b407-ae9523427520','kg',18000.00,28000.00,'2026-03-16 22:31:50',0),('407332c2-214d-11f1-bc74-00155d480fff','16','Hành tây','89d8c4df-4c67-49a9-b407-ae9523427520','kg',22000.00,32000.00,'2026-03-16 22:31:50',0),('40733509-214d-11f1-bc74-00155d480fff','17','Tỏi','89d8c4df-4c67-49a9-b407-ae9523427520','kg',50000.00,70000.00,'2026-03-16 22:31:50',0),('40733674-214d-11f1-bc74-00155d480fff','18','Ớt','89d8c4df-4c67-49a9-b407-ae9523427520','kg',30000.00,45000.00,'2026-03-16 22:31:50',0),('407337af-214d-11f1-bc74-00155d480fff','19','Rau cải','89d8c4df-4c67-49a9-b407-ae9523427520','kg',10000.00,20000.00,'2026-03-16 22:31:50',0),('407338dc-214d-11f1-bc74-00155d480fff','20','Xà lách','89d8c4df-4c67-49a9-b407-ae9523427520','kg',12000.00,22000.00,'2026-03-16 22:31:50',0),('5eed3f4b-ff8a-4480-9e8d-016207cadbbb','1','Thịt','89d8c4df-4c67-49a9-b407-ae9523427520','100',NULL,NULL,'2026-03-16 21:41:54',0);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `suppliers`
--

DROP TABLE IF EXISTS `suppliers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `suppliers` (
  `id` char(36) NOT NULL,
  `name` varchar(255) NOT NULL,
  `address` varchar(500) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `email` varchar(255) DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `is_deleted` tinyint DEFAULT '0',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `suppliers`
--

LOCK TABLES `suppliers` WRITE;
/*!40000 ALTER TABLE `suppliers` DISABLE KEYS */;
INSERT INTO `suppliers` VALUES ('1b6c31b1-80f1-48ea-b349-9ede73797d40','Toan','Nghệ An','032711554474','123@gmail.com','2026-03-16 21:41:24',1),('6225de0e-214d-11f1-bc74-00155d480fff','Công ty Minh Anh','Hà Nội','0900000001','minhanh@gmail.com','2026-03-16 22:32:46',0),('6225eed2-214d-11f1-bc74-00155d480fff','Công ty Hoàng Long','Hải Phòng','0900000002','hoanglong@gmail.com','2026-03-16 22:32:46',0),('6225f094-214d-11f1-bc74-00155d480fff','Công ty Phú Quý','Đà Nẵng','0900000003','phuquy@gmail.com','2026-03-16 22:32:46',0),('6225f162-214d-11f1-bc74-00155d480fff','Công ty Thành Công','TP HCM','0900000004','thanhcong@gmail.com','2026-03-16 22:32:46',0),('6225f1f5-214d-11f1-bc74-00155d480fff','Công ty Đại Phát','Bình Dương','0900000005','daiphat@gmail.com','2026-03-16 22:32:46',0),('6225f27e-214d-11f1-bc74-00155d480fff','Công ty Hưng Thịnh','Đồng Nai','0900000006','hungthinh@gmail.com','2026-03-16 22:32:46',0),('6225f309-214d-11f1-bc74-00155d480fff','Công ty An Phát','Cần Thơ','0900000007','anphat@gmail.com','2026-03-16 22:32:46',0),('6225f391-214d-11f1-bc74-00155d480fff','Công ty Ngọc Hà','Huế','0900000008','ngocha@gmail.com','2026-03-16 22:32:46',0),('6225f413-214d-11f1-bc74-00155d480fff','Công ty Việt Nhật','Quảng Ninh','0900000009','vietnhat@gmail.com','2026-03-16 22:32:46',0),('6225f499-214d-11f1-bc74-00155d480fff','Công ty Thái Bình','Nam Định','0900000010','thaibinh@gmail.com','2026-03-16 22:32:46',0),('6225f536-214d-11f1-bc74-00155d480fff','Công ty Hoà Bình','Hà Nam','0900000011','hoabinh@gmail.com','2026-03-16 22:32:46',0),('6225f5bb-214d-11f1-bc74-00155d480fff','Công ty Á Châu','Nha Trang','0900000012','achau@gmail.com','2026-03-16 22:32:46',0),('6225f63f-214d-11f1-bc74-00155d480fff','Công ty Đại Nam','Bắc Ninh','0900000013','dainam@gmail.com','2026-03-16 22:32:46',0),('6225f6c2-214d-11f1-bc74-00155d480fff','Công ty Kim Long','Hải Dương','0900000014','kimlong@gmail.com','2026-03-16 22:32:46',0),('6225f74a-214d-11f1-bc74-00155d480fff','Công ty Trường Phát','Thanh Hoá','0900000015','truongphat@gmail.com','2026-03-16 22:32:46',0),('6225f7ce-214d-11f1-bc74-00155d480fff','Công ty Tân Phú','Quảng Bình','0900000016','tanphu@gmail.com','2026-03-16 22:32:46',0),('6225f88c-214d-11f1-bc74-00155d480fff','Công ty Hoàng Gia','Bình Thuận','0900000017','hoanggia@gmail.com','2026-03-16 22:32:46',0),('6225f90e-214d-11f1-bc74-00155d480fff','Công ty Phúc An','An Giang','0900000018','phucan@gmail.com','2026-03-16 22:32:46',0),('6225f98d-214d-11f1-bc74-00155d480fff','Công ty Thành Đạt','Vũng Tàu','0900000019','thanhdat@gmail.com','2026-03-16 22:32:46',0);
/*!40000 ALTER TABLE `suppliers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `id` char(36) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `full_name` varchar(255) DEFAULT NULL,
  `role` varchar(20) DEFAULT NULL,
  `created_at` datetime DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `username` (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES ('0557ed4b-2146-11f1-bc74-00155d480fff','admin','123456','Administrator','admin','2026-03-16 21:40:04'),('055820a6-2146-11f1-bc74-00155d480fff','staff','123456','Staff User','staff','2026-03-16 21:40:04');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-17 20:24:42
