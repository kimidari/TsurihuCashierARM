using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Загружаем статистику
                Statistics stats = DataService.GetTodayStatistics();

                lblTodayOrders.Text = "Заказов: " + stats.TodayOrders.ToString();
                lblTodayRevenue.Text = "Выручка: " + stats.TodayRevenue.ToString("N2") + " руб.";
                lblActiveOrders.Text = "Всего активных: " + stats.ActiveOrders.ToString();
                lblCookingOrders.Text = "Готовятся: " + stats.CookingOrders.ToString();
                lblReadyOrders.Text = "Готовы к выдаче: " + stats.ReadyOrders.ToString();

                // Загружаем популярные блюда
                List<PopularDish> popularDishes = DataService.GetPopularDishes(5);
                listViewPopular.Items.Clear();

                foreach (PopularDish dish in popularDishes)
                {
                    ListViewItem item = new ListViewItem(dish.DishName);
                    item.SubItems.Add(dish.OrderCount.ToString());
                    item.SubItems.Add(dish.TotalQuantity.ToString());
                    listViewPopular.Items.Add(item);
                }

                // Загружаем заказы
                List<Order> orders = DataService.GetAllOrders(50);
                listViewOrders.Items.Clear();

                foreach (Order order in orders)
                {
                    string tableNumber = order.TableNumber.HasValue ? order.TableNumber.Value.ToString() : "Навынос";

                    ListViewItem item = new ListViewItem(order.Id.ToString());
                    item.SubItems.Add(order.Status);
                    item.SubItems.Add(order.TotalAmount.ToString("N2"));
                    item.SubItems.Add(order.Comments);
                    item.SubItems.Add(tableNumber);

                    // Цвет строки в зависимости от статуса
                    if (order.Status == "Принят") item.BackColor = Color.LightYellow;
                    else if (order.Status == "Готовится") item.BackColor = Color.LightBlue;
                    else if (order.Status == "Готов") item.BackColor = Color.LightGreen;
                    else if (order.Status == "Выдан") item.BackColor = Color.LightGray;

                    listViewOrders.Items.Add(item);
                }

                // Загружаем пользователей
                List<User> users = DataService.GetAllUsers();
                listViewUsers.Items.Clear();

                foreach (User user in users)
                {
                    ListViewItem item = new ListViewItem(user.Username);
                    item.SubItems.Add(user.Role);
                    item.SubItems.Add(user.CreatedAt.ToString("dd.MM.yyyy HH:mm"));

                    // Выделение администраторов
                    if (user.Role == "Admin")
                    {
                        item.BackColor = Color.LightCoral;
                        item.Font = new Font(listViewUsers.Font, FontStyle.Bold);
                    }

                    listViewUsers.Items.Add(item);
                }

                // Загружаем категории
                List<Category> categories = DataService.GetCategories();
                listViewCategories.Items.Clear();

                foreach (Category category in categories)
                {
                    ListViewItem item = new ListViewItem(category.Id.ToString());
                    item.SubItems.Add(category.Name);
                    item.SubItems.Add(category.DisplayOrder.ToString());
                    listViewCategories.Items.Add(item);
                }

                // Загружаем блюда
                List<Dish> dishes = DataService.GetAllDishes();
                listViewDishes.Items.Clear();

                foreach (Dish dish in dishes)
                {
                    string isActive = dish.IsActive ? "Да" : "Нет";

                    ListViewItem item = new ListViewItem(dish.Id.ToString());
                    item.SubItems.Add(dish.Name);
                    item.SubItems.Add(dish.BasePrice.ToString("N2"));
                    item.SubItems.Add(isActive);
                    listViewDishes.Items.Add(item);
                }

                // Загружаем ингредиенты
                List<Ingredient> ingredients = DataService.GetIngredients();
                listViewIngredients.Items.Clear();

                foreach (Ingredient ingredient in ingredients)
                {
                    ListViewItem item = new ListViewItem(ingredient.Id.ToString());
                    item.SubItems.Add(ingredient.Name);
                    item.SubItems.Add(ingredient.Price.ToString("N2"));
                    listViewIngredients.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadDashboardData();

        private void btnBack_Click(object sender, EventArgs e) => this.Close();
    }
}