using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    public partial class DishCustomizationForm : Form
    {
        private Dish selectedDish;
        private List<Ingredient> ingredients;
        private List<DishVariant> variants;
        private decimal basePrice;
        private decimal addedIngredientsCost;
        private DishVariant selectedVariant;
        private List<Ingredient> selectedIngredients = new List<Ingredient>();
        private List<Ingredient> removedIngredients = new List<Ingredient>();

        public OrderItem OrderItem { get; private set; }

        public DishCustomizationForm(Dish dish)
        {
            InitializeComponent();
            selectedDish = dish;
            basePrice = dish.BasePrice;
            LoadData();
            SetupForm();
            UpdatePrice();
        }

        private void LoadData()
        {
            variants = DataService.GetDishVariants(selectedDish.Id);
            ingredients = DataService.GetIngredientsForDish(selectedDish.Id);
        }

        private void SetupForm()
        {
            lblDishName.Text = selectedDish.Name;
            lblDescription.Text = selectedDish.Description;
            LoadVariants();
            LoadIngredients();
        }

        private void LoadVariants()
        {
            flowLayoutPanelVariants.Controls.Clear();

            if (variants.Count > 0)
            {
                foreach (var variant in variants)
                {
                    RadioButton rb = new RadioButton
                    {
                        Text = $"{variant.VariantName} - {variant.Price:F2} ₽",
                        Tag = variant,
                        AutoSize = true,
                        Margin = new Padding(0, 5, 10, 5),
                        Font = new System.Drawing.Font("Segoe UI", 10F)
                    };

                    if (selectedVariant == null)
                    {
                        selectedVariant = variant;
                        basePrice = variant.Price;
                        rb.Checked = true;
                    }

                    rb.CheckedChanged += VariantRadioButton_CheckedChanged;
                    flowLayoutPanelVariants.Controls.Add(rb);
                }
            }
            else
            {
                RadioButton rb = new RadioButton
                {
                    Text = $"Стандарт - {basePrice:F2} ₽",
                    Tag = null,
                    AutoSize = true,
                    Margin = new Padding(0, 5, 10, 5),
                    Font = new System.Drawing.Font("Segoe UI", 10F),
                    Checked = true
                };
                rb.CheckedChanged += VariantRadioButton_CheckedChanged;
                flowLayoutPanelVariants.Controls.Add(rb);
            }
        }

        private void LoadIngredients()
        {
            flowLayoutPanelIngredients.Controls.Clear();

            var categories = new Dictionary<string, List<Ingredient>>();

            foreach (var ingredient in ingredients)
            {
                if (!categories.ContainsKey(ingredient.Category))
                {
                    categories[ingredient.Category] = new List<Ingredient>();
                }
                categories[ingredient.Category].Add(ingredient);
            }

            foreach (var category in categories)
            {
                Label categoryLabel = new Label
                {
                    Text = category.Key + ":",
                    Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(45, 45, 45),
                    AutoSize = true,
                    Margin = new Padding(0, 10, 0, 5)
                };
                flowLayoutPanelIngredients.Controls.Add(categoryLabel);

                foreach (var ingredient in category.Value)
                {
                    string prefix = "";
                    if (ingredient.IsAdditive) prefix = "[Добавить] ";
                    else if (ingredient.IsRemovable) prefix = "[Убрать] ";

                    string priceText = ingredient.Price > 0 ? $" (+{ingredient.Price:F2} ₽)" : "";

                    CheckBox cb = new CheckBox
                    {
                        Text = prefix + ingredient.Name + priceText,
                        Tag = ingredient,
                        AutoSize = true,
                        Margin = new Padding(20, 0, 0, 5),
                        Font = new System.Drawing.Font("Segoe UI", 9F)
                        // Убрал Checked = ingredient.IsDefault
                    };

                    cb.CheckedChanged += IngredientCheckBox_CheckedChanged;
                    flowLayoutPanelIngredients.Controls.Add(cb);
                }
            }
        }

        private void VariantRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                if (rb.Tag is DishVariant variant)
                {
                    selectedVariant = variant;
                    basePrice = variant.Price;
                }
                else
                {
                    selectedVariant = null;
                    basePrice = selectedDish.BasePrice;
                }
                UpdatePrice();
            }
        }

        private void IngredientCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            if (cb == null || !(cb.Tag is Ingredient ingredient))
                return;

            if (cb.Checked)
            {
                if (ingredient.IsAdditive && !selectedIngredients.Contains(ingredient))
                {
                    selectedIngredients.Add(ingredient);
                }
                else if (ingredient.IsRemovable && !removedIngredients.Contains(ingredient))
                {
                    removedIngredients.Add(ingredient);
                }
            }
            else
            {
                if (ingredient.IsAdditive)
                {
                    selectedIngredients.Remove(ingredient);
                }
                else if (ingredient.IsRemovable)
                {
                    removedIngredients.Remove(ingredient);
                }
            }

            UpdatePrice();
        }

        private void UpdatePrice()
        {
            addedIngredientsCost = 0;

            foreach (var ingredient in selectedIngredients)
            {
                addedIngredientsCost += ingredient.Price;
            }

            decimal totalPrice = (basePrice + addedIngredientsCost) * numericUpDownQuantity.Value;
            lblTotalPrice.Text = totalPrice.ToString("F2");
        }

        private void UpdateQuantity(int delta)
        {
            var newValue = (int)numericUpDownQuantity.Value + delta;
            if (newValue >= 1 && newValue <= 10)
            {
                numericUpDownQuantity.Value = newValue;
                UpdatePrice();
            }
        }

        private void btnMinus_Click(object sender, EventArgs e) => UpdateQuantity(-1);

        private void btnPlus_Click(object sender, EventArgs e) => UpdateQuantity(1);

        private void numericUpDownQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            List<string> notes = new List<string>();

            if (selectedIngredients.Count > 0)
            {
                notes.Add("Добавлено: " + string.Join(", ", selectedIngredients.ConvertAll(i => i.Name)));
            }

            if (removedIngredients.Count > 0)
            {
                notes.Add("Убрано: " + string.Join(", ", removedIngredients.ConvertAll(i => i.Name)));
            }

            if (!string.IsNullOrWhiteSpace(txtSpecialRequests.Text))
            {
                notes.Add("Пожелания: " + txtSpecialRequests.Text.Trim());
            }

            string customizationNotes = notes.Count > 0 ? string.Join(". ", notes) : "";

            OrderItem = new OrderItem
            {
                DishId = selectedDish.Id,
                DishName = selectedDish.Name,
                DishVariantId = selectedVariant?.Id ?? 0,
                VariantName = selectedVariant?.VariantName ?? "Стандарт",
                Quantity = (int)numericUpDownQuantity.Value,
                UnitPrice = basePrice,
                AddedIngredientsCost = addedIngredientsCost,
                CustomizationNotes = customizationNotes
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}