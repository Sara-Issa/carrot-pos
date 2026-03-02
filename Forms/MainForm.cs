using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CarrotRestaurantPOS.UserControls;

namespace CarrotRestaurantPOS.Forms
{
    public partial class MainForm : Form
    {
        private readonly int _userId;
        private readonly string _userName;
        private readonly string _userRole;
        private Panel contentPanel; // Holds the active page

        public MainForm(int userId, string userName, string userRole)
        {
            InitializeComponent();

            _userId = userId;
            _userName = userName;
            _userRole = userRole;

            // 📐 Create layout container
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, sidebarControl1.Width)); // Sidebar fixed
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // Content fills rest

            // ⬅ Add sidebar
            sidebarControl1.Dock = DockStyle.Fill;
            layout.Controls.Add(sidebarControl1, 0, 0);

            // ➡ Add content panel
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true
            };
            layout.Controls.Add(contentPanel, 1, 0);

            Controls.Add(layout); // Add layout to the form

            // 🔄 Sidebar logic
            if (sidebarControl1 != null)
            {
                sidebarControl1.ItemClicked += Sidebar_ItemClicked;

                var firstBtn = sidebarControl1.Buttons.FirstOrDefault();
                if (firstBtn?.Tag is Section firstSection)
                {
                    firstBtn.IsSelected = true;
                    LoadPage(firstSection);
                }
            }
        }


        // **Adjusts ContentPanel Width & Height on Resize**
        private void AdjustContentPanelSize()
        {
            contentPanel.Width = this.Width - sidebarControl1.Width; // ✅ Ensure it always fills remaining space
            contentPanel.Height = this.Height; // ✅ Keep the height aligned
        }

        // **Handles page switching based on sidebar selection**
        private void Sidebar_ItemClicked(object? sender, SectionEventArgs e)
        {
            LoadPage(e.Section);
        }

        private void LoadPage(Section section)
        {
            Console.WriteLine($"Loading page: {section}");

            SuspendLayout(); // 🚀 Improves performance by suspending layout updates
            contentPanel.Controls.Clear(); // ✅ Remove previous page

            UserControl page = section switch
            {
                Section.Home => new HomeControl(),
                Section.Menu => new MenuControl(),
                Section.Order => new OrderControl(),
                Section.Report => new ReportsControl(),
                Section.History => new HistoryControl(),
                Section.Table => new TableControl(),
                Section.Alert => new AlertControl(),
                Section.Settings => new SettingsControl(),
                Section.Profile => new ProfileControl(),
                _ => new HomeControl() // ✅ Fallback in case of unknown section
            };

            page.Dock = DockStyle.Fill; // ✅ Stretch the control to fill contentPanel
            contentPanel.Controls.Add(page); // ✅ Add new         page to content panel

            ResumeLayout(); // ✅ Resumes layout updates for smooth UI transitions
        }

    }
}
