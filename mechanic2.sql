-- MySQL dump 10.13  Distrib 8.0.45, for Win64 (x86_64)
--
-- Host: localhost    Database: mechanic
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
-- Table structure for table `car_brands`
--

DROP TABLE IF EXISTS `car_brands`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `car_brands` (
  `brand_id` int NOT NULL AUTO_INCREMENT,
  `brand_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`brand_id`),
  UNIQUE KEY `brand_name` (`brand_name`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `car_brands`
--

LOCK TABLES `car_brands` WRITE;
/*!40000 ALTER TABLE `car_brands` DISABLE KEYS */;
INSERT INTO `car_brands` VALUES (5,'BMW'),(4,'Kia'),(1,'Lada'),(2,'Toyota'),(3,'Volkswagen');
/*!40000 ALTER TABLE `car_brands` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `car_models`
--

DROP TABLE IF EXISTS `car_models`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `car_models` (
  `model_id` int NOT NULL AUTO_INCREMENT,
  `brand_id` int NOT NULL,
  `model_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`model_id`),
  UNIQUE KEY `unique_brand_model` (`brand_id`,`model_name`),
  CONSTRAINT `fk_model_brand` FOREIGN KEY (`brand_id`) REFERENCES `car_brands` (`brand_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `car_models`
--

LOCK TABLES `car_models` WRITE;
/*!40000 ALTER TABLE `car_models` DISABLE KEYS */;
INSERT INTO `car_models` VALUES (2,1,'Granta'),(1,1,'Vesta'),(3,2,'Camry'),(4,2,'Land Cruiser'),(5,3,'Polo'),(6,3,'Tiguan'),(7,4,'Rio'),(8,4,'Sportage'),(9,5,'M5');
/*!40000 ALTER TABLE `car_models` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cars`
--

DROP TABLE IF EXISTS `cars`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cars` (
  `car_id` int NOT NULL AUTO_INCREMENT,
  `client_id` int NOT NULL,
  `model_id` int NOT NULL,
  `vin` varchar(17) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `license_plate` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `year` int DEFAULT NULL,
  `mileage` int DEFAULT '0',
  PRIMARY KEY (`car_id`),
  UNIQUE KEY `vin` (`vin`),
  KEY `fk_car_client` (`client_id`),
  KEY `fk_car_model` (`model_id`),
  CONSTRAINT `fk_car_client` FOREIGN KEY (`client_id`) REFERENCES `clients` (`client_id`) ON DELETE CASCADE,
  CONSTRAINT `fk_car_model` FOREIGN KEY (`model_id`) REFERENCES `car_models` (`model_id`),
  CONSTRAINT `cars_chk_1` CHECK ((`year` between 1950 and 2030))
) ENGINE=InnoDB AUTO_INCREMENT=33 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cars`
--

LOCK TABLES `cars` WRITE;
/*!40000 ALTER TABLE `cars` DISABLE KEYS */;
INSERT INTO `cars` VALUES (1,1,1,'XTA21150053912345','А123ВС36',2020,45000),(2,2,5,'WVWZZZ1KZAW123456','В456ЕК36',2018,89000),(3,3,3,'JT2BF22K1W0123456','С789МН36',2019,60000),(4,4,7,'KNAFX411AF1234567','Е012ОР36',2021,25000),(5,5,2,'XTA21150053912346','К345РС36',2017,120000),(6,6,6,'WVWZZZ1KZAW123457','М678ТУ36',2022,15000),(7,7,4,'JT2BF22K1W0123457','Н901ФХ36',2015,180000),(8,8,8,'KNAFX411AF1234568','О234ЦЧ36',2020,55000),(9,9,1,'XTA21150053912347','Р567ШЩ36',2021,30000),(10,10,3,'JT2BF22K1W0123458','Т890ЭЮ36',2016,140000),(11,11,5,'WVWZZZ1KZAW123458','У123ЯА36',2019,70000),(12,12,7,'KNAFX411AF1234569','Ф456БВ36',2022,10000),(13,13,2,'XTA21150053912348','Х789ГД36',2018,95000),(14,14,4,'JT2BF22K1W0123459','Ц012ЕЖ36',2014,200000),(15,15,6,'WVWZZZ1KZAW123459','Ч345ЗИ36',2023,5000),(16,16,8,'KNAFX411AF1234570','Ш678КЛ36',2021,40000),(17,17,1,'XTA21150053912349','Щ901МН36',2019,85000),(18,18,3,'JT2BF22K1W0123460','Э234ОП36',2017,110000),(19,19,5,'WVWZZZ1KZAW123460','Ю567РС36',2020,60000),(20,20,7,'KNAFX411AF1234571','Я890ТУ36',2022,20000),(21,1,3,'JT2BF22K1W0123461','А123ВС37',2021,35000),(22,5,1,'XTA21150053912350','В456ЕК37',2018,90000),(23,8,4,'JT2BF22K1W0123462','С789МН37',2016,150000),(24,12,6,'WVWZZZ1KZAW123461','Е012ОР37',2023,10000),(25,15,2,'XTA21150053912351','К345РС37',2019,75000),(26,18,8,'KNAFX411AF1234572','М678ТУ37',2020,50000),(27,3,5,'WVWZZZ1KZAW123462','Н901ФХ37',2017,105000),(28,7,7,'KNAFX411AF1234573','О234ЦЧ37',2021,45000),(29,10,1,'XTA21150053912352','Р567ШЩ37',2022,25000),(30,14,3,'JT2BF22K1W0123463','Т890ЭЮ37',2015,170000),(31,18,3,'777','А123МР',NULL,0),(32,1,3,'121','А000МР36',NULL,0);
/*!40000 ALTER TABLE `cars` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `clients`
--

DROP TABLE IF EXISTS `clients`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `clients` (
  `client_id` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `first_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `middle_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `discount_card` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Номер дисконтной карты',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`client_id`),
  UNIQUE KEY `phone` (`phone`),
  UNIQUE KEY `discount_card` (`discount_card`)
) ENGINE=InnoDB AUTO_INCREMENT=23 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clients`
--

LOCK TABLES `clients` WRITE;
/*!40000 ALTER TABLE `clients` DISABLE KEYS */;
INSERT INTO `clients` VALUES (1,'Горских','Алексей','Владимирович','+79161234567','gorskih@mail.ru','DC-1001','2026-11-20 10:18:47'),(2,'Смирнова','Ольга','Игоревна','+79167654321','smirnova@yandex.ru',NULL,'2026-11-20 10:18:47'),(3,'Кузнецов','Дмитрий','Алексеевич','+79031112233','kuznetsov@mail.ru','DC-1002','2026-11-20 10:18:47'),(4,'Попова','Анна','Сергеевна','+79204445566','popova@gmail.com',NULL,'2026-11-20 10:18:47'),(5,'Васильев','Игорь','Петрович','+79617778899','vasiliev@mail.ru',NULL,'2026-11-20 10:18:47'),(6,'Михайлова','Елена','Владимировна','+79851239876','mihailova@bk.ru','DC-1003','2026-11-20 10:18:47'),(7,'Новиков','Андрей','Николаевич','+79994561230',NULL,NULL,'2026-11-20 10:18:47'),(8,'Федорова','Мария','Александровна','+79778889900','fed@mail.ru',NULL,'2026-11-20 10:18:47'),(9,'Морозов','Сергей','Иванович','+79150001122',NULL,'DC-1004','2026-11-20 10:18:47'),(10,'Волкова','Татьяна','Олеговна','+79221113344','volkova@list.ru',NULL,'2026-11-20 10:18:47'),(11,'Соколов','Павел','Дмитриевич','+79032224455',NULL,NULL,'2026-11-20 10:18:47'),(12,'Лебедева','Ирина','Александровна','+79613335566','lebedeva@mail.ru',NULL,'2026-11-20 10:18:47'),(13,'Козлов','Максим','Сергеевич','+79854446677',NULL,NULL,'2026-11-20 10:18:47'),(14,'Егорова','Ольга','Ивановна','+79065557788','egorova@yandex.ru','DC-1005','2026-11-20 10:18:47'),(15,'Степанов','Артем','Владимирович','+79677778899',NULL,NULL,'2026-11-20 10:18:47'),(16,'Николаева','Дарья','Алексеевна','+79889990011','nikolaeva@mail.ru',NULL,'2026-11-20 10:18:47'),(17,'Орлов','Владислав','Игоревич','+79091112233',NULL,NULL,'2026-11-20 10:18:47'),(18,'Андреева','Светлана','Петровна','+79132223344','andreeva@bk.ru',NULL,'2026-11-20 10:18:47'),(19,'Макаров','Денис','Сергеевич','+79543334455',NULL,NULL,'2026-11-20 10:18:47'),(20,'Захарова','Ксения','Андреевна','+79764445566','zaharova@list.ru',NULL,'2026-11-20 10:18:47'),(22,'Пащенко','Данил',NULL,'+79007779898',NULL,NULL,'2026-11-20 13:07:22');
/*!40000 ALTER TABLE `clients` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_parts`
--

DROP TABLE IF EXISTS `order_parts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_parts` (
  `order_part_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `part_id` int NOT NULL,
  `quantity` int NOT NULL,
  `actual_price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`order_part_id`),
  KEY `fk_op_order` (`order_id`),
  KEY `fk_op_part` (`part_id`),
  CONSTRAINT `fk_op_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE,
  CONSTRAINT `fk_op_part` FOREIGN KEY (`part_id`) REFERENCES `parts` (`part_id`)
) ENGINE=InnoDB AUTO_INCREMENT=23 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_parts`
--

LOCK TABLES `order_parts` WRITE;
/*!40000 ALTER TABLE `order_parts` DISABLE KEYS */;
INSERT INTO `order_parts` VALUES (1,1,1,1,3500.00),(2,1,2,1,600.00),(3,2,4,1,3000.00),(4,3,1,1,3500.00),(5,3,6,1,1600.00),(6,4,5,1,2500.00),(7,5,3,1,800.00),(8,5,8,1,1200.00),(9,6,1,1,3500.00),(10,6,7,1,7500.00),(11,7,4,1,3000.00),(12,8,9,1,1400.00),(13,9,10,1,600.00),(14,10,4,1,3000.00),(15,10,5,1,2500.00),(16,11,1,1,3500.00),(17,11,2,1,600.00),(18,12,4,1,3000.00),(19,13,6,1,1600.00),(20,14,7,1,7500.00),(21,14,1,1,3500.00),(22,15,8,1,1200.00);
/*!40000 ALTER TABLE `order_parts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_services`
--

DROP TABLE IF EXISTS `order_services`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_services` (
  `order_service_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `service_id` int NOT NULL,
  `mechanic_id` int DEFAULT NULL,
  `actual_price` decimal(10,2) NOT NULL,
  `status` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT 'Выполнено',
  PRIMARY KEY (`order_service_id`),
  KEY `fk_os_order` (`order_id`),
  KEY `fk_os_service` (`service_id`),
  KEY `fk_os_mechanic` (`mechanic_id`),
  CONSTRAINT `fk_os_mechanic` FOREIGN KEY (`mechanic_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `fk_os_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE,
  CONSTRAINT `fk_os_service` FOREIGN KEY (`service_id`) REFERENCES `services` (`service_id`)
) ENGINE=InnoDB AUTO_INCREMENT=27 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_services`
--

LOCK TABLES `order_services` WRITE;
/*!40000 ALTER TABLE `order_services` DISABLE KEYS */;
INSERT INTO `order_services` VALUES (1,1,1,3,1500.00,'Выполнено'),(2,1,2,3,2000.00,'Выполнено'),(3,2,3,4,2500.00,'Выполнено'),(4,2,5,3,2500.00,'Выполнено'),(5,3,1,4,1500.00,'Выполнено'),(6,3,7,4,1500.00,'Выполнено'),(7,4,4,3,2500.00,'Выполнено'),(8,5,2,4,2000.00,'Выполнено'),(9,5,8,4,1500.00,'Выполнено'),(10,6,1,3,1500.00,'Выполнено'),(11,6,6,3,2000.00,'Выполнено'),(12,7,10,4,2000.00,'Выполнено'),(13,7,3,4,2500.00,'Выполнено'),(14,8,9,3,1500.00,'Выполнено'),(15,8,1,3,1500.00,'Выполнено'),(16,9,5,4,2500.00,'Выполнено'),(17,10,2,3,2000.00,'Выполнено'),(18,10,4,3,2500.00,'Выполнено'),(19,11,1,4,1500.00,'Выполнено'),(20,12,3,3,2500.00,'Выполнено'),(21,12,5,3,2500.00,'Выполнено'),(22,13,7,4,1500.00,'Выполнено'),(23,13,8,4,1500.00,'Выполнено'),(24,14,6,3,2000.00,'Выполнено'),(25,15,1,4,1500.00,'Выполнено'),(26,15,2,4,2000.00,'Выполнено');
/*!40000 ALTER TABLE `order_services` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_status_history`
--

DROP TABLE IF EXISTS `order_status_history`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_status_history` (
  `history_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `old_status_id` int DEFAULT NULL,
  `new_status_id` int NOT NULL,
  `changed_by` int NOT NULL,
  `change_date` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`history_id`),
  KEY `fk_osh_order` (`order_id`),
  KEY `fk_osh_old` (`old_status_id`),
  KEY `fk_osh_new` (`new_status_id`),
  KEY `fk_osh_user` (`changed_by`),
  CONSTRAINT `fk_osh_new` FOREIGN KEY (`new_status_id`) REFERENCES `order_statuses` (`status_id`),
  CONSTRAINT `fk_osh_old` FOREIGN KEY (`old_status_id`) REFERENCES `order_statuses` (`status_id`),
  CONSTRAINT `fk_osh_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE,
  CONSTRAINT `fk_osh_user` FOREIGN KEY (`changed_by`) REFERENCES `users` (`user_id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_status_history`
--

LOCK TABLES `order_status_history` WRITE;
/*!40000 ALTER TABLE `order_status_history` DISABLE KEYS */;
INSERT INTO `order_status_history` VALUES (1,1,1,2,2,'2026-11-20 10:18:48'),(2,1,2,3,3,'2026-11-20 10:18:48'),(3,2,1,3,2,'2026-11-20 10:18:48'),(4,3,1,2,2,'2026-11-20 10:18:48'),(5,3,2,6,2,'2026-11-20 10:18:48');
/*!40000 ALTER TABLE `order_status_history` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_statuses`
--

DROP TABLE IF EXISTS `order_statuses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_statuses` (
  `status_id` int NOT NULL AUTO_INCREMENT,
  `status_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Новый, Диагностика, В работе, Ожидание запчастей, Готов, Выдан, Отменен',
  PRIMARY KEY (`status_id`),
  UNIQUE KEY `status_name` (`status_name`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_statuses`
--

LOCK TABLES `order_statuses` WRITE;
/*!40000 ALTER TABLE `order_statuses` DISABLE KEYS */;
INSERT INTO `order_statuses` VALUES (3,'В работе'),(6,'Выдан'),(5,'Готов'),(2,'Диагностика'),(1,'Новый'),(4,'Ожидание запчастей'),(7,'Отменен');
/*!40000 ALTER TABLE `order_statuses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `order_id` int NOT NULL AUTO_INCREMENT,
  `order_number` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Формат: ZN-YYYYMMDD-001',
  `client_id` int NOT NULL,
  `car_id` int NOT NULL,
  `status_id` int NOT NULL DEFAULT '1',
  `manager_id` int NOT NULL COMMENT 'Кто принял авто',
  `mechanic_id` int DEFAULT NULL COMMENT 'Кто назначен на ремонт',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `closed_at` timestamp NULL DEFAULT NULL,
  `notes` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`order_id`),
  UNIQUE KEY `order_number` (`order_number`),
  KEY `fk_order_client` (`client_id`),
  KEY `fk_order_car` (`car_id`),
  KEY `fk_order_status` (`status_id`),
  KEY `fk_order_manager` (`manager_id`),
  KEY `fk_order_mechanic` (`mechanic_id`),
  CONSTRAINT `fk_order_car` FOREIGN KEY (`car_id`) REFERENCES `cars` (`car_id`),
  CONSTRAINT `fk_order_client` FOREIGN KEY (`client_id`) REFERENCES `clients` (`client_id`),
  CONSTRAINT `fk_order_manager` FOREIGN KEY (`manager_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `fk_order_mechanic` FOREIGN KEY (`mechanic_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `fk_order_status` FOREIGN KEY (`status_id`) REFERENCES `order_statuses` (`status_id`)
) ENGINE=InnoDB AUTO_INCREMENT=33 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,'ZN-20231120-001',3,3,2,2,4,'2026-11-19 10:18:47',NULL,NULL),(2,'ZN-20231120-002',10,10,3,2,4,'2026-11-18 10:18:47',NULL,NULL),(3,'ZN-20231120-003',14,14,6,2,4,'2026-11-17 10:18:47',NULL,NULL),(4,'ZN-20231120-004',11,11,5,2,4,'2026-11-16 10:18:47',NULL,NULL),(5,'ZN-20231120-005',20,20,3,2,3,'2026-11-15 10:18:47',NULL,NULL),(6,'ZN-20231120-006',10,10,2,2,4,'2026-11-14 10:18:47',NULL,NULL),(7,'ZN-20231120-007',18,18,4,2,3,'2026-11-13 10:18:47',NULL,NULL),(8,'ZN-20231120-008',6,6,5,2,4,'2026-11-12 10:18:47',NULL,NULL),(9,'ZN-20231120-009',10,10,4,2,4,'2026-11-11 10:18:47',NULL,NULL),(10,'ZN-20231120-010',3,3,6,2,3,'2026-11-10 10:18:47',NULL,NULL),(11,'ZN-20231120-011',12,12,5,2,3,'2026-11-09 10:18:47',NULL,NULL),(12,'ZN-20231120-012',5,5,5,2,4,'2026-11-08 10:18:47',NULL,NULL),(13,'ZN-20231120-013',15,15,5,2,4,'2026-11-07 10:18:47',NULL,NULL),(14,'ZN-20231120-014',20,20,5,2,3,'2026-11-06 10:18:47',NULL,NULL),(15,'ZN-20231120-015',2,2,2,2,4,'2026-11-05 10:18:47',NULL,NULL),(16,'ZN-20231120-016',17,17,1,2,3,'2026-11-04 10:18:47',NULL,NULL),(17,'ZN-20231120-017',1,1,6,2,4,'2026-11-03 10:18:47',NULL,NULL),(18,'ZN-20231120-018',1,1,3,2,3,'2026-11-02 10:18:47',NULL,NULL),(19,'ZN-20231120-019',20,20,6,2,3,'2026-11-01 10:18:47',NULL,NULL),(20,'ZN-20231120-020',7,7,2,2,3,'2026-10-31 10:18:47',NULL,NULL),(21,'ZN-20231120-021',11,11,4,2,3,'2026-10-30 10:18:47',NULL,NULL),(22,'ZN-20231120-022',6,6,1,2,4,'2026-10-29 10:18:47',NULL,NULL),(23,'ZN-20231120-023',10,10,6,2,4,'2026-10-28 10:18:47',NULL,NULL),(24,'ZN-20231120-024',2,2,4,2,4,'2026-10-27 10:18:47',NULL,NULL),(25,'ZN-20231120-025',12,12,6,2,4,'2026-10-26 10:18:47',NULL,NULL),(26,'ZN-20231120-026',3,3,4,2,4,'2026-10-25 10:18:48',NULL,NULL),(27,'ZN-20231120-027',3,3,6,2,3,'2026-10-24 10:18:48',NULL,NULL),(28,'ZN-20231120-028',20,20,3,2,3,'2026-10-23 10:18:48',NULL,NULL),(29,'ZN-20231120-029',4,4,5,2,4,'2026-10-22 10:18:48',NULL,NULL),(30,'ZN-20231120-030',3,3,1,2,3,'2026-10-21 10:18:48',NULL,NULL),(31,'ZN-20261120-001',1,32,1,1,3,'2026-11-20 14:26:11',NULL,NULL),(32,'ZN-20261124-001',4,4,6,1,4,'2026-11-24 10:09:23',NULL,NULL);
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `parts`
--

DROP TABLE IF EXISTS `parts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `parts` (
  `part_id` int NOT NULL AUTO_INCREMENT,
  `part_name` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `article` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Артикул',
  `purchase_price` decimal(10,2) NOT NULL,
  `retail_price` decimal(10,2) NOT NULL,
  `quantity_in_stock` int DEFAULT '0',
  PRIMARY KEY (`part_id`),
  UNIQUE KEY `article` (`article`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `parts`
--

LOCK TABLES `parts` WRITE;
/*!40000 ALTER TABLE `parts` DISABLE KEYS */;
INSERT INTO `parts` VALUES (1,'Масло моторное 5W-40 (4л)','OIL-5W40-4L',2000.00,3500.00,60),(2,'Фильтр масляный Lada','FLT-LADA-01',300.00,600.00,100),(3,'Фильтр воздушный Lada','FLT-LADA-AIR',400.00,800.00,80),(4,'Колодки тормозные передние','BRK-FRT-01',1500.00,3000.00,30),(5,'Колодки тормозные задние','BRK-REAR-01',1200.00,2500.00,25),(6,'Свечи зажигания (комплект 4шт)','SPK-4PCS-01',800.00,1600.00,40),(7,'Ремень ГРМ с роликами','TMB-BELT-01',4000.00,7500.00,10),(8,'Фильтр салонный угольный','FLT-CAB-01',600.00,1200.00,60),(9,'Антифриз G12 (5л)','CLT-G12-5L',700.00,1400.00,35),(10,'Тормозная жидкость DOT-4','BRK-FLD-4',300.00,600.00,45);
/*!40000 ALTER TABLE `parts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `role_id` int NOT NULL AUTO_INCREMENT,
  `role_code` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'admin, manager, mechanic',
  `role_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`role_id`),
  UNIQUE KEY `role_code` (`role_code`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'admin','Администратор'),(2,'manager','Мастер-приемщик'),(3,'mechanic','Автомеханик');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `services`
--

DROP TABLE IF EXISTS `services`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `services` (
  `service_id` int NOT NULL AUTO_INCREMENT,
  `service_name` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `standard_hours` decimal(4,2) NOT NULL COMMENT 'Нормо-часы',
  `price_per_hour` decimal(10,2) NOT NULL,
  `total_price` decimal(10,2) GENERATED ALWAYS AS ((`standard_hours` * `price_per_hour`)) STORED,
  PRIMARY KEY (`service_id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `services`
--

LOCK TABLES `services` WRITE;
/*!40000 ALTER TABLE `services` DISABLE KEYS */;
INSERT INTO `services` (`service_id`, `service_name`, `standard_hours`, `price_per_hour`) VALUES (1,'Замена масла ДВС',0.50,1500.00),(2,'Компьютерная диагностика',1.00,2000.00),(3,'Замена тормозных колодок (перед)',1.50,2500.00),(4,'Замена тормозных колодок (зад)',1.50,2500.00),(5,'Развал-схождение',1.00,2500.00),(6,'Замена ремня ГРМ',3.00,2000.00),(7,'Замена свечей зажигания',0.80,1500.00),(8,'Замена воздушного фильтра',0.30,1500.00),(9,'Замена салонного фильтра',0.40,1500.00),(10,'Ремонт ходовой части (диагностика)',2.00,2000.00);
/*!40000 ALTER TABLE `services` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `suppliers`
--

DROP TABLE IF EXISTS `suppliers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `suppliers` (
  `supplier_id` int NOT NULL AUTO_INCREMENT,
  `company_name` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `inn` varchar(12) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `is_active` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`supplier_id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `suppliers`
--

LOCK TABLES `suppliers` WRITE;
/*!40000 ALTER TABLE `suppliers` DISABLE KEYS */;
INSERT INTO `suppliers` VALUES (1,'ООО \"АвтоДеталь\"','7701234567','+74951234567','sales@autodetal.ru',1),(2,'ИП Смирнов (Запчасти)','770123456789','+79031234567','smirnov@parts.ru',1),(3,'ООО \"Иномарка-Сервис\"','7801234567','+78129876543','info@inomarka.ru',1);
/*!40000 ALTER TABLE `suppliers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `supply_orders`
--

DROP TABLE IF EXISTS `supply_orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `supply_orders` (
  `supply_id` int NOT NULL AUTO_INCREMENT,
  `supplier_id` int NOT NULL,
  `part_id` int NOT NULL,
  `quantity` int NOT NULL,
  `supply_date` date NOT NULL,
  `total_cost` decimal(10,2) NOT NULL,
  PRIMARY KEY (`supply_id`),
  KEY `fk_supply_supplier` (`supplier_id`),
  KEY `fk_supply_part` (`part_id`),
  CONSTRAINT `fk_supply_part` FOREIGN KEY (`part_id`) REFERENCES `parts` (`part_id`),
  CONSTRAINT `fk_supply_supplier` FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`supplier_id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `supply_orders`
--

LOCK TABLES `supply_orders` WRITE;
/*!40000 ALTER TABLE `supply_orders` DISABLE KEYS */;
INSERT INTO `supply_orders` VALUES (1,1,1,10,'2026-11-27',700.00);
/*!40000 ALTER TABLE `supply_orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `system_logs`
--

DROP TABLE IF EXISTS `system_logs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `system_logs` (
  `log_id` bigint NOT NULL AUTO_INCREMENT,
  `user_id` int DEFAULT NULL,
  `action_type` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `table_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `record_id` int DEFAULT NULL,
  `details` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `log_date` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`log_id`),
  KEY `fk_log_user` (`user_id`),
  CONSTRAINT `fk_log_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `system_logs`
--

LOCK TABLES `system_logs` WRITE;
/*!40000 ALTER TABLE `system_logs` DISABLE KEYS */;
/*!40000 ALTER TABLE `system_logs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `login` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `password_hash` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `password_salt` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `role_id` int NOT NULL,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `login` (`login`),
  KEY `fk_user_role` (`role_id`),
  CONSTRAINT `fk_user_role` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Иванов Иван (Директор)','admin','Nzp37TNjOJu1qDbVCT7IVoeQBg03i4JPgB1AwuaCmqc=','mtQ0USZd17gMxdT/1yTfhQ==','+79990001122',1,1,'2026-11-20 10:18:47'),(2,'Петров Петр (Мастер)','manager','Z9y8X7w6V5u4T3s2R1q0P9o8N7m6L5k4J3h2G1f0E9d=','a1s2d3f4g5h6j7k8l9q0wert=','+79990003344',2,1,'2026-11-20 10:18:47'),(3,'Сидоров Семен (Механик)','mechanic','Q1w2E3r4T5y6U7i8O9p0A1s2D3f4G5h6J7k8L9z0X1c=','z1x2c3v4b5n6m7q8w9e0rtYu=','+79990005566',3,1,'2026-11-20 10:18:47'),(4,'Кузнецов Олег (Механик)','mechanic2','Q1w2E3r4T5y6U7i8O9p0A1s2D3f4G5h6J7k8L9z0X1c=','z1x2c3v4b5n6m7q8w9e0rtYu=','+79990007788',3,1,'2026-11-20 10:18:47'),(6,'Ляпин Олег Николаевич','mechanic3','zs0BmSSEReW8SFQx60xaH3jsjI3hEjtmd47ceTYjf20=','0erzA4ea6AnLzftnTGBZDg==','+79103435687',3,1,'2026-11-24 09:39:28'),(7,'Горских Никита Владимирович','admin1','8zAYOmR677rLJ/LlUi3AxaGh9SqU7JB69v724ntcFw0=','mHpuSQ1xpqSrmd9wewQ3VQ==','79008008080',1,1,'2026-11-24 10:10:30');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary view structure for view `vw_order_totals`
--

DROP TABLE IF EXISTS `vw_order_totals`;
/*!50001 DROP VIEW IF EXISTS `vw_order_totals`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_order_totals` AS SELECT 
 1 AS `order_id`,
 1 AS `order_number`,
 1 AS `total_services`,
 1 AS `total_parts`,
 1 AS `grand_total`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_orders_full`
--

DROP TABLE IF EXISTS `vw_orders_full`;
/*!50001 DROP VIEW IF EXISTS `vw_orders_full`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_orders_full` AS SELECT 
 1 AS `order_id`,
 1 AS `order_number`,
 1 AS `client_name`,
 1 AS `client_phone`,
 1 AS `car_brand`,
 1 AS `car_model`,
 1 AS `license_plate`,
 1 AS `status_name`,
 1 AS `manager_name`,
 1 AS `mechanic_name`,
 1 AS `created_at`,
 1 AS `closed_at`*/;
SET character_set_client = @saved_cs_client;

--
-- Final view structure for view `vw_order_totals`
--

/*!50001 DROP VIEW IF EXISTS `vw_order_totals`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_order_totals` AS select `o`.`order_id` AS `order_id`,`o`.`order_number` AS `order_number`,ifnull((select sum(`os`.`actual_price`) from `order_services` `os` where (`os`.`order_id` = `o`.`order_id`)),0) AS `total_services`,ifnull((select sum((`op`.`actual_price` * `op`.`quantity`)) from `order_parts` `op` where (`op`.`order_id` = `o`.`order_id`)),0) AS `total_parts`,(ifnull((select sum(`os`.`actual_price`) from `order_services` `os` where (`os`.`order_id` = `o`.`order_id`)),0) + ifnull((select sum((`op`.`actual_price` * `op`.`quantity`)) from `order_parts` `op` where (`op`.`order_id` = `o`.`order_id`)),0)) AS `grand_total` from `orders` `o` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_orders_full`
--

/*!50001 DROP VIEW IF EXISTS `vw_orders_full`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_orders_full` AS select `o`.`order_id` AS `order_id`,`o`.`order_number` AS `order_number`,concat(`c`.`last_name`,' ',`c`.`first_name`,' ',ifnull(`c`.`middle_name`,'')) AS `client_name`,`c`.`phone` AS `client_phone`,`b`.`brand_name` AS `car_brand`,`m`.`model_name` AS `car_model`,`car`.`license_plate` AS `license_plate`,`s`.`status_name` AS `status_name`,`u`.`full_name` AS `manager_name`,ifnull(`mec`.`full_name`,'Не назначен') AS `mechanic_name`,`o`.`created_at` AS `created_at`,`o`.`closed_at` AS `closed_at` from (((((((`orders` `o` join `clients` `c` on((`o`.`client_id` = `c`.`client_id`))) join `cars` `car` on((`o`.`car_id` = `car`.`car_id`))) join `car_models` `m` on((`car`.`model_id` = `m`.`model_id`))) join `car_brands` `b` on((`m`.`brand_id` = `b`.`brand_id`))) join `order_statuses` `s` on((`o`.`status_id` = `s`.`status_id`))) join `users` `u` on((`o`.`manager_id` = `u`.`user_id`))) left join `users` `mec` on((`o`.`mechanic_id` = `mec`.`user_id`))) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-27  1:26:35
