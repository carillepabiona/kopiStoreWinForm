using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace kopiStore
{
    public partial class MenuForm : Form
    {
        private List<OrderItem> orderItems = new List<OrderItem>();

        public MenuForm()
        {
            InitializeComponent();

            SetupOrderTable();
            ShowEspressoMenu();
        }

        // =========================
        // ORDER ITEM CLASS
        // =========================

        private class OrderItem
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }

            public decimal Subtotal
            {
                get { return Price * Quantity; }
            }
        }

        // =========================
        // ORDER TABLE
        // =========================

        private void SetupOrderTable()
        {
            dgvOrder.Columns.Clear();

            dgvOrder.Columns.Add("Item", "Item");
            dgvOrder.Columns.Add("Qty", "Qty");
            dgvOrder.Columns.Add("Price", "Price");
            dgvOrder.Columns.Add("Subtotal", "Subtotal");

            dgvOrder.Columns["Item"].FillWeight = 40;
            dgvOrder.Columns["Qty"].FillWeight = 15;
            dgvOrder.Columns["Price"].FillWeight = 25;
            dgvOrder.Columns["Subtotal"].FillWeight = 30;
        }

        // =========================
        // ADD ITEM TO ORDER
        // =========================

        private void AddToOrder(string name, decimal price)
        {
            OrderItem existingItem = orderItems
                .FirstOrDefault(item => item.Name == name);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                orderItems.Add(new OrderItem
                {
                    Name = name,
                    Price = price,
                    Quantity = 1
                });
            }

            UpdateOrderDisplay();
        }

        // =========================
        // UPDATE ORDER DISPLAY
        // =========================

        private void UpdateOrderDisplay()
        {
            dgvOrder.Rows.Clear();

            decimal total = 0;

            foreach (OrderItem item in orderItems)
            {
                dgvOrder.Rows.Add(
                    item.Name,
                    item.Quantity,
                    "₱" + item.Price.ToString("0.00"),
                    "₱" + item.Subtotal.ToString("0.00")
                );

                total += item.Subtotal;
            }

            lblSubtotal.Text = "₱" + total.ToString("0.00");
            lblTotal.Text = "₱" + total.ToString("0.00");
        }

        // =========================
        // CATEGORY BUTTONS
        // =========================

        private void btnEspresso_Click(object sender, EventArgs e)
        {
            ShowEspressoMenu();
        }

        private void btnBlended_Click(object sender, EventArgs e)
        {
            lblMenuTitle.Text = "Blended Menu";

            btnAmericano.Text = "Java Chip\r\n₱170";
            btnCappuccino.Text = "Mocha Frappe\r\n₱175";
            btnCafeLatte.Text = "Caramel Frappe\r\n₱180";
            btnMocha.Text = "Cookies & Cream\r\n₱180";
            btnCaramelMacchiato.Text = "Coffee Frappe\r\n₱165";
            btnVanillaLatte.Text = "Vanilla Frappe\r\n₱175";

            btnAmericano.Tag = "Java Chip|170";
            btnCappuccino.Tag = "Mocha Frappe|175";
            btnCafeLatte.Tag = "Caramel Frappe|180";
            btnMocha.Tag = "Cookies & Cream|180";
            btnCaramelMacchiato.Tag = "Coffee Frappe|165";
            btnVanillaLatte.Tag = "Vanilla Frappe|175";

        }

        private void btnNonCoffee_Click(object sender, EventArgs e)
        {
            lblMenuTitle.Text = "Non-Coffee Menu";

            btnAmericano.Text = "Chocolate\r\n₱130";
            btnCappuccino.Text = "Matcha Latte\r\n₱150";
            btnCafeLatte.Text = "Strawberry Milk\r\n₱145";
            btnMocha.Text = "Iced Tea\r\n₱110";
            btnCaramelMacchiato.Text = "Milk Tea\r\n₱140";
            btnVanillaLatte.Text = "Hot Chocolate\r\n₱125";

            btnAmericano.Tag = "Chocolate|130";
            btnCappuccino.Tag = "Matcha Latte|150";
            btnCafeLatte.Tag = "Strawberry Milk|145";
            btnMocha.Tag = "Iced Tea|110";
            btnCaramelMacchiato.Tag = "Milk Tea|140";
            btnVanillaLatte.Tag = "Hot Chocolate|125";


        }

        private void btnPastries_Click(object sender, EventArgs e)
        {
            lblMenuTitle.Text = "Pastries";

            btnAmericano.Text = "Croissant\r\n₱95";
            btnCappuccino.Text = "Chocolate Cake\r\n₱120";
            btnCafeLatte.Text = "Blueberry Muffin\r\n₱100";
            btnMocha.Text = "Cheesecake\r\n₱130";
            btnCaramelMacchiato.Text = "Cinnamon Roll\r\n₱105";
            btnVanillaLatte.Text = "Cookies\r\n₱80";

            btnAmericano.Tag = "Croissant|95";
            btnCappuccino.Tag = "Chocolate Cake|120";
            btnCafeLatte.Tag = "Blueberry Muffin|100";
            btnMocha.Tag = "Cheesecake|130";
            btnCaramelMacchiato.Tag = "Cinnamon Roll|105";
            btnVanillaLatte.Tag = "Cookies|80";


        }

        private void ShowEspressoMenu()
        {
            lblMenuTitle.Text = "Espresso Menu";

            btnAmericano.Text = "Americano\r\n₱120";
            btnCappuccino.Text = "Cappuccino\r\n₱140";
            btnCafeLatte.Text = "Cafe Latte\r\n₱145";
            btnMocha.Text = "Mocha\r\n₱150";
            btnCaramelMacchiato.Text = "Caramel Macchiato\r\n₱160";
            btnVanillaLatte.Text = "Vanilla Latte\r\n₱155";

            btnAmericano.Tag = "Americano|120";
            btnCappuccino.Tag = "Cappuccino|140";
            btnCafeLatte.Tag = "Cafe Latte|145";
            btnMocha.Tag = "Mocha|150";
            btnCaramelMacchiato.Tag = "Caramel Macchiato|160";
            btnVanillaLatte.Tag = "Vanilla Latte|155";


        }

        // =========================
        // MENU BUTTON EVENTS
        // =========================

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;

            if (button == null || button.Tag == null)
                return;

            string[] data = button.Tag.ToString().Split('|');

            string itemName = data[0];
            decimal price = decimal.Parse(data[1]);

            AddToOrder(itemName, price);
        }

        // =========================
        // ESPRESSO BUTTON EVENTS
        // =========================

        private void btnAmericano_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnCappuccino_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnCafeLatte_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnMocha_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnCaramelMacchiato_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnVanillaLatte_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void AddFromButton(object sender)
        {
            Button button = sender as Button;

            if (button == null || button.Tag == null)
                return;

            string[] data = button.Tag.ToString().Split('|');

            string itemName = data[0];
            decimal price = decimal.Parse(data[1]);

            AddToOrder(itemName, price);
        }

        // =========================
        // REMOVE ITEM
        // =========================

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an item to remove.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int selectedIndex = dgvOrder.SelectedRows[0].Index;

            if (selectedIndex >= 0 && selectedIndex < orderItems.Count)
            {
                orderItems.RemoveAt(selectedIndex);
                UpdateOrderDisplay();
            }
        }

        // =========================
        // CLEAR ORDER
        // =========================

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (orderItems.Count == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear the order?",
                "KopiStore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                orderItems.Clear();
                UpdateOrderDisplay();
            }
        }

        // =========================
        // PLACE ORDER
        // =========================

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (orderItems.Count == 0)
            {
                MessageBox.Show(
                    "Please add at least one item to the order.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal total = orderItems.Sum(item => item.Subtotal);

            DialogResult result = MessageBox.Show(
                "Order Total: ₱" + total.ToString("0.00") +
                "\n\nWould you like to place this order?",
                "Confirm Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Order placed successfully!\n\nTotal: ₱" +
                    total.ToString("0.00"),
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                orderItems.Clear();
                UpdateOrderDisplay();
            }
        }

        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
            //
        }
    }
}