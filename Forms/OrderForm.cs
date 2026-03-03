using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    public partial class OrderForm : Form
    {
        private string currentCashier;
        private List<OrderItem> cartItems;
        private List<Category> categories;
        private Timer updateTimer;

        public OrderForm(string cashierName)
        {
            InitializeComponent();
            currentCashier = cashierName;
            cartItems = new List<OrderItem>();
            LoadCategories();
            SetupCategoryButtons();
            UpdateCartDisplay();

            // Подписываемся на события изменения размера
            this.Resize += OrderForm_Resize;
            splitMain.SplitterMoved += SplitMain_SplitterMoved;
        }

        private void OrderForm_Resize(object sender, EventArgs e)
        {
            AdjustLayout();
        }

        private void SplitMain_SplitterMoved(object sender, SplitterEventArgs e)
        {
            AdjustLayout();
        }

        private void AdjustLayout()
        {
            // Адаптируем размеры элементов при изменении окна
            int categoryButtonWidth = Math.Min(180, (flowLayoutPanelCategories.Width - 30) / 3);

            foreach (Control control in flowLayoutPanelCategories.Controls)
            {
                if (control is Button btn)
                {
                    btn.Width = categoryButtonWidth;
                }
            }

            int dishPanelWidth = Math.Min(200, (flowLayoutPanelDishes.Width - 30) / 3);

            foreach (Control control in flowLayoutPanelDishes.Controls)
            {
                if (control is Panel dishPanel)
                {
                    dishPanel.Width = dishPanelWidth;

                    // Адаптируем внутренние элементы
                    foreach (Control innerControl in dishPanel.Controls)
                    {
                        if (innerControl is Label label)
                        {
                            label.Width = dishPanelWidth - 20;
                        }
                        else if (innerControl is Button btn)
                        {
                            btn.Width = dishPanelWidth - 20;
                            btn.Location = new Point(10, dishPanel.Height - 45);
                        }
                    }
                }
            }
        }

        private void LoadCategories()
        {
            try
            {
                categories = DataService.GetCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                categories = new List<Category>();
            }
        }

        private void SetupCategoryButtons()
        {
            flowLayoutPanelCategories.Controls.Clear();
            flowLayoutPanelCategories.Padding = new Padding(10);

            if (categories.Count == 0)
            {
                Label emptyLabel = new Label
                {
                    Text = "Категории не загружены",
                    Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(150, 150, 150),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                flowLayoutPanelCategories.Controls.Add(emptyLabel);
                return;
            }

            int buttonWidth = Math.Min(180, (flowLayoutPanelCategories.Width - 30) / 3);
            int buttonHeight = 50;

            foreach (var category in categories)
            {
                Button btn = new Button
                {
                    Text = category.Name.ToUpper(),
                    Tag = category.Id,
                    Size = new Size(buttonWidth, buttonHeight),
                    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(45, 45, 45),
                    BackColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(5),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                btn.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 245, 245);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 250, 250);

                btn.Click += CategoryButton_Click;
                flowLayoutPanelCategories.Controls.Add(btn);
            }

            // Выделяем первую категорию по умолчанию
            if (categories.Count > 0 && flowLayoutPanelCategories.Controls[0] is Button firstButton)
            {
                SelectCategory(firstButton);
            }
        }

        private void CategoryButton_Click(object sender, EventArgs e)
        {
            if (sender is Button clickedButton)
            {
                SelectCategory(clickedButton);
            }
        }

        private void SelectCategory(Button selectedButton)
        {
            // Сбрасываем стиль всех кнопок
            foreach (Control control in flowLayoutPanelCategories.Controls)
            {
                if (control is Button btn)
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.FromArgb(45, 45, 45);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 245, 245);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 250, 250);
                }
            }

            // Выделяем выбранную кнопку
            selectedButton.BackColor = Color.FromArgb(25, 25, 25);
            selectedButton.ForeColor = Color.White;
            selectedButton.FlatAppearance.BorderColor = Color.FromArgb(25, 25, 25);
            selectedButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(25, 25, 25);
            selectedButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 25, 25);

            int categoryId = (int)selectedButton.Tag;
            LoadDishesByCategory(categoryId);
        }

        private void LoadDishesByCategory(int categoryId)
        {
            flowLayoutPanelDishes.Controls.Clear();
            flowLayoutPanelDishes.Padding = new Padding(10);

            try
            {
                var categoryDishes = DataService.GetDishesByCategory(categoryId);

                if (categoryDishes.Count == 0)
                {
                    Label emptyLabel = new Label
                    {
                        Text = "В этой категории пока нет блюд",
                        Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                        ForeColor = Color.FromArgb(150, 150, 150),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Size = new Size(300, 100),
                        Margin = new Padding(10)
                    };
                    flowLayoutPanelDishes.Controls.Add(emptyLabel);
                    return;
                }

                int dishPanelWidth = Math.Min(200, (flowLayoutPanelDishes.Width - 30) / 3);
                int dishPanelHeight = 160;

                foreach (var dish in categoryDishes)
                {
                    Panel dishPanel = CreateDishPanel(dish, dishPanelWidth, dishPanelHeight);
                    flowLayoutPanelDishes.Controls.Add(dishPanel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки блюд: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateDishPanel(Dish dish, int width, int height)
        {
            Panel dishPanel = new Panel
            {
                Size = new Size(width, height),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8),
                Cursor = Cursors.Hand,
                Tag = dish
            };

            // Анимация при наведении
            dishPanel.MouseEnter += (s, args) =>
            {
                dishPanel.BackColor = Color.FromArgb(250, 250, 250);
                dishPanel.BorderStyle = BorderStyle.Fixed3D;
            };

            dishPanel.MouseLeave += (s, args) =>
            {
                dishPanel.BackColor = Color.White;
                dishPanel.BorderStyle = BorderStyle.FixedSingle;
            };

            // Название блюда
            Label nameLabel = new Label
            {
                Text = dish.Name,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                Location = new Point(8, 10),
                Size = new Size(width - 16, 40),
                TextAlign = ContentAlignment.TopCenter,
                Cursor = Cursors.Hand
            };

            // Цена
            Label priceLabel = new Label
            {
                Text = $"{dish.BasePrice:F2} ₽",
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 142, 60),
                Location = new Point(8, 50),
                Size = new Size(width - 16, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            // Кнопка добавления
            Button addButton = new Button
            {
                Text = "➕ Добавить",
                Tag = dish,
                Size = new Size(width - 16, 40),
                Location = new Point(8, height - 50),
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(76, 175, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            addButton.FlatAppearance.BorderSize = 0;
            addButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(56, 142, 60);
            addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 160, 71);
            addButton.Click += DishButton_Click;

            // Добавляем элементы на панель
            dishPanel.Controls.Add(nameLabel);
            dishPanel.Controls.Add(priceLabel);
            dishPanel.Controls.Add(addButton);

            // Клик по панели или меткам также добавляет блюдо
            dishPanel.Click += (s, args) => AddDishToCart(dish, addButton);
            nameLabel.Click += (s, args) => AddDishToCart(dish, addButton);
            priceLabel.Click += (s, args) => AddDishToCart(dish, addButton);

            return dishPanel;
        }

        private void DishButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is Dish dish)
            {
                AddDishToCart(dish, button);
            }
        }

        private void AddDishToCart(Dish dish, Button sourceButton = null)
        {
            DishCustomizationForm customizationForm = new DishCustomizationForm(dish);

            if (customizationForm.ShowDialog() == DialogResult.OK)
            {
                cartItems.Add(customizationForm.OrderItem);
                UpdateCartDisplay();

                // Анимация кнопки
                if (sourceButton != null)
                {
                    AnimateButton(sourceButton);
                }

                // Подсветка итоговой суммы
                HighlightTotalAmount();
            }
        }

        private void AnimateButton(Button btn)
        {
            Color originalColor = btn.BackColor;
            btn.BackColor = Color.FromArgb(46, 125, 50);

            Timer timer = new Timer { Interval = 200 };
            timer.Tick += (s, args) =>
            {
                btn.BackColor = originalColor;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private void HighlightTotalAmount()
        {
            lblTotalAmount.ForeColor = Color.FromArgb(46, 125, 50);

            Timer timer = new Timer { Interval = 300 };
            timer.Tick += (s, args) =>
            {
                lblTotalAmount.ForeColor = Color.FromArgb(56, 142, 60);
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private void UpdateCartDisplay()
        {
            try
            {
                listViewCart.BeginUpdate();
                listViewCart.Items.Clear();

                if (cartItems.Count == 0)
                {
                    listViewCart.EndUpdate();
                    lblTotalAmount.Text = "0.00";
                    lblItemCount.Text = "0";
                    return;
                }

                decimal totalAmount = 0;

                foreach (var item in cartItems)
                {
                    ListViewItem listItem = new ListViewItem(item.DishName);

                    // Чередование цветов строк
                    listItem.BackColor = cartItems.IndexOf(item) % 2 == 0
                        ? Color.White
                        : Color.FromArgb(248, 250, 252);

                    // Количество
                    ListViewItem.ListViewSubItem quantitySubItem = new ListViewItem.ListViewSubItem(listItem, item.Quantity.ToString())
                    {
                        Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(33, 150, 243)
                    };
                    listItem.SubItems.Add(quantitySubItem);

                    // Цена за единицу
                    ListViewItem.ListViewSubItem priceSubItem = new ListViewItem.ListViewSubItem(listItem, item.UnitPrice.ToString("0.00"))
                    {
                        Font = new Font("Segoe UI", 10F),
                        ForeColor = Color.FromArgb(97, 97, 97)
                    };
                    listItem.SubItems.Add(priceSubItem);

                    // Общая стоимость
                    ListViewItem.ListViewSubItem totalSubItem = new ListViewItem.ListViewSubItem(listItem, item.TotalPrice.ToString("0.00"))
                    {
                        Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(56, 142, 60)
                    };
                    listItem.SubItems.Add(totalSubItem);

                    listItem.Tag = item;
                    listViewCart.Items.Add(listItem);
                    totalAmount += item.TotalPrice;
                }

                listViewCart.EndUpdate();

                lblTotalAmount.Text = totalAmount.ToString("0.00");
                lblItemCount.Text = cartItems.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления корзины: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (listViewCart.SelectedItems.Count > 0)
            {
                if (listViewCart.SelectedItems[0].Tag is OrderItem selectedItem)
                {
                    cartItems.Remove(selectedItem);
                    UpdateCartDisplay();
                }
            }
            else
            {
                MessageBox.Show("Выберите позицию для удаления",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0) return;

            DialogResult result = MessageBox.Show(
                "Очистить корзину?\nВсе позиции будут удалены.",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                cartItems.Clear();
                UpdateCartDisplay();
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show(
                    "Корзина пуста!\nДобавьте блюда для оформления заказа.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                int orderId = DataService.CreateOrder(currentCashier, cartItems);

                MessageBox.Show(
                    $"Заказ #{orderId} успешно оформлен!\n\n" +
                    $"Сумма: {lblTotalAmount.Text} ₽\n" +
                    $"Позиций: {cartItems.Count}\n\n" +
                    $"Спасибо за использование Tsurihu Cashier!",
                    "Заказ оформлен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                cartItems.Clear();
                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при оформлении заказа:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (cartItems.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "У вас есть неоформленные позиции.\nВыйти без сохранения?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Очищаем таймеры при закрытии
            updateTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}