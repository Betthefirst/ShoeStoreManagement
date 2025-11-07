using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dapper;
using ShoeStoreManagement.Models;

namespace ShoeStoreManagement.Data
{
    public class Repository
    {
        private readonly DatabaseContext _context;

        public Repository()
        {
            _context = new DatabaseContext();
        }

        // Методы для пользователей
        public User GetUserByLogin(string login)
        {
            using (var connection = _context.GetConnection())
            {
                return connection.QueryFirstOrDefault<User>(
                    "SELECT * FROM Users WHERE Login = @Login",
                    new { Login = login });
            }
        }

        // Методы для товаров
        public List<Product> GetAllProducts()
        {
            using (var connection = _context.GetConnection())
            {
                return connection.Query<Product>("SELECT * FROM Tovar").AsList();
            }
        }

        public Product GetProductByArticul(string articul)
        {
            using (var connection = _context.GetConnection())
            {
                return connection.QueryFirstOrDefault<Product>(
                    "SELECT * FROM Tovar WHERE Articul = @Articul",
                    new { Articul = articul });
            }
        }

        public void AddProduct(Product product)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Execute(@"
                    INSERT INTO Tovar (Articul, Name, Unit, Price, Supplier, Manufacturer, 
                                     Category, Discount, StockQuantity, Description, Photo)
                    VALUES (@Articul, @Name, @Unit, @Price, @Supplier, @Manufacturer, 
                           @Category, @Discount, @StockQuantity, @Description, @Photo)", product);
            }
        }

        public void UpdateProduct(Product product)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Execute(@"
                    UPDATE Tovar SET 
                        Name = @Name, Unit = @Unit, Price = @Price, Supplier = @Supplier,
                        Manufacturer = @Manufacturer, Category = @Category, Discount = @Discount,
                        StockQuantity = @StockQuantity, Description = @Description, Photo = @Photo
                    WHERE Articul = @Articul", product);
            }
        }

        public void DeleteProduct(string articul)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Execute(
                    "DELETE FROM Tovar WHERE Articul = @Articul",
                    new { Articul = articul });
            }
        }

        // Методы для заказов
        public List<Order> GetAllOrders()
        {
            using (var connection = _context.GetConnection())
            {
                return connection.Query<Order>(@"
                    SELECT o.*, p.Address as PickupAddress 
                    FROM Orders o 
                    JOIN PickupPoints p ON o.PickupPointId = p.Id").AsList();
            }
        }

        // Другие методы по необходимости...
    }
}
