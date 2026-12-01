namespace MovieRentalApp
{
    partial class ViewBalanceForm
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
            dgvViewRentals = new DataGridView();
            labelBalance = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvViewRentals).BeginInit();
            SuspendLayout();
            // 
            // dgvViewRentals
            // 
            dgvViewRentals.AllowUserToAddRows = false;
            dgvViewRentals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvViewRentals.Location = new Point(51, 51);
            dgvViewRentals.MultiSelect = false;
            dgvViewRentals.Name = "dgvViewRentals";
            dgvViewRentals.ReadOnly = true;
            dgvViewRentals.RowHeadersWidth = 51;
            dgvViewRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvViewRentals.Size = new Size(664, 277);
            dgvViewRentals.TabIndex = 0;
            // 
            // labelBalance
            // 
            labelBalance.AutoSize = true;
            labelBalance.Location = new Point(51, 355);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(44, 20);
            labelBalance.TabIndex = 2;
            labelBalance.Text = "$0.00";
            // 
            // ViewBalanceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelBalance);
            Controls.Add(dgvViewRentals);
            Name = "ViewBalanceForm";
            Text = "ViewBalanceForm";
            Load += ViewBalanceForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvViewRentals).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvViewRentals;
        private Label labelBalance;
    }
}