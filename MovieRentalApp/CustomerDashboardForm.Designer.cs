namespace MovieRentalApp
{
    partial class CustomerDashboardForm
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
            dgvSearchResult = new DataGridView();
            cboGenre = new ComboBox();
            txtTitle = new TextBox();
            txtActor = new TextBox();
            btnFilter = new Button();
            labelWelcome = new Label();
            btnRent = new Button();
            btnViewRentals = new Button();
            btnExpire = new Button();
            btnViewBalance = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSearchResult).BeginInit();
            SuspendLayout();
            // 
            // dgvSearchResult
            // 
            dgvSearchResult.AllowUserToAddRows = false;
            dgvSearchResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSearchResult.Location = new Point(12, 140);
            dgvSearchResult.MultiSelect = false;
            dgvSearchResult.Name = "dgvSearchResult";
            dgvSearchResult.ReadOnly = true;
            dgvSearchResult.RowHeadersWidth = 51;
            dgvSearchResult.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSearchResult.Size = new Size(746, 373);
            dgvSearchResult.TabIndex = 0;
            // 
            // cboGenre
            // 
            cboGenre.FormattingEnabled = true;
            cboGenre.Items.AddRange(new object[] { "Action", "Comedy", "Drama", "Foreign" });
            cboGenre.Location = new Point(12, 87);
            cboGenre.Name = "cboGenre";
            cboGenre.Size = new Size(151, 28);
            cboGenre.TabIndex = 1;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(169, 87);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Title";
            txtTitle.Size = new Size(295, 27);
            txtTitle.TabIndex = 2;
            // 
            // txtActor
            // 
            txtActor.Location = new Point(470, 86);
            txtActor.Name = "txtActor";
            txtActor.PlaceholderText = "Actor";
            txtActor.Size = new Size(188, 27);
            txtActor.TabIndex = 3;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(664, 85);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(94, 29);
            btnFilter.TabIndex = 4;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Location = new Point(12, 33);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(71, 20);
            labelWelcome.TabIndex = 5;
            labelWelcome.Text = "Welcome";
            // 
            // btnRent
            // 
            btnRent.Location = new Point(793, 385);
            btnRent.Name = "btnRent";
            btnRent.Size = new Size(181, 71);
            btnRent.TabIndex = 6;
            btnRent.Text = "Rent Selected Movie";
            btnRent.UseVisualStyleBackColor = true;
            btnRent.Click += btnRent_Click;
            // 
            // btnViewRentals
            // 
            btnViewRentals.Location = new Point(796, 290);
            btnViewRentals.Name = "btnViewRentals";
            btnViewRentals.Size = new Size(78, 80);
            btnViewRentals.TabIndex = 7;
            btnViewRentals.Text = "View Rentals";
            btnViewRentals.UseVisualStyleBackColor = true;
            btnViewRentals.Click += btnViewRentals_Click;
            // 
            // btnExpire
            // 
            btnExpire.Location = new Point(880, 290);
            btnExpire.Name = "btnExpire";
            btnExpire.Size = new Size(94, 80);
            btnExpire.TabIndex = 8;
            btnExpire.Text = "Expire Selected Movies";
            btnExpire.UseVisualStyleBackColor = true;
            btnExpire.Click += btnExpire_Click;
            // 
            // btnViewBalance
            // 
            btnViewBalance.Location = new Point(796, 473);
            btnViewBalance.Name = "btnViewBalance";
            btnViewBalance.Size = new Size(178, 29);
            btnViewBalance.TabIndex = 9;
            btnViewBalance.Text = "View Balance";
            btnViewBalance.UseVisualStyleBackColor = true;
            btnViewBalance.Click += btnViewBalance_Click;
            // 
            // CustomerDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 547);
            Controls.Add(btnViewBalance);
            Controls.Add(btnExpire);
            Controls.Add(btnViewRentals);
            Controls.Add(btnRent);
            Controls.Add(labelWelcome);
            Controls.Add(btnFilter);
            Controls.Add(txtActor);
            Controls.Add(txtTitle);
            Controls.Add(cboGenre);
            Controls.Add(dgvSearchResult);
            Name = "CustomerDashboardForm";
            Text = "CustomerDashboardForm";
            ((System.ComponentModel.ISupportInitialize)dgvSearchResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSearchResult;
        private ComboBox cboGenre;
        private TextBox txtTitle;
        private TextBox txtActor;
        private Button btnFilter;
        private Label labelWelcome;
        private Button btnRent;
        private Button btnViewRentals;
        private Button btnExpire;
        private Button btnViewBalance;
    }
}