using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace CarrotRestaurantPOS.UserControls
{
    public partial class HistoryControl : UserControl
    {
        SqlConnection con = new SqlConnection(@"Server=SARA\MSSQLSERVER01;Database=CarrotPOS;Integrated Security=True;TrustServerCertificate=True");

        public HistoryControl()
        {
            InitializeComponent();
            //AddExportButton(); // Dynamically add export button
        }

        private void HistoryControl_Load(object sender, EventArgs e)
        {
            LoadOrderHistory();
        }

        private void LoadOrderHistory()
        {
            try
            {
                con.Open();

                string query = @"
                  SELECT 
                        oh.history_id,
                        oh.order_id,
                        o.status AS current_status,
                        oh.previous_status,
                        oh.new_status,
                        u.name AS changed_by,
                        oh.changed_at
                    FROM order_history oh
                    JOIN orders o ON oh.order_id = o.order_id
                    LEFT JOIN users u ON oh.changed_by = u.user_id
                    ORDER BY oh.changed_at DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading order history: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // 🔹 Add Export Button
        //private void AddExportButton()
        //{
        //    Button btnExport = new Button
        //    {
        //        Text = "Export to Excel",
        //        Location = new Point(10, 10),
        //        AutoSize = true
        //    };

        //    btnExport.Click += new EventHandler(ExportToExcel);
        //    this.Controls.Add(btnExport);
        //}

        // 🔹 Export DataGridView to Excel Using OpenXML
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
                        Name = "Order History"
                    };
                    sheets.Append(sheet);

                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                    // ✅ Add Column Headers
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

                    // ✅ Add Rows from DataGridView
                    foreach (DataGridViewRow gridRow in dataGridView1.Rows)
                    {
                        if (!gridRow.IsNewRow) // Avoid empty row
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

        
    }
}
