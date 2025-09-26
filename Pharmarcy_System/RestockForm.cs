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
    public partial class RestockForm : Form
    {
        public RestockForm()
        {
            InitializeComponent();
        }

        readonly SqlConnection con = new SqlConnection(DatabaseConnection.connectionString);
        int supplierId = -1;
        int productId = -1;
        decimal unitPrice = 0;


        private void RestockForm_Load(object sender, EventArgs e)
        {
            LoadSuppliersToComboBox();
        }

        private void LoadSuppliersToComboBox()
        {
            try
            {
                string query = @"
                SELECT 
                    s.id AS SupplierId,
                    s.name AS SupplierName,
                    p.id AS ProductId,
                    p.name AS ProductName,
                    p.unitPrice AS UnitPrice
                FROM supplier s
                INNER JOIN product p ON s.productId = p.id";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Bind the DataTable to the ComboBox
                cmboxSupplierId.DataSource = dt;
                cmboxSupplierId.DisplayMember = "SupplierId";  // what is shown in dropdown
                cmboxSupplierId.ValueMember = "SupplierId";    // actual value
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Suppliers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool validateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtboxProductName.Text) || string.IsNullOrWhiteSpace(txtboxSupplierName.Text))
            {
                MessageBox.Show("Please fill blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (numericUpDownQty.Value <= 0)
            {
                MessageBox.Show("Please enter a Quantity ", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            } 
            else if (supplierId < 0 || productId < 0)
            {
                MessageBox.Show("Please select Supplier Id again ", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void cmboxSupplierId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmboxSupplierId.SelectedItem is DataRowView row)
            {
                supplierId = int.Parse(row["SupplierId"].ToString());
                productId = int.Parse(row["ProductId"].ToString());

                txtboxSupplierName.Text = row["SupplierName"].ToString();
                txtboxProductName.Text = row["ProductName"].ToString();
                numericUpDownQty.Value = 0;
                unitPrice = decimal.Parse(row["UnitPrice"].ToString());
                lblUnitPrice.Text = $"Rs. {unitPrice}";
                lblTotalAmount.Text = $"Rs. 0";
            }
        }


        private void numericUpDownQty_ValueChanged(object sender, EventArgs e)
        {
            decimal qty = numericUpDownQty.Value;
            decimal totalAmount = qty * unitPrice;
            lblTotalAmount.Text = $"Rs. {totalAmount}";
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (!validateInputs())
            {
                return;
            }
            else
            {
                int quantity = (int)numericUpDownQty.Value;
                decimal amount = decimal.Parse(lblTotalAmount.Text.Replace("Rs. ", ""));

                // insert expense in expense history table
                try
                {
                    con.Open();

                    SqlCommand cnn = new SqlCommand("INSERT INTO [expenseHistory] (supplierId, productId, [quantity], [amount], [date], [time]) VALUES (@supplierId, @productId, @quantity, @amount, @date, @time)", con);

                    cnn.Parameters.AddWithValue("@supplierId", supplierId);
                    cnn.Parameters.AddWithValue("@productId", productId);
                    cnn.Parameters.AddWithValue("@quantity", quantity);
                    cnn.Parameters.AddWithValue("@amount", amount);
                    cnn.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    cnn.Parameters.AddWithValue("@time", DateTime.Now.ToString("HH:mm:ss"));

                    int rowsAffected = cnn.ExecuteNonQuery();


                    //con.Close();

                    if (rowsAffected > 0)
                    {
                        // Query executed successfully
                        MessageBox.Show("Expense recorded successfully.");

                        numericUpDownQty.Value = 0;
                    }
                    else
                    {
                        // No rows affected, query might not have executed successfully
                        MessageBox.Show("Error: Expense not recorded.");

                        numericUpDownQty.Value = 0;

                        cmboxSupplierId.Focus();
                    }

                    LoadSuppliersToComboBox();
                }
                catch (FormatException)
                {
                    MessageBox.Show($"Invalid input format. Please enter valid numeric values for Quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("An error occurred while recording Expense: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    con.Close();
                }


                // Update Quantity in product table
                try
                {
                    con.Open();

                    string query = $"UPDATE product SET quantity = quantity - @quantity WHERE id = {productId}";
                    SqlCommand cmd = new SqlCommand(query, con);

                    // Parameters
                    cmd.Parameters.AddWithValue("@quantity", quantity);

                    int rowsAffected = cmd.ExecuteNonQuery();


                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Quantity updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Error: Quantity not updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Refresh the grid
                    LoadSuppliersToComboBox();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Invalid input format. Please enter integer values for Quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("An error occurred while updating quantity: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    amount = 1;
                    quantity = -1;
                    supplierId = -1;
                    productId = -1;
                    con.Close();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            numericUpDownQty.Value = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
