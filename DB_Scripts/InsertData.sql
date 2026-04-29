-- נתוני דמה 
-- 1. הכנסת 3 ספקים
INSERT INTO Suppliers (SupplierName, Phone, Email)
VALUES 
('All Gift Wholesale', '050-1112222', 'office@allgift.co.il'),
('Premium Wraps', '052-3334444', 'sales@p-wraps.com'),
('Design & More', '054-5556666', 'info@designmore.com');

-- 2. הכנסת 3 מוצרים 
INSERT INTO Products (Barcode, ProductName, Price, CurrentStock, MinStockThreshold, SupplierID)
VALUES 
('BR-100', 'Red Satin Ribbon 2cm', 4.50, 100, 15, 1),
('GB-202', 'Large Cardboard Box', 12.90, 45, 10, 1),
('PP-50', 'Floral Wrapping Paper', 3.00, 200, 50, 2);