namespace Pharmarcy_System
{
    partial class inventoryPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtboxProductName = new System.Windows.Forms.TextBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtboxQty = new System.Windows.Forms.TextBox();
            this.txtboxUnitPrice = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.inventoryDataGridView = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // txtboxProductName
            // 
            this.txtboxProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtboxProductName.Location = new System.Drawing.Point(170, 113);
            this.txtboxProductName.Name = "txtboxProductName";
            this.txtboxProductName.Size = new System.Drawing.Size(408, 30);
            this.txtboxProductName.TabIndex = 40;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblProduct.Location = new System.Drawing.Point(40, 118);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(90, 25);
            this.lblProduct.TabIndex = 39;
            this.lblProduct.Text = "Product: ";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(730, 234);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 56);
            this.btnRefresh.TabIndex = 38;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtboxQty
            // 
            this.txtboxQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtboxQty.Location = new System.Drawing.Point(170, 245);
            this.txtboxQty.Name = "txtboxQty";
            this.txtboxQty.Size = new System.Drawing.Size(408, 30);
            this.txtboxQty.TabIndex = 37;
            // 
            // txtboxUnitPrice
            // 
            this.txtboxUnitPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtboxUnitPrice.Location = new System.Drawing.Point(170, 181);
            this.txtboxUnitPrice.Name = "txtboxUnitPrice";
            this.txtboxUnitPrice.Size = new System.Drawing.Size(408, 30);
            this.txtboxUnitPrice.TabIndex = 36;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(478, 610);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 56);
            this.btnAdd.TabIndex = 34;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(607, 610);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 56);
            this.btnUpdate.TabIndex = 33;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(730, 610);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 56);
            this.btnDelete.TabIndex = 32;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblQty.Location = new System.Drawing.Point(40, 251);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(96, 25);
            this.lblQty.TabIndex = 31;
            this.lblQty.Text = "Quantity: ";
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblUnitPrice.Location = new System.Drawing.Point(40, 184);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(106, 25);
            this.lblUnitPrice.TabIndex = 29;
            this.lblUnitPrice.Text = "Unit Price: ";
            // 
            // inventoryDataGridView
            // 
            this.inventoryDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.inventoryDataGridView.Location = new System.Drawing.Point(45, 312);
            this.inventoryDataGridView.Name = "inventoryDataGridView";
            this.inventoryDataGridView.ReadOnly = true;
            this.inventoryDataGridView.RowHeadersWidth = 62;
            this.inventoryDataGridView.RowTemplate.Height = 28;
            this.inventoryDataGridView.Size = new System.Drawing.Size(795, 280);
            this.inventoryDataGridView.TabIndex = 28;
            this.inventoryDataGridView.SelectionChanged += new System.EventHandler(this.customerDataGridView_SelectionChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Bright", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label2.Location = new System.Drawing.Point(336, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(242, 41);
            this.label2.TabIndex = 27;
            this.label2.Text = "INVENTORY";
            // 
            // inventoryPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.Controls.Add(this.txtboxProductName);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.txtboxQty);
            this.Controls.Add(this.txtboxUnitPrice);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.lblUnitPrice);
            this.Controls.Add(this.inventoryDataGridView);
            this.Controls.Add(this.label2);
            this.Name = "inventoryPage";
            this.Size = new System.Drawing.Size(901, 710);
            this.Load += new System.EventHandler(this.suppliersPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtboxProductName;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtboxQty;
        private System.Windows.Forms.TextBox txtboxUnitPrice;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.DataGridView inventoryDataGridView;
        private System.Windows.Forms.Label label2;
    }
}
