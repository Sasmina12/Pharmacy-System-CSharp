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
    public partial class historyPage : UserControl
    {
        public historyPage()
        {
            InitializeComponent();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            using (SalesHistory salesHistory = new SalesHistory())
            {
                salesHistory.ShowDialog();  // Opens the form modally
            }
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            using (ExpensesHistory expensesHistory = new ExpensesHistory())
            {
                expensesHistory.ShowDialog();  // Opens the form modally
            }
        }
    }
}
