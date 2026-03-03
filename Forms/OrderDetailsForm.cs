using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    public partial class OrderDetailsForm : Form
    {
        private Order selectedOrder;
        private List<OrderItem> orderItems;

        public OrderDetailsForm(Order order)
        {
            InitializeComponent();
            selectedOrder = order;
            orderItems = DataService.GetOrderItems(order.Id);
            DisplayOrderDetails();
        }

        private void DisplayOrderDetails()
        {
            lblOrderTitle.Text = $"Детали заказа #{selectedOrder.Id}";

            lblOrderInfo.Text = $"Статус: {selectedOrder.Status} | " +
                               $"Сумма: {selectedOrder.TotalAmount.ToString("0.00")} руб.";

            if (!string.IsNullOrEmpty(selectedOrder.Comments))
            {
                lblComments.Text = $"Комментарий: {selectedOrder.Comments}";
                lblComments.Visible = true;
            }
            else
            {
                lblComments.Visible = false;
            }

            LoadOrderItems();

            decimal totalAmount = 0;
            foreach (var item in orderItems)
            {
                totalAmount += item.TotalPrice;
            }

            lblTotalAmount.Text = totalAmount.ToString("0.00");
        }

        private void LoadOrderItems()
        {
            listViewOrderItems.Items.Clear();

            foreach (var item in orderItems)
            {
                ListViewItem listItem = new ListViewItem(item.DishName);
                listItem.SubItems.Add(item.Quantity.ToString());
                listItem.SubItems.Add(item.UnitPrice.ToString("0.00"));
                listItem.SubItems.Add(item.AddedIngredientsCost.ToString("0.00"));
                listItem.SubItems.Add(item.TotalPrice.ToString("0.00"));

                if (!string.IsNullOrEmpty(item.CustomizationNotes))
                {
                    ListViewItem detailItem = new ListViewItem($"  • {item.CustomizationNotes}");
                    detailItem.ForeColor = System.Drawing.Color.Gray;
                    listViewOrderItems.Items.Add(detailItem);
                }
                listViewOrderItems.Items.Add(listItem);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}