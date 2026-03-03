namespace TsurihuCashierARM
{
    partial class OrderForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewItem listViewItem5 = new System.Windows.Forms.ListViewItem(new string[] {
            "Шаурма классическая",
            "1",
            "250",
            "250"}, -1);
            this.panelContainer = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.panelMenuSection = new System.Windows.Forms.Panel();
            this.panelDishesContainer = new System.Windows.Forms.Panel();
            this.lblDishesTitle = new System.Windows.Forms.Label();
            this.flowLayoutPanelDishes = new System.Windows.Forms.FlowLayoutPanel();
            this.panelCategoriesContainer = new System.Windows.Forms.Panel();
            this.lblCategoriesTitle = new System.Windows.Forms.Label();
            this.flowLayoutPanelCategories = new System.Windows.Forms.FlowLayoutPanel();
            this.panelCartSection = new System.Windows.Forms.Panel();
            this.panelCartContent = new System.Windows.Forms.Panel();
            this.panelCartActions = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.panelCartStats = new System.Windows.Forms.Panel();
            this.lblItemCount = new System.Windows.Forms.Label();
            this.lblItems = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.listViewCart = new System.Windows.Forms.ListView();
            this.columnHeaderDish = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderQuantity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPrice = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderTotal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelCartHeader = new System.Windows.Forms.Panel();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.panelMenuSection.SuspendLayout();
            this.panelDishesContainer.SuspendLayout();
            this.panelCategoriesContainer.SuspendLayout();
            this.panelCartSection.SuspendLayout();
            this.panelCartContent.SuspendLayout();
            this.panelCartActions.SuspendLayout();
            this.panelCartStats.SuspendLayout();
            this.panelCartHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContainer
            // 
            this.panelContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelContainer.Controls.Add(this.splitMain);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(0, 0);
            this.panelContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(1104, 641);
            this.panelContainer.TabIndex = 1;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.panelMenuSection);
            this.splitMain.Panel1MinSize = 600;
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.BackColor = System.Drawing.Color.White;
            this.splitMain.Panel2.Controls.Add(this.panelCartSection);
            this.splitMain.Panel2MinSize = 380;
            this.splitMain.Size = new System.Drawing.Size(1104, 641);
            this.splitMain.SplitterDistance = 720;
            this.splitMain.TabIndex = 0;
            // 
            // panelMenuSection
            // 
            this.panelMenuSection.Controls.Add(this.panelDishesContainer);
            this.panelMenuSection.Controls.Add(this.panelCategoriesContainer);
            this.panelMenuSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenuSection.Location = new System.Drawing.Point(0, 0);
            this.panelMenuSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelMenuSection.Name = "panelMenuSection";
            this.panelMenuSection.Padding = new System.Windows.Forms.Padding(15);
            this.panelMenuSection.Size = new System.Drawing.Size(720, 641);
            this.panelMenuSection.TabIndex = 0;
            // 
            // panelDishesContainer
            // 
            this.panelDishesContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelDishesContainer.BackColor = System.Drawing.Color.White;
            this.panelDishesContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDishesContainer.Controls.Add(this.lblDishesTitle);
            this.panelDishesContainer.Controls.Add(this.flowLayoutPanelDishes);
            this.panelDishesContainer.Location = new System.Drawing.Point(15, 248);
            this.panelDishesContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelDishesContainer.Name = "panelDishesContainer";
            this.panelDishesContainer.Padding = new System.Windows.Forms.Padding(10);
            this.panelDishesContainer.Size = new System.Drawing.Size(690, 378);
            this.panelDishesContainer.TabIndex = 1;
            // 
            // lblDishesTitle
            // 
            this.lblDishesTitle.AutoSize = true;
            this.lblDishesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDishesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblDishesTitle.Location = new System.Drawing.Point(10, 5);
            this.lblDishesTitle.Name = "lblDishesTitle";
            this.lblDishesTitle.Size = new System.Drawing.Size(88, 32);
            this.lblDishesTitle.TabIndex = 1;
            this.lblDishesTitle.Text = "Блюда";
            // 
            // flowLayoutPanelDishes
            // 
            this.flowLayoutPanelDishes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelDishes.AutoScroll = true;
            this.flowLayoutPanelDishes.Location = new System.Drawing.Point(10, 45);
            this.flowLayoutPanelDishes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowLayoutPanelDishes.Name = "flowLayoutPanelDishes";
            this.flowLayoutPanelDishes.Size = new System.Drawing.Size(665, 318);
            this.flowLayoutPanelDishes.TabIndex = 0;
            // 
            // panelCategoriesContainer
            // 
            this.panelCategoriesContainer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCategoriesContainer.BackColor = System.Drawing.Color.White;
            this.panelCategoriesContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCategoriesContainer.Controls.Add(this.lblCategoriesTitle);
            this.panelCategoriesContainer.Controls.Add(this.flowLayoutPanelCategories);
            this.panelCategoriesContainer.Location = new System.Drawing.Point(15, 15);
            this.panelCategoriesContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCategoriesContainer.Name = "panelCategoriesContainer";
            this.panelCategoriesContainer.Padding = new System.Windows.Forms.Padding(10);
            this.panelCategoriesContainer.Size = new System.Drawing.Size(690, 225);
            this.panelCategoriesContainer.TabIndex = 0;
            // 
            // lblCategoriesTitle
            // 
            this.lblCategoriesTitle.AutoSize = true;
            this.lblCategoriesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCategoriesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblCategoriesTitle.Location = new System.Drawing.Point(10, 5);
            this.lblCategoriesTitle.Name = "lblCategoriesTitle";
            this.lblCategoriesTitle.Size = new System.Drawing.Size(130, 32);
            this.lblCategoriesTitle.TabIndex = 1;
            this.lblCategoriesTitle.Text = "Категории";
            // 
            // flowLayoutPanelCategories
            // 
            this.flowLayoutPanelCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelCategories.AutoScroll = true;
            this.flowLayoutPanelCategories.Location = new System.Drawing.Point(10, 45);
            this.flowLayoutPanelCategories.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowLayoutPanelCategories.Name = "flowLayoutPanelCategories";
            this.flowLayoutPanelCategories.Size = new System.Drawing.Size(665, 165);
            this.flowLayoutPanelCategories.TabIndex = 0;
            // 
            // panelCartSection
            // 
            this.panelCartSection.Controls.Add(this.panelCartContent);
            this.panelCartSection.Controls.Add(this.panelCartHeader);
            this.panelCartSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCartSection.Location = new System.Drawing.Point(0, 0);
            this.panelCartSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCartSection.Name = "panelCartSection";
            this.panelCartSection.Size = new System.Drawing.Size(380, 641);
            this.panelCartSection.TabIndex = 0;
            // 
            // panelCartContent
            // 
            this.panelCartContent.Controls.Add(this.panelCartActions);
            this.panelCartContent.Controls.Add(this.panelCartStats);
            this.panelCartContent.Controls.Add(this.listViewCart);
            this.panelCartContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCartContent.Location = new System.Drawing.Point(0, 54);
            this.panelCartContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCartContent.Name = "panelCartContent";
            this.panelCartContent.Padding = new System.Windows.Forms.Padding(10);
            this.panelCartContent.Size = new System.Drawing.Size(380, 587);
            this.panelCartContent.TabIndex = 1;
            // 
            // panelCartActions
            // 
            this.panelCartActions.Controls.Add(this.btnBack);
            this.panelCartActions.Controls.Add(this.btnRemoveItem);
            this.panelCartActions.Controls.Add(this.btnClearCart);
            this.panelCartActions.Controls.Add(this.btnCheckout);
            this.panelCartActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCartActions.Location = new System.Drawing.Point(10, 407);
            this.panelCartActions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCartActions.Name = "panelCartActions";
            this.panelCartActions.Size = new System.Drawing.Size(360, 170);
            this.panelCartActions.TabIndex = 2;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBack.FlatAppearance.BorderSize = 2;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBack.Location = new System.Drawing.Point(0, 132);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(360, 40);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Назад в меню";
            this.btnBack.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.btnRemoveItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRemoveItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnRemoveItem.FlatAppearance.BorderSize = 2;
            this.btnRemoveItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnRemoveItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoveItem.Location = new System.Drawing.Point(0, 92);
            this.btnRemoveItem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(360, 40);
            this.btnRemoveItem.TabIndex = 8;
            this.btnRemoveItem.Text = "Удалить выбранное";
            this.btnRemoveItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // btnClearCart
            // 
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.btnClearCart.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnClearCart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClearCart.FlatAppearance.BorderSize = 2;
            this.btnClearCart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.btnClearCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClearCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnClearCart.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClearCart.Location = new System.Drawing.Point(0, 52);
            this.btnClearCart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(360, 40);
            this.btnClearCart.TabIndex = 7;
            this.btnClearCart.Text = "Очистить корзину";
            this.btnClearCart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnCheckout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.btnCheckout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCheckout.Location = new System.Drawing.Point(0, 0);
            this.btnCheckout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(360, 52);
            this.btnCheckout.TabIndex = 6;
            this.btnCheckout.Text = "ОФОРМИТЬ ЗАКАЗ";
            this.btnCheckout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // panelCartStats
            // 
            this.panelCartStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelCartStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCartStats.Controls.Add(this.lblItemCount);
            this.panelCartStats.Controls.Add(this.lblItems);
            this.panelCartStats.Controls.Add(this.lblTotalAmount);
            this.panelCartStats.Controls.Add(this.lblTotal);
            this.panelCartStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCartStats.Location = new System.Drawing.Point(10, 328);
            this.panelCartStats.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCartStats.Name = "panelCartStats";
            this.panelCartStats.Size = new System.Drawing.Size(360, 79);
            this.panelCartStats.TabIndex = 1;
            // 
            // lblItemCount
            // 
            this.lblItemCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblItemCount.AutoSize = true;
            this.lblItemCount.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblItemCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.lblItemCount.Location = new System.Drawing.Point(281, 45);
            this.lblItemCount.Name = "lblItemCount";
            this.lblItemCount.Size = new System.Drawing.Size(25, 30);
            this.lblItemCount.TabIndex = 5;
            this.lblItemCount.Text = "0";
            // 
            // lblItems
            // 
            this.lblItems.AutoSize = true;
            this.lblItems.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblItems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblItems.Location = new System.Drawing.Point(8, 45);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(198, 30);
            this.lblItems.TabIndex = 4;
            this.lblItems.Text = "Позиций в заказе:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(244, 5);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(64, 45);
            this.lblTotalAmount.TabIndex = 3;
            this.lblTotalAmount.Text = "0.0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblTotal.Location = new System.Drawing.Point(8, 10);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(103, 38);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Итого:";
            // 
            // listViewCart
            // 
            this.listViewCart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewCart.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderDish,
            this.columnHeaderQuantity,
            this.columnHeaderPrice,
            this.columnHeaderTotal});
            this.listViewCart.Dock = System.Windows.Forms.DockStyle.Top;
            this.listViewCart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewCart.FullRowSelect = true;
            this.listViewCart.GridLines = true;
            this.listViewCart.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewCart.HideSelection = false;
            this.listViewCart.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem5});
            this.listViewCart.Location = new System.Drawing.Point(10, 10);
            this.listViewCart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewCart.MultiSelect = false;
            this.listViewCart.Name = "listViewCart";
            this.listViewCart.Size = new System.Drawing.Size(360, 318);
            this.listViewCart.TabIndex = 0;
            this.listViewCart.UseCompatibleStateImageBehavior = false;
            this.listViewCart.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderDish
            // 
            this.columnHeaderDish.Text = "Блюдо";
            this.columnHeaderDish.Width = 150;
            // 
            // columnHeaderQuantity
            // 
            this.columnHeaderQuantity.Text = "Кол-во";
            this.columnHeaderQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderQuantity.Width = 70;
            // 
            // columnHeaderPrice
            // 
            this.columnHeaderPrice.Text = "Цена";
            this.columnHeaderPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderPrice.Width = 70;
            // 
            // columnHeaderTotal
            // 
            this.columnHeaderTotal.Text = "Сумма";
            this.columnHeaderTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderTotal.Width = 70;
            // 
            // panelCartHeader
            // 
            this.panelCartHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelCartHeader.Controls.Add(this.lblCartTitle);
            this.panelCartHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCartHeader.Location = new System.Drawing.Point(0, 0);
            this.panelCartHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCartHeader.Name = "panelCartHeader";
            this.panelCartHeader.Size = new System.Drawing.Size(380, 54);
            this.panelCartHeader.TabIndex = 0;
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCartTitle.ForeColor = System.Drawing.Color.White;
            this.lblCartTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(380, 54);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "КОРЗИНА";
            this.lblCartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1104, 641);
            this.Controls.Add(this.panelContainer);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "OrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Новый заказ • Tsurihu";
            this.panelContainer.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelMenuSection.ResumeLayout(false);
            this.panelDishesContainer.ResumeLayout(false);
            this.panelDishesContainer.PerformLayout();
            this.panelCategoriesContainer.ResumeLayout(false);
            this.panelCategoriesContainer.PerformLayout();
            this.panelCartSection.ResumeLayout(false);
            this.panelCartContent.ResumeLayout(false);
            this.panelCartActions.ResumeLayout(false);
            this.panelCartStats.ResumeLayout(false);
            this.panelCartStats.PerformLayout();
            this.panelCartHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel panelMenuSection;
        private System.Windows.Forms.Panel panelCartSection;
        private System.Windows.Forms.Panel panelCategoriesContainer;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCategories;
        private System.Windows.Forms.Label lblCategoriesTitle;
        private System.Windows.Forms.Panel panelDishesContainer;
        private System.Windows.Forms.Label lblDishesTitle;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelDishes;
        private System.Windows.Forms.Panel panelCartHeader;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.Panel panelCartContent;
        private System.Windows.Forms.ListView listViewCart;
        private System.Windows.Forms.ColumnHeader columnHeaderDish;
        private System.Windows.Forms.ColumnHeader columnHeaderQuantity;
        private System.Windows.Forms.ColumnHeader columnHeaderPrice;
        private System.Windows.Forms.ColumnHeader columnHeaderTotal;
        private System.Windows.Forms.Panel panelCartStats;
        private System.Windows.Forms.Label lblItemCount;
        private System.Windows.Forms.Label lblItems;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel panelCartActions;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Button btnCheckout;
    }
}