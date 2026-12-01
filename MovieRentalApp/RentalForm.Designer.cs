namespace MovieRentalApp
{
    partial class RentalForm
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
            txtName = new TextBox();
            txtId = new TextBox();
            btnSearch = new Button();
            dgvResults = new DataGridView();
            btnDisable = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(45, 49);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Customer Name";
            txtName.Size = new Size(163, 27);
            txtName.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Location = new Point(214, 49);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "Customer ID";
            txtId.Size = new Size(163, 27);
            txtId.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(479, 49);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(43, 97);
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersWidth = 51;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(530, 170);
            dgvResults.TabIndex = 3;
            // 
            // btnDisable
            // 
            btnDisable.Location = new Point(421, 293);
            btnDisable.Name = "btnDisable";
            btnDisable.Size = new Size(152, 29);
            btnDisable.TabIndex = 4;
            btnDisable.Text = "Disable Account";
            btnDisable.UseVisualStyleBackColor = true;
            btnDisable.Click += btnDisable_Click;
            // 
            // RentalForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 360);
            Controls.Add(btnDisable);
            Controls.Add(dgvResults);
            Controls.Add(btnSearch);
            Controls.Add(txtId);
            Controls.Add(txtName);
            Margin = new Padding(2);
            Name = "RentalForm";
            Text = "Rental";
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtId;
        private Button btnSearch;
        private DataGridView dgvResults;
        private Button btnDisable;
    }
}