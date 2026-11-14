PRAGMA foreign_keys = ON;
-- 1. Suppliers (id 1, 2, 3)
INSERT INTO suppliers(suppliername, addressline, contactperson, email, phone)
VALUES
    ('Kvarngården AB', 'Kvarnvägen 1, 41101 Göteborg', 'Anna Berg', 'anna@kvarngarden.se', '031-111111'),
    ('Söta Sverige AB', 'Sockergatan 5, 21120 Malmö', 'Erik Lund', 'erik@sotasverige.se', '040-222222'),
    ('Mejeri Norr AB', 'Mjölkvägen 9, 90325 Umeå', 'Sara Holm', 'sara@mejerinorr.se', '090-333333');

-- 2. Products (id 1, 2, 3)
INSERT INTO products(productname)
VALUES
    ('Kanelbulle'),
    ('Kardemummabulle'),
    ('Limpa');

-- 3. Ingredients (id 1..7)
INSERT INTO ingredients(articlenumber, ingredientname, priceperkg, supplier_id, stockkg, reorderlevelkg)
VALUES
    ('KG-100', 'Vetemjöl',    12.50, 1, 40, 25),   -- id 1
    ('KG-101', 'Jäst',        60.00, 1,  2,  1),   -- id 2
    ('SS-200', 'Strösocker',  15.00, 2,  8, 10),   -- id 3  (below reorder level!)
    ('SS-201', 'Kanel',      180.00, 2,  1,  0.5), -- id 4
    ('SS-202', 'Kardemumma', 450.00, 2, 0.2, 0.5), -- id 5  (below reorder level!)
    ('MN-300', 'Smör',        95.00, 3, 15, 10),   -- id 6
    ('MN-301', 'Mjölk',       14.00, 3, 20, 15);   -- id 7

-- 4. Recipes (product_id, ingredient_id, kg per batch)
INSERT INTO recipes(product_id, ingredient_id, quantitykg)
VALUES
    (1, 1, 1.00), (1, 2, 0.05), (1, 3, 0.15), (1, 4, 0.02), (1, 6, 0.20), (1, 7, 0.30),  -- Kanelbulle
    (2, 1, 1.00), (2, 2, 0.05), (2, 3, 0.15), (2, 5, 0.01), (2, 6, 0.20), (2, 7, 0.30),  -- Kardemummabulle
    (3, 1, 1.20), (3, 2, 0.03), (3, 7, 0.50);                                              -- Limpa

-- 5. Purchases
INSERT INTO purchases(ingredient_id, quantitykg, purchasedate)
VALUES
    (1, 50, '2026-11-01'),
    (3, 20, '2026-11-01'),
    (6, 25, '2026-11-03'),
    (1, 25, '2026-11-08'),
    (7, 30, '2026-11-10');

