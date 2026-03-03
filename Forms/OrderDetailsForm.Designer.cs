namespace TsurihuCashierARM
{
    partial class OrderDetailsForm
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
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "Шаурма классическая",
            "1",
            "250",
            "+соус, -лук",
            "250"}, -1);
            this.panelContainer = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTotal = new System.Windows.Forms.Panel();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.panelOrderItems = new System.Windows.Forms.Panel();
            this.listViewOrderItems = new System.Windows.Forms.ListView();
            this.columnHeaderDish = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderQuantity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderUnitPrice = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderAdditions = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderTotal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelOrderInfo = new System.Windows.Forms.Panel();
            this.lblComments = new System.Windows.Forms.Label();
            this.lblOrderInfo = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.panelContainer.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.panelTotal.SuspendLayout();
            this.panelOrderItems.SuspendLayout();
            this.panelOrderInfo.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContainer
            // 
            this.panelContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelContainer.Controls.Add(this.panelContent);
            this.panelContainer.Controls.Add(this.panelHeader);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(0, 0);
            this.panelContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(808, 600);
            this.panelContainer.TabIndex = 0;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelActions);
            this.panelContent.Controls.Add(this.panelTotal);
            this.panelContent.Controls.Add(this.panelOrderItems);
            this.panelContent.Controls.Add(this.panelOrderInfo);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 96);
            this.panelContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(808, 504);
            this.panelContent.TabIndex = 1;
            // 
            // panelActions
            // 
            this.panelActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelActions.Controls.Add(this.btnClose);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(0, 384);
            this.panelActions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(808, 60);
            this.panelActions.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClose.FlatAppearance.BorderSize = 2;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(630, 10);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(163, 40);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Закрыть";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelTotal
            // 
            this.panelTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(251)))), ((int)(((byte)(238)))));
            this.panelTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTotal.Controls.Add(this.lblTotalAmount);
            this.panelTotal.Controls.Add(this.lblTotalText);
            this.panelTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTotal.Location = new System.Drawing.Point(0, 444);
            this.panelTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelTotal.Name = "panelTotal";
            this.panelTotal.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.panelTotal.Size = new System.Drawing.Size(808, 60);
            this.panelTotal.TabIndex = 2;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(664, 6);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(89, 48);
            this.lblTotalAmount.TabIndex = 1;
            this.lblTotalAmount.Text = "0.00";
            // 
            // lblTotalText
            // 
            this.lblTotalText.AutoSize = true;
            this.lblTotalText.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblTotalText.Location = new System.Drawing.Point(15, 7);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(116, 45);
            this.lblTotalText.TabIndex = 0;
            this.lblTotalText.Text = "Итого:";
            // 
            // panelOrderItems
            // 
            this.panelOrderItems.Controls.Add(this.listViewOrderItems);
            this.panelOrderItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOrderItems.Location = new System.Drawing.Point(0, 110);
            this.panelOrderItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelOrderItems.Name = "panelOrderItems";
            this.panelOrderItems.Padding = new System.Windows.Forms.Padding(15);
            this.panelOrderItems.Size = new System.Drawing.Size(808, 394);
            this.panelOrderItems.TabIndex = 1;
            // 
            // listViewOrderItems
            // 
            this.listViewOrderItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewOrderItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderDish,
            this.columnHeaderQuantity,
            this.columnHeaderUnitPrice,
            this.columnHeaderAdditions,
            this.columnHeaderTotal});
            this.listViewOrderItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewOrderItems.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewOrderItems.FullRowSelect = true;
            this.listViewOrderItems.GridLines = true;
            this.listViewOrderItems.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewOrderItems.HideSelection = false;
            this.listViewOrderItems.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem2});
            this.listViewOrderItems.Location = new System.Drawing.Point(15, 15);
            this.listViewOrderItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listViewOrderItems.Name = "listViewOrderItems";
            this.listViewOrderItems.Size = new System.Drawing.Size(778, 364);
            this.listViewOrderItems.TabIndex = 3;
            this.listViewOrderItems.UseCompatibleStateImageBehavior = false;
            this.listViewOrderItems.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderDish
            // 
            this.columnHeaderDish.Text = "Блюдо";
            this.columnHeaderDish.Width = 220;
            // 
            // columnHeaderQuantity
            // 
            this.columnHeaderQuantity.Text = "Кол-во";
            this.columnHeaderQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderQuantity.Width = 70;
            // 
            // columnHeaderUnitPrice
            // 
            this.columnHeaderUnitPrice.Text = "Цена";
            this.columnHeaderUnitPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderUnitPrice.Width = 90;
            // 
            // columnHeaderAdditions
            // 
            this.columnHeaderAdditions.Text = "Комментарии";
            this.columnHeaderAdditions.Width = 240;
            // 
            // columnHeaderTotal
            // 
            this.columnHeaderTotal.Text = "Сумма";
            this.columnHeaderTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderTotal.Width = 110;
            // 
            // panelOrderInfo
            // 
            this.panelOrderInfo.BackColor = System.Drawing.Color.White;
            this.panelOrderInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOrderInfo.Controls.Add(this.lblComments);
            this.panelOrderInfo.Controls.Add(this.lblOrderInfo);
            this.panelOrderInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOrderInfo.Location = new System.Drawing.Point(0, 0);
            this.panelOrderInfo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelOrderInfo.Name = "panelOrderInfo";
            this.panelOrderInfo.Padding = new System.Windows.Forms.Padding(15);
            this.panelOrderInfo.Size = new System.Drawing.Size(808, 110);
            this.panelOrderInfo.TabIndex = 0;
            // 
            // lblComments
            // 
            this.lblComments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblComments.AutoEllipsis = true;
            this.lblComments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblComments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblComments.Location = new System.Drawing.Point(15, 56);
            this.lblComments.Name = "lblComments";
            this.lblComments.Size = new System.Drawing.Size(778, 38);
            this.lblComments.TabIndex = 2;
            this.lblComments.Text = "Комментарий к заказу отсутствует";
            // 
            // lblOrderInfo
            // 
            this.lblOrderInfo.AutoSize = true;
            this.lblOrderInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOrderInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblOrderInfo.Location = new System.Drawing.Point(15, 15);
            this.lblOrderInfo.Name = "lblOrderInfo";
            this.lblOrderInfo.Size = new System.Drawing.Size(314, 38);
            this.lblOrderInfo.TabIndex = 1;
            this.lblOrderInfo.Text = "Информация о заказе";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelHeader.Controls.Add(this.lblOrderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(808, 96);
            this.panelHeader.TabIndex = 0;
            // 
            // lblOrderTitle
            // 
            this.lblOrderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOrderTitle.ForeColor = System.Drawing.Color.White;
            this.lblOrderTitle.Location = new System.Drawing.Point(0, 0);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(808, 96);
            this.lblOrderTitle.TabIndex = 0;
            this.lblOrderTitle.Text = "Детали заказа №";
            this.lblOrderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OrderDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 600);
            this.Controls.Add(this.panelContainer);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Name = "OrderDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Детали заказа • Tsurihu";
            this.panelContainer.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            this.panelTotal.ResumeLayout(false);
            this.panelTotal.PerformLayout();
            this.panelOrderItems.ResumeLayout(false);
            this.panelOrderInfo.ResumeLayout(false);
            this.panelOrderInfo.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelOrderInfo;
        private System.Windows.Forms.Label lblComments;
        private System.Windows.Forms.Label lblOrderInfo;
        private System.Windows.Forms.Panel panelOrderItems;
        private System.Windows.Forms.ListView listViewOrderItems;
        private System.Windows.Forms.ColumnHeader columnHeaderDish;
        private System.Windows.Forms.ColumnHeader columnHeaderQuantity;
        private System.Windows.Forms.ColumnHeader columnHeaderUnitPrice;
        private System.Windows.Forms.ColumnHeader columnHeaderAdditions;
        private System.Windows.Forms.ColumnHeader columnHeaderTotal;
        private System.Windows.Forms.Panel panelTotal;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblTotalText;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnClose;
    }
}