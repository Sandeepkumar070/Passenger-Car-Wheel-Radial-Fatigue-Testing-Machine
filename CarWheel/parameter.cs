using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ActUtlTypeLib;

namespace CarWheel
{
    public partial class parameter : Form
    {
        string connectionString = "Server=localhost\\SQLEXPRESS;Database=RFT_DB;Integrated Security=True";

        ActUtlType PLC_1 = new ActUtlType();
        public parameter()
        {
            InitializeComponent();
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void parameter_Load(object sender, EventArgs e)
        {
            PLC_1.ActLogicalStationNumber = 1;
        }

        ////Position Parameter Setting
        //int Alarm_REF_POs;
        //int Displace_Alarm_len;
        //int cyclinder_load;

        ////Load Parameter Setting
        //int cyc_more;
        //int set_target;
        //int loading;
        //int set_loading;
        //int set_speed;
        //int actual_kilometer;

        ////Test Project Setting
      
        //int test_operator;
        //int central_hole;
        //int PCD_size;
        //int product_off;
        //string Reserve_info;

        // Recipe Insert Function --------------------------------------------------------------------

        public void InsertProgramRecipe()
       
        {
            string query = @"
            INSERT INTO [RFT_DB].[dbo].[Program_Recipe] 
            ([Model_Name], [Wheel_Dia], [Testing_Load], [No_of_Cycle], [Speed], 
             [Slow_Ahead_Pos], [FWD_Stop_Pos], [Return_Stop_Pos], [Alarm_Ref_Pos], 
             [Center_Hole_Size], [PCD_Size], [Product_Offset], [Sample_No])
            VALUES (@ModelName, @WheelDia, @TestingLoad, @NoOfCycle, @Speed, 
                    @SlowAheadPos, @FWDStopPos, @ReturnStopPos, @AlarmRefPos, 
                    @CenterHoleSize, @PCDSize, @ProductOffset, @SampleNo)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ModelName", textBox1.Text);
                command.Parameters.AddWithValue("@WheelDia", textBox3.Text);
                command.Parameters.AddWithValue("@TestingLoad", Convert.ToInt16(textBox9.Text));
                command.Parameters.AddWithValue("@NoOfCycle", Convert.ToInt32(textBox2.Text));
                command.Parameters.AddWithValue("@Speed", Convert.ToInt32(textBox8.Text));
                command.Parameters.AddWithValue("@SlowAheadPos", Convert.ToInt16(textBox17.Text));
                command.Parameters.AddWithValue("@FWDStopPos", Convert.ToInt16(textBox16.Text));
                command.Parameters.AddWithValue("@ReturnStopPos", Convert.ToInt16(textBox15.Text));
                command.Parameters.AddWithValue("@AlarmRefPos", Convert.ToInt16(textBox14.Text));
                command.Parameters.AddWithValue("@CenterHoleSize",textBox4.Text);
                command.Parameters.AddWithValue("@PCDSize", textBox5.Text);
                command.Parameters.AddWithValue("@ProductOffset",textBox6.Text );
                command.Parameters.AddWithValue("@SampleNo", Convert.ToInt16(textBox19.Text));

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    MessageBox.Show("Model Name Data Record Sucessfully ..Rows affected: " + rowsAffected );
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }
        }

        // Parameters Update ================================

        public void UpdateProgramRecipe(string modelName)
        {
            // SQL Update command
            string query = @"
    UPDATE [RFT_DB].[dbo].[Program_Recipe]
    SET [Wheel_Dia] = @WheelDia,
        [Testing_Load] = @TestingLoad,
        [No_of_Cycle] = @NoOfCycle,
        [Speed] = @Speed,
        [Slow_Ahead_Pos] = @SlowAheadPos,
        [FWD_Stop_Pos] = @FWDStopPos,
        [Return_Stop_Pos] = @ReturnStopPos,
        [Alarm_Ref_Pos] = @AlarmRefPos,
        [Center_Hole_Size] = @CenterHoleSize,
        [PCD_Size] = @PCDSize,
        [Product_Offset] = @ProductOffset,
        [Sample_No] = @SampleNo
    WHERE [Model_Name] = @ModelName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Setting parameters with values from the text boxes or any other source
                command.Parameters.AddWithValue("@ModelName", modelName);
                command.Parameters.AddWithValue("@WheelDia", textBox3.Text);
                command.Parameters.AddWithValue("@TestingLoad", Convert.ToInt16(textBox9.Text));
                command.Parameters.AddWithValue("@NoOfCycle", Convert.ToInt32(textBox2.Text));
                command.Parameters.AddWithValue("@Speed", Convert.ToInt32(textBox8.Text));
                command.Parameters.AddWithValue("@SlowAheadPos", Convert.ToInt16(textBox17.Text));
                command.Parameters.AddWithValue("@FWDStopPos", Convert.ToInt16(textBox16.Text));
                command.Parameters.AddWithValue("@ReturnStopPos", Convert.ToInt16(textBox15.Text));
                command.Parameters.AddWithValue("@AlarmRefPos", Convert.ToInt16(textBox14.Text));
                command.Parameters.AddWithValue("@CenterHoleSize", textBox4.Text);
                command.Parameters.AddWithValue("@PCDSize", textBox5.Text);
                command.Parameters.AddWithValue("@ProductOffset", textBox6.Text);
                command.Parameters.AddWithValue("@SampleNo", Convert.ToInt16(textBox19.Text));

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    MessageBox.Show("Model Name Data Record Updated Successfully ..Rows affected: " + rowsAffected);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }
        }








        private void button1_Click_1(object sender, EventArgs e)
        {


            //PLC_1.Open();
            
            //Slow_Ahead_Position = Convert.ToInt16(textBox17.Text);
            //PLC_1.SetDevice("D2002", Slow_Ahead_Position);
            //FWD_stop_pos = Convert.ToInt16(textBox16.Text);
            //PLC_1.SetDevice("D2004", FWD_stop_pos);
            //Return_stop_pos = Convert.ToInt16(textBox15.Text);
            //PLC_1.SetDevice("D2006", Return_stop_pos);
            //Alarm_REF_POs = Convert.ToInt16(textBox14.Text);
            //PLC_1.SetDevice("D2008", Alarm_REF_POs);
            //Displace_Alarm_len = Convert.ToInt16(textBox13.Text);
            //PLC_1.SetDevice("D2010", Displace_Alarm_len);
            //cyclinder_load = Convert.ToInt16(textBox20.Text);
            //PLC_1.SetDevice("D2012",cyclinder_load);


            ////Load Parameter Setting
            ////cyc_more = Convert.ToInt16(textBox12.Text);
            ////PLC_1.SetDevice("D2012", cyc_more);
            //set_target = Convert.ToInt32(textBox11.Text);
            //PLC_1.SetDevice("D2014", set_target);
            ////loading = Convert.ToInt16(textBox10.Text);
            ////PLC_1.SetDevice("D2016", loading);
            //set_loading = Convert.ToInt16(textBox9.Text);
            //PLC_1.SetDevice("D2018", set_loading);
            //set_speed = Convert.ToInt16(textBox8.Text);
            //PLC_1.SetDevice("D2020", set_speed);
            ////actual_kilometer = Convert.ToInt16(textBox7.Text);
            ////PLC_1.SetDevice("D2022", actual_kilometer);

            ////Test Project Setting

            //test_operator = Convert.ToInt16(textBox3.Text);
            //PLC_1.SetDevice("D2024", test_operator);

            ////central_hole  = Convert.ToInt16(textBox4.Text);
            ////PLC_1.SetDevice("D2026", central_hole);

            //PCD_size = Convert.ToInt16(textBox6.Text);
            //PLC_1.SetDevice("D2028", PCD_size);

            //product_off = Convert.ToInt16(textBox5.Text);
            //PLC_1.SetDevice("D2030", product_off);

            //PLC_1.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //PLC_1.Open();
            //PLC_1.GetDevice("D1030", out current_location);
            //textBox18.Text = current_location.ToString();
            //PLC_1.GetDevice("D2002", out Slow_Ahead_Position);
            //textBox17.Text = Slow_Ahead_Position.ToString();
            //PLC_1.GetDevice("D2004", out FWD_stop_pos);
            //textBox16.Text = FWD_stop_pos.ToString();
            //PLC_1.GetDevice("D2006", out Return_stop_pos);
            //textBox15.Text = Return_stop_pos.ToString();
            //PLC_1.GetDevice("D2008", out Alarm_REF_POs);
            //textBox14.Text = Alarm_REF_POs.ToString();
            //PLC_1.GetDevice("D2010", out Displace_Alarm_len);
            //textBox13.Text = Displace_Alarm_len.ToString();
            //PLC_1.GetDevice("D2012", out cyclinder_load);
            //textBox20.Text = cyclinder_load.ToString();

            ////Load Parameter Setting
            //PLC_1.GetDevice("D1050", out cyc_more);
            //textBox12.Text = cyc_more.ToString();
            //PLC_1.GetDevice("D2014", out set_target);

            //int settargeti = Convert.ToInt32(set_target);
            //textBox11.Text = set_target.ToString();


            //PLC_1.GetDevice("D1010", out loading);
            //textBox10.Text = loading.ToString();
            //PLC_1.GetDevice("D2018", out set_loading);
            //textBox9.Text = set_loading.ToString();
            //PLC_1.GetDevice("D2020", out set_speed);
            //textBox8.Text = set_speed.ToString();
            //PLC_1.GetDevice("D2022", out actual_kilometer);
            //textBox7.Text = actual_kilometer.ToString();

            ////Test Project Setting

            //PLC_1.GetDevice("D2024", out test_operator);
            //textBox3.Text = test_operator.ToString();
            
            //PLC_1.GetDevice("D2026", out central_hole);
            //float hole = Convert.ToSingle(central_hole) / 10;
            //textBox4.Text = hole.ToString();

            //PLC_1.GetDevice("D2028", out PCD_size);
            //textBox6.Text = PCD_size.ToString();
            //PLC_1.GetDevice("D2030", out product_off);
            //textBox5.Text = product_off.ToString();



            //PLC_1.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            InsertProgramRecipe();
            LoadDataIntoDataGridView();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Model Name cannot be empty. Please enter a valid model name.");
                textBox1.Focus(); // Optionally, set focus back to the text box
                return; // Exit the event handler if validation fails
            }

            // Proceed with updating the record if validation passes
            UpdateProgramRecipe(textBox1.Text);

            // Reload data into the DataGridView
            LoadDataIntoDataGridView();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadDataIntoDataGridView();
        }

        public void LoadDataIntoDataGridView()
        {
            string query = "SELECT [Model_Name], [Wheel_Dia], [Testing_Load], [No_of_Cycle], [Speed], " +
                           "[Slow_Ahead_Pos], [FWD_Stop_Pos], [Return_Stop_Pos], [Alarm_Ref_Pos], " +
                           "[Center_Hole_Size], [PCD_Size], [Product_Offset], [Sample_No] " +
                           "FROM [RFT_DB].[dbo].[Program_Recipe]";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Bind the data to the DataGridView
                    dataGridView1.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        public void DeleteProgramRecipe(string modelName)
        {
            // SQL Delete command
            string query = "DELETE FROM [RFT_DB].[dbo].[Program_Recipe] WHERE [Model_Name] = @ModelName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Set the parameter
                command.Parameters.AddWithValue("@ModelName", modelName);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record deleted successfully.");
                    }
                    else
                    {
                        MessageBox.Show("No record found with the specified Model Name.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }




        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Populate text boxes with the selected row's data
                textBox1.Text = selectedRow.Cells["Model_Name"].Value.ToString();
                textBox3.Text = selectedRow.Cells["Wheel_Dia"].Value.ToString();
                textBox9.Text = selectedRow.Cells["Testing_Load"].Value.ToString();
                textBox2.Text = selectedRow.Cells["No_of_Cycle"].Value.ToString();
                textBox8.Text = selectedRow.Cells["Speed"].Value.ToString();
                textBox17.Text = selectedRow.Cells["Slow_Ahead_Pos"].Value.ToString();
                textBox16.Text = selectedRow.Cells["FWD_Stop_Pos"].Value.ToString();
                textBox15.Text = selectedRow.Cells["Return_Stop_Pos"].Value.ToString();
                textBox14.Text = selectedRow.Cells["Alarm_Ref_Pos"].Value.ToString();
                textBox4.Text = selectedRow.Cells["Center_Hole_Size"].Value.ToString();
                textBox5.Text = selectedRow.Cells["PCD_Size"].Value.ToString();
                textBox6.Text = selectedRow.Cells["Product_Offset"].Value.ToString();
                textBox19.Text = selectedRow.Cells["Sample_No"].Value.ToString();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Validate that the Model_Name text box is not empty
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Model Name cannot be empty. Please enter a valid model name.");
                textBox1.Focus(); // Set the focus back to the text box if validation fails
                return; // Exit the event handler if validation fails
            }

            // Call the Delete function and pass the Model_Name
            DeleteProgramRecipe(textBox1.Text);

            // Load updated data into the DataGridView
            LoadDataIntoDataGridView();

            // Optionally, you can add a message after deletion for user feedback
            MessageBox.Show("Deletion process completed. Please check the data grid for updates.");
        }
    }
    
}
