using System;
using System.Data;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using Microsoft.Data.SqlClient;

namespace CarrotRestaurantPOS.UserControls
{
    public partial class ReportsControl : UserControl
    {
        // Replace with your actual connection string if it varies.
        private string connectionString =@"Server=;Database=;Integrated Security=True;TrustServerCertificate=True";

        public ReportsControl()
        {
            InitializeComponent();
            // Wire up the Load event.
            this.Load += ReportsControl_Load;

            // Optionally, wire up the ValueChanged events for your DateTimePickers
            // Make sure these controls exist on your design.
            dtpStartDate.ValueChanged += DateFilter_ValueChanged;
            dtpEndDate.ValueChanged += DateFilter_ValueChanged;
        }

        // Event handler called when the control loads.
        private void ReportsControl_Load(object sender, EventArgs e)
        {
            // Optionally set default dates. For example, show the last 7 days:
            dtpEndDate.Value = DateTime.Today;
            dtpStartDate.Value = DateTime.Today.AddDays(-7);

            LoadFinancialReport();
        }

        // Refresh the report when date filters change.
        private void DateFilter_ValueChanged(object sender, EventArgs e)
        {
            LoadFinancialReport();
        }

        /// <summary>
        /// Runs a query that aggregates key financial metrics on a per-day basis,
        /// filtering orders by the user-selected date range.
        /// Adjust the query to include any additional fields needed.
        /// </summary>
        private void LoadFinancialReport()
        {
            // Retrieve dates from the DateTimePicker controls.
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            string query = @"
                SELECT 
                    CAST(o.placed_at AS date) AS [Date], 
                    COUNT(o.order_id) AS [NumberOfOrders],
                    SUM(COALESCE(o.total_amount, 0)) AS [TotalSales],
                    SUM(COALESCE(p.amount, 0)) AS [TotalPayments],
                    SUM(COALESCE(t.rate * p.amount / 100, 0)) AS [TotalTax],
                    SUM(COALESCE(d.rate * p.amount / 100, 0)) AS [TotalDiscount],
                    SUM(COALESCE(o.total_amount, 0) - COALESCE(d.rate * p.amount / 100, 0)) AS [NetSales]
                FROM orders o
                LEFT JOIN payments p ON o.order_id = p.order_id
                LEFT JOIN tax_rules t ON p.tax_id = t.tax_id
                LEFT JOIN discounts d ON p.discount_id = d.discount_id
                WHERE CAST(o.placed_at AS date) BETWEEN @StartDate AND @EndDate
                GROUP BY CAST(o.placed_at AS date)
                ORDER BY CAST(o.placed_at AS date) DESC
            ";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Add filtering parameters.
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable reportTable = new DataTable();
                        adapter.Fill(reportTable);
                        dataGridView1.DataSource = reportTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading financial report: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // This event handler triggers if a cell in the grid is clicked. Optional.
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell clicks if needed.
        }

        // Exporting the grid data to an Excel file using OpenXML.
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No records to export!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Title = "Save Excel File"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (SpreadsheetDocument document = SpreadsheetDocument.Create(saveDialog.FileName, SpreadsheetDocumentType.Workbook))
                {
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet(new SheetData());

                    Sheets sheets = document.WorkbookPart.Workbook.AppendChild(new Sheets());
                    Sheet sheet = new Sheet()
                    {
                        Id = document.WorkbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Financial Report"
                    };
                    sheets.Append(sheet);

                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                    // Add column headers.
                    Row headerRow = new Row();
                    foreach (DataGridViewColumn column in dataGridView1.Columns)
                    {
                        headerRow.Append(new Cell()
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(column.HeaderText)
                        });
                    }
                    sheetData.AppendChild(headerRow);

                    // Add rows from the DataGridView.
                    foreach (DataGridViewRow gridRow in dataGridView1.Rows)
                    {
                        if (!gridRow.IsNewRow) // avoid the empty new row
                        {
                            Row newRow = new Row();
                            foreach (DataGridViewCell cell in gridRow.Cells)
                            {
                                newRow.Append(new Cell()
                                {
                                    DataType = CellValues.String,
                                    CellValue = new CellValue(cell.Value?.ToString() ?? "")
                                });
                            }
                            sheetData.AppendChild(newRow);
                        }
                    }

                    workbookPart.Workbook.Save();
                }

                MessageBox.Show("Export Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // (Optional) If you have a date picker control that needs a ValueChanged event handler.
        private void roundedDateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // You could call LoadFinancialReport() here if needed.
        }
    }
}
