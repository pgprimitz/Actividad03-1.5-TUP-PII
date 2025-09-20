CREATE DATABASE [DB_PII_ACT_PRAC_01_2025]
GO
USE [DB_PII_ACT_PRAC_01_2025]
GO

CREATE TABLE Articles (
    idArticle INT IDENTITY(1,1),
    articleName VARCHAR(50),
    priceUnitary INT,
	active BIT
    CONSTRAINT pk_article PRIMARY KEY (idArticle)
);

CREATE TABLE PaymentMethods (
    idPaymentMethod INT IDENTITY(1,1),
    paymentName VARCHAR(50)
    CONSTRAINT pk_PaymentMethod PRIMARY KEY (idPaymentMethod)
);

CREATE TABLE Budgets (
    idBudget INT IDENTITY(1,1),
    budgetDate DATETIME,
	client VARCHAR(50),
    idPaymentMethod INT,
	active BIT
    CONSTRAINT pk_idBudget PRIMARY KEY (idBudget),
    CONSTRAINT fk_PaymentMethod FOREIGN KEY (idPaymentMethod) REFERENCES PaymentMethods(idPaymentMethod)
);

CREATE TABLE BudgetsDetails (
    idBudgetDetails INT IDENTITY(1,1),
    idArticle INT,
	quantity INT,
	idBudget INT
    CONSTRAINT pk_idBudgetDetails PRIMARY KEY (idBudgetDetails),
	CONSTRAINT fk_idArticle FOREIGN KEY (idArticle) REFERENCES Articles(idArticle),
    CONSTRAINT fk_idBudget FOREIGN KEY (idBudget) REFERENCES Budgets(idBudget)
);

-- Datos cargados a la BD
INSERT INTO Articles (articleName, priceUnitary, active) VALUES
('Lenovo ThinkPad Laptop', 1200, 1),
('Logitech Mouse', 25, 1),
('Mechanical Keyboard', 80, 1),
('Samsung 24-inch Monitor', 200, 1),
('1TB SSD Drive', 150, 1);

INSERT INTO PaymentMethods (paymentName) VALUES
('Cash'),
('Credit Card'),
('Debit Card'),
('Bank Transfer');

INSERT INTO Budgets (budgetDate, client, idPaymentMethod, active) VALUES
(GETDATE(), 'John Smith', 1, 1),
(GETDATE(), 'Emily Johnson', 2, 1),
(GETDATE(), 'Michael Brown', 3, 1);

-- Budget 1 (John Smith)
INSERT INTO BudgetsDetails (idArticle, quantity, idBudget) VALUES
(1, 1, 1),  -- 1 Lenovo ThinkPad Laptop
(1, 2, 2),  -- 2 Logitech Mouse
(1, 5, 1);  -- 1 SSD Drive

-- Budget 2 (Emily Johnson)
INSERT INTO BudgetsDetails (idArticle, quantity, idBudget) VALUES
(2, 3, 1),  -- 1 Mechanical Keyboard
(2, 4, 2);  -- 2 Samsung Monitors

-- Budget 3 (Michael Brown)
INSERT INTO BudgetsDetails (idArticle, quantity, idBudget) VALUES
(3, 1, 1),  -- 1 Lenovo ThinkPad Laptop
(3, 3, 1),  -- 1 Mechanical Keyboard
(3, 5, 2);  -- 2 SSD Drives


------------------------------------------
----- SP que se usan en el Programa. -----
------------------------------------------


-- 001 Obtener todos los articulos de nuestra DB
GO
CREATE PROCEDURE SP_GetAll_Articles
as
select * from Articles
GO

-- Prueba de ejecucion 001
-- Execute SP_GetAll_Articles


-- 002 Obtener articulo por ID
use DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_GetByID_Article
	@idFilter int=1
as
select * from Articles
where idArticle=@idFilter

-- Prueba de ejecucion 002
-- Execute SP_GetByID_Article @idFilter=2

-- 003 Remover articulo por ID
GO
use DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_Delete_Article
	@idFilter int
as
BEGIN
UPDATE Articles SET active = 0 where idArticle=@idFilter
END

-- Prueba de ejecucion 003
-- Execute SP_Delete_Article @idFilter=10
--INSERT INTO Articles (articleName, priceUnitary, active) VALUES ('PEPE Laptop', 1000, 1)
--Execute SP_GetAll_Articles


-- 004 Añadir o Actualizar un articulo basandonos en su ID
GO
use DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_Save_Article
	@idArticle int = 0,
	@articleName varchar(50) = '', 
	@priceUnitary int = 0, 
	@active bit = 1
as
BEGIN
	IF @idArticle = 0
		BEGIN
			INSERT INTO Articles (articleName, priceUnitary, active)
			VALUES (@articleName, @priceUnitary, 1);
		END
	ELSE
		BEGIN
			update Articles
			set 
				articleName = @articleName, 
				priceUnitary = @priceUnitary, 
				active = @active
			where idArticle=@idArticle
		END
END
GO

-- 005 Obtener todas las facturas y detalles facturas
use DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_RECUPERAR_FACTURA
AS
select b.*, bd.*
from Budgets b
join BudgetsDetails bd on b.idBudget=bd.idBudget

-- Prueba de ejecucion 005
-- Execute SP_RECUPERAR_FACTURA


-- 006 Obtener detalles facturas por id
GO
use DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_RECUPERAR_FACTURA_POR_ID
@id int=0
AS
select b.*, bd.*
from Budgets b
join BudgetsDetails bd on b.idBudget=bd.idBudget
where (bd.idBudgetDetails = @id)

-- Prueba de ejecucion 006
-- Execute SP_RECUPERAR_FACTURA_POR_ID @id=2


-- 007 Eliminar una Factura
GO
use DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_ELIMINAR_FACTURA_POR_ID
	@idFilter int
as
BEGIN
	UPDATE Budgets SET active = 0 WHERE idBudget=@idFilter;
END

-- Prueba de ejecucion 007
-- Execute SP_ELIMINAR_FACTURA_POR_ID @idFilter=1

-- 008 Añadir una factura
GO
use DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_INSERTAR_FACTURA
	@idBudget INT OUTPUT,
	@client VARCHAR(50),
    @idPaymentMethod INT,
	@active BIT
as
BEGIN
	INSERT INTO Budgets (budgetDate, client, idPaymentMethod, active) VALUES (GETDATE(), @client, @idPaymentMethod, @active)
	SET @idBudget= SCOPE_IDENTITY();
END
GO
-- Prueba de ejecucion 008
--Execute SP_INSERTAR_FACTURA @idBudget=0, @client='PEPON LO L 2', @idPaymentMethod=1, @active=1
--SELECT * FROM Budgets

-- Actualizar NO USAR
		--BEGIN
		--	update Budgets
		--	set 
		--		client = @client,
		--		idPaymentMethod = @idPaymentMethod,
		--		active = @active
		--	where idBudget=@idBudget;
		--END

-- Insertar un detalle con la factura 010
USE DB_PII_ACT_PRAC_01_2025
GO
CREATE PROCEDURE SP_INSERTAR_DETALLE_FACTURA
	@idArticle int,
	@quantity int,
	@idBudget int
as
BEGIN
	INSERT INTO BudgetsDetails (idArticle, quantity, idBudget)
	values (@idArticle,@quantity,@idBudget)
END
GO
-- Prueba de ejecucion 010
--select * from BudgetsDetails
--select * from Budgets
--EXECUTE SP_INSERTAR_DETALLE_FACTURA @idArticle=1, @quantity=2, @idBudget=8
--EXECUTE SP_INSERTAR_DETALLE_FACTURA @idArticle=2, @quantity=4, @idBudget=8
