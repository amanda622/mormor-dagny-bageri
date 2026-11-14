SELECT ingredientname, priceperkg, suppliername, contactperson
FROM ingredients INNER JOIN suppliers
    ON ingredients.supplier_id = suppliers.id;

SELECT productname, ingredientname, quantitykg, suppliername
FROM products INNER JOIN recipes
    ON products.id = recipes.product_id INNER JOIN ingredients
    ON recipes.ingredient_id = ingredients.id INNER JOIN suppliers
    ON ingredients.supplier_id = suppliers.id
ORDER BY productname;

SELECT DISTINCT productname, suppliername
FROM products INNER JOIN recipes
    ON products.id = recipes.product_id INNER JOIN ingredients
    ON recipes.ingredient_id = ingredients.id INNER JOIN suppliers
    ON ingredients.supplier_id = suppliers.id
ORDER BY productname;

SELECT ingredientname, stockkg, reorderlevelkg, suppliername, contactperson, phone
FROM ingredients INNER JOIN suppliers
    ON ingredients.supplier_id = suppliers.id
WHERE stockkg < reorderlevelkg;

SELECT purchasedate, ingredientname, quantitykg, suppliername
FROM purchases
INNER JOIN ingredients  ON purchases.ingredient_id = ingredients.id
INNER JOIN suppliers    ON ingredients.supplier_id = suppliers.id