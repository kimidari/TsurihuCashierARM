namespace TsurihuCashierARM
{
    partial class ActiveOrdersForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelStatsContainer = new System.Windows.Forms.Panel();
            this.statReady = new System.Windows.Forms.Panel();
            this.lblReadyCount = new System.Windows.Forms.Label();
            this.lblReadyTitle = new System.Windows.Forms.Label();
            this.statCooking = new System.Windows.Forms.Panel();
            this.lblCookingCount = new System.Windows.Forms.Label();
            this.lblCookingTitle = new System.Windows.Forms.Label();
            this.statTotal = new System.Windows.Forms.Panel();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.panelFilterBar = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.comboBoxStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterByStatus = new System.Windows.Forms.Label();
            this.panelGridContainer = new System.Windows.Forms.Panel();
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.ColumnSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnOrderId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnComments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelActionBar = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnSetCompleted = new System.Windows.Forms.Button();
            this.btnSetReady = new System.Windows.Forms.Button();
            this.btnSetCooking = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelStatsContainer.SuspendLayout();
            this.statReady.SuspendLayout();
            this.statCooking.SuspendLayout();
            this.statTotal.SuspendLayout();
            this.panelFilterBar.SuspendLayout();
            this.panelGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            this.panelActionBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(329, 54);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Заказы в работе";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelHeader.Controls.Add(this.panelStatsContainer);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1028, 120);
            this.panelHeader.TabIndex = 1;
            // 
            // panelStatsContainer
            // 
            this.panelStatsContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panelStatsContainer.Controls.Add(this.statReady);
            this.panelStatsContainer.Controls.Add(this.statCooking);
            this.panelStatsContainer.Controls.Add(this.statTotal);
            this.panelStatsContainer.Location = new System.Drawing.Point(404, 15);
            this.panelStatsContainer.Name = "panelStatsContainer";
            this.panelStatsContainer.Size = new System.Drawing.Size(609, 90);
            this.panelStatsContainer.TabIndex = 1;
            // 
            // statReady
            // 
            this.statReady.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(251)))), ((int)(((byte)(238)))));
            this.statReady.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statReady.Controls.Add(this.lblReadyCount);
            this.statReady.Controls.Add(this.lblReadyTitle);
            this.statReady.Location = new System.Drawing.Point(409, 0);
            this.statReady.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.statReady.Name = "statReady";
            this.statReady.Size = new System.Drawing.Size(200, 90);
            this.statReady.TabIndex = 2;
            // 
            // lblReadyCount
            // 
            this.lblReadyCount.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblReadyCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.lblReadyCount.Location = new System.Drawing.Point(0, 15);
            this.lblReadyCount.Name = "lblReadyCount";
            this.lblReadyCount.Size = new System.Drawing.Size(200, 40);
            this.lblReadyCount.TabIndex = 1;
            this.lblReadyCount.Text = "0";
            this.lblReadyCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReadyTitle
            // 
            this.lblReadyTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblReadyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblReadyTitle.Location = new System.Drawing.Point(0, 55);
            this.lblReadyTitle.Name = "lblReadyTitle";
            this.lblReadyTitle.Size = new System.Drawing.Size(200, 30);
            this.lblReadyTitle.TabIndex = 0;
            this.lblReadyTitle.Text = "Готовы к выдаче";
            this.lblReadyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // statCooking
            // 
            this.statCooking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(225)))));
            this.statCooking.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statCooking.Controls.Add(this.lblCookingCount);
            this.statCooking.Controls.Add(this.lblCookingTitle);
            this.statCooking.Location = new System.Drawing.Point(204, 0);
            this.statCooking.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.statCooking.Name = "statCooking";
            this.statCooking.Size = new System.Drawing.Size(200, 90);
            this.statCooking.TabIndex = 1;
            // 
            // lblCookingCount
            // 
            this.lblCookingCount.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblCookingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.lblCookingCount.Location = new System.Drawing.Point(0, 15);
            this.lblCookingCount.Name = "lblCookingCount";
            this.lblCookingCount.Size = new System.Drawing.Size(200, 40);
            this.lblCookingCount.TabIndex = 1;
            this.lblCookingCount.Text = "0";
            this.lblCookingCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCookingTitle
            // 
            this.lblCookingTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCookingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblCookingTitle.Location = new System.Drawing.Point(0, 55);
            this.lblCookingTitle.Name = "lblCookingTitle";
            this.lblCookingTitle.Size = new System.Drawing.Size(200, 30);
            this.lblCookingTitle.TabIndex = 0;
            this.lblCookingTitle.Text = "В процессе готовки";
            this.lblCookingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // statTotal
            // 
            this.statTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.statTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statTotal.Controls.Add(this.lblTotalCount);
            this.statTotal.Controls.Add(this.lblTotalTitle);
            this.statTotal.Location = new System.Drawing.Point(0, 0);
            this.statTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.statTotal.Name = "statTotal";
            this.statTotal.Size = new System.Drawing.Size(200, 90);
            this.statTotal.TabIndex = 0;
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.lblTotalCount.Location = new System.Drawing.Point(0, 15);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(200, 40);
            this.lblTotalCount.TabIndex = 1;
            this.lblTotalCount.Text = "0";
            this.lblTotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblTotalTitle.Location = new System.Drawing.Point(0, 55);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "Всего заказов";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelFilterBar
            // 
            this.panelFilterBar.BackColor = System.Drawing.Color.White;
            this.panelFilterBar.Controls.Add(this.btnRefresh);
            this.panelFilterBar.Controls.Add(this.comboBoxStatusFilter);
            this.panelFilterBar.Controls.Add(this.lblFilterByStatus);
            this.panelFilterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilterBar.Location = new System.Drawing.Point(0, 120);
            this.panelFilterBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelFilterBar.Name = "panelFilterBar";
            this.panelFilterBar.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.panelFilterBar.Size = new System.Drawing.Size(1028, 70);
            this.panelFilterBar.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnRefresh.FlatAppearance.BorderSize = 2;
            this.btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefresh.Location = new System.Drawing.Point(841, 15);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(162, 40);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // comboBoxStatusFilter
            // 
            this.comboBoxStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.comboBoxStatusFilter.FormattingEnabled = true;
            this.comboBoxStatusFilter.Location = new System.Drawing.Point(240, 17);
            this.comboBoxStatusFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comboBoxStatusFilter.Name = "comboBoxStatusFilter";
            this.comboBoxStatusFilter.Size = new System.Drawing.Size(200, 38);
            this.comboBoxStatusFilter.TabIndex = 1;
            // 
            // lblFilterByStatus
            // 
            this.lblFilterByStatus.AutoSize = true;
            this.lblFilterByStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFilterByStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblFilterByStatus.Location = new System.Drawing.Point(20, 20);
            this.lblFilterByStatus.Name = "lblFilterByStatus";
            this.lblFilterByStatus.Size = new System.Drawing.Size(201, 30);
            this.lblFilterByStatus.TabIndex = 0;
            this.lblFilterByStatus.Text = "Фильтр по статусу:";
            // 
            // panelGridContainer
            // 
            this.panelGridContainer.BackColor = System.Drawing.Color.White;
            this.panelGridContainer.Controls.Add(this.dataGridViewOrders);
            this.panelGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGridContainer.Location = new System.Drawing.Point(0, 190);
            this.panelGridContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelGridContainer.Name = "panelGridContainer";
            this.panelGridContainer.Padding = new System.Windows.Forms.Padding(15);
            this.panelGridContainer.Size = new System.Drawing.Size(1028, 360);
            this.panelGridContainer.TabIndex = 3;
            // 
            // dataGridViewOrders
            // 
            this.dataGridViewOrders.AllowUserToAddRows = false;
            this.dataGridViewOrders.AllowUserToDeleteRows = false;
            this.dataGridViewOrders.AllowUserToResizeRows = false;
            this.dataGridViewOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOrders.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridViewOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewOrders.ColumnHeadersHeight = 45;
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnSelect,
            this.ColumnOrderId,
            this.ColumnTime,
            this.ColumnType,
            this.ColumnAmount,
            this.ColumnStatus,
            this.ColumnComments});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewOrders.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewOrders.EnableHeadersVisualStyles = false;
            this.dataGridViewOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.dataGridViewOrders.Location = new System.Drawing.Point(15, 15);
            this.dataGridViewOrders.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridViewOrders.MultiSelect = false;
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridViewOrders.RowHeadersVisible = false;
            this.dataGridViewOrders.RowHeadersWidth = 50;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.dataGridViewOrders.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewOrders.RowTemplate.Height = 40;
            this.dataGridViewOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOrders.Size = new System.Drawing.Size(998, 330);
            this.dataGridViewOrders.TabIndex = 0;
            // 
            // ColumnSelect
            // 
            this.ColumnSelect.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColumnSelect.FillWeight = 5F;
            this.ColumnSelect.HeaderText = "";
            this.ColumnSelect.MinimumWidth = 40;
            this.ColumnSelect.Name = "ColumnSelect";
            this.ColumnSelect.ReadOnly = true;
            this.ColumnSelect.Width = 40;
            // 
            // ColumnOrderId
            // 
            this.ColumnOrderId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColumnOrderId.FillWeight = 10F;
            this.ColumnOrderId.HeaderText = "№ заказа";
            this.ColumnOrderId.MinimumWidth = 80;
            this.ColumnOrderId.Name = "ColumnOrderId";
            this.ColumnOrderId.ReadOnly = true;
            // 
            // ColumnTime
            // 
            this.ColumnTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColumnTime.FillWeight = 10F;
            this.ColumnTime.HeaderText = "Время";
            this.ColumnTime.MinimumWidth = 100;
            this.ColumnTime.Name = "ColumnTime";
            this.ColumnTime.ReadOnly = true;
            // 
            // ColumnType
            // 
            this.ColumnType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColumnType.FillWeight = 10F;
            this.ColumnType.HeaderText = "Тип";
            this.ColumnType.MinimumWidth = 80;
            this.ColumnType.Name = "ColumnType";
            this.ColumnType.ReadOnly = true;
            // 
            // ColumnAmount
            // 
            this.ColumnAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColumnAmount.FillWeight = 10F;
            this.ColumnAmount.HeaderText = "Сумма";
            this.ColumnAmount.MinimumWidth = 80;
            this.ColumnAmount.Name = "ColumnAmount";
            this.ColumnAmount.ReadOnly = true;
            // 
            // ColumnStatus
            // 
            this.ColumnStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColumnStatus.FillWeight = 20F;
            this.ColumnStatus.HeaderText = "Статус";
            this.ColumnStatus.MinimumWidth = 120;
            this.ColumnStatus.Name = "ColumnStatus";
            this.ColumnStatus.ReadOnly = true;
            // 
            // ColumnComments
            // 
            this.ColumnComments.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColumnComments.FillWeight = 35F;
            this.ColumnComments.HeaderText = "Комментарий";
            this.ColumnComments.MinimumWidth = 200;
            this.ColumnComments.Name = "ColumnComments";
            this.ColumnComments.ReadOnly = true;
            // 
            // panelActionBar
            // 
            this.panelActionBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelActionBar.Controls.Add(this.btnBack);
            this.panelActionBar.Controls.Add(this.btnViewDetails);
            this.panelActionBar.Controls.Add(this.btnSetCompleted);
            this.panelActionBar.Controls.Add(this.btnSetReady);
            this.panelActionBar.Controls.Add(this.btnSetCooking);
            this.panelActionBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActionBar.Location = new System.Drawing.Point(0, 550);
            this.panelActionBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelActionBar.Name = "panelActionBar";
            this.panelActionBar.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.panelActionBar.Size = new System.Drawing.Size(1028, 70);
            this.panelActionBar.TabIndex = 4;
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
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBack.Location = new System.Drawing.Point(849, 15);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(154, 40);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Назад";
            this.btnBack.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewDetails.BackColor = System.Drawing.Color.White;
            this.btnViewDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnViewDetails.FlatAppearance.BorderSize = 2;
            this.btnViewDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnViewDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnViewDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnViewDetails.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnViewDetails.Location = new System.Drawing.Point(690, 15);
            this.btnViewDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(154, 40);
            this.btnViewDetails.TabIndex = 3;
            this.btnViewDetails.Text = "Детали заказа";
            this.btnViewDetails.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // btnSetCompleted
            // 
            this.btnSetCompleted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(251)))), ((int)(((byte)(238)))));
            this.btnSetCompleted.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnSetCompleted.FlatAppearance.BorderSize = 2;
            this.btnSetCompleted.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(231)))), ((int)(((byte)(218)))));
            this.btnSetCompleted.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(241)))), ((int)(((byte)(228)))));
            this.btnSetCompleted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetCompleted.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSetCompleted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.btnSetCompleted.Location = new System.Drawing.Point(288, 15);
            this.btnSetCompleted.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSetCompleted.Name = "btnSetCompleted";
            this.btnSetCompleted.Size = new System.Drawing.Size(130, 40);
            this.btnSetCompleted.TabIndex = 2;
            this.btnSetCompleted.Text = "Выдан";
            this.btnSetCompleted.UseVisualStyleBackColor = false;
            this.btnSetCompleted.Click += new System.EventHandler(this.btnSetCompleted_Click);
            // 
            // btnSetReady
            // 
            this.btnSetReady.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(251)))), ((int)(((byte)(238)))));
            this.btnSetReady.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnSetReady.FlatAppearance.BorderSize = 2;
            this.btnSetReady.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(231)))), ((int)(((byte)(218)))));
            this.btnSetReady.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(241)))), ((int)(((byte)(228)))));
            this.btnSetReady.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetReady.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSetReady.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.btnSetReady.Location = new System.Drawing.Point(153, 15);
            this.btnSetReady.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSetReady.Name = "btnSetReady";
            this.btnSetReady.Size = new System.Drawing.Size(130, 40);
            this.btnSetReady.TabIndex = 1;
            this.btnSetReady.Text = "Готов";
            this.btnSetReady.UseVisualStyleBackColor = false;
            this.btnSetReady.Click += new System.EventHandler(this.btnSetReady_Click);
            // 
            // btnSetCooking
            // 
            this.btnSetCooking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(225)))));
            this.btnSetCooking.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnSetCooking.FlatAppearance.BorderSize = 2;
            this.btnSetCooking.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(228)))), ((int)(((byte)(205)))));
            this.btnSetCooking.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(238)))), ((int)(((byte)(215)))));
            this.btnSetCooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetCooking.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSetCooking.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnSetCooking.Location = new System.Drawing.Point(18, 15);
            this.btnSetCooking.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSetCooking.Name = "btnSetCooking";
            this.btnSetCooking.Size = new System.Drawing.Size(130, 40);
            this.btnSetCooking.TabIndex = 0;
            this.btnSetCooking.Text = "В работу";
            this.btnSetCooking.UseVisualStyleBackColor = false;
            this.btnSetCooking.Click += new System.EventHandler(this.btnSetCooking_Click);
            // 
            // ActiveOrdersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1028, 620);
            this.Controls.Add(this.panelGridContainer);
            this.Controls.Add(this.panelActionBar);
            this.Controls.Add(this.panelFilterBar);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "ActiveOrdersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление заказами • Tsurihu";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelStatsContainer.ResumeLayout(false);
            this.statReady.ResumeLayout(false);
            this.statCooking.ResumeLayout(false);
            this.statTotal.ResumeLayout(false);
            this.panelFilterBar.ResumeLayout(false);
            this.panelFilterBar.PerformLayout();
            this.panelGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            this.panelActionBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelFilterBar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox comboBoxStatusFilter;
        private System.Windows.Forms.Label lblFilterByStatus;
        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.Panel panelActionBar;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnSetCompleted;
        private System.Windows.Forms.Button btnSetReady;
        private System.Windows.Forms.Button btnSetCooking;
        private System.Windows.Forms.Panel panelGridContainer;
        private System.Windows.Forms.Panel panelStatsContainer;
        private System.Windows.Forms.Panel statReady;
        private System.Windows.Forms.Label lblReadyCount;
        private System.Windows.Forms.Label lblReadyTitle;
        private System.Windows.Forms.Panel statCooking;
        private System.Windows.Forms.Label lblCookingCount;
        private System.Windows.Forms.Label lblCookingTitle;
        private System.Windows.Forms.Panel statTotal;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColumnSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnOrderId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnComments;
    }
}