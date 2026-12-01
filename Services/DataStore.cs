using OliveBranchBakesProject.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace OliveBranchBakesProject.Services
{
    public class DataStore
    {
        public List<Customer> Customers { get; set; }
        public List<Product> Products { get; set; }
        public List<Order> Orders { get; set; }
        public List<OrderItem> OrderItems { get; set; }

        public DataStore()
        {
            Customers = new List<Customer>();
            Products = new List<Product>();
            Orders = new List<Order>();
            OrderItems = new List<OrderItem>();
        }
        public List<Product> GetProductsByCategory(string category)
        {
            List<Product> matchingProducts = new List<Product>();

            foreach (Product product in Products)
            {
                if (product.Category == category && product.IsAvailable)
                {
                    if (product.SeasonStart == DateTime.MinValue ||
                        (product.SeasonStart <= DateTime.Today &&
                         product.SeasonEnd >= DateTime.Today))
                    {
                        matchingProducts.Add(product);
                    }
                }
            }

            return matchingProducts;
        }
        public List<Product> GetAvailableSeasonalProducts()
        {
            List<Product> seasonalProducts = new List<Product>();

            foreach (Product product in Products)
            {
                if (product.SeasonStart <= DateTime.Today &&
                    product.SeasonEnd >= DateTime.Today &&
                    product.IsAvailable)
                {
                    seasonalProducts.Add(product);
                }
            }

            return seasonalProducts;
        }
            public List<Product> GetMenuProducts()
        {
            List<Product> menuProducts = new List<Product>();

            foreach (Product product in Products)
            {
                if (product.IsAvailable)
                {
                    if (product.SeasonStart == DateTime.MinValue ||
                        (product.SeasonStart <= DateTime.Today &&
                         product.SeasonEnd >= DateTime.Today))
                    {
                        menuProducts.Add(product);
                    }
                }
            }

            return menuProducts;
        }
        
        




        public void Save()
        {
            JavaScriptSerializer serializer =
              new JavaScriptSerializer();

            string json = serializer.Serialize(this);

            File.WriteAllText("BakeryData.json", json);
        }

        public void Load()
        {
            if (File.Exists("BakeryData.json"))
            {
                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                string json = File.ReadAllText("BakeryData.json");

                DataStore savedData =
                    serializer.Deserialize<DataStore>(json);

                Customers = savedData.Customers;
                Products = savedData.Products;
                Orders = savedData.Orders;
                OrderItems = savedData.OrderItems;
            }
            else
            {
                AddSeedData();
                Save();
            }
        }

        public void AddSeedData()
        {
            // Regular menu items
            Products.Add(new Product { ProductId = 1, ProductName = "Sourdough Loaf", Description = "Fresh sourdough bread", Price = 7.50m, Category = "Breads", IsAvailable = true });
            Products.Add(new Product { ProductId = 2, ProductName = "Chocolate Chip Cookie", Description = "Chocolate chip cookie", Price = 2.25m, Category = "Cookies", IsAvailable = true });
            Products.Add(new Product { ProductId = 3, ProductName = "Blueberry Muffin", Description = "Fresh blueberry muffin", Price = 3.00m, Category = "Muffins", IsAvailable = true });
            Products.Add(new Product { ProductId = 4, ProductName = "Cinnamon Roll", Description = "Homemade cinnamon roll", Price = 3.75m, Category = "Pastries", IsAvailable = true });
            Products.Add(new Product { ProductId = 5, ProductName = "Apple Pie", Description = "Nine-inch apple pie", Price = 22.00m, Category = "Pies", IsAvailable = true });
            Products.Add(new Product { ProductId = 6, ProductName = "Decorated Cake", Description = "Custom decorated cake", Price = 45.00m, Category = "Cakes", IsAvailable = true });
            Products.Add(new Product { ProductId = 7, ProductName = "Honey Butter", Description = "Jar of honey butter", Price = 5.00m, Category = "Extras", IsAvailable = true });

            Products.Add(new Product { ProductId = 8, ProductName = "Whole Wheat Bread", Description = "Whole wheat loaf", Price = 6.50m, Category = "Breads", IsAvailable = true });
            Products.Add(new Product { ProductId = 9, ProductName = "Dinner Rolls", Description = "Package of dinner rolls", Price = 5.00m, Category = "Breads", IsAvailable = true });
            Products.Add(new Product { ProductId = 10, ProductName = "Sugar Cookie", Description = "Classic sugar cookie", Price = 2.00m, Category = "Cookies", IsAvailable = true });
            Products.Add(new Product { ProductId = 11, ProductName = "Oatmeal Cookie", Description = "Oatmeal raisin cookie", Price = 2.25m, Category = "Cookies", IsAvailable = true });
            Products.Add(new Product { ProductId = 12, ProductName = "Banana Muffin", Description = "Fresh banana muffin", Price = 3.00m, Category = "Muffins", IsAvailable = true });
            Products.Add(new Product { ProductId = 13, ProductName = "Blueberry Scone", Description = "Homemade blueberry scone", Price = 3.50m, Category = "Pastries", IsAvailable = true });
            Products.Add(new Product { ProductId = 14, ProductName = "Peach Pie", Description = "Nine-inch peach pie", Price = 22.00m, Category = "Pies", IsAvailable = true });
            Products.Add(new Product { ProductId = 15, ProductName = "Vanilla Cupcakes", Description = "Package of vanilla cupcakes", Price = 18.00m, Category = "Cakes", IsAvailable = true });

            // Seasonal menu item
            Products.Add(new Product { ProductId = 16, ProductName = "Sweet Potato Pie", Description = "Nine-inch seasonal sweet potato pie", Price = 21.00m, Category = "Pies", IsAvailable = true,
            SeasonStart = new DateTime(DateTime.Today.Year, 11, 1),
                SeasonEnd = new DateTime(DateTime.Today.Year, 12, 31)
            });
          
            // Customers
            Customers.Add(new Customer("1", "Olivia Smith", "olivia@example.com", "555-123-4567"));
            Customers.Add(new Customer("2", "James Brown", "james@example.com", "555-234-5678"));
            Customers.Add(new Customer("3", "Sarah Johnson", "sarah@example.com", "555-345-6789"));

            Customers[0].PreviousOrderCount = 3;
            Customers[1].PreviousOrderCount = 5;
            Customers[2].PreviousOrderCount = 2;
            Orders.Add(new Order
            {
                OrderId = 1,
                CustomerId = 1,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(3),
                Status = "Pending",
                SpecialInstructions = ""
            });

            Orders.Add(new Order
            {
                OrderId = 2,
                CustomerId = 2,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(4),
                Status = "Pending",
                SpecialInstructions = ""
            });

            Orders.Add(new Order
            {
                OrderId = 3,
                CustomerId = 3,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(5),
                Status = "Pending",
                SpecialInstructions = ""
            });

            Orders.Add(new Order
            {
                OrderId = 4,
                CustomerId = 1,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(3),
                Status = "Pending",
                SpecialInstructions = ""
            });

            Orders.Add(new Order
            {
                OrderId = 5,
                CustomerId = 2,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(6),
                Status = "Pending",
                SpecialInstructions = ""
            });

            Orders.Add(new Order
            {
                OrderId = 6,
                CustomerId = 3,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(7),
                Status = "Pending",
                SpecialInstructions = ""
            });

            Orders.Add(new Order
            {
                OrderId = 7,
                CustomerId = 1,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(8),
                Status = "Pending",
                SpecialInstructions = ""
            });


            Orders.Add(new Order
            {
                OrderId = 8,
                CustomerId = 2,
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(9),
                Status = "Pending",
                SpecialInstructions = ""
            });
            // Items for each order
            OrderItems.Add(new OrderItem { OrderItemId = 1, OrderId = 1, ProductId = 1, Quantity = 2 });
            OrderItems.Add(new OrderItem { OrderItemId = 2, OrderId = 1, ProductId = 2, Quantity = 6 });
            OrderItems.Add(new OrderItem { OrderItemId = 3, OrderId = 1, ProductId = 5, Quantity = 1 });

            OrderItems.Add(new OrderItem { OrderItemId = 4, OrderId = 2, ProductId = 3, Quantity = 4 });
            OrderItems.Add(new OrderItem { OrderItemId = 5, OrderId = 2, ProductId = 4, Quantity = 2 });

            OrderItems.Add(new OrderItem { OrderItemId = 6, OrderId = 3, ProductId = 6, Quantity = 1 });
            OrderItems.Add(new OrderItem { OrderItemId = 7, OrderId = 3, ProductId = 7, Quantity = 2 });

            OrderItems.Add(new OrderItem { OrderItemId = 8, OrderId = 4, ProductId = 8, Quantity = 2 });
            OrderItems.Add(new OrderItem { OrderItemId = 9, OrderId = 5, ProductId = 10, Quantity = 5 });
            OrderItems.Add(new OrderItem { OrderItemId = 10, OrderId = 6, ProductId = 12, Quantity = 3 });
            OrderItems.Add(new OrderItem { OrderItemId = 11, OrderId = 7, ProductId = 14, Quantity = 1 });
            OrderItems.Add(new OrderItem { OrderItemId = 12, OrderId = 8, ProductId = 15, Quantity = 1 });

        }
    }
}

