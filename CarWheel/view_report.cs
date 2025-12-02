using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CarWheel.Properties;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace CarWheel
{
    public partial class view_report : Form
    {
        //string connectionString = "Server=localhost;Database=RFT_DB;Integrated Security=True";
        string connectionString = "Server=localhost\\SQLEXPRESS;Database=RFT_DB;Integrated Security=True";
        public view_report()
        {
            InitializeComponent();
        }
       

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void view_report_Load(object sender, EventArgs e)
        {
           
        }
       
       

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            LoadDataForTestNumber(textBox1.Text);
        }
        public void LoadTestingDataBetweenDates(string formattedStartDate, string formattedEndDate)
        {
            // Create a DataTable to hold the results
            DataTable dataTable = new DataTable();

            // SQL query to select data based on Start_Time between the given dates
            string query = @"
    SELECT TOP (1000) 
        [ID], [Test_No], [Start_Time], [End_Time], 
        [Operator_No], [Model_Name], [Company_Name]
    FROM 
        [RFT_DB].[dbo].[Testing_Data]
    WHERE 
        Start_Time Between @StartDate and @EndDate";
     

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Set the parameters for the start and end dates
                    command.Parameters.AddWithValue("@startDate", formattedStartDate);
                    command.Parameters.AddWithValue("@endDate", formattedEndDate);
                    // EndDate as string

                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable); // Fill the DataTable with results

                        // Bind the DataTable to the DataGridView
                        dataGridView1.DataSource = dataTable;

                        // Optionally set DataGridView column headers if needed
                        dataGridView1.Columns[0].HeaderText = "ID";
                        dataGridView1.Columns[1].HeaderText = "Test No";
                        dataGridView1.Columns[2].HeaderText = "Start Time";
                        dataGridView1.Columns[3].HeaderText = "End Time";
                        dataGridView1.Columns[4].HeaderText = "Operator No";
                        dataGridView1.Columns[5].HeaderText = "Model Name";
                        dataGridView1.Columns[6].HeaderText = "Company Name";

                        MessageBox.Show("Data loaded successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
        }











        private void ExportToCSV(string filePath)
        {
            // Ensure that the DataGridView has data
            if (dataGridView2.Rows.Count > 0)
            {
                // Create a StringBuilder to hold CSV data
                StringBuilder csvContent = new StringBuilder();

                // Get the headers
                string[] columnNames = dataGridView2.Columns.Cast<DataGridViewColumn>()
                    .Select(column => column.HeaderText).ToArray();
                csvContent.AppendLine(string.Join(",", columnNames));

                // Get the data rows
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    // Skip the new row placeholder
                    if (!row.IsNewRow)
                    {
                        string[] rowData = row.Cells.Cast<DataGridViewCell>()
                            .Select(cell => cell.Value?.ToString()).ToArray();
                        csvContent.AppendLine(string.Join(",", rowData));
                    }
                }

                // Write the CSV content to a file
                System.IO.File.WriteAllText(filePath, csvContent.ToString());
                MessageBox.Show("Data exported successfully to " + filePath);
            }
            else
            {
                MessageBox.Show("No data available to export.");
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                saveFileDialog.Title = "Save as CSV File";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Call the method to export data
                    ExportToCSV(saveFileDialog.FileName);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string startDate = dateTimePicker1.Value.ToString("dd-MM-yyyy"); 
            string endDate = dateTimePicker2.Value.ToString("dd-MM-yyyy"); 

            // Call the function to get the data
            LoadTestingDataBetweenDates(startDate, endDate);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // e.RowIndex is -1 when the header row is clicked
            {
                // Get the selected row
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Retrieve the Test_No value from the selected row
                // Assuming Test_No is located in the second column (index 1) in the DataGridView
                string testNo = selectedRow.Cells["Test_No"].Value.ToString(); // Use the column name for clarity

                // Set the retrieved Test_No into textBox1
                textBox1.Text = testNo;
            }
        }

       public void LoadDataForTestNumber(string testNo)
        {
            // Create a DataTable to hold the results
            DataTable dataTable = new DataTable();

            // SQL query to select data using the provided Test_No
            string query = @"
    SELECT TOP (1000) 
        rd.[ID] AS Running_ID,
        rd.[Time_Stamp],
        rd.[Test_No],
        rd.[Set_Speed],
        rd.[Running_Speed],
        rd.[Pressing_Load_Set],
        rd.[Pressing_Load_Actual],
        rd.[Cycle_Set],
        rd.[Complete_Cycle],
        td.[Start_Time],
        td.[Operator_No],
        td.[Model_Name] AS Testing_Model_Name,
        td.[Company_Name],
        pr.[Wheel_Dia],
        pr.[Testing_Load],
        pr.[No_of_Cycle],
        pr.[Speed],
        pr.[Slow_Ahead_Pos],
        pr.[FWD_Stop_Pos],
        pr.[Return_Stop_Pos],
        pr.[Alarm_Ref_Pos],
        pr.[Center_Hole_Size],
        pr.[PCD_Size],
        pr.[Product_Offset],
        pr.[Sample_No]
    FROM 
        [RFT_DB].[dbo].[Running_Data] rd
    INNER JOIN 
        [RFT_DB].[dbo].[Testing_Data] td 
    ON 
        rd.[Test_No] = td.[Test_No]
    INNER JOIN 
        [RFT_DB].[dbo].[Program_Recipe] pr 
    ON 
        td.[Model_Name] = pr.[Model_Name]
    WHERE 
        td.[Test_No] = @TestNo"; // Use parameterized query for safety

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Set the parameter for Test_No
                    command.Parameters.AddWithValue("@TestNo", testNo);

                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable); // Fill the DataTable with results

                        // Bind the DataTable to the DataGridView
                        dataGridView2.DataSource = dataTable;

                        // Optionally set DataGridView column headers if needed
                        dataGridView2.Columns[0].HeaderText = "Running ID";
                        dataGridView2.Columns[1].HeaderText = "Time Stamp";
                        dataGridView2.Columns[2].HeaderText = "Test No";
                        dataGridView2.Columns[3].HeaderText = "Set Speed";
                        dataGridView2.Columns[4].HeaderText = "Running Speed";
                        dataGridView2.Columns[5].HeaderText = "Pressing Load Set";
                        dataGridView2.Columns[6].HeaderText = "Pressing Load Actual";
                        dataGridView2.Columns[7].HeaderText = "Cycle Set";
                        dataGridView2.Columns[8].HeaderText = "Complete Cycle";
                        dataGridView2.Columns[9].HeaderText = "Start Time";
                        dataGridView2.Columns[10].HeaderText = "Operator No";
                        dataGridView2.Columns[11].HeaderText = "Testing Model Name";
                        dataGridView2.Columns[12].HeaderText = "Company Name";
                        dataGridView2.Columns[13].HeaderText = "Wheel Dia";
                        dataGridView2.Columns[14].HeaderText = "Testing Load";
                        dataGridView2.Columns[15].HeaderText = "No of Cycle";
                        dataGridView2.Columns[16].HeaderText = "Speed";
                        dataGridView2.Columns[17].HeaderText = "Slow Ahead Pos";
                        dataGridView2.Columns[18].HeaderText = "FWD Stop Pos";
                        dataGridView2.Columns[19].HeaderText = "Return Stop Pos";
                        dataGridView2.Columns[20].HeaderText = "Alarm Ref Pos";
                        dataGridView2.Columns[21].HeaderText = "Center Hole Size";
                        dataGridView2.Columns[22].HeaderText = "PCD Size";
                        dataGridView2.Columns[23].HeaderText = "Product Offset";
                        dataGridView2.Columns[24].HeaderText = "Sample No";

                        MessageBox.Show("Data loaded successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
       }

        private void logindata()
        {
            
            string password = textBox2.Text;
        
            string password1 = "admin1234";


  
            if ( string.IsNullOrEmpty(password))
            {
                MessageBox.Show(" Password cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password == password1)
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                Edit_data ed = new Edit_data();
                ed.ShowDialog();
            }
            else
            {
                MessageBox.Show(" password incorrect Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            logindata();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            chart ch = new chart();
            ch.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }
    }
}
    

