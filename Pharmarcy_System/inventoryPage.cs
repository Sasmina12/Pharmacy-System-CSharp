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

namespace Pharmarcy_System
{
    public partial class inventoryPage : UserControl
    {
        public inventoryPage()
        {
            InitializeComponent();
        }

        readonly SqlConnection con = new SqlConnection(DatabaseConnection.connectionString);
        int selectedId = -1;

        private void suppliersPage_Load(object sender, EventArgs e)
        {
            LoadInventoryData();
        }

        private void LoadInventoryData()
        {
            try
            {
                SqlCommand cnn = new SqlCommand("SELECT * FROM [product]", con);
                SqlDataAdapter da = new SqlDataAdapter(cnn);
                DataTable table = new DataTable();

                da.Fill(table);

                inventoryDataGridView.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving Product data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void clearInventoryData()
        {
            selectedId = -1;
            txtboxProductName.Text = "";
            txtboxQty.Text = "";
            txtboxUnitPrice.Text = "";
        }

        private bool ValidateInputs()
        {


            if (string.IsNullOrWhiteSpace(txtboxUnitPrice.Text) || string.IsNullOrWhiteSpace(txtboxQty.Text) || string.IsNullOrWhiteSpace(txtboxProductName.Text))
            {
                MessageBox.Show("Please fill blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validate numeric inputs
            else if (!applicationValidations.IsNumeric(txtboxQty.Text) || !applicationValidations.IsNumeric(txtboxUnitPrice.Text))
            {
                MessageBox.Show("Quantity and Unit Price can only consist of Numerical characters", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void customerDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (inventoryDataGridView.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = inventoryDataGridView.SelectedRows[0];

                    // Converting and storing value of 1st row into "id" varible
                    int id = Convert.ToInt32(selectedRow.Cells["id"].Value);
                    selectedId = id;

                    // Update textboxes with values from the selected row
                    txtboxProductName.Text = selectedRow.Cells["name"].Value?.ToString();
                    //txtboxQty.Text = string.Format("{0:0.00}", selectedRow.Cells["unitPrice"].Value);
                    txtboxUnitPrice.Text = selectedRow.Cells["unitPrice"].Value?.ToString();
                    txtboxQty.Text = selectedRow.Cells["quantity"].Value?.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            clearInventoryData();
            LoadInventoryData();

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


                        SqlCommand cnn = new SqlCommand("INSERT INTO [product] (name, unitPrice, [quantity]) VALUES (@name, @unitPrice, @qty)", con);

                        cnn.Parameters.AddWithValue("@name", txtboxProductName.Text);

                        cnn.Parameters.AddWithValue("@unitPrice", decimal.Parse( txtboxUnitPrice.Text));
                        cnn.Parameters.AddWithValue("@qty", int.Parse(txtboxQty.Text));

                        int rowsAffected = cnn.ExecuteNonQuery();


                        //con.Close();

                        if (rowsAffected > 0)
                        {
                            // Query executed successfully
                            MessageBox.Show("Product added successfully.");

                            clearInventoryData();
                        }
                        else
                        {
                            // No rows affected, query might not have executed successfully
                            MessageBox.Show("Error: Product not added.");

                            clearInventoryData();

                            txtboxProductName.Focus();
                        }



                        LoadInventoryData();
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid input format. Please enter valid numeric values for Quantity and Unit Price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("An error occurred while adding product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (selectedId < 0)
            {
                MessageBox.Show("Please select a Product to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                        string query = $"UPDATE product SET name = @name, unitPrice = @unitPrice, [quantity] = @qty WHERE id = {selectedId}";
                        SqlCommand cmd = new SqlCommand(query, con);

                        // Parameters
                        cmd.Parameters.AddWithValue("@name", txtboxProductName.Text);
                        cmd.Parameters.AddWithValue("@unitPrice", decimal.Parse(txtboxUnitPrice.Text));
                        cmd.Parameters.AddWithValue("@qty", int.Parse(txtboxQty.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        //con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clearInventoryData();
                        }
                        else
                        {
                            MessageBox.Show("Error: Product not updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        // Refresh the grid
                        LoadInventoryData();
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid input format. Please enter valid numeric values for Qantity and Unit Price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("An error occurred while updating product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                txtboxProductName.Focus();
            }
            else
            {
                try
                {
                    con.Open();

                    SqlCommand cnn = new SqlCommand($"DELETE FROM [product] WHERE id = {selectedId}", con);

                    // Checks amount of rows affected by query
                    int rowsAffected = cnn.ExecuteNonQuery();


                    // IF ELSE block To show success or error messages and clear the textboxes
                    if (rowsAffected > 0)
                    {
                        // Query executed successfully
                        MessageBox.Show("Product deleted successfully.");

                        clearInventoryData();
                    }
                    else
                    {
                        // No rows affected, query might not have executed successfully
                        MessageBox.Show("Error: Product not deleted.");
                        clearInventoryData();
                    }
                    //con.Close();
                    LoadInventoryData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting Product data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    con.Close();
                }
            }
        }

    }
}
