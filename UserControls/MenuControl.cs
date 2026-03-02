using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CarrotRestaurantPOS.UserControls.LoopElements;
using Microsoft.Data.SqlClient;

namespace CarrotRestaurantPOS.UserControls
{
    public partial class MenuControl : System.Windows.Forms.UserControl
    {
        // <summary>
        // Connection string used throughout to open SQL Server connections.
        // </summary>
        private const string ConnectionString =
           @"Server=;Database=;Integrated Security=True;TrustServerCertificate=True";

        // <summary>
        // Initializes the UserControl, wires up events for loading and placing an order.
        // </summary>
        public MenuControl()
        {
            InitializeComponent();

            // When the “Place Order” button is clicked, call btnPlaceOrder_Click
            btnPlaceOrder.Click += btnPlaceOrder_Click;

            // When the control first loads, run MenuControl_Load
            Load += MenuControl_Load;
        }

        // <summary>
        // Fired once when the control is first shown.
        // - Populates the table dropdown, category buttons, and menu items.
        // - Hooks into the order panel’s control-added/removed events to recalc summary.
        // </summary>
        private void MenuControl_Load(object sender, EventArgs e)
        {
            PopulateTableComboBox();
            PopulateCategories();
            PopulateMenuItems();

            // Recompute the order total when an item is added or removed
            FlowPanelOrder.ControlAdded += (s, args) => UpdateOrderSummary();
            FlowPanelOrder.ControlRemoved += (s, args) => UpdateOrderSummary();
        }

        // <summary>
        // Loads all currently available tables into the combo box.
        // Catches and reports any SQL or connection errors.
        // </summary>
        private void PopulateTableComboBox()
        {
            cboTableNumber.Items.Clear();

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                const string query =
                    "SELECT table_id, table_number " +
                    "FROM restaurant_tables " +
                    "WHERE status = 'Available'";

                using var cmd = new SqlCommand(query, con);
                using var reader = cmd.ExecuteReader();

                var tableList = new List<KeyValuePair<int, string>>();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string no = reader.GetInt32(1).ToString();
                    tableList.Add(new KeyValuePair<int, string>(id, no));
                }

                // Bind the list as the DataSource, displaying Value (number) and storing Key (id)
                cboTableNumber.DataSource = tableList;
                cboTableNumber.DisplayMember = "Value";
                cboTableNumber.ValueMember = "Key";
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show(
                    $"SQL error while loading tables:\n{sqlEx.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (InvalidOperationException invOpEx)
            {
                MessageBox.Show(
                    $"Connection failed:\n{invOpEx.Message}",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unexpected error:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // <summary>
        // Enables or disables the table-number dropdown depending on Dine-In vs Takeaway.
        // </summary>
        private void rbDineIn_CheckedChanged(object sender, EventArgs e)
            => cboTableNumber.Enabled = rbDineIn.Checked;

        // <summary>
        // Always disables the table-number dropdown when Takeaway is chosen.
        // </summary>
        private void rbTakeAway_CheckedChanged(object sender, EventArgs e)
            => cboTableNumber.Enabled = false;

        // <summary>
        // Inserts a new row into the orders table.
        // Returns the newly created order_id.
        // </summary>


        // <summary>
        // Creates a new order row and returns its generated order_id.
        // Uses 0 for table_id when Take-Away is selected.
        // </summary>
        private int InsertNewOrder(SqlConnection con, SqlTransaction tx)
        {
            const string sql =
                "INSERT INTO orders " +
                "(user_id, table_id, status, total_amount, placed_at, updated_at) " +
                "VALUES (@uid, @tid, @st, 0, GETDATE(), GETDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var cmd = new SqlCommand(sql, con, tx);

            // hard-code user = 1 or pull from your auth context
            cmd.Parameters.AddWithValue("@uid", 1);

            // if Dine-In, use selected table; otherwise 0 = Take-Away
            int tableId = rbDineIn.Checked
                && cboTableNumber.SelectedItem is KeyValuePair<int, string> kv
             ? kv.Key
             : 0;

            cmd.Parameters.AddWithValue("@tid", tableId);


            // new orders always start as "pending"
            cmd.Parameters.AddWithValue("@st", "pending");

            return (int)cmd.ExecuteScalar();
        }


        // <summary>
        // Inserts one menu-item into order_items, plus any applied modifiers.
        // </summary>
        private void InsertOrderItem(SqlConnection con, SqlTransaction tx, int orderId, OrderCard card)
        {
            // 1) Insert the order_item row
            const string sqlItem =
                "INSERT INTO order_items " +
                "(order_id, item_id, quantity, price, notes, created_at) " +
                "VALUES (@oid, @iid, @qty, @pr, @notes, GETDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int itemDbId = GetMenuItemIdByName(con, tx, card.MenuNameText);

            using (var cmd = new SqlCommand(sqlItem, con, tx))
            {
                cmd.Parameters.AddWithValue("@oid", orderId);
                cmd.Parameters.AddWithValue("@iid", itemDbId);
                cmd.Parameters.AddWithValue("@qty", card.Quantity);
                // Parse the currency-formatted price
                cmd.Parameters.AddWithValue("@pr",
                    decimal.Parse(card.PriceText, NumberStyles.Currency, CultureInfo.CurrentCulture));
                cmd.Parameters.AddWithValue("@notes", card.ModificationText ?? string.Empty);

                cmd.ExecuteScalar();
            }

            // 2) If this card has modifiers, insert them too
            foreach (var mod in card.AppliedModifiers)
            {
                using var cmdMod = new SqlCommand(
                    "INSERT INTO order_item_modifiers " +
                    "(order_item_id, modifier_id, extra_price) " +
                    "VALUES (@oi, @mid, @ep);",
                    con, tx);

                cmdMod.Parameters.AddWithValue("@oi", orderId);
                cmdMod.Parameters.AddWithValue("@mid", mod.ModifierId);
                cmdMod.Parameters.AddWithValue("@ep", mod.ExtraPrice);
                cmdMod.ExecuteNonQuery();
            }
        }

        // <summary>
        // Records a payment for the given order_id and amount.
        // Method = “online” for Takeaway, “cash” for Dine-In.
        // </summary>
        private void InsertPayment(SqlConnection con, SqlTransaction tx, int orderId, decimal amount)
        {
            const string sql =
                "INSERT INTO payments " +
                "(order_id, method, amount, description, paid_at) " +
                "VALUES (@oid, @meth, @amt, @desc, GETDATE());";

            using var cmd = new SqlCommand(sql, con, tx);
            cmd.Parameters.AddWithValue("@oid", orderId);
            cmd.Parameters.AddWithValue("@meth", rbTakeAway.Checked ? "online" : "cash");
            cmd.Parameters.AddWithValue("@amt", amount);
            cmd.Parameters.AddWithValue("@desc", $"Payment for order {orderId}");
            cmd.ExecuteNonQuery();
        }

        // <summary>
        // Handles the Place Order button click.
        // - Validates that there is at least one OrderCard.
        // - Opens a transaction, inserts order, items, payment.
        // - Commits or rolls back on error.
        // </summary>
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            // 1) collect order cards
            var cards = FlowPanelOrder.Controls
                           .OfType<OrderCard>()
                           .ToList();

            if (cards.Count == 0)
            {
                MessageBox.Show(
                    "No items in the order.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var con = new SqlConnection(ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();

            try
            {
                // 2) Insert order and get its ID
                int orderId = InsertNewOrder(con, tx);

                // 3) Log initial status in history
                InsertOrderHistory(con, tx,
                    orderId,
                    previousStatus: null,
                    newStatus: "pending",
                    changedByUserId: 1);

                // 4) Insert each line-item
                foreach (var card in cards)
                    InsertOrderItem(con, tx, orderId, card);

                // 5) Read total from your label (e.g. "₹123.45")
                string totalText = TotalAmountLabel.Text;
                decimal totalAmount = decimal.Parse(
                    totalText,
                    NumberStyles.Currency,
                    CultureInfo.CurrentCulture);

                // 6) Record payment for that exact total
                InsertPayment(con, tx, orderId, totalAmount);

                // 7) Commit & clear UI
                tx.Commit();
                MessageBox.Show(
                    $"Order #{orderId} placed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                OrderIDLabel.Text = $"Order ID: {orderId}";
                FlowPanelOrder.Controls.Clear();
                UpdateOrderSummary();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show(
                    $"Failed to place order:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // <summary>
        // Inserts a row into order_history for the given order.
        // </summary>
        private void InsertOrderHistory( SqlConnection con, SqlTransaction tx, int orderId, string previousStatus,  string newStatus, int changedByUserId)
        {
            const string sql = @"
        INSERT INTO order_history
            (order_id, previous_status, new_status, changed_by, changed_at)
        VALUES
            (@oid, @prev, @new, @by, GETDATE());";

            using var cmd = new SqlCommand(sql, con, tx);
            cmd.Parameters.AddWithValue("@oid", orderId);
            cmd.Parameters.AddWithValue("@prev",
                (object)previousStatus ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@new", newStatus);
            cmd.Parameters.AddWithValue("@by", changedByUserId);
            cmd.ExecuteNonQuery();
        }


        // <summary>
        // Populates all menu items (optionally filtered by category).
        // Clears and repopulates the panel with MenuCard controls.
        // </summary>
        private void PopulateMenuItems(string categoryName = "")
        {
            menuFlowPanel.SuspendLayout();
            menuFlowPanel.Controls.Clear();

            var items = GetMenuItemsFromDB(categoryName);

            foreach (var item in items)
            {
                var card = new MenuCard
                {
                    MenuItemName = item.Name,
                    Price = item.Price,
                    Status = item.Status,
                    ImagePath = item.ImagePath
                };

                // If the image file exists, load it
                if (File.Exists(item.ImagePath))
                {
                    card.SetImage(new Bitmap(item.ImagePath));
                }

                // Wire up click event
                card.MenuCardClicked += MenuCard_MenuCardClicked;
                menuFlowPanel.Controls.Add(card);
            }

            menuFlowPanel.ResumeLayout();
        }

        // -------------------------------------------------------------------
        // Data retrieval and mapping
        // -------------------------------------------------------------------

        // <summary>
        // Retrieves menu items from the database.
        // If <paramref name="categoryName"/> is empty, returns all items;
        // otherwise filters by the given category name.
        // Maps each row into a MenuItemData instance.
        // </summary>
        private List<MenuItemData> GetMenuItemsFromDB(string categoryName)
        {
            var list = new List<MenuItemData>();

            using var con = new SqlConnection(ConnectionString);
            con.Open();

            // Choose SQL based on whether we're filtering by category
            string sql = string.IsNullOrEmpty(categoryName)
                ? "SELECT name, price, availability, image_url FROM menu_items"
                : @"SELECT mi.name, mi.price, mi.availability, mi.image_url
                    FROM menu_items mi
                    JOIN Categories c
                      ON mi.category_id = c.category_id
                   WHERE c.name = @cat";

            using var cmd = new SqlCommand(sql, con);

            // Add category parameter if needed
            if (!string.IsNullOrEmpty(categoryName))
                cmd.Parameters.AddWithValue("@cat", categoryName);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Convert bit to “Available”/“Unavailable”
                string availability = reader.GetBoolean(2)
                    ? "Available"
                    : "Unavailable";

                // Compute full image path
                string imagePath = Path.Combine(
                    Application.StartupPath,
                    "Resources",
                    "menu-images",
                    reader.GetString(3));

                // Add to list
                list.Add(new MenuItemData(
                    name: reader.GetString(0),
                    price: reader.GetDecimal(1),
                    status: availability,
                    imagePath: imagePath));
            }

            return list;
        }

        // -------------------------------------------------------------------
        // Category panel population
        // -------------------------------------------------------------------

        // <summary>
        // Builds the list of CategoryButton controls and places them
        // into the categoryFlowPanel. Each button’s click filters
        // the menu item list by that category.
        // </summary>
        private void PopulateCategories()
        {
            categoryFlowPanel.SuspendLayout();
            categoryFlowPanel.Controls.Clear();

            // Fetch all categories
            var cats = GetCategoriesFromDB();

            foreach (var btn in cats)
            {
                // When clicked, repopulate menu items by this category
                btn.CategoryClicked += (s, e) =>
                    PopulateMenuItems(btn.ButtonText);

                categoryFlowPanel.Controls.Add(btn);
            }

            categoryFlowPanel.ResumeLayout();
        }

        // <summary>
        // Reads all categories from the database and maps each into
        // a CategoryButton (with icon). Uses ConvertBytesToImage
        // to decode any binary icon data.
        // </summary>
        private List<CategoryButton> GetCategoriesFromDB()
        {
            var list = new List<CategoryButton>();

            using var con = new SqlConnection(ConnectionString);
            con.Open();

            const string sql = "SELECT name, icon_name FROM Categories";
            using var cmd = new SqlCommand(sql, con);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string name = reader.GetString(0);
                string iconFile = reader.GetString(1);
                string iconPath = Path.Combine(
                    Application.StartupPath,
                    "Resources",
                    "category-icons",
                    iconFile);

                // If file exists, read bytes; otherwise empty array
                byte[] iconBytes = File.Exists(iconPath)
                    ? File.ReadAllBytes(iconPath)
                    : Array.Empty<byte>();

                // Create a CategoryButton with decoded image
                list.Add(new CategoryButton(
                    categoryName: name,
                    categoryIcon: ConvertBytesToImage(iconBytes)));
            }

            return list;
        }

        // <summary>
        // Utility: converts a byte array (e.g. from File.ReadAllBytes)
        // into a System.Drawing.Image, or returns null if no data.
        // </summary>
        private Image ConvertBytesToImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            using var ms = new MemoryStream(bytes);
            return Image.FromStream(ms);
        }

        // -------------------------------------------------------------------
        // Order insertion and lookups
        // -------------------------------------------------------------------

        // <summary>
        // Given an open connection and transaction, looks up the
        // menu_items.item_id by its unique name.
        // </summary>
        private int GetMenuItemIdByName(  SqlConnection con,  SqlTransaction tx, string name)
        {
            const string sql = "SELECT item_id FROM menu_items WHERE name = @name";
            using var cmd = new SqlCommand(sql, con, tx);
            cmd.Parameters.AddWithValue("@name", name);
            return (int)cmd.ExecuteScalar();
        }

        // -------------------------------------------------------------------
        // Order summary calculations
        // -------------------------------------------------------------------

       
        // Sums up quantity*price for every OrderCard in the FlowPanelOrder.
        // Returns a tuple of (subtotal, tax, total).
        // Tax is hard-coded at 10%.
        private (decimal Subtotal, decimal Tax, decimal Total) GetOrderSummary()
        {
            decimal sub = 0;

            // Sum each card’s price*quantity
            foreach (OrderCard oc in FlowPanelOrder.Controls
                                               .OfType<OrderCard>())
            {
                if (decimal.TryParse(
                        oc.PriceText,
                        NumberStyles.Currency,
                        CultureInfo.CurrentCulture,
                        out var price))
                {
                    sub += price * oc.Quantity;
                }
            }

            const decimal taxRate = 0.10m;
            decimal tax = sub * taxRate;
            decimal total = sub + tax;

            return (sub, tax, total);
        }


        // Updates the UI labels for item count, subtotal, tax, and total.
        // Called whenever items are added, removed, or their quantity changes.

        private void UpdateOrderSummary()
        {
            // Total number of items (sum of quantities)
            int count = FlowPanelOrder.Controls
                          .OfType<OrderCard>()
                          .Sum(oc => oc.Quantity);

            var (sub, tax, total) = GetOrderSummary();

            ItemsLabel.Text = $"Items: ({count})";
            TotalItemsAmountLabel.Text = sub.ToString("C");
            TaxLabel.Text = "Tax (10%):";
            TotalTaxAmountLabel.Text = tax.ToString("C");
            TotalAmountLabel.Text = total.ToString("C");
        }

        // <summary>
        // Fired when the user clicks on a MenuCard in the menuFlowPanel.
        // If an OrderCard for that item already exists in FlowPanelOrder,
        // increments its quantity; otherwise adds a new OrderCard.
        // Hooks quantity-changed and remove events to recalc summary.
        // </summary>
        private void MenuCard_MenuCardClicked(object sender, MenuCard e)
        {
            if (!(sender is MenuCard card))
                return;

            // Check if an OrderCard for this menu item already exists
            var existing = FlowPanelOrder.Controls
                                .OfType<OrderCard>()
                                .FirstOrDefault(oc =>
                                    oc.MenuNameText == card.MenuItemName);

            if (existing != null)
            {
                // Just bump qty
                existing.Quantity++;
            }
            else
            {
                // Create new OrderCard and wire up events
                var oc = new OrderCard
                {
                    MenuNameText = card.MenuItemName,
                    PriceText = card.Price.ToString("C"),
                    Quantity = 1
                };

                // When quantity changes or user removes, update summary
                oc.QuantityChanged += (s, a) => UpdateOrderSummary();
                oc.Removed += (s, a) => UpdateOrderSummary();

                FlowPanelOrder.Controls.Add(oc);
            }

            UpdateOrderSummary();
        }
    }

    // <summary>
    // Simple data transfer object for menu items.
    // </summary>
    public class MenuItemData
    {
        public string Name { get; }
        public decimal Price { get; }
        public string Status { get; }
        public string ImagePath { get; }

        public MenuItemData(
            string name,
            decimal price,
            string status,
            string imagePath)
        {
            Name = name;
            Price = price;
            Status = status;
            ImagePath = imagePath;
        }

    }
}