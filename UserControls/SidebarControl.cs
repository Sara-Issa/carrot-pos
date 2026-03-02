#nullable enable // Enables nullable reference type checking

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls
{
    // Represents the Sidebar Control containing multiple SidebarButton instances
    public partial class SidebarControl : UserControl
    {
        // Property to get the first SidebarButton in the panel
        public SidebarButton? FirstButton => flow.Controls.OfType<SidebarButton>().FirstOrDefault();

        // Property to get all SidebarButton instances in the panel
        public IEnumerable<SidebarButton> Buttons => flow.Controls.OfType<SidebarButton>();

        // Event triggered when a button is clicked
        public event EventHandler<SectionEventArgs>? ItemClicked;

        // FlowLayoutPanel to arrange sidebar buttons in a vertical layout
        private FlowLayoutPanel flow;

        // Constructor: Initializes the sidebar
        public SidebarControl()
        {
            this.Dock = DockStyle.Left; // Position sidebar on the left of the window
            this.Width = 120; // Set width of the sidebar
            this.DoubleBuffered = true; // Reduces flicker in UI rendering
            BuildLayout(); // Call method to create the layout
        }

        // Builds the sidebar layout by creating buttons
        private void BuildLayout()
        {
            // Initialize FlowLayoutPanel with proper styling
            flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown, // ✅ Stack items vertically
                WrapContents = false, // 🚀 Prevents buttons from moving into new columns
                AutoScroll = true, // ✅ Enable scrolling when content exceeds height
                Padding = new Padding(10, 30, 10, 20),
                BackColor = Color.Transparent,
            };


            this.Controls.Add(flow); // Add the layout to the control

            // Define sidebar sections with icons & labels
            var items = new List<(Section sec, Image icon, string label)>
            {
                (Section.Home,     Properties.Resources.home,     "Home"),
                (Section.Table,    Properties.Resources.tables,   "Table"),
                (Section.Menu,     Properties.Resources.menu,     "Menu"),
                (Section.Order,    Properties.Resources.orders,   "Order"),
                (Section.History,  Properties.Resources.history,  "History"),
                (Section.Report,   Properties.Resources.reports,  "Report"),
                (Section.Alert,    Properties.Resources.notification, "Alert"),
                (Section.Settings, Properties.Resources.settings, "Settings"),
                (Section.Profile,  Properties.Resources.profile,  "Profile"),
            };

            // Loop through each section and create a SidebarButton
            foreach (var (sec, icon, lbl) in items)
            {
                var btn = new SidebarButton
                {
                    Icon = icon, // Set button icon
                    Label = lbl, // Set button label
                    Tag = sec, // Store section information in Tag property
                    Margin = new Padding(0, 0, 0, 6), // Space between buttons
                    Width = this.Width - 50, // Button width relative to sidebar
                    Height = 75, // Button height
                };

                btn.Clicked += Btn_Clicked; // Attach button click event handler
                flow.Controls.Add(btn); // Add button to the sidebar
            }
        }

        // Handles button click events
        private void Btn_Clicked(object? sender, EventArgs e)
        {
            // Deselect all sidebar buttons before selecting a new one
            foreach (var btn in flow.Controls.OfType<SidebarButton>())
            {
                btn.IsSelected = false;
            }

            // Ensure sender is a SidebarButton and retrieve section info
            if (sender is SidebarButton clicked && clicked.Tag is Section sec)
            {
                clicked.IsSelected = true; // Highlight selected button
                ItemClicked?.Invoke(this, new SectionEventArgs(sec)); // Fire event with section details
            }
        }
    }

    // Enum defining available sidebar sections
    public enum Section
    {
        Home, Table, Menu, Order, History, Report, Alert, Settings, Profile
    }

    // Custom event arguments for section selection event
    public class SectionEventArgs : EventArgs
    {
        public Section Section { get; }
        public SectionEventArgs(Section sec) => Section = sec; // Store section info
    }
}
