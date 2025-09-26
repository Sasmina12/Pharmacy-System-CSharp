using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pharmarcy_System
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void LoadPage(UserControl uc)
        {
            panelMainDisplay.Controls.Clear();
            uc.Dock = DockStyle.Fill;     // Fill the main panel
            panelMainDisplay.Controls.Add(uc);   // Add new page
            uc.BringToFront();
        }

        private void customer_Click(object sender, EventArgs e)
        {
            LoadPage(new customerPage());
        }

        private void supplier_Click(object sender, EventArgs e)
        {
            LoadPage(new suppliersPage());
        }

        private void inventory_click(object sender, EventArgs e)
        {
            LoadPage(new inventoryPage());
        }

        private void history_click(object sender, EventArgs e)
        {
            LoadPage(new historyPage());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            LoadPage(new SalesPage());
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
