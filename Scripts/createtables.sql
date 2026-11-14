-- SQLite
CREATE TABLE suppliers(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    suppliername VARCHAR(80) NOT NULL UNIQUE,
    addressline VARCHAR(60) NOT NULL,
    contactperson VARCHAR(80) NOT NULL,
    email VARCHAR(128) NOT NULL,
    phone VARCHAR(15) NOT NULL
);

CREATE TABLE products(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    productname VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE ingredients(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    articlenumber VARCHAR(15) NOT NULL UNIQUE,
    ingredientname VARCHAR(80) NOT NULL,
    priceperkg FLOAT NOT NULL,
    supplier_id INTEGER NOT NULL,
    CONSTRAINT fk_supplier FOREIGN KEY(supplier_id) REFERENCES suppliers(id)
);

CREATE TABLE recipes(
    product_id INTEGER NOT NULL,
    ingredient_id INTEGER NOT NULL,
    quantitykg FLOAT NOT NULL,
    CONSTRAINT pk_recipes PRIMARY KEY(product_id, ingredient_id),
    CONSTRAINT fk_product FOREIGN KEY(product_id) REFERENCES products(id),
    CONSTRAINT fk_ingredient FOREIGN KEY(ingredient_id) REFERENCES ingredients(id)
);

CREATE TABLE purchases(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    ingredient_id INTEGER NOT NULL,
    quantitykg FLOAT NOT NULL,
    purchasedate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_purchase_ingredient FOREIGN KEY(ingredient_id) REFERENCES ingredients(id)
);

