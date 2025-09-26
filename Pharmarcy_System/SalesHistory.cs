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
    public partial class SalesHistory : Form
    {
        public SalesHistory()
        {
            InitializeComponent();
        }

        readonly SqlConnection con = new SqlConnection(DatabaseConnection.connectionString);


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SalesHistory_Load(object sender, EventArgs e)
        {
            LoadSalesHistory();
        }

        private void LoadSalesHistory()
        {
            try
            {
                con.Open();
                    string query = @"SELECT s.salesId, c.name AS CustomerName, 
                                    s.totalPrice, s.date, s.time
                             FROM Sales s
                             INNER JOIN Customer c ON s.customerId = c.id
                             ORDER BY s.date DESC, s.time DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    salesHistoryDataGrid.DataSource = dt;
                }
            
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales history: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void salesHistoryDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (salesHistoryDataGrid.SelectedRows.Count > 0)
            {
                int saleId = Convert.ToInt32(salesHistoryDataGrid.SelectedRows[0].Cells["salesId"].Value);
                LoadSaleDetails(saleId);
            }
        }

        private void LoadSaleDetails(int saleId)
        {
            try
            {
                con.Open();
                    string query = @"SELECT sd.productId, p.name AS ProductName, 
                                    sd.quantity, sd.unitPrice, sd.subTotal
                             FROM saleDetails sd
                             INNER JOIN product p ON sd.productId = p.id
                             WHERE sd.saleId = @saleId";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@saleId", saleId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    salesHistoryDataGrid.DataSource = dt;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sale details: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadSalesHistory();
        }
    }
}
