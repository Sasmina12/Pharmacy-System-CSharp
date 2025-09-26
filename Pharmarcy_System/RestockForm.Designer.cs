namespace Pharmarcy_System
{
    partial class RestockForm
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
            this.txtboxProductName = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtboxSupplierName = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblSupplierId = new System.Windows.Forms.Label();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnUpdateStock = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblAmount = new System.Windows.Forms.Label();
            this.cmboxSupplierId = new System.Windows.Forms.ComboBox();
            this.numericUpDownQty = new System.Windows.Forms.NumericUpDown();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQty)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Bright", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label2.Location = new System.Drawing.Point(329, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 41);
            this.label2.TabIndex = 2;
            this.label2.Text = "RESTOCK";
            // 
            // txtboxProductName
            // 
            this.txtboxProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtboxProductName.Location = new System.Drawing.Point(262, 235);
            this.txtboxProductName.Name = "txtboxProductName";
            this.txtboxProductName.ReadOnly = true;
            this.txtboxProductName.Size = new System.Drawing.Size(408, 35);
            this.txtboxProductName.TabIndex = 33;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblProductName.Location = new System.Drawing.Point(50, 242);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(179, 29);
            this.lblProductName.TabIndex = 32;
            this.lblProductName.Text = "Product Name: ";
            // 
            // txtboxSupplierName
            // 
            this.txtboxSupplierName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtboxSupplierName.Location = new System.Drawing.Point(262, 179);
            this.txtboxSupplierName.Name = "txtboxSupplierName";
            this.txtboxSupplierName.ReadOnly = true;
            this.txtboxSupplierName.Size = new System.Drawing.Size(408, 35);
            this.txtboxSupplierName.TabIndex = 30;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblQty.Location = new System.Drawing.Point(50, 294);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(112, 29);
            this.lblQty.TabIndex = 28;
            this.lblQty.Text = "Quantity: ";
            // 
            // lblSupplierId
            // 
            this.lblSupplierId.AutoSize = true;
            this.lblSupplierId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblSupplierId.Location = new System.Drawing.Point(50, 132);
            this.lblSupplierId.Name = "lblSupplierId";
            this.lblSupplierId.Size = new System.Drawing.Size(136, 29);
            this.lblSupplierId.TabIndex = 27;
            this.lblSupplierId.Text = "Supplier Id:";
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblSupplierName.Location = new System.Drawing.Point(50, 184);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(187, 29);
            this.lblSupplierName.TabIndex = 26;
            this.lblSupplierName.Text = "Supplier Name: ";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(492, 541);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 56);
            this.btnClear.TabIndex = 35;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnUpdateStock
            // 
            this.btnUpdateStock.Location = new System.Drawing.Point(689, 541);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new System.Drawing.Size(142, 56);
            this.btnUpdateStock.TabIndex = 34;
            this.btnUpdateStock.Text = "Update Stock";
            this.btnUpdateStock.UseVisualStyleBackColor = true;
            this.btnUpdateStock.Click += new System.EventHandler(this.btnUpdateStock_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(46, 541);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(110, 56);
            this.btnBack.TabIndex = 36;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblAmount.Location = new System.Drawing.Point(50, 423);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(167, 29);
            this.lblAmount.TabIndex = 37;
            this.lblAmount.Text = "Total Amount: ";
            // 
            // cmboxSupplierId
            // 
            this.cmboxSupplierId.FormattingEnabled = true;
            this.cmboxSupplierId.Location = new System.Drawing.Point(262, 121);
            this.cmboxSupplierId.Name = "cmboxSupplierId";
            this.cmboxSupplierId.Size = new System.Drawing.Size(408, 28);
            this.cmboxSupplierId.TabIndex = 39;
            this.cmboxSupplierId.SelectedIndexChanged += new System.EventHandler(this.cmboxSupplierId_SelectedIndexChanged);
            // 
            // numericUpDownQty
            // 
            this.numericUpDownQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.numericUpDownQty.Location = new System.Drawing.Point(262, 294);
            this.numericUpDownQty.Name = "numericUpDownQty";
            this.numericUpDownQty.Size = new System.Drawing.Size(408, 35);
            this.numericUpDownQty.TabIndex = 40;
            this.numericUpDownQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownQty.ValueChanged += new System.EventHandler(this.numericUpDownQty_ValueChanged);
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(257, 423);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(54, 29);
            this.lblTotalAmount.TabIndex = 41;
            this.lblTotalAmount.Text = "Rs. ";
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnitPrice.Location = new System.Drawing.Point(257, 363);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(54, 29);
            this.lblUnitPrice.TabIndex = 43;
            this.lblUnitPrice.Text = "Rs. ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label3.Location = new System.Drawing.Point(50, 363);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 29);
            this.label3.TabIndex = 42;
            this.label3.Text = "Unit Price: ";
            // 
            // RestockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(879, 654);
            this.Controls.Add(this.lblUnitPrice);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTotalAmount);
            this.Controls.Add(this.numericUpDownQty);
            this.Controls.Add(this.cmboxSupplierId);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnUpdateStock);
            this.Controls.Add(this.txtboxProductName);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.txtboxSupplierName);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.lblSupplierId);
            this.Controls.Add(this.lblSupplierName);
            this.Controls.Add(this.label2);
            this.Name = "RestockForm";
            this.Text = "RestockForm";
            this.Load += new System.EventHandler(this.RestockForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtboxProductName;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtboxSupplierName;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Label lblSupplierId;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnUpdateStock;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.ComboBox cmboxSupplierId;
        private System.Windows.Forms.NumericUpDown numericUpDownQty;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.Label label3;
    }
}