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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pharmarcy_System
{
    public partial class customerPage : UserControl
    {
        public customerPage()
        {
            InitializeComponent();
        }

        readonly SqlConnection con = new SqlConnection(DatabaseConnection.connectionString);
        int selectedId = -1;

        private void customerPage_Load(object sender, EventArgs e)
        {
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            try
            {
                SqlCommand cnn = new SqlCommand("SELECT * FROM [customer]", con);
                SqlDataAdapter da = new SqlDataAdapter(cnn);
                DataTable table = new DataTable();

                da.Fill(table);

                customerDataGridView.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving Customer data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void clearCustomerData()
        {
            selectedId = -1;
            txtboxContactNo.Text = "";
            txtboxName.Text = "";
            txtboxNIC.Text = "";
        }

        private void customerDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (customerDataGridView.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = customerDataGridView.SelectedRows[0];

                    // Converting and storing value of 1st row into "id" varible
                    int id = Convert.ToInt32(selectedRow.Cells["id"].Value);
                    selectedId = id;

                    // Update textboxes with values from the selected row
                    txtboxName.Text = selectedRow.Cells["name"].Value?.ToString();
                    txtboxNIC.Text = selectedRow.Cells["nic"].Value?.ToString();
                    txtboxContactNo.Text = selectedRow.Cells["Phone No"].Value?.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            clearCustomerData();
            LoadCustomerData();

        }

        private bool ValidateInputs()
        {


            if (string.IsNullOrWhiteSpace(txtboxNIC.Text) || string.IsNullOrWhiteSpace(txtboxName.Text) || string.IsNullOrWhiteSpace(txtboxContactNo.Text))
            {
                MessageBox.Show("Please fill blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validate numeric inputs
            else if (!applicationValidations.IsNumeric(txtboxContactNo.Text))
            {
                MessageBox.Show("Customer Contact No can only consist of Numerical characters", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedId > 0)
            {
                MessageBox.Show(
                    "Please refresh and enter data again.",   // message text
                    "Information",                            // caption (title of message box)
                    MessageBoxButtons.OK,                     // buttons
                    MessageBoxIcon.Information                // icon
                );
            }
            else
            {

                if (!ValidateInputs())
                {
                    return; // Exit method if validation fails
                }
                else
                {
                    try
                    {
                        con.Open();


                        SqlCommand cnn = new SqlCommand("INSERT INTO [customer] (name, nic, [Phone No]) VALUES (@name, @nic, @Phone_No)", con);

                        cnn.Parameters.AddWithValue("@name", txtboxName.Text);

                        cnn.Parameters.AddWithValue("@nic", txtboxNIC.Text);
                        cnn.Parameters.AddWithValue("@Phone_No", int.Parse(txtboxContactNo.Text));

                        int rowsAffected = cnn.ExecuteNonQuery();


                        //con.Close();

                        if (rowsAffected > 0)
                        {
                            // Query executed successfully
                            MessageBox.Show("Customer added successfully.");

                            clearCustomerData();
                        }
                        else
                        {
                            // No rows affected, query might not have executed successfully
                            MessageBox.Show("Error: Customer not added.");

                            clearCustomerData();

                            txtboxNIC.Focus();
                        }



                        LoadCustomerData();
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid input format. Please enter valid numeric values for Customer Contact No.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("An error occurred while adding customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId < 0)
            {
                MessageBox.Show("Please select a valid row.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtboxNIC.Focus();
            }
            else
            {
                try
                {
                    con.Open();

                    SqlCommand cnn = new SqlCommand($"DELETE FROM [customer] WHERE id = {selectedId}", con);

                    // Checks amount of rows affected by query
                    int rowsAffected = cnn.ExecuteNonQuery();


                    // IF ELSE block To show success or error messages and clear the textboxes
                    if (rowsAffected > 0)
                    {
                        // Query executed successfully
                        MessageBox.Show("Customer deleted successfully.");

                        clearCustomerData();
                    }
                    else
                    {
                        // No rows affected, query might not have executed successfully
                        MessageBox.Show("Error: Customer not deleted.");
                        clearCustomerData();
                    }
                    //con.Close();
                    LoadCustomerData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting Customer data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (selectedId < 0)
            {
                MessageBox.Show("Please select a customer to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                if (!ValidateInputs())
                {
                    return;
                }
                else
                {
                    try
                    {
                        con.Open();

                        string query = $"UPDATE customer SET name = @name, nic = @nic, [Phone No] = @Phone_No WHERE id = {selectedId}";
                        SqlCommand cmd = new SqlCommand(query, con);

                        // Parameters
                        cmd.Parameters.AddWithValue("@name", txtboxName.Text);
                        cmd.Parameters.AddWithValue("@nic", txtboxNIC.Text);
                        cmd.Parameters.AddWithValue("@Phone_No", int.Parse(txtboxContactNo.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        //con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clearCustomerData();
                        }
                        else
                        {
                            MessageBox.Show("Error: Customer not updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        // Refresh the grid
                        LoadCustomerData();
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid input format. Please enter valid numeric values for Customer Contact No.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("An error occurred while updating customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }


        }
    }
}
