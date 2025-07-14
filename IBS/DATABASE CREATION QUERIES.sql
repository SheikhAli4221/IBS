-- SQL Queries for Project of DB
CREATE DATABASE IF NOT EXISTS billing_solution;

USE billing_solution;

CREATE TABLE IF NOT EXISTS user(
u_id INT PRIMARY KEY,
u_name VARCHAR(255),
u_cnic VARCHAR (255),
u_role VARCHAR(255)
);

CREATE TABLE IF NOT EXISTS user_contact(
u_id INT,
u_email VARCHAR(255),
u_phone VARCHAR(20),
FOREIGN KEY (u_id) REFERENCES user(u_id)
	ON DELETE CASCADE
	ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS supplier(
sup_id INT PRIMARY KEY,
sup_name VARCHAR(255),
sup_company VARCHAR(255),
sup_role VARCHAR(255)
);

CREATE TABLE IF NOT EXISTS sup_pmnt(
sup_id INT,
pmnt_id INT,
pmnt_date DATE,
pmnt_amount INT,
balance INT,
total INT,
FOREIGN KEY (sup_id) REFERENCES supplier(sup_id)
	ON DELETE CASCADE
	ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS sup_contact(
sup_id INT,
sup_email VARCHAR(255),
sup_phone VARCHAR(20),
FOREIGN KEY (sup_id) REFERENCES supplier(sup_id)
	ON DELETE CASCADE
	ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS stock(
prod_id INT PRIMARY KEY,
prod_name VARCHAR(255),
buy_price INT,
sale_price INT,
category VARCHAR(255),
quantity INT
);

CREATE TABLE IF NOT EXISTS invoice(
inv_id INT PRIMARY KEY AUTO_INCREMENT,
inv_date DATE,
grand_total INT
);

CREATE TABLE IF NOT EXISTS `order`(
inv_id INT,
prod_id INT,
ord_quantity INT,
ord_total INT,
FOREIGN KEY (inv_id) REFERENCES invoice(inv_id)
	ON DELETE CASCADE
	ON UPDATE CASCADE,
FOREIGN KEY (prod_id) REFERENCES stock(prod_id)
	ON DELETE CASCADE
	ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS `return`(
ret_id INT PRIMARY KEY AUTO_INCREMENT,
inv_id INT,
prod_id INT,
ret_quantity INT,
ret_total INT,
FOREIGN KEY (inv_id) REFERENCES invoice(inv_id)
	ON DELETE CASCADE
	ON UPDATE CASCADE,
FOREIGN KEY (prod_id) REFERENCES stock(prod_id)
	ON DELETE CASCADE
	ON UPDATE CASCADE
);

DELIMITER $$

CREATE TRIGGER before_return_insert
BEFORE INSERT ON `return`
FOR EACH ROW
BEGIN
    DECLARE sale_price DECIMAL(10,2) DEFAULT 0;

    -- Check if the product exists and has a valid sale price
    SELECT s.sale_price INTO sale_price
    FROM stock s
    WHERE s.prod_id = NEW.prod_id
    LIMIT 1;

    IF sale_price IS NULL THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Product not found or sale_price is NULL in stock table.';
    ELSE
        SET NEW.ret_total = sale_price * NEW.ret_quantity;
    END IF;
END$$

DELIMITER ;


DELIMITER ;

DELIMITER $$

CREATE TRIGGER trg_calc_balance_before_insert
BEFORE INSERT ON sup_pmnt
FOR EACH ROW
BEGIN
    -- Calculate the remaining balance
    SET NEW.balance = NEW.total - NEW.pmnt_amount;
END;
$$

DELIMITER ;


-- END OF DATABASE CREATION QUERIES