using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    public partial class ActiveOrdersForm : Form
    {
        private List<Order> activeOrders;
        private List<string> statuses = new List<string> { "Все", "Принят", "Готовится", "Готов", "Выдан" };

        public ActiveOrdersForm()
        {
            InitializeComponent();
            LoadOrders();
            SetupStatusFilter();
        }

        private void LoadOrders()
        {
            activeOrders = DataService.GetActiveOrders();
            UpdateOrdersDisplay();
        }

        private void SetupStatusFilter()
        {
            comboBoxStatusFilter.Items.Clear();
            comboBoxStatusFilter.Items.AddRange(statuses.ToArray());
            comboBoxStatusFilter.SelectedIndex = 0;
        }

        private void UpdateOrdersDisplay()
        {
            dataGridViewOrders.Rows.Clear();

            string selectedStatus = comboBoxStatusFilter.SelectedItem?.ToString() ?? "Все";

            foreach (var order in activeOrders)
            {
                if (selectedStatus != "Все" && order.Status != selectedStatus)
                    continue;

                string orderType = order.TableNumber.HasValue ? $"Стол {order.TableNumber}" : "Навынос";

                dataGridViewOrders.Rows.Add(
                    false,
                    order.Id,
                    orderType,
                    order.TotalAmount.ToString("0.00"),
                    order.Status,
                    order.Comments ?? ""
                );
            }
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            int totalOrders = dataGridViewOrders.Rows.Count;
            int cookingOrders = 0;
            int readyOrders = 0;

            foreach (System.Windows.Forms.DataGridViewRow row in dataGridViewOrders.Rows)
            {
                if (row.Cells["ColumnStatus"].Value != null)
                {
                    string status = row.Cells["ColumnStatus"].Value.ToString();
                    if (status == "Готовится") cookingOrders++;
                    if (status == "Готов") readyOrders++;
                }
            }

            lblTotalCount.Text = totalOrders.ToString();
            lblCookingCount.Text = cookingOrders.ToString();
            lblReadyCount.Text = readyOrders.ToString();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void comboBoxStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateOrdersDisplay();
        }

        private void UpdateOrderStatus(string newStatus)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridViewOrders.SelectedRows[0];
            if (!(selectedRow.Cells["ColumnOrderId"].Value is int orderId))
            {
                MessageBox.Show("Некорректный ID заказа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataService.UpdateOrderStatus(orderId, newStatus);
                selectedRow.Cells["ColumnStatus"].Value = newStatus;
                UpdateStatistics();

                MessageBox.Show($"Статус заказа #{orderId} изменен на \"{newStatus}\"",
                    "Статус обновлен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetCooking_Click(object sender, EventArgs e) => UpdateOrderStatus("Готовится");
        private void btnSetReady_Click(object sender, EventArgs e) => UpdateOrderStatus("Готов");
        private void btnSetCompleted_Click(object sender, EventArgs e) => UpdateOrderStatus("Выдан");
    
        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count > 0)
            {
                System.Windows.Forms.DataGridViewRow selectedRow = dataGridViewOrders.SelectedRows[0];
                int orderId = Convert.ToInt32(selectedRow.Cells["ColumnOrderId"].Value);

                Order selectedOrder = activeOrders.Find(o => o.Id == orderId);

                if (selectedOrder != null) new OrderDetailsForm(selectedOrder).ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заказ для просмотра деталей", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void dataGridViewOrders_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dataGridViewOrders.SelectedRows.Count > 0;
            btnViewDetails.Enabled = hasSelection;
            btnSetCooking.Enabled = hasSelection;
            btnSetReady.Enabled = hasSelection;
            btnSetCompleted.Enabled = hasSelection;
        }
    }
}