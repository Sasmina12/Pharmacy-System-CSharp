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
    public partial class SalesPage : UserControl
    {
        public SalesPage()
        {
            InitializeComponent();
        }

        readonly SqlConnection con = new SqlConnection(DatabaseConnection.connectionString);
        string productName = "";
        string customerName = "";
        int customerId = -1;
        int productId = -1;
        int quantity = -1;
        decimal unitPrice = -1;
        decimal subTotal = -1;
        decimal totalAmount = -1;


        private void SalesPage_Load(object sender, EventArgs e)
        {
            LoadProductNames();
            LoadCustomerNames();
            SetupCartGrid();
        }

        // Load products from DB into ComboBox
        private void LoadProductNames()
        {

            try
            {
                string query = "SELECT * FROM [product]";
                SqlDataAdapter daProducts = new SqlDataAdapter(query, con);
                DataTable dtProducts = new DataTable();
                daProducts.Fill(dtProducts);

                cmboxProductId.DataSource = dtProducts;
                cmboxProductId.DisplayMember = "name";
                cmboxProductId.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving Product data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Load products from DB into ComboBox
        private void LoadCustomerNames()
        {

            try
            {
                string query = "SELECT * FROM [customer]";
                SqlDataAdapter daCustomer = new SqlDataAdapter(query, con);
                DataTable dtCustomer = new DataTable();
                daCustomer.Fill(dtCustomer);

                cmboxCustomerId.DataSource = dtCustomer;
                cmboxCustomerId.DisplayMember = "name";
                cmboxCustomerId.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving Customer data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SetupCartGrid()
        {
            cartDataGridView.Columns.Clear();

            cartDataGridView.Columns.Add("ProductId", "Product ID");
            cartDataGridView.Columns.Add("ProductName", "Product Name");
            cartDataGridView.Columns.Add("UnitPrice", "Unit Price");
            cartDataGridView.Columns.Add("Quantity", "Quantity");
            cartDataGridView.Columns.Add("Subtotal", "Subtotal");
        }

        private void UpdateTotal()
        {
            totalAmount = 0;

            foreach (DataGridViewRow row in cartDataGridView.Rows)
            {
                if (row.IsNewRow) continue; // skip the blank row
                totalAmount += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }
            lblTotalAmount.Text = $"Total: {totalAmount:C}";
        }


        private void cmboxProductId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmboxProductId.SelectedItem is DataRowView row)
            {
                productId = int.Parse(row["id"].ToString());
                productName = row["name"].ToString();
                unitPrice = decimal.Parse(row["unitPrice"].ToString());
                numericUpDownQty.Value = 0;
            }
        }

        private void cmboxCustomerId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmboxCustomerId.SelectedItem is DataRowView row)
            {
                customerId = int.Parse(row["id"].ToString());
                customerName = row["name"].ToString();
            }
        }

        private void numericUpDownQty_ValueChanged(object sender, EventArgs e)
        {
            quantity = (int)numericUpDownQty.Value;

            decimal qty = numericUpDownQty.Value;
            subTotal = qty * unitPrice;
            lblSubTotal.Text = $"Rs. {subTotal}";
        }

        private void btnAddCart_Click(object sender, EventArgs e)
        {
            cartDataGridView.Rows.Add(productId, productName, unitPrice, quantity, subTotal);

            UpdateTotal();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (cartDataGridView.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in cartDataGridView.SelectedRows)
                {
                    if (!row.IsNewRow) // don’t touch the last blank row
                    {
                        cartDataGridView.Rows.Remove(row);
                    }
                }

                UpdateTotal(); // recalc after removal
            }
            else
            {
                MessageBox.Show("Please select a row to remove.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {

            con.Open();

            SqlTransaction sqlTran = con.BeginTransaction();

            try
            {
                // 1. Insert Transaction
                string insertTransaction = "INSERT INTO Sales (customerId, totalPrice, date, time) " +
                                           "OUTPUT INSERTED.salesId " +
                                           "VALUES (@customer_id, @total_price, @date, @time)";

                SqlCommand cmdTrans = new SqlCommand(insertTransaction, con, sqlTran);
                cmdTrans.Parameters.AddWithValue("@customer_id", customerId); // Or selected from ComboBox
                cmdTrans.Parameters.AddWithValue("@total_price", totalAmount);
                cmdTrans.Parameters.AddWithValue("@date", DateTime.Now.Date);
                cmdTrans.Parameters.AddWithValue("@time", DateTime.Now.TimeOfDay);

                int saleId = (int)cmdTrans.ExecuteScalar();

                // 2. Insert Transaction Details
                foreach (DataGridViewRow row in cartDataGridView.Rows)
                {

                    if (row.IsNewRow) continue; // 🔥 skip the blank row


                    string insertDetail = "INSERT INTO saleDetails (saleId, productId, quantity, unitPrice, subTotal) " +
                                          "VALUES (@salesId, @product_id, @quantity, @unit_price, @subtotal)";

                    SqlCommand cmdDetail = new SqlCommand(insertDetail, con, sqlTran);
                    cmdDetail.Parameters.AddWithValue("@salesId", saleId);
                    cmdDetail.Parameters.AddWithValue("@product_id", row.Cells["ProductId"].Value);
                    cmdDetail.Parameters.AddWithValue("@quantity", row.Cells["Quantity"].Value);
                    cmdDetail.Parameters.AddWithValue("@unit_price", row.Cells["UnitPrice"].Value);
                    cmdDetail.Parameters.AddWithValue("@subtotal", row.Cells["Subtotal"].Value);

                    cmdDetail.ExecuteNonQuery();

                    // 🔥 Reduce product stock
                    string updateStock = "UPDATE product " +
                                         "SET quantity = quantity - @quantity " +
                                         "WHERE id = @product_id";

                    SqlCommand cmdUpdate = new SqlCommand(updateStock, con, sqlTran);
                    cmdUpdate.Parameters.AddWithValue("@quantity", row.Cells["Quantity"].Value);
                    cmdUpdate.Parameters.AddWithValue("@product_id", row.Cells["ProductId"].Value);

                    cmdUpdate.ExecuteNonQuery();
                }

                sqlTran.Commit();
                MessageBox.Show("Sale recorded successfully!");
            }
            catch (Exception ex)
            {
                sqlTran.Rollback();
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                 productName = "";
                 customerId = -1;
                 productId = -1;
                 quantity = -1;
                 unitPrice = -1;
                 subTotal = -1;
                 totalAmount = -1;
                con.Close();

                numericUpDownQty.Value = 0;
                LoadProductNames();
                LoadCustomerNames();
                SetupCartGrid();
            }

        }
    }
}
