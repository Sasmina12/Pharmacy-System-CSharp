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
    public partial class suppliersPage : UserControl
    {
        public suppliersPage()
        {
            InitializeComponent();
        }

        readonly SqlConnection con = new SqlConnection(DatabaseConnection.connectionString);
        int selectedId = -1;

        private void suppliersPage_Load(object sender, EventArgs e)
        {
            LoadSupplierData();
        }

        private void LoadSupplierData()
        {
            try
            {
                string query = @"
                    SELECT 
                        s.id AS SupplierID,
                        s.name AS SupplierName,
                        s.nic AS NIC,
                        s.contactNo AS ContactNumber,
                        p.id AS ProductId,
                        p.name AS ProductName
                    FROM supplier s
                    INNER JOIN product p ON s.productId = p.id";

                SqlCommand cnn = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cnn);
                DataTable table = new DataTable();

                da.Fill(table);

                supplierDataGridView.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving Supplier data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void clearSupplierData()
        {
            selectedId = -1;
            txtboxContactNo.Text = "";
            txtboxName.Text = "";
            txtboxNIC.Text = "";
            txtboxProductId.Text = "";
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtboxNIC.Text) || string.IsNullOrWhiteSpace(txtboxName.Text) || string.IsNullOrWhiteSpace(txtboxContactNo.Text) || string.IsNullOrWhiteSpace(txtboxProductId.Text))
            {
                MessageBox.Show("Please fill blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validate numeric inputs
            else if (!applicationValidations.IsNumeric(txtboxContactNo.Text) || !applicationValidations.IsNumeric(txtboxProductId.Text))
            {
                MessageBox.Show("Supplier Contact No and Product Id can only consist of Numerical characters", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void supplierDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (supplierDataGridView.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = supplierDataGridView.SelectedRows[0];

                    // Converting and storing value of 1st row into "id" varible
                    int id = Convert.ToInt32(selectedRow.Cells["SupplierID"].Value);
                    selectedId = id;

                    // Update textboxes with values from the selected row
                    txtboxName.Text = selectedRow.Cells["SupplierName"].Value?.ToString();
                    txtboxNIC.Text = selectedRow.Cells["NIC"].Value?.ToString();
                    txtboxContactNo.Text = selectedRow.Cells["ContactNumber"].Value?.ToString();
                    txtboxProductId.Text = selectedRow.Cells["ProductId"].Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            clearSupplierData();
            LoadSupplierData();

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


                        SqlCommand cnn = new SqlCommand("INSERT INTO [supplier] (name, nic, [contactNo], [productId]) VALUES (@name, @nic, @contactNo, @prductId)", con);

                        cnn.Parameters.AddWithValue("@name", txtboxName.Text);

                        cnn.Parameters.AddWithValue("@nic", txtboxNIC.Text);
                        cnn.Parameters.AddWithValue("@contactNo", int.Parse(txtboxContactNo.Text));
                        cnn.Parameters.AddWithValue("@prductId", int.Parse(txtboxProductId.Text));

                        int rowsAffected = cnn.ExecuteNonQuery();


                        //con.Close();

                        if (rowsAffected > 0)
                        {
                            // Query executed successfully
                            MessageBox.Show("Supplier added successfully.");

                            clearSupplierData();
                        }
                        else
                        {
                            // No rows affected, query might not have executed successfully
                            MessageBox.Show("Error: Supplier not added.");

                            clearSupplierData();

                            txtboxNIC.Focus();
                        }

                        LoadSupplierData();
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid input format. Please enter valid numeric values for Supplier Contact No and Product Id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("An error occurred while adding supplier: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                    SqlCommand cnn = new SqlCommand($"DELETE FROM [supplier] WHERE id = {selectedId}", con);

                    // Checks amount of rows affected by query
                    int rowsAffected = cnn.ExecuteNonQuery();


                    // IF ELSE block To show success or error messages and clear the textboxes
                    if (rowsAffected > 0)
                    {
                        // Query executed successfully
                        MessageBox.Show("Supplier deleted successfully.");

                        clearSupplierData();
                    }
                    else
                    {
                        // No rows affected, query might not have executed successfully
                        MessageBox.Show("Error: Supplier not deleted.");
                        clearSupplierData();
                    }
                    //con.Close();
                    LoadSupplierData();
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
                MessageBox.Show("Please select a supplier to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                        string query = $"UPDATE supplier SET name = @name, productId = @productId, [contactNo] = @contactNo , [productId] = @productId WHERE id = {selectedId}";
                        SqlCommand cmd = new SqlCommand(query, con);

                        // Parameters
                        cmd.Parameters.AddWithValue("@name", txtboxName.Text);
                        cmd.Parameters.AddWithValue("@nic", txtboxNIC.Text);
                        cmd.Parameters.AddWithValue("@contactNo", int.Parse(txtboxContactNo.Text));
                        cmd.Parameters.AddWithValue("@productId", int.Parse(txtboxProductId.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();


                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Supplier updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clearSupplierData();
                        }
                        else
                        {
                            MessageBox.Show("Error: Supplier not updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        // Refresh the grid
                        LoadSupplierData();
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid input format. Please enter valid numeric values for Supplier Contact No and Product Id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("An error occurred while updating supplier: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }


        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            using (RestockForm restockForm = new RestockForm())
            {
                restockForm.ShowDialog();  // Opens the form modally
            }
            //RestockForm restockForm = new RestockForm();
            //restockForm.Show();

        }
    }
}
