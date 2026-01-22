-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Gegenereerd op: 04 apr 2024 om 00:07
-- Serverversie: 10.4.28-MariaDB
-- PHP-versie: 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `casus_pizza`
--

-- --------------------------------------------------------

--
-- Tabelstructuur voor tabel `customers`
--

CREATE TABLE `customers` (
  `CustomerID` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Address` varchar(255) NOT NULL,
  `City` varchar(100) NOT NULL,
  `PostalCode` varchar(10) NOT NULL,
  `OrderDateTime` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Gegevens worden geëxporteerd voor tabel `customers`
--

INSERT INTO `customers` (`CustomerID`, `Name`, `Address`, `City`, `PostalCode`, `OrderDateTime`) VALUES
(39, 'test1', 'test1', 'test1', 'test1', '2024-04-03 22:38:38'),
(40, 'test1', 'test1', 'test1', 'test1', '2024-04-03 22:38:38'),
(41, 'test1', 'test1', 'test1', 'test1', '2024-04-03 22:45:02'),
(42, 'test2', 'test2', 'test2', 'test2', '2024-04-03 23:21:18'),
(43, 'test3', 'test3', 'test3', 'test3', '2024-04-03 23:55:25'),
(44, 'test4', 'test4', 'test4', 'test4', '2024-04-04 00:03:02'),
(45, 'test4', 'test4', 'test4', 'test4', '2024-04-04 00:03:02');

-- --------------------------------------------------------

--
-- Tabelstructuur voor tabel `orders`
--

CREATE TABLE `orders` (
  `OrderID` int(11) NOT NULL,
  `CustomerID` int(11) DEFAULT NULL,
  `OrderDateTime` datetime NOT NULL,
  `PizzaID` int(11) DEFAULT NULL,
  `PizzaToppings` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Gegevens worden geëxporteerd voor tabel `orders`
--

INSERT INTO `orders` (`OrderID`, `CustomerID`, `OrderDateTime`, `PizzaID`, `PizzaToppings`) VALUES
(39, 41, '2024-04-03 22:45:02', 2, 'Mushrooms'),
(40, 42, '2024-04-03 23:21:18', 1, 'Onions'),
(41, 43, '2024-04-03 23:55:25', 1, 'Onions'),
(42, 44, '2024-04-04 00:03:02', 1, 'Onions'),
(43, 45, '2024-04-04 00:03:02', 2, 'Mushrooms');

-- --------------------------------------------------------

--
-- Tabelstructuur voor tabel `order_toppings`
--

CREATE TABLE `order_toppings` (
  `OrderToppingID` int(11) NOT NULL,
  `PIzzaID` int(11) NOT NULL,
  `OrderID` int(11) NOT NULL,
  `ToppingID` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Tabelstructuur voor tabel `pizzas`
--

CREATE TABLE `pizzas` (
  `PizzaID` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `Description` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Gegevens worden geëxporteerd voor tabel `pizzas`
--

INSERT INTO `pizzas` (`PizzaID`, `Name`, `Price`, `Description`) VALUES
(1, 'Margherita', 8.99, 'Classic tomato sauce and mozzarella cheese'),
(2, 'Pepperoni', 9.99, 'Tomato sauce, mozzarella cheese, and pepperoni slices'),
(3, 'Hawaiian', 10.99, 'Tomato sauce, mozzarella cheese, ham, and pineapple'),
(4, 'Vegetarian', 9.49, 'Tomato sauce, mozzarella cheese, bell peppers, onions, mushrooms, and olives');

-- --------------------------------------------------------

--
-- Tabelstructuur voor tabel `pizza_toppings`
--

CREATE TABLE `pizza_toppings` (
  `PizzaID` int(11) NOT NULL,
  `ToppingID` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Gegevens worden geëxporteerd voor tabel `pizza_toppings`
--

INSERT INTO `pizza_toppings` (`PizzaID`, `ToppingID`) VALUES
(1, 3),
(2, 1),
(2, 2),
(2, 5),
(3, 2),
(3, 3),
(3, 4),
(4, 1);

-- --------------------------------------------------------

--
-- Tabelstructuur voor tabel `toppings`
--

CREATE TABLE `toppings` (
  `ToppingID` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `Description` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Gegevens worden geëxporteerd voor tabel `toppings`
--

INSERT INTO `toppings` (`ToppingID`, `Name`, `Price`, `Description`) VALUES
(1, 'Mushrooms', 1.50, 'Sliced mushrooms'),
(2, 'Olives', 1.00, 'Black olives'),
(3, 'Onions', 0.75, 'Sliced onions'),
(4, 'Bell Peppers', 1.25, 'Assorted bell peppers'),
(5, 'Extra Cheese', 2.00, 'Additional mozzarella cheese');

--
-- Indexen voor geëxporteerde tabellen
--

--
-- Indexen voor tabel `customers`
--
ALTER TABLE `customers`
  ADD PRIMARY KEY (`CustomerID`);

--
-- Indexen voor tabel `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`OrderID`),
  ADD KEY `CustomerID` (`CustomerID`);

--
-- Indexen voor tabel `order_toppings`
--
ALTER TABLE `order_toppings`
  ADD PRIMARY KEY (`OrderToppingID`),
  ADD KEY `OrderID` (`OrderID`),
  ADD KEY `PIzzaID` (`PIzzaID`);

--
-- Indexen voor tabel `pizzas`
--
ALTER TABLE `pizzas`
  ADD PRIMARY KEY (`PizzaID`);

--
-- Indexen voor tabel `pizza_toppings`
--
ALTER TABLE `pizza_toppings`
  ADD PRIMARY KEY (`PizzaID`,`ToppingID`),
  ADD KEY `fk_topping_id` (`ToppingID`);

--
-- Indexen voor tabel `toppings`
--
ALTER TABLE `toppings`
  ADD PRIMARY KEY (`ToppingID`);

--
-- AUTO_INCREMENT voor geëxporteerde tabellen
--

--
-- AUTO_INCREMENT voor een tabel `customers`
--
ALTER TABLE `customers`
  MODIFY `CustomerID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=46;

--
-- AUTO_INCREMENT voor een tabel `orders`
--
ALTER TABLE `orders`
  MODIFY `OrderID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=44;

--
-- AUTO_INCREMENT voor een tabel `order_toppings`
--
ALTER TABLE `order_toppings`
  MODIFY `OrderToppingID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT voor een tabel `pizzas`
--
ALTER TABLE `pizzas`
  MODIFY `PizzaID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT voor een tabel `toppings`
--
ALTER TABLE `toppings`
  MODIFY `ToppingID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Beperkingen voor geëxporteerde tabellen
--

--
-- Beperkingen voor tabel `orders`
--
ALTER TABLE `orders`
  ADD CONSTRAINT `fk_customer_id` FOREIGN KEY (`CustomerID`) REFERENCES `customers` (`CustomerID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Beperkingen voor tabel `order_toppings`
--
ALTER TABLE `order_toppings`
  ADD CONSTRAINT `order_toppings_ibfk_1` FOREIGN KEY (`OrderID`) REFERENCES `orders` (`OrderID`),
  ADD CONSTRAINT `order_toppings_ibfk_2` FOREIGN KEY (`PIzzaID`) REFERENCES `pizzas` (`PizzaID`);

--
-- Beperkingen voor tabel `pizza_toppings`
--
ALTER TABLE `pizza_toppings`
  ADD CONSTRAINT `fk_pizza_id` FOREIGN KEY (`PizzaID`) REFERENCES `pizzas` (`PizzaID`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_topping_id` FOREIGN KEY (`ToppingID`) REFERENCES `toppings` (`ToppingID`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
