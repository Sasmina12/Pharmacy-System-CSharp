using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pharmarcy_System
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtBoxUsername.Text == "admin" && txtBoxPassword.Text == "adminPass")
            {
                DashBoard form1 = new DashBoard();
                form1.Show();
                this.Hide();
                
            }
            else
            {
                // Show popup
                    MessageBox.Show("Invalid, please try again",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // Reset input fields
                txtBoxUsername.Clear();   // clears the textbox
                txtBoxPassword.Clear();   // clears the textbox
                txtBoxUsername.Focus();   // sets the cursor back to it
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBoxUsername.Text = "";
            txtBoxPassword.Text = "";

        }
    }
}
