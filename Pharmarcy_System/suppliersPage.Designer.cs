namespace Pharmarcy_System
{
    partial class suppliersPage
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
            this.label2 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtboxContactNo = new System.Windows.Forms.TextBox();
            this.txtboxName = new System.Windows.Forms.TextBox();
            this.txtboxNIC = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblContactNo = new System.Windows.Forms.Label();
            this.lblNIC = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.supplierDataGridView = new System.Windows.Forms.DataGridView();
            this.txtboxProductId = new System.Windows.Forms.TextBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.btnRestock = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.supplierDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Bright", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label2.Location = new System.Drawing.Point(321, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 41);
            this.label2.TabIndex = 1;
            this.label2.Text = "SUPPLIERS";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(734, 237);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 56);
            this.btnRefresh.TabIndex = 23;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtboxContactNo
            // 
            this.txtboxContactNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtboxContactNo.Location = new System.Drawing.Point(174, 262);
            this.txtboxContactNo.Name = "txtboxContactNo";
            this.txtboxContactNo.Size = new System.Drawing.Size(408, 30);
            this.txtboxContactNo.TabIndex = 22;
            // 
            // txtboxName
            // 
            this.txtboxName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtboxName.Location = new System.Drawing.Point(174, 155);
            this.txtboxName.Name = "txtboxName";
            this.txtboxName.Size = new System.Drawing.Size(408, 30);
            this.txtboxName.TabIndex = 21;
            // 
            // txtboxNIC
            // 
            this.txtboxNIC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtboxNIC.Location = new System.Drawing.Point(174, 103);
            this.txtboxNIC.Name = "txtboxNIC";
            this.txtboxNIC.Size = new System.Drawing.Size(408, 30);
            this.txtboxNIC.TabIndex = 20;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(482, 613);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 56);
            this.btnAdd.TabIndex = 19;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(611, 613);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 56);
            this.btnUpdate.TabIndex = 18;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(734, 613);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 56);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblContactNo
            // 
            this.lblContactNo.AutoSize = true;
            this.lblContactNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblContactNo.Location = new System.Drawing.Point(44, 268);
            this.lblContactNo.Name = "lblContactNo";
            this.lblContactNo.Size = new System.Drawing.Size(121, 25);
            this.lblContactNo.TabIndex = 16;
            this.lblContactNo.Text = "Contact No: ";
            // 
            // lblNIC
            // 
            this.lblNIC.AutoSize = true;
            this.lblNIC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblNIC.Location = new System.Drawing.Point(44, 106);
            this.lblNIC.Name = "lblNIC";
            this.lblNIC.Size = new System.Drawing.Size(57, 25);
            this.lblNIC.TabIndex = 15;
            this.lblNIC.Text = "NIC: ";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblName.Location = new System.Drawing.Point(44, 158);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(75, 25);
            this.lblName.TabIndex = 14;
            this.lblName.Text = "Name: ";
            // 
            // supplierDataGridView
            // 
            this.supplierDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.supplierDataGridView.Location = new System.Drawing.Point(49, 315);
            this.supplierDataGridView.Name = "supplierDataGridView";
            this.supplierDataGridView.ReadOnly = true;
            this.supplierDataGridView.RowHeadersWidth = 62;
            this.supplierDataGridView.RowTemplate.Height = 28;
            this.supplierDataGridView.Size = new System.Drawing.Size(795, 280);
            this.supplierDataGridView.TabIndex = 13;
            this.supplierDataGridView.SelectionChanged += new System.EventHandler(this.supplierDataGridView_SelectionChanged);
            // 
            // txtboxProductId
            // 
            this.txtboxProductId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtboxProductId.Location = new System.Drawing.Point(174, 211);
            this.txtboxProductId.Name = "txtboxProductId";
            this.txtboxProductId.Size = new System.Drawing.Size(408, 30);
            this.txtboxProductId.TabIndex = 25;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblProduct.Location = new System.Drawing.Point(44, 216);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(90, 25);
            this.lblProduct.TabIndex = 24;
            this.lblProduct.Text = "Product: ";
            // 
            // btnRestock
            // 
            this.btnRestock.Location = new System.Drawing.Point(734, 144);
            this.btnRestock.Name = "btnRestock";
            this.btnRestock.Size = new System.Drawing.Size(110, 56);
            this.btnRestock.TabIndex = 26;
            this.btnRestock.Text = "Restock";
            this.btnRestock.UseVisualStyleBackColor = true;
            this.btnRestock.Click += new System.EventHandler(this.btnRestock_Click);
            // 
            // suppliersPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.Controls.Add(this.btnRestock);
            this.Controls.Add(this.txtboxProductId);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.txtboxContactNo);
            this.Controls.Add(this.txtboxName);
            this.Controls.Add(this.txtboxNIC);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblContactNo);
            this.Controls.Add(this.lblNIC);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.supplierDataGridView);
            this.Controls.Add(this.label2);
            this.Name = "suppliersPage";
            this.Size = new System.Drawing.Size(901, 710);
            this.Load += new System.EventHandler(this.suppliersPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.supplierDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtboxContactNo;
        private System.Windows.Forms.TextBox txtboxName;
        private System.Windows.Forms.TextBox txtboxNIC;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblContactNo;
        private System.Windows.Forms.Label lblNIC;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.DataGridView supplierDataGridView;
        private System.Windows.Forms.TextBox txtboxProductId;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Button btnRestock;
    }
}
