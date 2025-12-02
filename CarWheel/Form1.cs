using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using ActUtlTypeLib;

namespace CarWheel
{
    public partial class Form1 : Form
    {
        // Variable =============
        int pause_ON_CMD;
        int Pump_ON_CMD;
        int Pump_ON_FBD;
        int Fan_ON_CMD;
        int Fan_ON_FBD;
        int Break_ON_CMD;
        int Break_ON_FBD;
        int Auto_ON_CMD;
        int Auto_ON_FBD;
        int Actual_Load;
        int Acual_Loacation;
        int Fwd_cmd;
        int Rev_Cmd;
        int UP_cmd;
        int DOWN_cmd;
        int Drum_run_CMD;
        int Drum_Run_FBD;
        int Drum_Speed;
        int kilometer_speed;
        int Counter;
        int Counter_Factor_red;
        int EMG_stop;
        int loadfing;
        int setcycl;
        int product_model;
        // testing parameter
        int test_start_type ;
        int no_of_cycle_set;
        int no_of_cycle_set_factor;
        int load_set;
        int rpm_set;
        int slow_ahed_pos_set;
        int fwd_stop_pos_set;
        int return__stop_pos_set;
        int alam_ref_pos_set;
        int Test_end_bit;
        int Auto_Cycle_Running_FBD;
        int display_status;
        int safety;
       
       


        
















        string connectionString = "Server=localhost\\SQLEXPRESS;Database=RFT_DB;Integrated Security=True";
        ActUtlType PLC = new ActUtlType();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            PLC.ActLogicalStationNumber = 1;
            backgroundWorker1.RunWorkerAsync();
            LoadAllTestNumbers();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            textBox13.Text = DateTime.Now.ToString("dd-MM-yyyy");
            textBox12.Text = DateTime.Now.ToString("hh-mm-ss");

            if (Auto_Cycle_Running_FBD == 1)
            {
                log_timer.Interval = (Convert.ToInt16(textBox9.Text) * 1000);
                log_timer.Start();
            }
            else
            {
                log_timer.Stop();
            }




        }

      
      

       
       
       
        
        private void button10_Click(object sender, EventArgs e)
        {
            view_report report = new view_report();
            report.ShowDialog();    

        }

        private void button12_Click(object sender, EventArgs e)
        {
            help help = new help();
            help.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            parameter parametershow = new parameter();
            parametershow.ShowDialog(); 
        }
        // Oil Pimp ON/OFF
        private void button8_Click(object sender, EventArgs e)
        {

            if (Pump_ON_CMD == 1)
            {
                Pump_ON_CMD = 0;
               
            }
            else
            {
                Pump_ON_CMD = 1;
            }
            
           
        }

        private void EMG()
        {
            if (EMG_stop == 0)
            {
                Pump_ON_CMD = 0;
                Drum_run_CMD = 0;
            }

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

            while (true)
            {
                System.Threading.Thread.Sleep(100);
                int PLC_Status = PLC.Open();
                if (PLC_Status == 0)
                {

                    textBox11.Invoke(new Action(() =>
                    {
                        textBox11.Text = "Connected";
                        textBox11.BackColor = Color.Lime;
                    }));

                    PLC.GetDevice("Y11", out Pump_ON_FBD);
                    PLC.GetDevice("Y0", out Auto_ON_FBD);
                    PLC.GetDevice("Y10", out Fan_ON_FBD);
                    PLC.GetDevice("Y1", out Break_ON_FBD);
                    PLC.GetDevice("D25", out pause_ON_CMD);
                    PLC.GetDevice("M103", out Auto_Cycle_Running_FBD);



                    PLC.GetDevice("D2028", out Actual_Load);
                    PLC.GetDevice("D1030", out Acual_Loacation);
                    PLC.GetDevice("Y6", out Drum_Run_FBD);
                    PLC.GetDevice("D1050",out Counter);
                    PLC.GetDevice("D1054", out Counter_Factor_red);
                    PLC.GetDevice("D2018", out loadfing);
                    
                    PLC.GetDevice("D2014", out setcycl);
                    PLC.GetDevice("D2024", out product_model);
                    PLC.GetDevice("D2020", out kilometer_speed);
                    PLC.GetDevice("D26", out Test_end_bit);

                    //EmG stop
                    PLC.GetDevice("M1", out EMG_stop);

                    PLC.GetDevice("D40", out display_status);
                    PLC.GetDevice("Y7", out safety);


                    // Hydroulics ON/OFF CMD 

                    PLC.SetDevice("D10", Pump_ON_CMD);
                    PLC.SetDevice("D18", Auto_ON_CMD);
                    PLC.SetDevice("D15", Fan_ON_CMD);
                    PLC.SetDevice("D17", Break_ON_CMD);
                    // PLC.SetDevice("D25", pause_ON_CMD);

                    PLC.SetDevice("D11", Fwd_cmd);
                    PLC.SetDevice("D12",Rev_Cmd);
                    PLC.SetDevice("D13", UP_cmd);
                    PLC.SetDevice("D14", DOWN_cmd);
                    PLC.SetDevice("D16",Drum_run_CMD);
                    PLC.SetDevice("D1200", Drum_Speed);


                    // Auto Running Data Write 

                    if (Data_Wite_PLC == true)
                    {




                        PLC.SetDevice("D2024", load_set);
                        PLC.SetDevice("D2014", no_of_cycle_set);
                        PLC.SetDevice("D2012", no_of_cycle_set_factor);
                        PLC.SetDevice("D2002", slow_ahed_pos_set);
                        PLC.SetDevice("D2004", fwd_stop_pos_set);
                        PLC.SetDevice("D2006", return__stop_pos_set);
                        PLC.SetDevice("D2020", rpm_set);
                        PLC.SetDevice("D25", test_start_type);


                     

                        Data_Wite_PLC = false;
                    }

                    if (Test_end_bit == 1)
                    {
                        UpdateEndTimeInDatabase();
                        PLC.SetDevice("D26", 0);
                        LoadAllTestNumbers();
                    }




                    show();
                    EMG();
                    Display_Fun();
                }
                else
                {
                    textBox11.Invoke(new Action(() =>
                    {
                        textBox11.Text = "Disconnected";
                        textBox11.BackColor = Color.Red;
                    }));
                }

                PLC.Close();

            }

        }




        private void get_data_for_PLC()
        {

             no_of_cycle_set = Convert.ToUInt16(textBox5.Text);
             load_set = Convert.ToUInt16(textBox16.Text);
             rpm_set = Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Speed"]);
             slow_ahed_pos_set = Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Slow_Ahead_Pos"]);
             fwd_stop_pos_set = Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["FWD_Stop_Pos"]);
             return__stop_pos_set = Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Return_Stop_Pos"]);
             alam_ref_pos_set = Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Alarm_Ref_Pos"]);
            
        }


        private void Display_Fun()
        {

            if (Break_ON_FBD == 1)
            {
                button6.Invoke(new Action(() =>
                {
                    button6.Text = "BREAK ON";
                    button6.BackColor = Color.Lime;
                }));
            }
            else
            {
                button6.Invoke(new Action(() =>
                {
                    button6.Text = "BREAK OFF";
                    button6.BackColor = Color.Red;
                }));

            }


           Invoke(new Action(() =>
            {
                if (safety == 1)
                {
                    Auto_ON_CMD = 0;
                    Pump_ON_CMD = 0;
                    Pump_ON_FBD = 0;
                }
            }));


            if (Pump_ON_FBD == 1)
            {
                button8.Invoke(new Action(() =>
                {
                    button8.Text = "OIL PUMP ON";
                    button8.BackColor = Color.Lime;
                }));
            }
            else
            {
                button8.Invoke(new Action(() =>
                {
                    button8.Text = "OIL PUMP OFF";
                    button8.BackColor = Color.Red;
                }));

            }

            if (Drum_Run_FBD == 1)
            {
                button7.Invoke(new Action(() =>
                {
                    button7.Text = "STEEL DRUM ON";
                    button7.BackColor = Color.Lime;
                }));
            }
            if (Drum_Run_FBD == 0)
            {
                button7.Invoke(new Action(() =>
                {
                    button7.Text = "STEEL DRUM OFF";
                    button7.BackColor = Color.Red;
                }));
            }
            if (Fan_ON_FBD == 1)
            {
                button5.Invoke(new Action(() =>
                {
                    button5.Text = "FAN ON";
                    button5.BackColor = Color.Lime;
                }));
            }
            else
            {
                button5.Invoke(new Action(() =>
                {
                    button5.Text = "FAN OFF";
                    button5.BackColor = Color.Red;
                }));

            }

            if (Auto_ON_FBD == 1)
            {
                button19.BackColor = Color.LimeGreen;
            }
            else
            {
                button19.BackColor = Color.Red;

            }

            textBox6.Invoke(new Action(() =>
            {
                textBox6.Text = kilometer_speed.ToString();

            }));


            textBox8.Invoke(new Action(() =>
            {
                textBox8.Text = Actual_Load.ToString();
               
            }));
            textBox15.Invoke(new Action(() =>
            {
                textBox15.Text = Acual_Loacation.ToString();

            }));

            textBox7.Invoke(new Action(() =>
            {


                textBox7.Text = (Counter_Factor_red * 10000 + Counter).ToString();

                
            }));

          
          

        }


        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }

        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            Rev_Cmd = 1;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            Rev_Cmd = 0;
        }

        private void button2_MouseUp(object sender, MouseEventArgs e)
        {
            Rev_Cmd = 0;
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            Fwd_cmd = 1;
        }

        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            Fwd_cmd = 0;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Drum_Speed = Convert.ToInt16(textBox6.Text);
            if (Drum_run_CMD == 1)
            {
                Drum_run_CMD = 0;   
            }
            else
            {

                Drum_run_CMD = 1;
               
            }
        }

     

        private void button3_MouseDown(object sender, MouseEventArgs e)
        {
            UP_cmd = 1;
        }

        private void button3_MouseUp(object sender, MouseEventArgs e)
        {
            UP_cmd = 0;
        }

        private void button4_MouseDown(object sender, MouseEventArgs e)
        {
            DOWN_cmd = 1;
        }

        private void button4_MouseUp(object sender, MouseEventArgs e)
        {
            DOWN_cmd= 0;
        }

        private void button4_MouseLeave(object sender, EventArgs e)
        {
            DOWN_cmd = 0;
        }

        private void button14_Click(object sender, EventArgs e)
        {




            if (Auto_ON_CMD == 1)
            {
                Auto_ON_CMD = 0;

            }
            else
            {
                Auto_ON_CMD = 1;
            }


        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

       

        private void button15_Click(object sender, EventArgs e)
        {
            if (pause_ON_CMD == 1)
            {
                pause_ON_CMD= 0;
                
            }
            else
            {
                pause_ON_CMD = 1;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (Fan_ON_CMD == 1)
            {
                Fan_ON_CMD = 0;
               

            }
            else
            {
                Fan_ON_CMD = 1;
               
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        // Load Model Name 
        public void LoadModelNamesIntoComboBox()
        {
            string query = "SELECT [Model_Name] FROM [RFT_DB].[dbo].[Program_Recipe];";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    comboBox1.Items.Clear(); // Clear existing items in the ComboBox

                    while (reader.Read())
                    {
                        // Add each Model_Name to the ComboBox
                        comboBox1.Items.Add(reader["Model_Name"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            LoadModelNamesIntoComboBox();
        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox2.Text = "T-" + DateTime.Now.ToString("ddMMyyyy HHmmss");
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
            textBox2.Text = "T-" + DateTime.Now.ToString("ddMMyyyy HHmmss");
        }

        private void button20_Click(object sender, EventArgs e)
        {
            // Validate that textBox2 (for Test_No) is not empty
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Test Number cannot be empty. Please enter a valid Test Number.");
                textBox2.Focus(); // Set focus back to the text box for user convenience
                return; // Exit the event handler if validation fails
            }

            // Call the InsertTestNumber function with the value from textBox2
            InsertTestNumber(textBox2.Text);
            textBox10.Text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            UpdateTestRecord();
            LoadAllTestNumbers();
        }

        public void InsertTestNumber(string testNo)
        {
            // SQL Insert command
            string query = @"
    INSERT INTO [RFT_DB].[dbo].[Testing_Data] ([Test_No])
    VALUES (@TestNo)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Set the parameter
                command.Parameters.AddWithValue("@TestNo", testNo);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    // Optionally display a message
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Test Number inserted successfully.");
                    }
                    else
                    {
                        MessageBox.Show("No record was inserted.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }
        public void LoadAllTestNumbers()
        {
            string query = @"
        SELECT TOP 5 [Test_No], [Start_Time], [End_Time], [Operator_No], [Model_Name], [Company_Name]
        FROM [RFT_DB].[dbo].[Testing_Data]
        ORDER BY ID DESC"; // You can adjust the ordering based on your requirement

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);


                    dataGridView1.Invoke(new Action(() =>
                    {
                        dataGridView1.DataSource = dataTable;

                    }));



                    // Bind the data to the DataGridView
                 
                        // Call the method on the UI thread
                       

                        // Set DataGridView column headers
                       

                  
                }
                catch (Exception )
                {
                   // MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure that the clicked cell is not a header cell
            if (e.RowIndex >= 0) // e.RowIndex is -1 when the header row is clicked
            {
                // Get the selected row
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Retrieve values from the selected row
                string testNo = selectedRow.Cells[0].Value.ToString();           // Test_No
                string modelName = selectedRow.Cells[4].Value.ToString();        // Model_Name
                string operatorName = selectedRow.Cells[3].Value.ToString();     // Operator_No
                string companyName = selectedRow.Cells[5].Value.ToString();      // Company_Name
                string startTime = selectedRow.Cells[1].Value.ToString();        // Start_Time

                // Populate the text boxes with the retrieved values
                textBox2.Text = testNo;        // Test No into textBox2
                textBox1.Text = modelName;     // Model Name into textBox1
                textBox3.Text = operatorName;  // Operator No into textBox3
                textBox4.Text = companyName;    // Company Name into textBox4
                textBox10.Text = startTime;     // Start Time into textBox10
            }
        }

        // Test_No update Function ==================================
        private void UpdateTestRecordInDatabase(string testNo, string modelName, string operatorName, string companyName, string startTime)
        {
            string query = @"
            UPDATE [RFT_DB].[dbo].[Testing_Data]
            SET [Model_Name] = @ModelName,
                [Operator_No] = @OperatorName,
                [Company_Name] = @CompanyName,
                [Start_Time] = @StartTime
            WHERE [Test_No] = @TestNo"; // Condition to find the record to update

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Set the parameters
                command.Parameters.AddWithValue("@ModelName", modelName);
                command.Parameters.AddWithValue("@OperatorName", operatorName);
                command.Parameters.AddWithValue("@CompanyName", companyName);
                command.Parameters.AddWithValue("@StartTime", startTime);
                command.Parameters.AddWithValue("@TestNo", testNo); // Condition parameter

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    // Show success or no record found message
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record updated successfully.");
                    }
                    else
                    {
                        MessageBox.Show("No matching record found to update.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }
        private void UpdateTestRecord()
        {
            // Validate that Test_No text box is not empty
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Test Number cannot be empty.");
                textBox2.Focus(); // Set focus to the Test_No text box
                return; // Exit if validation fails
            }

            // Gather values to be updated from the text boxes
            string testNo = textBox2.Text;        // Test_No from textBox2
            string modelName = textBox1.Text;     // Model_Name from textBox1
            string operatorName = textBox3.Text;  // Operator_No from textBox3
            string companyName = textBox4.Text;    // Company_Name from textBox4
            string startTime = textBox10.Text;     // Start_Time from textBox10

            // Validate that the other text boxes are not empty
            if (string.IsNullOrWhiteSpace(modelName) ||
                string.IsNullOrWhiteSpace(operatorName) ||
                string.IsNullOrWhiteSpace(companyName) ||
                string.IsNullOrWhiteSpace(startTime))
            {
                MessageBox.Show("All fields must be populated.");
                return; // Exit if any validation fails
            }

            // Call the method to update the record in the database
            UpdateTestRecordInDatabase(testNo, modelName, operatorName, companyName, startTime);
        }

        // get att Data from Program Recipe =========================================

        DataTable Program_Recipe_TBL = new DataTable();
        public DataTable GetDataByModelName(string modelName)
        {
            // Create a DataTable to hold the results
            DataTable dataTable = new DataTable();

            // SQL query to select all data for the specified Model_Name
            string query = @"
            SELECT *
            FROM [RFT_DB].[dbo].[Program_Recipe]
            WHERE [Model_Name] = @ModelName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ModelName", modelName); // Set parameter

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable); // Fill the DataTable with results
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }

            return dataTable; // Return the populated DataTable
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null && !string.IsNullOrWhiteSpace(comboBox1.SelectedItem.ToString()))
            {
                // Get the selected model name and retrieve data
                string selectedModelName = comboBox1.SelectedItem.ToString();
                textBox1.Text = comboBox1.SelectedItem.ToString();
                Program_Recipe_TBL.Clear();
                Program_Recipe_TBL = GetDataByModelName(selectedModelName);

                // Optionally bind the retrieved data to a DataGridView or process it further
                if (Program_Recipe_TBL.Rows.Count > 0)
                {
                   textBox16.Text = Program_Recipe_TBL.Rows[0]["Testing_Load"].ToString();
                   textBox5.Text = Program_Recipe_TBL.Rows[0]["No_of_Cycle"].ToString();
                 
                   
                  // no_of_cycle_set = Convert.ToUInt16(textBox5.Text);

                    if (int.TryParse(textBox5.Text, out int number))
                    {
                        int divisor = 10000;

                        // Calculate quotient and remainder
                        no_of_cycle_set_factor = number / divisor; // Integer division
                        no_of_cycle_set = number % divisor; // Modulus

                        // Display the results
                       
                    }

                    load_set = Convert.ToUInt16(textBox16.Text);
                   rpm_set = Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Speed"]);
                   slow_ahed_pos_set = Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Slow_Ahead_Pos"]);
                   fwd_stop_pos_set= Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["FWD_Stop_Pos"]);
                   return__stop_pos_set= Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Return_Stop_Pos"]);
                   alam_ref_pos_set= Convert.ToUInt16(Program_Recipe_TBL.Rows[0]["Alarm_Ref_Pos"]);



                }
                else
                {
                    MessageBox.Show("No data found for the selected Model Name.");
                }
            }
            else
            {
                MessageBox.Show("Please select a valid Model Name from the combo box.");
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            UpdateTestRecord();
            LoadAllTestNumbers();
        }

        bool Data_Wite_PLC = false;
        private void button18_Click(object sender, EventArgs e)
        {
          
                Data_Wite_PLC = true;
                MessageBox.Show("All Testing Data Has been Write into PLC Memory");
        



           
            //button19.Enabled = true;


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            test_start_type = 1;

            if (checkBox2.Checked)
            {
                checkBox2.Checked = false;
            }
        }


        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            test_start_type = 2;

            if (checkBox1.Checked)
            {
                checkBox1.Checked = false;
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (Auto_ON_CMD == 0)
            {
                Auto_ON_CMD = 1;
            }
            else
            {
                Auto_ON_CMD = 0;
            }
        }







        private void UpdateEndTimeInDatabase()
        {
            string query = @"
            UPDATE [RFT_DB].[dbo].[Testing_Data]
            SET [End_Time] = @EndTime
            WHERE [Test_No] = @TestNo"; // Condition to find the record to update

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Set the parameters
                command.Parameters.AddWithValue("@EndTime", DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                command.Parameters.AddWithValue("@TestNo", textBox2.Text); // Condition parameter

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    // Show success or no record found message
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("End Time updated successfully.");
                    }
                    else
                    {
                        MessageBox.Show("No matching record found to update.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        public void InsertRunningData()
        {
            // SQL Insert command
            string query = @"
            INSERT INTO [RFT_DB].[dbo].[Running_Data]
            ([Time_Stamp], [Test_No], [Set_Speed], [Running_Speed], 
             [Pressing_Load_Set], [Pressing_Load_Actual], [Cycle_Set], [Complete_Cycle])
            VALUES 
            (@TimeStamp, @TestNo, @SetSpeed, @RunningSpeed, 
             @PressingLoadSet, @PressingLoadActual, @CycleSet, @CompleteCycle)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Set the parameters
                command.Parameters.AddWithValue("@TimeStamp", DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                command.Parameters.AddWithValue("@TestNo", textBox2.Text);
                command.Parameters.AddWithValue("@SetSpeed", rpm_set);
                command.Parameters.AddWithValue("@RunningSpeed", kilometer_speed);
                command.Parameters.AddWithValue("@PressingLoadSet", load_set);
                command.Parameters.AddWithValue("@PressingLoadActual", Actual_Load);
                command.Parameters.AddWithValue("@CycleSet", textBox5.Text);
                command.Parameters.AddWithValue("@CompleteCycle", textBox7.Text);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    // Optionally inform the user
                    if (rowsAffected > 0)
                    {
                      //  MessageBox.Show("Record inserted successfully.");
                    }
                    else
                    {
                        //MessageBox.Show("No record was inserted.");
                    }
                }
                catch (Exception )
                {
                  //  MessageBox.Show("An error occurred while inserting: " + ex.Message);
                }
            }
        }

        private void log_timer_Tick(object sender, EventArgs e)
        {
            InsertRunningData();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (Break_ON_CMD == 1)
            {
                Break_ON_CMD = 0;


            }
            else
            {
                Break_ON_CMD= 1;

            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void show()
        {
            if (display_status == 0)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Machine Ready For Next Operation!";
                    textBox14.BackColor = Color.GreenYellow;
                }));
            }
            if(display_status == 1)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Drum Start";
                    textBox14.BackColor = Color.YellowGreen;
                }));

            }
            if (display_status == 2)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Cyl. FWD";
                    textBox14.BackColor = Color.YellowGreen;
                }));

            }
            if (display_status == 3)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Machine In Operation !";
                    textBox14.BackColor = Color.YellowGreen;
                }));

            }
            if (display_status == 4)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Cyl. REV";
                    textBox14.BackColor = Color.YellowGreen;
                }));

            }
            if (display_status == 5)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Machine Has Alarm !";
                    textBox14.BackColor = Color.Red;
                }));

            }
            if (display_status == 6)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Manual Mode ";
                    textBox14.BackColor = Color.YellowGreen;
                }));

            }
            if (display_status == 7)
            {
                textBox14.Invoke(new Action(() =>
                {
                    textBox14.Text = "Load Not Achieve";
                    textBox14.BackColor = Color.Red;
                }));

            }








        }

       
    }
    
}
