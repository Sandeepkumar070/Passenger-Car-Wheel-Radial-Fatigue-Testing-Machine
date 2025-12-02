using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarWheel
{
    public partial class Edit_data : Form
    {
        string connectionString = "Server=Localhost\\SQLEXPRESS;Database=RFT_DB;Integrated Security=True";
        //string connectionString = "Server=localhost;Database=RFT_DB;Integrated Security=True";
        public Edit_data()
        {
            InitializeComponent();
        }

        private void Edit_data_Load(object sender, EventArgs e)
        {
           






        }

      
       

        private void button1_Click(object sender, EventArgs e)
        {
            LoadRunningDataBetweenDates(textBox10.Text);
        }

        public void LoadRunningDataBetweenDates(string testNo)
        {
            // Create a DataTable to hold the results
            DataTable dataTable = new DataTable();

            // SQL query to select data based on Time_Stamp between the given dates
            string query = @"
    SELECT TOP (1000) 
        [ID], [Time_Stamp], [Test_No], [Set_Speed], [Running_Speed], 
        [Pressing_Load_Set], [Pressing_Load_Actual], [Cycle_Set], [Complete_Cycle]
    FROM 
        [RFT_DB].[dbo].[Running_Data] 
WHERE 
        [Test_No] = @TestNo";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@TestNo", testNo);
                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable); // Fill the DataTable with results

                        // Bind the DataTable to the DataGridView
                        dataGridView1.DataSource = dataTable;

                        // Optionally set DataGridView column headers if needed
                        dataGridView1.Columns[0].HeaderText = "ID";
                        dataGridView1.Columns[1].HeaderText = "Time Stamp";
                        dataGridView1.Columns[2].HeaderText = "Test No";
                        dataGridView1.Columns[3].HeaderText = "Set Speed";
                        dataGridView1.Columns[4].HeaderText = "Running Speed";
                        dataGridView1.Columns[5].HeaderText = "Pressing Load Set";
                        dataGridView1.Columns[6].HeaderText = "Pressing Load Actual";
                        dataGridView1.Columns[7].HeaderText = "Cycle Set";
                        dataGridView1.Columns[8].HeaderText = "Complete Cycle";

                        MessageBox.Show("Data loaded successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
        }
        
        //update command 

        private void UpdateData()
        {
            string query = @"
            UPDATE [RFT_DB].[dbo].[Running_Data]
            SET 
                [Time_Stamp] = @Time_Stamp,
                [Test_No] = @Test_No,
                [Set_Speed] = @Set_Speed,
                [Running_Speed] = @Running_Speed,
                [Pressing_Load_Set] = @Pressing_Load_Set,
                [Pressing_Load_Actual] = @Pressing_Load_Actual,
                [Cycle_Set] = @Cycle_Set,
                [Complete_Cycle] = @Complete_Cycle
            WHERE [ID] = @ID;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Add parameters to the SQL query
                command.Parameters.AddWithValue("@Time_Stamp", textBox2.Text);
                command.Parameters.AddWithValue("@Test_No", textBox3.Text);
                command.Parameters.AddWithValue("@Set_Speed", textBox4.Text);
                command.Parameters.AddWithValue("@Running_Speed", textBox5.Text);
                command.Parameters.AddWithValue("@Pressing_Load_Set", textBox6.Text);
                command.Parameters.AddWithValue("@Pressing_Load_Actual", textBox7.Text);
                command.Parameters.AddWithValue("@Cycle_Set", textBox8.Text);
                command.Parameters.AddWithValue("@Complete_Cycle", textBox9.Text);
                command.Parameters.AddWithValue("@ID", textBox1.Text);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    MessageBox.Show("Model Name Data Record Updated Successfully ..Rows affected: " + rowsAffected);
                    LoadRunningDataBetweenDates(textBox10.Text);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }

        }

        public void LoadTestingDataBetweenDates(string startDate, string endDate)
        {
            // Create a DataTable to hold the results
            DataTable dataTable = new DataTable();
            string query = @"
    SELECT TOP (1000) 
        [Test_No]
    FROM 
        [RFT_DB].[dbo].[Testing_Data]
    WHERE 
       Start_Time Between @StartDate and @EndDate";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Set the parameters for the start and end dates
                    command.Parameters.AddWithValue("@StartDate", startDate); // StartDate as string
                    command.Parameters.AddWithValue("@EndDate", endDate);
                     // EndDate as string

                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable); // Fill the DataTable with results

                        // Bind the DataTable to the DataGridView
                        dataGridView2.DataSource = dataTable;

                        // Optionally set DataGridView column headers if needed
                       
                        dataGridView2.Columns[0].HeaderText = "Test No";
                     

                        MessageBox.Show("Data loaded successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
        }












        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = selectedRow.Cells["ID"].Value.ToString();  // ID
                textBox2.Text = selectedRow.Cells["Time_Stamp"].Value.ToString();  // Time_Stamp
                textBox3.Text = selectedRow.Cells["Test_No"].Value.ToString();  // Test_No
                textBox4.Text = selectedRow.Cells["Set_Speed"].Value.ToString();  // Set_Speed
                textBox5.Text = selectedRow.Cells["Running_Speed"].Value.ToString();  // Running_Speed
                textBox6.Text = selectedRow.Cells["Pressing_Load_Set"].Value.ToString();  // Pressing_Load_Set
                textBox7.Text = selectedRow.Cells["Pressing_Load_Actual"].Value.ToString();  // Pressing_Load_Actual
                textBox8.Text = selectedRow.Cells["Cycle_Set"].Value.ToString();  // Cycle_Set
                textBox9.Text = selectedRow.Cells["Complete_Cycle"].Value.ToString();  //

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string startDate = dateTimePicker1.Value.ToString("dd-MM-yyyy");
            string endDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");     

            // Call the function to get the data
            LoadTestingDataBetweenDates(startDate, endDate);
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // e.RowIndex is -1 when the header row is clicked
            {
                // Get the selected row
                DataGridViewRow selectedRow = dataGridView2.Rows[e.RowIndex];

                // Retrieve the Test_No value from the selected row
                // Assuming Test_No is located in the second column (index 1) in the DataGridView
                string testNo = selectedRow.Cells["Test_No"].Value.ToString(); // Use the column name for clarity

                // Set the retrieved Test_No into textBox1
                textBox10.Text = testNo;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
