using System;

namespace TsurihuCashierARM
{
    public class OrderItem
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public int DishVariantId { get; set; }
        public string VariantName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal AddedIngredientsCost { get; set; }
        public string CustomizationNotes { get; set; }
        public decimal TotalPrice => (UnitPrice + AddedIngredientsCost) * Quantity;
    }

    public class Order
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string Comments { get; set; }
        public int? TableNumber { get; set; }
        public int UserId { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public decimal BasePrice { get; set; }
        public string Description { get; set; }
        public string PriceType { get; set; }
        public bool IsActive { get; set; }
    }

    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsRemovable { get; set; }
        public bool IsAdditive { get; set; }
        public string Category { get; set; }
    }

    public class DishIngredient
    {
        public int Id { get; set; }
        public int DishId { get; set; }
        public int IngredientId { get; set; }
        public bool IsDefault { get; set; }
        public decimal Quantity { get; set; }
    }

    public class DishVariant
    {
        public int Id { get; set; }
        public int DishId { get; set; }
        public string VariantName { get; set; }
        public decimal Price { get; set; }
        public string DisplayText { get; set; }
    }

    public class Statistics
    {
        public int TodayOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public int ActiveOrders { get; set; }
        public int CookingOrders { get; set; }
        public int ReadyOrders { get; set; }
    }

    public class PopularDish
    {
        public string DishName { get; set; }
        public int OrderCount { get; set; }
        public int TotalQuantity { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}