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
    public partial class ExpensesHistory : Form
    {
        public ExpensesHistory()
        {
            InitializeComponent();
        }

        readonly SqlConnection con = new SqlConnection(DatabaseConnection.connectionString);

        private void ExpensesHistory_Load(object sender, EventArgs e)
        {
            LoadExpenseHistory();
        }

        private void LoadExpenseHistory()
        {
            try
            {
                string query = @"
                    SELECT 
                        eh.expenseId AS ExpenseId,
                        s.name AS SupplierName,
                        p.name AS ProductName,
                        eh.quantity AS Quantity,
                        eh.amount AS Amount,
                        eh.date AS Date,
                        eh.time AS Time

                    FROM expenseHistory eh
                    INNER JOIN supplier s ON eh.supplierId = s.id
                    INNER JOIN product p ON eh.productId = p.id";

                SqlCommand cnn = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cnn);
                DataTable table = new DataTable();

                da.Fill(table);

                expenseHistoryDataGrid.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving Expense data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
