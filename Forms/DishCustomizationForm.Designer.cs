namespace TsurihuCashierARM
{
    partial class DishCustomizationForm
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
            this.panelContainer = new System.Windows.Forms.Panel();
            this.panelMainContent = new System.Windows.Forms.Panel();
            this.panelCustomization = new System.Windows.Forms.Panel();
            this.panelIngredientsSection = new System.Windows.Forms.Panel();
            this.flowLayoutPanelIngredients = new System.Windows.Forms.FlowLayoutPanel();
            this.lblIngredientsTitle = new System.Windows.Forms.Label();
            this.panelVariantsSection = new System.Windows.Forms.Panel();
            this.flowLayoutPanelVariants = new System.Windows.Forms.FlowLayoutPanel();
            this.lblVariantsTitle = new System.Windows.Forms.Label();
            this.panelQuantity = new System.Windows.Forms.Panel();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.numericUpDownQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.panelSpecialRequests = new System.Windows.Forms.Panel();
            this.txtSpecialRequests = new System.Windows.Forms.TextBox();
            this.lblSpecialRequests = new System.Windows.Forms.Label();
            this.panelPriceSection = new System.Windows.Forms.Panel();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblTotalPriceLabel = new System.Windows.Forms.Label();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAddToOrder = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblDishName = new System.Windows.Forms.Label();
            this.panelContainer.SuspendLayout();
            this.panelMainContent.SuspendLayout();
            this.panelCustomization.SuspendLayout();
            this.panelIngredientsSection.SuspendLayout();
            this.panelVariantsSection.SuspendLayout();
            this.panelQuantity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuantity)).BeginInit();
            this.panelSpecialRequests.SuspendLayout();
            this.panelPriceSection.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // panelContainer
            this.panelContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelContainer.Controls.Add(this.panelMainContent);
            this.panelContainer.Controls.Add(this.panelHeader);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(0, 0);
            this.panelContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(900, 650);
            this.panelContainer.TabIndex = 0;

            // panelMainContent
            this.panelMainContent.BackColor = System.Drawing.Color.White;
            this.panelMainContent.Controls.Add(this.panelCustomization);
            this.panelMainContent.Controls.Add(this.panelPriceSection);
            this.panelMainContent.Controls.Add(this.panelActions);
            this.panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainContent.Location = new System.Drawing.Point(0, 100);
            this.panelMainContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelMainContent.Name = "panelMainContent";
            this.panelMainContent.Size = new System.Drawing.Size(900, 550);
            this.panelMainContent.TabIndex = 1;

            // panelCustomization
            this.panelCustomization.Controls.Add(this.panelIngredientsSection);
            this.panelCustomization.Controls.Add(this.panelVariantsSection);
            this.panelCustomization.Controls.Add(this.panelQuantity);
            this.panelCustomization.Controls.Add(this.panelSpecialRequests);
            this.panelCustomization.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCustomization.Location = new System.Drawing.Point(0, 0);
            this.panelCustomization.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelCustomization.Name = "panelCustomization";
            this.panelCustomization.Padding = new System.Windows.Forms.Padding(15);
            this.panelCustomization.Size = new System.Drawing.Size(900, 380);
            this.panelCustomization.TabIndex = 0;

            // panelIngredientsSection
            this.panelIngredientsSection.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelIngredientsSection.BackColor = System.Drawing.Color.White;
            this.panelIngredientsSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelIngredientsSection.Controls.Add(this.flowLayoutPanelIngredients);
            this.panelIngredientsSection.Controls.Add(this.lblIngredientsTitle);
            this.panelIngredientsSection.Location = new System.Drawing.Point(370, 15);
            this.panelIngredientsSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelIngredientsSection.Name = "panelIngredientsSection";
            this.panelIngredientsSection.Size = new System.Drawing.Size(515, 350);
            this.panelIngredientsSection.TabIndex = 8;

            // flowLayoutPanelIngredients
            this.flowLayoutPanelIngredients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelIngredients.AutoScroll = true;
            this.flowLayoutPanelIngredients.BackColor = System.Drawing.Color.White;
            this.flowLayoutPanelIngredients.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelIngredients.Location = new System.Drawing.Point(10, 50);
            this.flowLayoutPanelIngredients.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowLayoutPanelIngredients.Name = "flowLayoutPanelIngredients";
            this.flowLayoutPanelIngredients.Padding = new System.Windows.Forms.Padding(10, 5, 10, 10);
            this.flowLayoutPanelIngredients.Size = new System.Drawing.Size(493, 288);
            this.flowLayoutPanelIngredients.TabIndex = 4;
            this.flowLayoutPanelIngredients.WrapContents = false;

            // lblIngredientsTitle
            this.lblIngredientsTitle.AutoSize = true;
            this.lblIngredientsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblIngredientsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblIngredientsTitle.Location = new System.Drawing.Point(10, 10);
            this.lblIngredientsTitle.Name = "lblIngredientsTitle";
            this.lblIngredientsTitle.Size = new System.Drawing.Size(249, 38);
            this.lblIngredientsTitle.TabIndex = 0;
            this.lblIngredientsTitle.Text = "Изменить состав:";

            // panelVariantsSection
            this.panelVariantsSection.BackColor = System.Drawing.Color.White;
            this.panelVariantsSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelVariantsSection.Controls.Add(this.flowLayoutPanelVariants);
            this.panelVariantsSection.Controls.Add(this.lblVariantsTitle);
            this.panelVariantsSection.Location = new System.Drawing.Point(15, 15);
            this.panelVariantsSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelVariantsSection.Name = "panelVariantsSection";
            this.panelVariantsSection.Size = new System.Drawing.Size(340, 100);
            this.panelVariantsSection.TabIndex = 7;

            // flowLayoutPanelVariants
            this.flowLayoutPanelVariants.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelVariants.AutoScroll = true;
            this.flowLayoutPanelVariants.Location = new System.Drawing.Point(3, 45);
            this.flowLayoutPanelVariants.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowLayoutPanelVariants.Name = "flowLayoutPanelVariants";
            this.flowLayoutPanelVariants.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.flowLayoutPanelVariants.Size = new System.Drawing.Size(332, 45);
            this.flowLayoutPanelVariants.TabIndex = 0;

            // lblVariantsTitle
            this.lblVariantsTitle.AutoSize = true;
            this.lblVariantsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblVariantsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblVariantsTitle.Location = new System.Drawing.Point(8, 8);
            this.lblVariantsTitle.Name = "lblVariantsTitle";
            this.lblVariantsTitle.Size = new System.Drawing.Size(229, 32);
            this.lblVariantsTitle.TabIndex = 1;
            this.lblVariantsTitle.Text = "Выберите вариант:";

            // panelQuantity
            this.panelQuantity.BackColor = System.Drawing.Color.White;
            this.panelQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelQuantity.Controls.Add(this.btnMinus);
            this.panelQuantity.Controls.Add(this.btnPlus);
            this.panelQuantity.Controls.Add(this.numericUpDownQuantity);
            this.panelQuantity.Controls.Add(this.lblQuantity);
            this.panelQuantity.Location = new System.Drawing.Point(15, 130);
            this.panelQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelQuantity.Name = "panelQuantity";
            this.panelQuantity.Size = new System.Drawing.Size(340, 70);
            this.panelQuantity.TabIndex = 9;

            // lblQuantity
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblQuantity.Location = new System.Drawing.Point(10, 20);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(151, 32);
            this.lblQuantity.TabIndex = 0;
            this.lblQuantity.Text = "Количество:";

            // numericUpDownQuantity
            this.numericUpDownQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericUpDownQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numericUpDownQuantity.Location = new System.Drawing.Point(150, 18);
            this.numericUpDownQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numericUpDownQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownQuantity.Name = "numericUpDownQuantity";
            this.numericUpDownQuantity.Size = new System.Drawing.Size(70, 39);
            this.numericUpDownQuantity.TabIndex = 1;
            this.numericUpDownQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownQuantity.ValueChanged += new System.EventHandler(this.numericUpDownQuantity_ValueChanged);

            // btnMinus
            this.btnMinus.BackColor = System.Drawing.Color.White;
            this.btnMinus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnMinus.FlatAppearance.BorderSize = 2;
            this.btnMinus.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnMinus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinus.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnMinus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnMinus.Location = new System.Drawing.Point(230, 18);
            this.btnMinus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(45, 39);
            this.btnMinus.TabIndex = 2;
            this.btnMinus.Text = "−";
            this.btnMinus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMinus.UseVisualStyleBackColor = false;
            this.btnMinus.Click += new System.EventHandler(this.btnMinus_Click);

            // btnPlus
            this.btnPlus.BackColor = System.Drawing.Color.White;
            this.btnPlus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnPlus.FlatAppearance.BorderSize = 2;
            this.btnPlus.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnPlus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlus.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnPlus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnPlus.Location = new System.Drawing.Point(285, 18);
            this.btnPlus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(45, 39);
            this.btnPlus.TabIndex = 3;
            this.btnPlus.Text = "+";
            this.btnPlus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPlus.UseVisualStyleBackColor = false;
            this.btnPlus.Click += new System.EventHandler(this.btnPlus_Click);

            // panelSpecialRequests
            this.panelSpecialRequests.BackColor = System.Drawing.Color.White;
            this.panelSpecialRequests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSpecialRequests.Controls.Add(this.txtSpecialRequests);
            this.panelSpecialRequests.Controls.Add(this.lblSpecialRequests);
            this.panelSpecialRequests.Location = new System.Drawing.Point(15, 215);
            this.panelSpecialRequests.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelSpecialRequests.Name = "panelSpecialRequests";
            this.panelSpecialRequests.Size = new System.Drawing.Size(340, 150);
            this.panelSpecialRequests.TabIndex = 10;

            // txtSpecialRequests
            this.txtSpecialRequests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSpecialRequests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSpecialRequests.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSpecialRequests.Location = new System.Drawing.Point(10, 50);
            this.txtSpecialRequests.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSpecialRequests.Multiline = true;
            this.txtSpecialRequests.Name = "txtSpecialRequests";
            this.txtSpecialRequests.Size = new System.Drawing.Size(318, 88);
            this.txtSpecialRequests.TabIndex = 7;

            // lblSpecialRequests
            this.lblSpecialRequests.AutoSize = true;
            this.lblSpecialRequests.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSpecialRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblSpecialRequests.Location = new System.Drawing.Point(10, 10);
            this.lblSpecialRequests.Name = "lblSpecialRequests";
            this.lblSpecialRequests.Size = new System.Drawing.Size(237, 32);
            this.lblSpecialRequests.TabIndex = 6;
            this.lblSpecialRequests.Text = "Особые пожелания:";

            // panelPriceSection
            this.panelPriceSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(251)))), ((int)(((byte)(238)))));
            this.panelPriceSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPriceSection.Controls.Add(this.lblTotalPrice);
            this.panelPriceSection.Controls.Add(this.lblTotalPriceLabel);
            this.panelPriceSection.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPriceSection.Location = new System.Drawing.Point(0, 380);
            this.panelPriceSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelPriceSection.Name = "panelPriceSection";
            this.panelPriceSection.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.panelPriceSection.Size = new System.Drawing.Size(900, 70);
            this.panelPriceSection.TabIndex = 1;

            // lblTotalPrice
            this.lblTotalPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(745, 10);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(112, 60);
            this.lblTotalPrice.TabIndex = 1;
            this.lblTotalPrice.Text = "0.00";

            // lblTotalPriceLabel
            this.lblTotalPriceLabel.AutoSize = true;
            this.lblTotalPriceLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalPriceLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblTotalPriceLabel.Location = new System.Drawing.Point(15, 15);
            this.lblTotalPriceLabel.Name = "lblTotalPriceLabel";
            this.lblTotalPriceLabel.Size = new System.Drawing.Size(132, 48);
            this.lblTotalPriceLabel.TabIndex = 0;
            this.lblTotalPriceLabel.Text = "Итого:";

            // panelActions
            this.panelActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelActions.Controls.Add(this.btnCancel);
            this.panelActions.Controls.Add(this.btnAddToOrder);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(0, 450);
            this.panelActions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(0, 10, 10, 10);
            this.panelActions.Size = new System.Drawing.Size(900, 100);
            this.panelActions.TabIndex = 2;

            // btnCancel
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCancel.FlatAppearance.BorderSize = 2;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnCancel.Location = new System.Drawing.Point(625, 20);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 60);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // btnAddToOrder
            this.btnAddToOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddToOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnAddToOrder.FlatAppearance.BorderSize = 0;
            this.btnAddToOrder.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.btnAddToOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnAddToOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToOrder.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnAddToOrder.ForeColor = System.Drawing.Color.White;
            this.btnAddToOrder.Location = new System.Drawing.Point(755, 20);
            this.btnAddToOrder.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAddToOrder.Name = "btnAddToOrder";
            this.btnAddToOrder.Size = new System.Drawing.Size(120, 60);
            this.btnAddToOrder.TabIndex = 9;
            this.btnAddToOrder.Text = "В корзину";
            this.btnAddToOrder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddToOrder.UseVisualStyleBackColor = false;
            this.btnAddToOrder.Click += new System.EventHandler(this.btnAddToOrder_Click);

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelHeader.Controls.Add(this.lblDescription);
            this.panelHeader.Controls.Add(this.lblDishName);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20);
            this.panelHeader.Size = new System.Drawing.Size(900, 100);
            this.panelHeader.TabIndex = 0;

            // lblDishName
            this.lblDishName.AutoSize = true;
            this.lblDishName.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDishName.ForeColor = System.Drawing.Color.White;
            this.lblDishName.Location = new System.Drawing.Point(20, 10);
            this.lblDishName.Name = "lblDishName";
            this.lblDishName.Size = new System.Drawing.Size(371, 60);
            this.lblDishName.TabIndex = 0;
            this.lblDishName.Text = "Название блюда";

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblDescription.Location = new System.Drawing.Point(22, 70);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(112, 30);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Описание";

            // DishCustomizationForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.Controls.Add(this.panelContainer);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "DishCustomizationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Настройка блюда • Tsurihu";
            this.panelContainer.ResumeLayout(false);
            this.panelMainContent.ResumeLayout(false);
            this.panelCustomization.ResumeLayout(false);
            this.panelIngredientsSection.ResumeLayout(false);
            this.panelIngredientsSection.PerformLayout();
            this.panelVariantsSection.ResumeLayout(false);
            this.panelVariantsSection.PerformLayout();
            this.panelQuantity.ResumeLayout(false);
            this.panelQuantity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuantity)).EndInit();
            this.panelSpecialRequests.ResumeLayout(false);
            this.panelSpecialRequests.PerformLayout();
            this.panelPriceSection.ResumeLayout(false);
            this.panelPriceSection.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDishName;
        private System.Windows.Forms.Panel panelMainContent;
        private System.Windows.Forms.Panel panelCustomization;
        private System.Windows.Forms.Panel panelPriceSection;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblTotalPriceLabel;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAddToOrder;
        private System.Windows.Forms.Panel panelSpecialRequests;
        private System.Windows.Forms.TextBox txtSpecialRequests;
        private System.Windows.Forms.Label lblSpecialRequests;
        private System.Windows.Forms.Panel panelQuantity;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.NumericUpDown numericUpDownQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Panel panelIngredientsSection;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelIngredients;
        private System.Windows.Forms.Label lblIngredientsTitle;
        private System.Windows.Forms.Panel panelVariantsSection;
        private System.Windows.Forms.Label lblVariantsTitle;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelVariants;
    }
}