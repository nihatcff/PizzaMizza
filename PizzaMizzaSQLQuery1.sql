CREATE DATABASE PizzaMizzaDB

use PizzaMizzaDB

CREATE TABLE Menu(
Id INT PRIMARY KEY IDENTITY,
[Name] NVARCHAR(32) NOT NULL,
Price DECIMAL(18,2) NOT NULL CHECK(Price>0),
IngredientsCount INT NOT NULL 
)

INSERT INTO Menu
VALUES
('Pepperoni',12,10),
('Margherita', 9.99, 5),
('BBQ Chicken', 14.25, 7);

SELECT * FROM Menu

DELETE FROM Menu WHERE Id= 