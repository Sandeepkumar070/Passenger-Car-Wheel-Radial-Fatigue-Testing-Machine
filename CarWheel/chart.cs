using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CarWheel
{
    public partial class chart : Form
    {
        //string connectionString = "Server=localhost;Database=RFT_DB;Integrated Security=True";
        string connectionString = "Server=Localhost\\SQLEXPRESS;Database=RFT_DB;Integrated Security=True";
        public chart()
        {
            InitializeComponent();
        }

        private void chart_Load(object sender, EventArgs e)
        {

        }

        //        public void LoadRunningDataBetweenDates(string startDate, string endDate)
        //        {
        //            // Create a DataTable to hold the results
        //            DataTable dataTable = new DataTable();

        //            // SQL query to select data based on Time_Stamp between the given dates
        //            string query = @"
        //    SELECT TOP (1000) 
        //        [ID], [Time_Stamp], [Test_No], [Set_Speed], [Running_Speed], 
        //        [Pressing_Load_Set], [Pressing_Load_Actual], [Cycle_Set], [Complete_Cycle]
        //    FROM 
        //        [RFT_DB].[dbo].[Running_Data] 
        //WHERE  CONVERT(datetime, [Time_Stamp], 101) BETWEEN CONVERT(datetime, @StartDate, 101) 
        //        AND CONVERT(datetime, @EndDate, 101)";

        //            using (SqlConnection connection = new SqlConnection(connectionString))
        //            {
        //                using (SqlCommand command = new SqlCommand(query, connection))
        //                {
        //                    command.Parameters.AddWithValue("@StartDate", startDate); // StartDate as string
        //                    command.Parameters.AddWithValue("@EndDate", endDate);


        //                    try
        //                    {
        //                        connection.Open();
        //                        SqlDataAdapter adapter = new SqlDataAdapter(command);
        //                        adapter.Fill(dataTable); // Fill the DataTable with results

        //                        // Bind the DataTable to the DataGridView
        //                        dataGridView1.DataSource = dataTable;

        //                        // Optionally set DataGridView column headers if needed
        //                        dataGridView1.Columns[0].HeaderText = "ID";
        //                        dataGridView1.Columns[1].HeaderText = "Time Stamp";
        //                        dataGridView1.Columns[2].HeaderText = "Test No";
        //                        dataGridView1.Columns[3].HeaderText = "Set Speed";
        //                        dataGridView1.Columns[4].HeaderText = "Running Speed";
        //                        dataGridView1.Columns[5].HeaderText = "Pressing Load Set";
        //                        dataGridView1.Columns[6].HeaderText = "Pressing Load Actual";
        //                        dataGridView1.Columns[7].HeaderText = "Cycle Set";
        //                        dataGridView1.Columns[8].HeaderText = "Complete Cycle";

        //                        MessageBox.Show("Data loaded successfully.");
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        MessageBox.Show("An error occurred: " + ex.Message);
        //                    }
        //                }
        //            }
        //        }

        public void LoadTestingDataBetweenDates(string startDate, string endDate)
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
                    command.Parameters.AddWithValue("@StartDate", startDate); // StartDate as string
                    command.Parameters.AddWithValue("@EndDate", endDate);     // EndDate as string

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






        private void button1_Click(object sender, EventArgs e)
        {
            string startDate = dateTimePicker1.Value.ToString("dd-MM-yyyy");
            string endDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");

            // Call the function to get the data
            LoadTestingDataBetweenDates(startDate, endDate);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string Test_No="";
            if (e.RowIndex >= 0) // e.RowIndex is -1 when the header row is clicked
            {
                // Get the selected row
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Retrieve the Test_No value from the selected row
                // Assuming Test_No is located in the second column (index 1) in the DataGridView
                string testNo = selectedRow.Cells["Test_No"].Value.ToString(); // Use the column name for clarity

                // Set the retrieved Test_No into textBox1
                Test_No = testNo;
            }


          



            // Create a DataTable to hold the results
            DataTable dataTable = new DataTable();
                            string query = @"SELECT TOP (1000)
                    [Time_Stamp],
                    [Pressing_Load_Actual]
                FROM [RFT_DB].[dbo].[Running_Data] Where [Test_No] = @Test_No";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Test_No", Test_No);

                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable); // Fill the DataTable with results


                        foreach (DataRow row in dataTable.Rows)
                        {
                            // Extract the values for Time_Stamp and Pressing_Load_Actual
                            string dateValue = row.Field<String>("Time_Stamp").ToString();
                            int pressingLoadValue = row.Field<int>("Pressing_Load_Actual");
                            chart1.Series[0].Points.AddXY(dateValue, pressingLoadValue);


                        }
                        PopulateAndSetupChart( dataTable);
                        //PopulateAndSetupChart2(dataTable);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }










        }















        private void PopulateAndSetupChart(DataTable dataTable)
        {
            // Clear any previous data
            chart1.Series[0].Points.Clear();
            chart1.Series[0].XValueType = ChartValueType.DateTime;

            // Iterate over the rows in the DataTable
            foreach (DataRow row in dataTable.Rows)
            {
                // Extract the values for Time_Stamp and Pressing_Load_Actual
                string dateValue = row.Field<string>("Time_Stamp").ToString();
                int pressingLoadValue = row.Field<int>("Pressing_Load_Actual");

                // Try to parse the date and add the data point if valid
                if (DateTime.TryParse(dateValue, out DateTime dateTime))
                {
                    chart1.Series[0].Points.AddXY(dateTime, pressingLoadValue);
                }
            }

            // Set X-axis properties (DateTime formatting and scrolling/zooming)
            var area = chart1.ChartAreas[0];
            area.AxisX.Title = "Time Stamp";
            area.AxisX.IntervalType = DateTimeIntervalType.Minutes;
            area.AxisX.Interval = 0;
            area.AxisX.LabelStyle.Format = "dd-MM-yyyy HH:mm:ss";
            area.AxisX.LabelStyle.Angle = 0;
            area.AxisX.MajorGrid.LineColor = Color.OrangeRed;

            // Set Y-axis properties (Label for Pressing Load and grid lines)
            area.AxisY.Title = "Pressing Load (Actual)";
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            // Adjust the chart area to accommodate tilted labels
            area.Position.Y = 15;
            area.Position.Height = 80;

            // Enable zooming and scrolling
            area.CursorX.IsUserEnabled = true;
            area.CursorX.IsUserSelectionEnabled = true;
            area.AxisX.ScaleView.Zoomable = true;
            area.AxisX.ScrollBar.IsPositionedInside = true;

            chart1.Series[0].BorderWidth = 2;  // Adjust the line width
            chart1.Series[0].BorderColor = Color.Blue;  // Set line color
            chart1.Series[0].Font = new Font("Arial", 8);
            chart1.Series[0].IsValueShownAsLabel = false;

        }

        //private void PopulateAndSetupChart2(DataTable dataTable)
        //{
        //    // Clear any previous data
        //    chart2.Series[0].Points.Clear();

        //    // Set the chart type to Pie Chart for chart2
        //    chart2.Series[0].ChartType = SeriesChartType.Pie;

        //    // Iterate over the rows in the DataTable
        //    foreach (DataRow row in dataTable.Rows)
        //    {
        //        // Extract the values for Time_Stamp and Pressing_Load_Actual
        //        string dateValue = row.Field<string>("Time_Stamp").ToString();
        //        int pressingLoadValue = row.Field<int>("Pressing_Load_Actual");

        //        // Instead of using DateTime, use a meaningful category as the label
        //        string label = dateValue; // You could also group by date, time, or another field if needed

        //        // Add a data point to the Pie Chart for chart2
        //        chart2.Series[0].Points.AddXY(label, pressingLoadValue);
        //    }

        //    // Set properties specific to the Pie Chart
        //    chart2.Series[0].BorderWidth = 1;
        //    chart2.Series[0].BorderColor = Color.Black;
        //    chart2.Series[0].Font = new Font("Arial", 8);

        //    // Set the chart area properties for better visualization
        //    var area2 = chart2.ChartAreas[0];
        //    area2.Area3DStyle.Enable3D = false; // Set to true if you want 3D pie effect
        //    area2.BackColor = Color.White;

        //    // Enable data labels on the Pie chart for chart2
        //    chart2.Series[0].IsValueShownAsLabel = true;
        //    chart2.Series[0].Label = "#PERCENT{P0}"; // Display percentage on each slice
        //    chart2.Series[0].LabelBackColor = Color.Transparent;

        //    // Set other visual properties like chart title, background color, etc. for chart2
        //    chart2.Titles.Clear();
        //    chart2.Titles.Add("Pressing Load Distribution (Chart 2)");

        //    // Optional: You can adjust the legend for chart2 as well
        //    chart2.Legends[0].Docking = Docking.Bottom;
        //    chart2.Legends[0].Alignment = StringAlignment.Center;
        //}


        //private void PopulateAndSetupChart2(DataTable dataTable)
        //{
        //    // Clear any previous data
        //    chart2.Series[0].Points.Clear();

        //    // Set the chart type to Line Chart for chart2
        //    chart2.Series[0].ChartType = SeriesChartType.Line;

        //    // Iterate over the rows in the DataTable
        //    foreach (DataRow row in dataTable.Rows)
        //    {
        //        // Extract the values for Time_Stamp and Pressing_Load_Actual
        //        string dateValue = row.Field<string>("Time_Stamp").ToString();
        //        int pressingLoadValue = row.Field<int>("Pressing_Load_Actual");

        //        // Try to parse the date and add the data point if valid
        //        if (DateTime.TryParse(dateValue, out DateTime dateTime))
        //        {
        //            chart2.Series[0].Points.AddXY(dateTime, pressingLoadValue);
        //        }
        //    }

        //    // Set X-axis properties (DateTime formatting and scrolling/zooming)
        //    var area2 = chart2.ChartAreas[0];
        //    area2.AxisX.Title = "Time Stamp";
        //    area2.AxisX.IntervalType = DateTimeIntervalType.Minutes;
        //    area2.AxisX.Interval = 0;
        //    area2.AxisX.LabelStyle.Format = "dd-MM-yyyy HH:mm:ss";
        //    area2.AxisX.LabelStyle.Angle = 45;  // Tilt X-axis labels for readability
        //    area2.AxisX.MajorGrid.LineColor = Color.LightGray;

        //    // Set Y-axis properties (Label for Pressing Load and grid lines)
        //    area2.AxisY.Title = "Pressing Load (Actual)";
        //    area2.AxisY.MajorGrid.LineColor = Color.LightGray;

        //    // Adjust the chart area to accommodate tilted labels
        //    area2.Position.Y = 15;
        //    area2.Position.Height = 80;

        //    // Enable zooming and scrolling
        //    area2.CursorX.IsUserEnabled = true;
        //    area2.CursorX.IsUserSelectionEnabled = true;
        //    area2.AxisX.ScaleView.Zoomable = true;
        //    area2.AxisX.ScrollBar.IsPositionedInside = true;

        //    // Set Line chart properties (Line width, color)
        //    chart2.Series[0].BorderWidth = 2;  // Adjust line width
        //    chart2.Series[0].BorderColor = Color.Blue;  // Set line color
        //    chart2.Series[0].Font = new Font("Arial", 8);
        //    chart2.Series[0].IsValueShownAsLabel = false; // Do not display data values on the line

        //    // Set other visual properties like chart title, background color, etc. for chart2
        //    chart2.Titles.Clear();
        //    chart2.Titles.Add("Pressing Load Distribution (Chart 2)");

        //    // Optional: You can adjust the legend for chart2 as well
        //    chart2.Legends[0].Docking = Docking.Bottom;
        //    chart2.Legends[0].Alignment = StringAlignment.Center;
        //}


    }
}
    


