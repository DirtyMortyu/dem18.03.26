-- MySQL dump 10.13  Distrib 8.0.36, for Win64 (x86_64)
--
-- Host: cfif31.ru    Database: ISPr25-22_KonkinMA_Sportmaster_EXAM
-- ------------------------------------------------------
-- Server version	8.0.45-0ubuntu0.24.04.1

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
-- Table structure for table `Category`
--

DROP TABLE IF EXISTS `Category`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Category` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Category`
--

LOCK TABLES `Category` WRITE;
/*!40000 ALTER TABLE `Category` DISABLE KEYS */;
INSERT INTO `Category` VALUES (1,'Мячи'),(2,'Обувь'),(3,'Тренажеры'),(4,'Лыжный спорт'),(5,'Экипировка'),(6,'Силовые'),(7,'Кардио'),(8,'Фитнес'),(9,'Одежда'),(10,'Туризм'),(11,'Единоборства'),(12,'Теннис'),(13,'Плавание');
/*!40000 ALTER TABLE `Category` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Manufacturer`
--

DROP TABLE IF EXISTS `Manufacturer`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Manufacturer` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=25 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Manufacturer`
--

LOCK TABLES `Manufacturer` WRITE;
/*!40000 ALTER TABLE `Manufacturer` DISABLE KEYS */;
INSERT INTO `Manufacturer` VALUES (1,'Adidas'),(2,'Nike'),(3,'Kettler'),(4,'Fischer'),(5,'СпортМастер'),(6,'Fischer'),(7,'Spalding'),(8,'Mikasa'),(9,'Demix'),(10,'Torneo'),(11,'Barbell'),(12,'Reebok'),(13,'Puma'),(14,'Under Armour'),(15,'Outventure'),(16,'Nordway'),(17,'Deuter'),(18,'Stanley'),(19,'Everlast'),(20,'Venum'),(21,'Wilson'),(22,'Head'),(23,'Speedo'),(24,'Joss');
/*!40000 ALTER TABLE `Manufacturer` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Order`
--

DROP TABLE IF EXISTS `Order`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Order` (
  `idOrder` int NOT NULL AUTO_INCREMENT,
  `Itemnumber` varchar(45) DEFAULT NULL,
  `Data_order` varchar(45) NOT NULL,
  `Data_delivery` varchar(45) NOT NULL,
  `pickup point` int NOT NULL,
  `user` int NOT NULL,
  `code_to_receive` int NOT NULL,
  `order_status` int NOT NULL,
  PRIMARY KEY (`idOrder`),
  KEY `4_idx` (`pickup point`),
  KEY `5_idx` (`user`),
  KEY `Fk__idx` (`order_status`),
  CONSTRAINT `fk_` FOREIGN KEY (`user`) REFERENCES `User` (`idUser`),
  CONSTRAINT `Fk_order` FOREIGN KEY (`order_status`) REFERENCES `Order_status` (`id`),
  CONSTRAINT `fk_point` FOREIGN KEY (`pickup point`) REFERENCES `Pickup point` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Order`
--

LOCK TABLES `Order` WRITE;
/*!40000 ALTER TABLE `Order` DISABLE KEYS */;
/*!40000 ALTER TABLE `Order` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Order_status`
--

DROP TABLE IF EXISTS `Order_status`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Order_status` (
  `id` int NOT NULL,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Order_status`
--

LOCK TABLES `Order_status` WRITE;
/*!40000 ALTER TABLE `Order_status` DISABLE KEYS */;
INSERT INTO `Order_status` VALUES (1,'Доставлен'),(2,'Отменен'),(3,'Формируется');
/*!40000 ALTER TABLE `Order_status` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Pickup point`
--

DROP TABLE IF EXISTS `Pickup point`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Pickup point` (
  `id` int NOT NULL,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Pickup point`
--

LOCK TABLES `Pickup point` WRITE;
/*!40000 ALTER TABLE `Pickup point` DISABLE KEYS */;
INSERT INTO `Pickup point` VALUES (1,'ул. Ленина, 15'),(2,'Пр. Мира, 42'),(3,'ул. Пушкина, 10'),(4,'ул. Ленина, 15'),(5,'ул. Гагарина, 8'),(6,'пр. Строителей, 1'),(7,'ул. Чехова, 33'),(8,'ул. Кирова, 12'),(9,'пер. Тихий, 4'),(10,'бульвар Роз, 7'),(11,'ул. Садовая, 19'),(12,'пр. Победы, 50'),(13,'ул. Новая, 2'),(14,'ул. Северная, 9'),(15,'ул. Южная, 11'),(16,'ул. Ленина, 15'),(17,'пр. Ленина, 100'),(18,'ул. Советская, 3'),(19,'ул. Труда, 14'),(20,'ул. Зеленая, 8'),(21,'пер. Школьный, 1'),(22,'ул. Цветочная, 5'),(23,'пр. Мира, 42'),(24,'ул. Гагарина, 8'),(25,'ул. Чехова, 33'),(26,'бульвар Роз, 7'),(27,'пр. Строителей, 1'),(28,'ул. Кирова, 12'),(29,'ул. Садовая, 19'),(30,'Пр. Мира, 42');
/*!40000 ALTER TABLE `Pickup point` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Role`
--

DROP TABLE IF EXISTS `Role`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Role` (
  `id` int NOT NULL,
  `name` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Role`
--

LOCK TABLES `Role` WRITE;
/*!40000 ALTER TABLE `Role` DISABLE KEYS */;
INSERT INTO `Role` VALUES (1,'Клиент');
/*!40000 ALTER TABLE `Role` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Suplier`
--

DROP TABLE IF EXISTS `Suplier`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Suplier` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Suplier`
--

LOCK TABLES `Suplier` WRITE;
/*!40000 ALTER TABLE `Suplier` DISABLE KEYS */;
INSERT INTO `Suplier` VALUES (1,'ООО СпортОпт'),(2,'ЗАО АктивЛайф'),(3,'ИП Смирнов'),(4,'ЗАО Актив'),(5,'ИП Иванов'),(6,'ЗАО Актив'),(7,'ООО ФитнесПро'),(8,'ООО ОбувьПро'),(9,'ООО Текстиль'),(10,'ООО ТурСнаб'),(11,'ООО Ринг'),(12,'ООО ВодаСпорт');
/*!40000 ALTER TABLE `Suplier` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Tovar`
--

DROP TABLE IF EXISTS `Tovar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Tovar` (
  `idTovar` int NOT NULL AUTO_INCREMENT,
  `Item number` varchar(45) NOT NULL,
  `name` varchar(45) NOT NULL,
  `unit` varchar(45) NOT NULL,
  `price` decimal(12,0) NOT NULL,
  `supliplier` int NOT NULL,
  `manufacturer` int NOT NULL,
  `category` int NOT NULL,
  `discount` varchar(45) DEFAULT NULL,
  `quantity` int NOT NULL,
  `description` text NOT NULL,
  `photo` varchar(256) DEFAULT NULL,
  PRIMARY KEY (`idTovar`,`quantity`),
  KEY `1_idx` (`manufacturer`),
  KEY `2_idx` (`supliplier`),
  KEY `3_idx` (`category`),
  CONSTRAINT `1` FOREIGN KEY (`manufacturer`) REFERENCES `Manufacturer` (`id`),
  CONSTRAINT `2` FOREIGN KEY (`supliplier`) REFERENCES `Suplier` (`id`),
  CONSTRAINT `3` FOREIGN KEY (`category`) REFERENCES `Category` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Tovar`
--

LOCK TABLES `Tovar` WRITE;
/*!40000 ALTER TABLE `Tovar` DISABLE KEYS */;
INSERT INTO `Tovar` VALUES (1,'P-001','Мяч футбольный Pro','шт',4500,1,1,1,'1',15,'Профессиональный мяч','1');
/*!40000 ALTER TABLE `Tovar` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `User`
--

DROP TABLE IF EXISTS `User`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `User` (
  `idUser` int NOT NULL,
  `Fullname` varchar(45) NOT NULL,
  `User_Login` varchar(45) NOT NULL,
  `User_Password` varchar(45) NOT NULL,
  `phone` varchar(45) NOT NULL,
  `email` varchar(45) NOT NULL,
  `role` int NOT NULL,
  PRIMARY KEY (`idUser`),
  KEY `FK_user_idx` (`role`),
  CONSTRAINT `FK_user` FOREIGN KEY (`role`) REFERENCES `Role` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `User`
--

LOCK TABLES `User` WRITE;
/*!40000 ALTER TABLE `User` DISABLE KEYS */;
INSERT INTO `User` VALUES (1,'Сидоров Алексей Михайлович','client_001','hash45678','+7 (911) 000-11-22','sidorov@mail.ru',1);
/*!40000 ALTER TABLE `User` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-04-16 17:09:35
