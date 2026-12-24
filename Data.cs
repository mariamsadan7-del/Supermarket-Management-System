namespace SmartMarket
{
    class Category { public string Name, Image; }
    class Product { public string Category, Name, Image; public decimal Price; }
    class CartItem
    {
        public Product P;
        public int Qty;
        public decimal Total { get { return P.Price * Qty; } }
    }

    // Edit categories, products and prices here.
    // The last text on each line is the picture file name inside the Images folder.
    // Prices are in EGP (approximate Egyptian market prices, Nov 2026) - change them freely.
    static class Data
    {
        public static readonly Category[] Categories =
        {
            new Category { Name = "Dairy", Image = "milk.png" },
            new Category { Name = "Drinks", Image = "pepsi.png" },
            new Category { Name = "Snacks", Image = "chips.png" },
            new Category { Name = "Meat", Image = "beef.png" },
            new Category { Name = "Vegetables", Image = "tomato.png" },
            new Category { Name = "Fruits", Image = "apple.png" },
            new Category { Name = "Cleaning", Image = "shampoo.png" },
            new Category { Name = "Bakery", Image = "croissant.png" }
        };

        public static readonly List<Product> Products = Build();

        static List<Product> Build()
        {
            var list = new List<Product>();
            void A(string cat, string name, decimal price, string img)
            {
                list.Add(new Product { Category = cat, Name = name, Price = price, Image = img });
            }
            A("Dairy", "Milk 1L", 38m, "milk.png");
            A("Dairy", "White Cheese 250g", 35m, "cheese.png");
            A("Dairy", "Yogurt Cup", 10m, "yogurt.png");
            A("Dairy", "Butter 200g", 60m, "butter.png");
            A("Dairy", "Eggs (6)", 29m, "eggs.png");
            A("Dairy", "Ice Cream", 20m, "ice_cream.png");
            A("Dairy", "Cheddar 200g", 60m, "cheddar.png");
            A("Dairy", "Cream 100g", 20m, "cream.png");
            A("Drinks", "Pepsi Can", 20m, "pepsi.png");
            A("Drinks", "Orange Juice", 12m, "orange_juice.png");
            A("Drinks", "Water 1.5L", 8m, "water.png");
            A("Drinks", "Tea 250g", 58m, "tea.png");
            A("Drinks", "Coffee 100g", 65m, "coffee.png");
            A("Drinks", "Cola Can", 18m, "cola_can.png");
            A("Drinks", "Lemonade", 12m, "lemonade.png");
            A("Drinks", "Milkshake", 18m, "milkshake.png");
            A("Snacks", "Chips", 10m, "chips.png");
            A("Snacks", "Chocolate", 20m, "chocolate.png");
            A("Snacks", "Popcorn", 8m, "popcorn.png");
            A("Snacks", "Cookies", 10m, "cookies.png");
            A("Snacks", "Candy", 5m, "candy.png");
            A("Snacks", "Donut", 8m, "donut.png");
            A("Snacks", "Peanuts", 15m, "peanuts.png");
            A("Snacks", "Crackers", 10m, "crackers.png");
            A("Meat", "Beef (kg)", 400m, "beef.png");
            A("Meat", "Chicken (kg)", 100m, "chicken.png");
            A("Meat", "Burger (4 pcs)", 70m, "burger.png");
            A("Meat", "Sausage Pack", 60m, "sausage.png");
            A("Meat", "Fish (kg)", 90m, "fish.png");
            A("Meat", "Shrimp 500g", 225m, "shrimp.png");
            A("Meat", "Bacon Pack", 90m, "bacon.png");
            A("Meat", "Kebab 500g", 150m, "kebab.png");
            A("Vegetables", "Tomato (kg)", 15m, "tomato.png");
            A("Vegetables", "Potato (kg)", 15m, "potato.png");
            A("Vegetables", "Cucumber (kg)", 15m, "cucumber.png");
            A("Vegetables", "Carrot (kg)", 12m, "carrot.png");
            A("Vegetables", "Corn (piece)", 8m, "corn.png");
            A("Vegetables", "Onion (kg)", 12m, "onion.png");
            A("Vegetables", "Garlic 250g", 25m, "garlic.png");
            A("Vegetables", "Broccoli (kg)", 30m, "broccoli.png");
            A("Fruits", "Apple (kg)", 55m, "apple.png");
            A("Fruits", "Banana (kg)", 30m, "banana.png");
            A("Fruits", "Orange (kg)", 20m, "orange.png");
            A("Fruits", "Grapes (kg)", 50m, "grapes.png");
            A("Fruits", "Strawberry (kg)", 50m, "strawberry.png");
            A("Fruits", "Watermelon (kg)", 12m, "watermelon.png");
            A("Fruits", "Mango (kg)", 70m, "mango.png");
            A("Fruits", "Pineapple", 50m, "pineapple.png");
            A("Cleaning", "Soap", 10m, "soap.png");
            A("Cleaning", "Shampoo", 55m, "shampoo.png");
            A("Cleaning", "Dish Soap", 30m, "dish_soap.png");
            A("Cleaning", "Tissues", 20m, "tissues.png");
            A("Cleaning", "Detergent 1kg", 70m, "detergent.png");
            A("Cleaning", "Broom", 40m, "broom.png");
            A("Cleaning", "Air Freshener", 50m, "air_freshener.png");
            A("Cleaning", "Gloves", 15m, "gloves.png");
            A("Bakery", "Bread (loaf)", 5m, "bread.png");
            A("Bakery", "Baguette", 6m, "baguette.png");
            A("Bakery", "Croissant", 10m, "croissant.png");
            A("Bakery", "Cake Slice", 35m, "cake.png");
            A("Bakery", "Bagel", 10m, "bagel.png");
            A("Bakery", "Pancakes", 25m, "pancakes.png");
            A("Bakery", "Waffle", 20m, "waffle.png");
            A("Bakery", "Cupcake", 10m, "cupcake.png");
            return list;
        }
    }
}
