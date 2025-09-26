namespace Pharmarcy_System
{
    partial class ExpensesHistory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.expenseHistoryDataGrid = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.expenseHistoryDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Bright", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label2.Location = new System.Drawing.Point(240, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(358, 41);
            this.label2.TabIndex = 28;
            this.label2.Text = "EXPENSE HISTORY";
            // 
            // expenseHistoryDataGrid
            // 
            this.expenseHistoryDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.expenseHistoryDataGrid.Location = new System.Drawing.Point(32, 141);
            this.expenseHistoryDataGrid.Name = "expenseHistoryDataGrid";
            this.expenseHistoryDataGrid.ReadOnly = true;
            this.expenseHistoryDataGrid.RowHeadersWidth = 62;
            this.expenseHistoryDataGrid.RowTemplate.Height = 28;
            this.expenseHistoryDataGrid.Size = new System.Drawing.Size(808, 396);
            this.expenseHistoryDataGrid.TabIndex = 29;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(674, 575);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(166, 56);
            this.btnBack.TabIndex = 35;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // ExpensesHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(879, 654);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.expenseHistoryDataGrid);
            this.Controls.Add(this.label2);
            this.Name = "ExpensesHistory";
            this.Text = "ExpensesHistory";
            this.Load += new System.EventHandler(this.ExpensesHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.expenseHistoryDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView expenseHistoryDataGrid;
        private System.Windows.Forms.Button btnBack;
    }
}