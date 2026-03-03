using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace TsurihuCashierARM
{
    public static class DataService
    {
        public static bool ValidateUser(string username, string password)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT Id FROM Users WHERE Username = @Username AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        return reader.HasRows;
                    }
                }
            }
        }

        public static string GetUserRole(string username)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT Role FROM Users WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        return result.ToString();
                    }
                    return "Cashier";
                }
            }
        }

        public static List<Category> GetCategories()
        {
            List<Category> categories = new List<Category>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT Id, Name, DisplayOrder FROM Categories WHERE Name != 'Основа' ORDER BY DisplayOrder";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Category category = new Category
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            DisplayOrder = reader.GetInt32(2)
                        };
                        categories.Add(category);
                    }
                }
            }

            return categories;
        }

        public static List<Dish> GetDishesByCategory(int categoryId)
        {
            List<Dish> dishes = new List<Dish>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT Id, Name, BasePrice, Description 
                               FROM Dishes 
                               WHERE CategoryId = @CategoryId AND IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Dish dish = new Dish
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                BasePrice = reader.GetDecimal(2),
                                Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                CategoryId = categoryId
                            };
                            dishes.Add(dish);
                        }
                    }
                }
            }

            return dishes;
        }

        public static List<DishVariant> GetDishVariants(int dishId)
        {
            List<DishVariant> variants = new List<DishVariant>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT Id, VariantName, Price, DisplayText 
                               FROM DishVariants 
                               WHERE DishId = @DishId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DishId", dishId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DishVariant variant = new DishVariant
                            {
                                Id = reader.GetInt32(0),
                                VariantName = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                DisplayText = reader.IsDBNull(3) ? "" : reader.GetString(3)
                            };
                            variants.Add(variant);
                        }
                    }
                }
            }

            return variants;
        }

        public static int CreateOrder(string username, List<OrderItem> cartItems)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                int userId = GetUserId(username);

                decimal totalAmount = 0;
                foreach (OrderItem item in cartItems)
                {
                    totalAmount += item.TotalPrice;
                }

                string insertOrderQuery = @"
                    INSERT INTO Orders (TotalAmount, UserId, CreatedAt, Status) 
                    VALUES (@TotalAmount, @UserId, GETDATE(), 'Принят');
                    SELECT SCOPE_IDENTITY();";

                int orderId;

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(insertOrderQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.Parameters.AddWithValue("@UserId", userId);

                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (OrderItem item in cartItems)
                        {
                            string insertItemQuery = @"
                                INSERT INTO OrderItems (OrderId, DishId, DishVariantId, Quantity, UnitPrice, 
                                                       CustomizationNotes, AddedIngredientsCost)
                                VALUES (@OrderId, @DishId, @DishVariantId, @Quantity, @UnitPrice, 
                                        @CustomizationNotes, @AddedIngredientsCost)";

                            using (SqlCommand cmd = new SqlCommand(insertItemQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OrderId", orderId);
                                cmd.Parameters.AddWithValue("@DishId", item.DishId);
                                cmd.Parameters.AddWithValue("@DishVariantId",
                                    item.DishVariantId == 0 ? (object)DBNull.Value : item.DishVariantId);
                                cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                                cmd.Parameters.AddWithValue("@CustomizationNotes",
                                    string.IsNullOrEmpty(item.CustomizationNotes) ?
                                    (object)DBNull.Value : item.CustomizationNotes);
                                cmd.Parameters.AddWithValue("@AddedIngredientsCost", item.AddedIngredientsCost);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static int GetUserId(string username)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT Id FROM Users WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        return Convert.ToInt32(result);

                    throw new Exception("Пользователь не найден");
                }
            }
        }

        public static List<Dish> GetAllDishes()
        {
            List<Dish> dishes = new List<Dish>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT Id, Name, CategoryId, BasePrice, Description, PriceType, IsActive 
                               FROM Dishes ORDER BY Name";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Dish dish = new Dish
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            CategoryId = reader.GetInt32(2),
                            BasePrice = reader.GetDecimal(3),
                            Description = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            PriceType = reader.GetString(5),
                            IsActive = reader.GetBoolean(6)
                        };
                        dishes.Add(dish);
                    }
                }
            }

            return dishes;
        }

        public static List<Ingredient> GetIngredients()
        {
            List<Ingredient> ingredients = new List<Ingredient>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT Id, Name, Price, Category, IsRemovable, IsAdditive 
                               FROM Ingredients ORDER BY Category, Name";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Ingredient ingredient = new Ingredient
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            Category = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            IsRemovable = reader.GetBoolean(4),
                            IsAdditive = reader.GetBoolean(5)
                        };
                        ingredients.Add(ingredient);
                    }
                }
            }

            return ingredients;
        }

        public static List<DishIngredient> GetDishIngredients()
        {
            List<DishIngredient> dishIngredients = new List<DishIngredient>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT Id, DishId, IngredientId, IsDefault, Quantity 
                               FROM DishIngredients ORDER BY DishId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DishIngredient dishIngredient = new DishIngredient
                        {
                            Id = reader.GetInt32(0),
                            DishId = reader.GetInt32(1),
                            IngredientId = reader.GetInt32(2),
                            IsDefault = reader.GetBoolean(3),
                            Quantity = reader.GetDecimal(4)
                        };
                        dishIngredients.Add(dishIngredient);
                    }
                }
            }

            return dishIngredients;
        }

        public static List<Order> GetActiveOrders()
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT Id, CreatedAt, TotalAmount, Status, Comments, TableNumber, UserId 
                       FROM Orders 
                       WHERE Status IN ('Принят', 'Готовится', 'Готов')
                       ORDER BY CreatedAt DESC";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Order order = new Order
                        {
                            Id = reader.GetInt32(0),
                            Status = reader.GetString(3),
                            TotalAmount = reader.GetDecimal(2),
                            Comments = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            TableNumber = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                            UserId = reader.GetInt32(6)
                        };
                        orders.Add(order);
                    }
                }
            }

            return orders;
        }

        public static void UpdateOrderStatus(int orderId, string newStatus)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "UPDATE Orders SET Status = @Status WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@Id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Ingredient> GetIngredientsForDish(int dishId)
        {
            List<Ingredient> ingredients = new List<Ingredient>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT i.Id, i.Name, i.Price, i.Category, i.IsRemovable, i.IsAdditive
                               FROM Ingredients i
                               INNER JOIN DishIngredients di ON i.Id = di.IngredientId
                               WHERE di.DishId = @DishId
                               ORDER BY i.Category, i.Name";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DishId", dishId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Ingredient ingredient = new Ingredient
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                Category = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                IsRemovable = reader.GetBoolean(4),
                                IsAdditive = reader.GetBoolean(5)
                            };
                            ingredients.Add(ingredient);
                        }
                    }
                }
            }

            return ingredients;
        }

        public static List<OrderItem> GetOrderItems(int orderId)
        {
            List<OrderItem> orderItems = new List<OrderItem>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"SELECT d.Name, oi.DishVariantId, dv.VariantName, oi.Quantity, 
                                        oi.UnitPrice, oi.CustomizationNotes, oi.AddedIngredientsCost
                               FROM OrderItems oi
                               INNER JOIN Dishes d ON oi.DishId = d.Id
                               LEFT JOIN DishVariants dv ON oi.DishVariantId = dv.Id
                               WHERE oi.OrderId = @OrderId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            OrderItem orderItem = new OrderItem
                            {
                                DishName = reader.GetString(0),
                                DishVariantId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                                VariantName = reader.IsDBNull(2) ? "Стандарт" : reader.GetString(2),
                                Quantity = reader.GetInt32(3),
                                UnitPrice = reader.GetDecimal(4),
                                CustomizationNotes = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                AddedIngredientsCost = reader.GetDecimal(6)
                            };
                            orderItems.Add(orderItem);
                        }
                    }
                }
            }

            return orderItems;
        }

        public static Statistics GetTodayStatistics()
        {
            Statistics stats = new Statistics();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string todayQuery = @"
                    SELECT 
                        COUNT(*) as OrderCount,
                        ISNULL(SUM(TotalAmount), 0) as TotalRevenue
                    FROM Orders 
                    WHERE CONVERT(DATE, CreatedAt) = CONVERT(DATE, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(todayQuery, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        stats.TodayOrders = reader.GetInt32(0);
                        stats.TodayRevenue = reader.GetDecimal(1);
                    }
                }

                string activeQuery = @"
                    SELECT Status, COUNT(*) as Count
                    FROM Orders 
                    WHERE Status IN ('Принят', 'Готовится', 'Готов')
                    GROUP BY Status";

                using (SqlCommand cmd = new SqlCommand(activeQuery, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string status = reader.GetString(0);
                        int count = reader.GetInt32(1);

                        if (status == "Готовится") stats.CookingOrders = count;
                        else if (status == "Готов") stats.ReadyOrders = count;

                        stats.ActiveOrders += count;
                    }
                }
            }

            return stats;
        }

        public static List<PopularDish> GetPopularDishes(int topCount = 5)
        {
            List<PopularDish> popularDishes = new List<PopularDish>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT TOP(@TopCount)
                        d.Name as DishName,
                        COUNT(DISTINCT oi.OrderId) as OrderCount,
                        SUM(oi.Quantity) as TotalQuantity
                    FROM OrderItems oi
                    INNER JOIN Dishes d ON oi.DishId = d.Id
                    INNER JOIN Orders o ON oi.OrderId = o.Id
                    WHERE o.CreatedAt >= DATEADD(DAY, -7, GETDATE())
                    GROUP BY d.Id, d.Name
                    ORDER BY TotalQuantity DESC, OrderCount DESC";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@TopCount", topCount);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PopularDish dish = new PopularDish
                            {
                                DishName = reader.GetString(0),
                                OrderCount = reader.GetInt32(1),
                                TotalQuantity = reader.GetInt32(2)
                            };
                            popularDishes.Add(dish);
                        }
                    }
                }
            }

            return popularDishes;
        }

        public static List<Order> GetAllOrders(int limit = 50)
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT TOP(@Limit) 
                        Id, CreatedAt, TotalAmount, Status, Comments, TableNumber, UserId
                    FROM Orders 
                    ORDER BY CreatedAt DESC";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Limit", limit);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Order order = new Order
                            {
                                Id = reader.GetInt32(0),
                                Status = reader.GetString(3),
                                TotalAmount = reader.GetDecimal(2),
                                Comments = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                TableNumber = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                                UserId = reader.GetInt32(6)
                            };
                            orders.Add(order);
                        }
                    }
                }
            }

            return orders;
        }

        public static List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"SELECT Id, Username, Role, CreatedAt FROM Users ORDER BY Username";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        User user = new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Role = reader.GetString(2),
                            CreatedAt = reader.GetDateTime(3)
                        };
                        users.Add(user);
                    }
                }
            }

            return users;
        }
    }
}