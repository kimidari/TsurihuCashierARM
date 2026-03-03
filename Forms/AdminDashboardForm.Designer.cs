namespace TsurihuCashierARM
{
    partial class AdminDashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewItem listViewItem15 = new System.Windows.Forms.ListViewItem(new string[] {
            "Шаурма классическая",
            "24",
            "48"}, -1);
            System.Windows.Forms.ListViewItem listViewItem16 = new System.Windows.Forms.ListViewItem(new string[] {
            "Шаурма острая",
            "18",
            "32"}, -1);
            System.Windows.Forms.ListViewItem listViewItem17 = new System.Windows.Forms.ListViewItem(new string[] {
            "№1001",
            "Готов",
            "450",
            "Без лука",
            "1"}, -1);
            System.Windows.Forms.ListViewItem listViewItem18 = new System.Windows.Forms.ListViewItem(new string[] {
            "cashier1",
            "Кассир",
            "2024-01-15"}, -1);
            System.Windows.Forms.ListViewItem listViewItem19 = new System.Windows.Forms.ListViewItem(new string[] {
            "1",
            "Курица",
            "150.00"}, -1);
            System.Windows.Forms.ListViewItem listViewItem20 = new System.Windows.Forms.ListViewItem(new string[] {
            "1",
            "Шаурма классическая",
            "250.00",
            "Да"}, -1);
            System.Windows.Forms.ListViewItem listViewItem21 = new System.Windows.Forms.ListViewItem(new string[] {
            "1",
            "Шаурма",
            "1"}, -1);
            this.panelContainer = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.panelDashboardContent = new System.Windows.Forms.Panel();
            this.panelPopularSection = new System.Windows.Forms.Panel();
            this.listViewPopular = new System.Windows.Forms.ListView();
            this.columnHeaderPopularDish = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPopularOrders = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPopularQuantity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblPopularTitle = new System.Windows.Forms.Label();
            this.panelStatsSection = new System.Windows.Forms.Panel();
            this.panelActiveOrders = new System.Windows.Forms.Panel();
            this.lblReadyOrders = new System.Windows.Forms.Label();
            this.lblCookingOrders = new System.Windows.Forms.Label();
            this.lblActiveOrders = new System.Windows.Forms.Label();
            this.lblActiveTitle = new System.Windows.Forms.Label();
            this.panelTodayStats = new System.Windows.Forms.Panel();
            this.lblTodayRevenue = new System.Windows.Forms.Label();
            this.lblTodayOrders = new System.Windows.Forms.Label();
            this.lblTodayTitle = new System.Windows.Forms.Label();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.panelOrdersContent = new System.Windows.Forms.Panel();
            this.listViewOrders = new System.Windows.Forms.ListView();
            this.columnHeaderOrderId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderOrderStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderOrderAmount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderOrderComments = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderOrderTable = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.panelUsersContent = new System.Windows.Forms.Panel();
            this.listViewUsers = new System.Windows.Forms.ListView();
            this.columnHeaderUserUsername = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderUserRole = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderUserCreated = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblUsersTitle = new System.Windows.Forms.Label();
            this.tabMenu = new System.Windows.Forms.TabPage();
            this.panelMenuContent = new System.Windows.Forms.Panel();
            this.panelIngredientsSection = new System.Windows.Forms.Panel();
            this.listViewIngredients = new System.Windows.Forms.ListView();
            this.columnHeaderIngredientId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderIngredientName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderIngredientPrice = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblIngredientsTitle = new System.Windows.Forms.Label();
            this.panelDishesSection = new System.Windows.Forms.Panel();
            this.listViewDishes = new System.Windows.Forms.ListView();
            this.columnHeaderDishId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDishName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDishPrice = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDishActive = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblDishesTitle = new System.Windows.Forms.Label();
            this.panelCategoriesSection = new System.Windows.Forms.Panel();
            this.listViewCategories = new System.Windows.Forms.ListView();
            this.columnHeaderCategoryId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderCategoryName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderCategoryOrder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblCategoriesTitle = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblAdminTitle = new System.Windows.Forms.Label();
            this.panelContainer.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.panelDashboardContent.SuspendLayout();
            this.panelPopularSection.SuspendLayout();
            this.panelStatsSection.SuspendLayout();
            this.panelActiveOrders.SuspendLayout();
            this.panelTodayStats.SuspendLayout();
            this.tabOrders.SuspendLayout();
            this.panelOrdersContent.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.panelUsersContent.SuspendLayout();
            this.tabMenu.SuspendLayout();
            this.panelMenuContent.SuspendLayout();
            this.panelIngredientsSection.SuspendLayout();
            this.panelDishesSection.SuspendLayout();
            this.panelCategoriesSection.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContainer
            // 
            this.panelContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelContainer.Controls.Add(this.tabControl);
            this.panelContainer.Controls.Add(this.panelHeader);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(0, 0);
            this.panelContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(1200, 800);
            this.panelContainer.TabIndex = 0;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabDashboard);
            this.tabControl.Controls.Add(this.tabOrders);
            this.tabControl.Controls.Add(this.tabUsers);
            this.tabControl.Controls.Add(this.tabMenu);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.tabControl.ItemSize = new System.Drawing.Size(120, 40);
            this.tabControl.Location = new System.Drawing.Point(0, 100);
            this.tabControl.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1200, 700);
            this.tabControl.TabIndex = 1;
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tabDashboard.Controls.Add(this.panelDashboardContent);
            this.tabDashboard.Location = new System.Drawing.Point(4, 44);
            this.tabDashboard.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabDashboard.Size = new System.Drawing.Size(1192, 652);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Дашборд";
            // 
            // panelDashboardContent
            // 
            this.panelDashboardContent.BackColor = System.Drawing.Color.White;
            this.panelDashboardContent.Controls.Add(this.panelPopularSection);
            this.panelDashboardContent.Controls.Add(this.panelStatsSection);
            this.panelDashboardContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDashboardContent.Location = new System.Drawing.Point(3, 4);
            this.panelDashboardContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelDashboardContent.Name = "panelDashboardContent";
            this.panelDashboardContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelDashboardContent.Size = new System.Drawing.Size(1186, 644);
            this.panelDashboardContent.TabIndex = 0;
            // 
            // panelPopularSection
            // 
            this.panelPopularSection.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelPopularSection.BackColor = System.Drawing.Color.White;
            this.panelPopularSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPopularSection.Controls.Add(this.listViewPopular);
            this.panelPopularSection.Controls.Add(this.lblPopularTitle);
            this.panelPopularSection.Location = new System.Drawing.Point(20, 200);
            this.panelPopularSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelPopularSection.Name = "panelPopularSection";
            this.panelPopularSection.Padding = new System.Windows.Forms.Padding(15);
            this.panelPopularSection.Size = new System.Drawing.Size(1146, 424);
            this.panelPopularSection.TabIndex = 2;
            // 
            // listViewPopular
            // 
            this.listViewPopular.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewPopular.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewPopular.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderPopularDish,
            this.columnHeaderPopularOrders,
            this.columnHeaderPopularQuantity});
            this.listViewPopular.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewPopular.FullRowSelect = true;
            this.listViewPopular.GridLines = true;
            this.listViewPopular.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewPopular.HideSelection = false;
            this.listViewPopular.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem15,
            listViewItem16});
            this.listViewPopular.Location = new System.Drawing.Point(15, 50);
            this.listViewPopular.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewPopular.Name = "listViewPopular";
            this.listViewPopular.Size = new System.Drawing.Size(1114, 359);
            this.listViewPopular.TabIndex = 1;
            this.listViewPopular.UseCompatibleStateImageBehavior = false;
            this.listViewPopular.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderPopularDish
            // 
            this.columnHeaderPopularDish.Text = "Блюдо";
            this.columnHeaderPopularDish.Width = 500;
            // 
            // columnHeaderPopularOrders
            // 
            this.columnHeaderPopularOrders.Text = "Заказов";
            this.columnHeaderPopularOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderPopularOrders.Width = 150;
            // 
            // columnHeaderPopularQuantity
            // 
            this.columnHeaderPopularQuantity.Text = "Порций";
            this.columnHeaderPopularQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderPopularQuantity.Width = 150;
            // 
            // lblPopularTitle
            // 
            this.lblPopularTitle.AutoSize = true;
            this.lblPopularTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblPopularTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblPopularTitle.Location = new System.Drawing.Point(15, 10);
            this.lblPopularTitle.Name = "lblPopularTitle";
            this.lblPopularTitle.Size = new System.Drawing.Size(402, 38);
            this.lblPopularTitle.TabIndex = 0;
            this.lblPopularTitle.Text = "Популярные блюда (неделя)";
            // 
            // panelStatsSection
            // 
            this.panelStatsSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelStatsSection.Controls.Add(this.panelActiveOrders);
            this.panelStatsSection.Controls.Add(this.panelTodayStats);
            this.panelStatsSection.Location = new System.Drawing.Point(20, 20);
            this.panelStatsSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelStatsSection.Name = "panelStatsSection";
            this.panelStatsSection.Size = new System.Drawing.Size(1146, 170);
            this.panelStatsSection.TabIndex = 1;
            // 
            // panelActiveOrders
            // 
            this.panelActiveOrders.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelActiveOrders.BackColor = System.Drawing.Color.White;
            this.panelActiveOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelActiveOrders.Controls.Add(this.lblReadyOrders);
            this.panelActiveOrders.Controls.Add(this.lblCookingOrders);
            this.panelActiveOrders.Controls.Add(this.lblActiveOrders);
            this.panelActiveOrders.Controls.Add(this.lblActiveTitle);
            this.panelActiveOrders.Location = new System.Drawing.Point(580, 0);
            this.panelActiveOrders.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelActiveOrders.Name = "panelActiveOrders";
            this.panelActiveOrders.Padding = new System.Windows.Forms.Padding(15);
            this.panelActiveOrders.Size = new System.Drawing.Size(566, 170);
            this.panelActiveOrders.TabIndex = 1;
            // 
            // lblReadyOrders
            // 
            this.lblReadyOrders.AutoSize = true;
            this.lblReadyOrders.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblReadyOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblReadyOrders.Location = new System.Drawing.Point(15, 120);
            this.lblReadyOrders.Name = "lblReadyOrders";
            this.lblReadyOrders.Size = new System.Drawing.Size(291, 30);
            this.lblReadyOrders.TabIndex = 3;
            this.lblReadyOrders.Text = "Готовы к выдаче: 0 заказов";
            // 
            // lblCookingOrders
            // 
            this.lblCookingOrders.AutoSize = true;
            this.lblCookingOrders.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCookingOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.lblCookingOrders.Location = new System.Drawing.Point(15, 85);
            this.lblCookingOrders.Name = "lblCookingOrders";
            this.lblCookingOrders.Size = new System.Drawing.Size(218, 30);
            this.lblCookingOrders.TabIndex = 2;
            this.lblCookingOrders.Text = "Готовятся: 0 заказов";
            // 
            // lblActiveOrders
            // 
            this.lblActiveOrders.AutoSize = true;
            this.lblActiveOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblActiveOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.lblActiveOrders.Location = new System.Drawing.Point(15, 50);
            this.lblActiveOrders.Name = "lblActiveOrders";
            this.lblActiveOrders.Size = new System.Drawing.Size(279, 36);
            this.lblActiveOrders.TabIndex = 1;
            this.lblActiveOrders.Text = "Всего активных: 0 шт.";
            // 
            // lblActiveTitle
            // 
            this.lblActiveTitle.AutoSize = true;
            this.lblActiveTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblActiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblActiveTitle.Location = new System.Drawing.Point(15, 10);
            this.lblActiveTitle.Name = "lblActiveTitle";
            this.lblActiveTitle.Size = new System.Drawing.Size(283, 45);
            this.lblActiveTitle.TabIndex = 0;
            this.lblActiveTitle.Text = "Активные заказы";
            // 
            // panelTodayStats
            // 
            this.panelTodayStats.BackColor = System.Drawing.Color.White;
            this.panelTodayStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTodayStats.Controls.Add(this.lblTodayRevenue);
            this.panelTodayStats.Controls.Add(this.lblTodayOrders);
            this.panelTodayStats.Controls.Add(this.lblTodayTitle);
            this.panelTodayStats.Location = new System.Drawing.Point(0, 0);
            this.panelTodayStats.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelTodayStats.Name = "panelTodayStats";
            this.panelTodayStats.Padding = new System.Windows.Forms.Padding(15);
            this.panelTodayStats.Size = new System.Drawing.Size(566, 170);
            this.panelTodayStats.TabIndex = 0;
            // 
            // lblTodayRevenue
            // 
            this.lblTodayRevenue.AutoSize = true;
            this.lblTodayRevenue.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblTodayRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.lblTodayRevenue.Location = new System.Drawing.Point(15, 95);
            this.lblTodayRevenue.Name = "lblTodayRevenue";
            this.lblTodayRevenue.Size = new System.Drawing.Size(206, 36);
            this.lblTodayRevenue.TabIndex = 2;
            this.lblTodayRevenue.Text = "Выручка: 0.00 ₽";
            // 
            // lblTodayOrders
            // 
            this.lblTodayOrders.AutoSize = true;
            this.lblTodayOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblTodayOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.lblTodayOrders.Location = new System.Drawing.Point(15, 50);
            this.lblTodayOrders.Name = "lblTodayOrders";
            this.lblTodayOrders.Size = new System.Drawing.Size(185, 36);
            this.lblTodayOrders.TabIndex = 1;
            this.lblTodayOrders.Text = "Заказов: 0 шт.";
            // 
            // lblTodayTitle
            // 
            this.lblTodayTitle.AutoSize = true;
            this.lblTodayTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTodayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblTodayTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(143, 45);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "Сегодня";
            // 
            // tabOrders
            // 
            this.tabOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tabOrders.Controls.Add(this.panelOrdersContent);
            this.tabOrders.Location = new System.Drawing.Point(4, 44);
            this.tabOrders.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabOrders.Size = new System.Drawing.Size(1192, 652);
            this.tabOrders.TabIndex = 1;
            this.tabOrders.Text = "Заказы";
            // 
            // panelOrdersContent
            // 
            this.panelOrdersContent.BackColor = System.Drawing.Color.White;
            this.panelOrdersContent.Controls.Add(this.listViewOrders);
            this.panelOrdersContent.Controls.Add(this.lblOrdersTitle);
            this.panelOrdersContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOrdersContent.Location = new System.Drawing.Point(3, 4);
            this.panelOrdersContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelOrdersContent.Name = "panelOrdersContent";
            this.panelOrdersContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelOrdersContent.Size = new System.Drawing.Size(1186, 644);
            this.panelOrdersContent.TabIndex = 0;
            // 
            // listViewOrders
            // 
            this.listViewOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewOrders.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderOrderId,
            this.columnHeaderOrderStatus,
            this.columnHeaderOrderAmount,
            this.columnHeaderOrderComments,
            this.columnHeaderOrderTable});
            this.listViewOrders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewOrders.FullRowSelect = true;
            this.listViewOrders.GridLines = true;
            this.listViewOrders.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewOrders.HideSelection = false;
            this.listViewOrders.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem17});
            this.listViewOrders.Location = new System.Drawing.Point(20, 60);
            this.listViewOrders.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewOrders.Name = "listViewOrders";
            this.listViewOrders.Size = new System.Drawing.Size(1146, 564);
            this.listViewOrders.TabIndex = 1;
            this.listViewOrders.UseCompatibleStateImageBehavior = false;
            this.listViewOrders.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderOrderId
            // 
            this.columnHeaderOrderId.Text = "Номер заказа";
            this.columnHeaderOrderId.Width = 150;
            // 
            // columnHeaderOrderStatus
            // 
            this.columnHeaderOrderStatus.Text = "Статус";
            this.columnHeaderOrderStatus.Width = 120;
            // 
            // columnHeaderOrderAmount
            // 
            this.columnHeaderOrderAmount.Text = "Сумма";
            this.columnHeaderOrderAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderOrderAmount.Width = 120;
            // 
            // columnHeaderOrderComments
            // 
            this.columnHeaderOrderComments.Text = "Комментарий";
            this.columnHeaderOrderComments.Width = 400;
            // 
            // columnHeaderOrderTable
            // 
            this.columnHeaderOrderTable.Text = "Стол";
            this.columnHeaderOrderTable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderOrderTable.Width = 80;
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblOrdersTitle.Location = new System.Drawing.Point(20, 15);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(185, 45);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "Все заказы";
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tabUsers.Controls.Add(this.panelUsersContent);
            this.tabUsers.Location = new System.Drawing.Point(4, 44);
            this.tabUsers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabUsers.Size = new System.Drawing.Size(1192, 652);
            this.tabUsers.TabIndex = 2;
            this.tabUsers.Text = "Пользователи";
            // 
            // panelUsersContent
            // 
            this.panelUsersContent.BackColor = System.Drawing.Color.White;
            this.panelUsersContent.Controls.Add(this.listViewUsers);
            this.panelUsersContent.Controls.Add(this.lblUsersTitle);
            this.panelUsersContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUsersContent.Location = new System.Drawing.Point(3, 4);
            this.panelUsersContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelUsersContent.Name = "panelUsersContent";
            this.panelUsersContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelUsersContent.Size = new System.Drawing.Size(1186, 644);
            this.panelUsersContent.TabIndex = 0;
            // 
            // listViewUsers
            // 
            this.listViewUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewUsers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderUserUsername,
            this.columnHeaderUserRole,
            this.columnHeaderUserCreated});
            this.listViewUsers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewUsers.FullRowSelect = true;
            this.listViewUsers.GridLines = true;
            this.listViewUsers.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewUsers.HideSelection = false;
            this.listViewUsers.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem18});
            this.listViewUsers.Location = new System.Drawing.Point(20, 60);
            this.listViewUsers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewUsers.Name = "listViewUsers";
            this.listViewUsers.Size = new System.Drawing.Size(1146, 564);
            this.listViewUsers.TabIndex = 1;
            this.listViewUsers.UseCompatibleStateImageBehavior = false;
            this.listViewUsers.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderUserUsername
            // 
            this.columnHeaderUserUsername.Text = "Логин";
            this.columnHeaderUserUsername.Width = 300;
            // 
            // columnHeaderUserRole
            // 
            this.columnHeaderUserRole.Text = "Роль";
            this.columnHeaderUserRole.Width = 200;
            // 
            // columnHeaderUserCreated
            // 
            this.columnHeaderUserCreated.Text = "Дата регистрации";
            this.columnHeaderUserCreated.Width = 250;
            // 
            // lblUsersTitle
            // 
            this.lblUsersTitle.AutoSize = true;
            this.lblUsersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblUsersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblUsersTitle.Location = new System.Drawing.Point(20, 15);
            this.lblUsersTitle.Name = "lblUsersTitle";
            this.lblUsersTitle.Size = new System.Drawing.Size(234, 45);
            this.lblUsersTitle.TabIndex = 0;
            this.lblUsersTitle.Text = "Пользователи";
            // 
            // tabMenu
            // 
            this.tabMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tabMenu.Controls.Add(this.panelMenuContent);
            this.tabMenu.Location = new System.Drawing.Point(4, 44);
            this.tabMenu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabMenu.Size = new System.Drawing.Size(1192, 652);
            this.tabMenu.TabIndex = 3;
            this.tabMenu.Text = "Меню";
            // 
            // panelMenuContent
            // 
            this.panelMenuContent.BackColor = System.Drawing.Color.White;
            this.panelMenuContent.Controls.Add(this.panelIngredientsSection);
            this.panelMenuContent.Controls.Add(this.panelDishesSection);
            this.panelMenuContent.Controls.Add(this.panelCategoriesSection);
            this.panelMenuContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenuContent.Location = new System.Drawing.Point(3, 4);
            this.panelMenuContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelMenuContent.Name = "panelMenuContent";
            this.panelMenuContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelMenuContent.Size = new System.Drawing.Size(1186, 644);
            this.panelMenuContent.TabIndex = 0;
            // 
            // panelIngredientsSection
            // 
            this.panelIngredientsSection.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelIngredientsSection.BackColor = System.Drawing.Color.White;
            this.panelIngredientsSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelIngredientsSection.Controls.Add(this.listViewIngredients);
            this.panelIngredientsSection.Controls.Add(this.lblIngredientsTitle);
            this.panelIngredientsSection.Location = new System.Drawing.Point(600, 20);
            this.panelIngredientsSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelIngredientsSection.Name = "panelIngredientsSection";
            this.panelIngredientsSection.Padding = new System.Windows.Forms.Padding(15);
            this.panelIngredientsSection.Size = new System.Drawing.Size(566, 604);
            this.panelIngredientsSection.TabIndex = 2;
            // 
            // listViewIngredients
            // 
            this.listViewIngredients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewIngredients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewIngredients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderIngredientId,
            this.columnHeaderIngredientName,
            this.columnHeaderIngredientPrice});
            this.listViewIngredients.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewIngredients.FullRowSelect = true;
            this.listViewIngredients.GridLines = true;
            this.listViewIngredients.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewIngredients.HideSelection = false;
            this.listViewIngredients.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem19});
            this.listViewIngredients.Location = new System.Drawing.Point(15, 55);
            this.listViewIngredients.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewIngredients.Name = "listViewIngredients";
            this.listViewIngredients.Size = new System.Drawing.Size(534, 534);
            this.listViewIngredients.TabIndex = 1;
            this.listViewIngredients.UseCompatibleStateImageBehavior = false;
            this.listViewIngredients.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderIngredientId
            // 
            this.columnHeaderIngredientId.Text = "ID";
            this.columnHeaderIngredientId.Width = 80;
            // 
            // columnHeaderIngredientName
            // 
            this.columnHeaderIngredientName.Text = "Название";
            this.columnHeaderIngredientName.Width = 280;
            // 
            // columnHeaderIngredientPrice
            // 
            this.columnHeaderIngredientPrice.Text = "Цена";
            this.columnHeaderIngredientPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderIngredientPrice.Width = 120;
            // 
            // lblIngredientsTitle
            // 
            this.lblIngredientsTitle.AutoSize = true;
            this.lblIngredientsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblIngredientsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblIngredientsTitle.Location = new System.Drawing.Point(15, 10);
            this.lblIngredientsTitle.Name = "lblIngredientsTitle";
            this.lblIngredientsTitle.Size = new System.Drawing.Size(197, 38);
            this.lblIngredientsTitle.TabIndex = 0;
            this.lblIngredientsTitle.Text = "Ингредиенты";
            // 
            // panelDishesSection
            // 
            this.panelDishesSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelDishesSection.BackColor = System.Drawing.Color.White;
            this.panelDishesSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDishesSection.Controls.Add(this.listViewDishes);
            this.panelDishesSection.Controls.Add(this.lblDishesTitle);
            this.panelDishesSection.Location = new System.Drawing.Point(20, 335);
            this.panelDishesSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelDishesSection.Name = "panelDishesSection";
            this.panelDishesSection.Padding = new System.Windows.Forms.Padding(15);
            this.panelDishesSection.Size = new System.Drawing.Size(566, 289);
            this.panelDishesSection.TabIndex = 1;
            // 
            // listViewDishes
            // 
            this.listViewDishes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewDishes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewDishes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderDishId,
            this.columnHeaderDishName,
            this.columnHeaderDishPrice,
            this.columnHeaderDishActive});
            this.listViewDishes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewDishes.FullRowSelect = true;
            this.listViewDishes.GridLines = true;
            this.listViewDishes.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewDishes.HideSelection = false;
            this.listViewDishes.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem20});
            this.listViewDishes.Location = new System.Drawing.Point(15, 55);
            this.listViewDishes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewDishes.Name = "listViewDishes";
            this.listViewDishes.Size = new System.Drawing.Size(534, 219);
            this.listViewDishes.TabIndex = 1;
            this.listViewDishes.UseCompatibleStateImageBehavior = false;
            this.listViewDishes.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderDishId
            // 
            this.columnHeaderDishId.Text = "ID";
            this.columnHeaderDishId.Width = 80;
            // 
            // columnHeaderDishName
            // 
            this.columnHeaderDishName.Text = "Название";
            this.columnHeaderDishName.Width = 220;
            // 
            // columnHeaderDishPrice
            // 
            this.columnHeaderDishPrice.Text = "Базовая цена";
            this.columnHeaderDishPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderDishPrice.Width = 120;
            // 
            // columnHeaderDishActive
            // 
            this.columnHeaderDishActive.Text = "Активно";
            this.columnHeaderDishActive.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderDishActive.Width = 100;
            // 
            // lblDishesTitle
            // 
            this.lblDishesTitle.AutoSize = true;
            this.lblDishesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblDishesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblDishesTitle.Location = new System.Drawing.Point(15, 10);
            this.lblDishesTitle.Name = "lblDishesTitle";
            this.lblDishesTitle.Size = new System.Drawing.Size(105, 38);
            this.lblDishesTitle.TabIndex = 0;
            this.lblDishesTitle.Text = "Блюда";
            // 
            // panelCategoriesSection
            // 
            this.panelCategoriesSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCategoriesSection.BackColor = System.Drawing.Color.White;
            this.panelCategoriesSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCategoriesSection.Controls.Add(this.listViewCategories);
            this.panelCategoriesSection.Controls.Add(this.lblCategoriesTitle);
            this.panelCategoriesSection.Location = new System.Drawing.Point(20, 20);
            this.panelCategoriesSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCategoriesSection.Name = "panelCategoriesSection";
            this.panelCategoriesSection.Padding = new System.Windows.Forms.Padding(15);
            this.panelCategoriesSection.Size = new System.Drawing.Size(566, 300);
            this.panelCategoriesSection.TabIndex = 0;
            // 
            // listViewCategories
            // 
            this.listViewCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewCategories.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewCategories.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderCategoryId,
            this.columnHeaderCategoryName,
            this.columnHeaderCategoryOrder});
            this.listViewCategories.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewCategories.FullRowSelect = true;
            this.listViewCategories.GridLines = true;
            this.listViewCategories.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewCategories.HideSelection = false;
            this.listViewCategories.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem21});
            this.listViewCategories.Location = new System.Drawing.Point(15, 55);
            this.listViewCategories.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewCategories.Name = "listViewCategories";
            this.listViewCategories.Size = new System.Drawing.Size(534, 230);
            this.listViewCategories.TabIndex = 1;
            this.listViewCategories.UseCompatibleStateImageBehavior = false;
            this.listViewCategories.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderCategoryId
            // 
            this.columnHeaderCategoryId.Text = "ID";
            this.columnHeaderCategoryId.Width = 80;
            // 
            // columnHeaderCategoryName
            // 
            this.columnHeaderCategoryName.Text = "Название";
            this.columnHeaderCategoryName.Width = 320;
            // 
            // columnHeaderCategoryOrder
            // 
            this.columnHeaderCategoryOrder.Text = "Порядок";
            this.columnHeaderCategoryOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderCategoryOrder.Width = 100;
            // 
            // lblCategoriesTitle
            // 
            this.lblCategoriesTitle.AutoSize = true;
            this.lblCategoriesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblCategoriesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblCategoriesTitle.Location = new System.Drawing.Point(15, 10);
            this.lblCategoriesTitle.Name = "lblCategoriesTitle";
            this.lblCategoriesTitle.Size = new System.Drawing.Size(155, 38);
            this.lblCategoriesTitle.TabIndex = 0;
            this.lblCategoriesTitle.Text = "Категории";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelHeader.Controls.Add(this.btnBack);
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Controls.Add(this.lblAdminTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBack.FlatAppearance.BorderSize = 2;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnBack.Location = new System.Drawing.Point(1020, 25);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 50);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(25, 25);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 50);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblAdminTitle
            // 
            this.lblAdminTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblAdminTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblAdminTitle.ForeColor = System.Drawing.Color.White;
            this.lblAdminTitle.Location = new System.Drawing.Point(0, 0);
            this.lblAdminTitle.Name = "lblAdminTitle";
            this.lblAdminTitle.Size = new System.Drawing.Size(1200, 100);
            this.lblAdminTitle.TabIndex = 0;
            this.lblAdminTitle.Text = "Панель администратора";
            this.lblAdminTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.panelContainer);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Администратор • Tsurihu";
            this.panelContainer.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.panelDashboardContent.ResumeLayout(false);
            this.panelPopularSection.ResumeLayout(false);
            this.panelPopularSection.PerformLayout();
            this.panelStatsSection.ResumeLayout(false);
            this.panelActiveOrders.ResumeLayout(false);
            this.panelActiveOrders.PerformLayout();
            this.panelTodayStats.ResumeLayout(false);
            this.panelTodayStats.PerformLayout();
            this.tabOrders.ResumeLayout(false);
            this.panelOrdersContent.ResumeLayout(false);
            this.panelOrdersContent.PerformLayout();
            this.tabUsers.ResumeLayout(false);
            this.panelUsersContent.ResumeLayout(false);
            this.panelUsersContent.PerformLayout();
            this.tabMenu.ResumeLayout(false);
            this.panelMenuContent.ResumeLayout(false);
            this.panelIngredientsSection.ResumeLayout(false);
            this.panelIngredientsSection.PerformLayout();
            this.panelDishesSection.ResumeLayout(false);
            this.panelDishesSection.PerformLayout();
            this.panelCategoriesSection.ResumeLayout(false);
            this.panelCategoriesSection.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabMenu;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblAdminTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel panelDashboardContent;
        private System.Windows.Forms.Panel panelStatsSection;
        private System.Windows.Forms.Panel panelTodayStats;
        private System.Windows.Forms.Label lblTodayRevenue;
        private System.Windows.Forms.Label lblTodayOrders;
        private System.Windows.Forms.Label lblTodayTitle;
        private System.Windows.Forms.Panel panelActiveOrders;
        private System.Windows.Forms.Label lblReadyOrders;
        private System.Windows.Forms.Label lblCookingOrders;
        private System.Windows.Forms.Label lblActiveOrders;
        private System.Windows.Forms.Label lblActiveTitle;
        private System.Windows.Forms.Panel panelPopularSection;
        private System.Windows.Forms.ListView listViewPopular;
        private System.Windows.Forms.ColumnHeader columnHeaderPopularDish;
        private System.Windows.Forms.ColumnHeader columnHeaderPopularOrders;
        private System.Windows.Forms.ColumnHeader columnHeaderPopularQuantity;
        private System.Windows.Forms.Label lblPopularTitle;
        private System.Windows.Forms.Panel panelOrdersContent;
        private System.Windows.Forms.ListView listViewOrders;
        private System.Windows.Forms.ColumnHeader columnHeaderOrderId;
        private System.Windows.Forms.ColumnHeader columnHeaderOrderStatus;
        private System.Windows.Forms.ColumnHeader columnHeaderOrderAmount;
        private System.Windows.Forms.ColumnHeader columnHeaderOrderComments;
        private System.Windows.Forms.ColumnHeader columnHeaderOrderTable;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Panel panelUsersContent;
        private System.Windows.Forms.ListView listViewUsers;
        private System.Windows.Forms.ColumnHeader columnHeaderUserUsername;
        private System.Windows.Forms.ColumnHeader columnHeaderUserRole;
        private System.Windows.Forms.ColumnHeader columnHeaderUserCreated;
        private System.Windows.Forms.Label lblUsersTitle;
        private System.Windows.Forms.Panel panelMenuContent;
        private System.Windows.Forms.Panel panelIngredientsSection;
        private System.Windows.Forms.ListView listViewIngredients;
        private System.Windows.Forms.ColumnHeader columnHeaderIngredientId;
        private System.Windows.Forms.ColumnHeader columnHeaderIngredientName;
        private System.Windows.Forms.ColumnHeader columnHeaderIngredientPrice;
        private System.Windows.Forms.Label lblIngredientsTitle;
        private System.Windows.Forms.Panel panelDishesSection;
        private System.Windows.Forms.ListView listViewDishes;
        private System.Windows.Forms.ColumnHeader columnHeaderDishId;
        private System.Windows.Forms.ColumnHeader columnHeaderDishName;
        private System.Windows.Forms.ColumnHeader columnHeaderDishPrice;
        private System.Windows.Forms.ColumnHeader columnHeaderDishActive;
        private System.Windows.Forms.Label lblDishesTitle;
        private System.Windows.Forms.Panel panelCategoriesSection;
        private System.Windows.Forms.ListView listViewCategories;
        private System.Windows.Forms.ColumnHeader columnHeaderCategoryId;
        private System.Windows.Forms.ColumnHeader columnHeaderCategoryName;
        private System.Windows.Forms.ColumnHeader columnHeaderCategoryOrder;
        private System.Windows.Forms.Label lblCategoriesTitle;
    }
}