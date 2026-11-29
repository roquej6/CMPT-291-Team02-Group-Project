namespace MovieRentalApp
{
    partial class MovieActorForm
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
            cmbMovies = new ComboBox();
            cmbActors = new ComboBox();
            btnLinkActor = new Button();
            btnRemoveActor = new Button();
            dgvActors = new DataGridView();
            lblStatus = new Label();
            lblHeading = new Label();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvActors).BeginInit();
            SuspendLayout();
            // 
            // cmbMovies
            // 
            cmbMovies.Font = new Font("Segoe UI", 10F);
            cmbMovies.FormattingEnabled = true;
            cmbMovies.Location = new Point(234, 90);
            cmbMovies.Margin = new Padding(5);
            cmbMovies.Name = "cmbMovies";
            cmbMovies.Size = new Size(321, 36);
            cmbMovies.TabIndex = 0;
            cmbMovies.SelectedIndexChanged += cmbMovies_SelectedIndexChanged;
            // 
            // cmbActors
            // 
            cmbActors.Font = new Font("Segoe UI", 10F);
            cmbActors.FormattingEnabled = true;
            cmbActors.Location = new Point(758, 90);
            cmbActors.Margin = new Padding(5);
            cmbActors.Name = "cmbActors";
            cmbActors.Size = new Size(321, 36);
            cmbActors.TabIndex = 1;
            // 
            // btnLinkActor
            // 
            btnLinkActor.FlatStyle = FlatStyle.Flat;
            btnLinkActor.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLinkActor.Location = new Point(516, 136);
            btnLinkActor.Margin = new Padding(5);
            btnLinkActor.Name = "btnLinkActor";
            btnLinkActor.Size = new Size(270, 72);
            btnLinkActor.TabIndex = 2;
            btnLinkActor.Text = "Link Actor";
            btnLinkActor.UseVisualStyleBackColor = true;
            btnLinkActor.Click += btnLinkActor_Click;
            // 
            // btnRemoveActor
            // 
            btnRemoveActor.FlatStyle = FlatStyle.Flat;
            btnRemoveActor.Font = new Font("Segoe UI", 10F);
            btnRemoveActor.Location = new Point(988, 638);
            btnRemoveActor.Margin = new Padding(5);
            btnRemoveActor.Name = "btnRemoveActor";
            btnRemoveActor.Size = new Size(270, 72);
            btnRemoveActor.TabIndex = 3;
            btnRemoveActor.Text = "Remove Actor";
            btnRemoveActor.UseVisualStyleBackColor = true;
            btnRemoveActor.Click += btnRemoveActor_Click;
            // 
            // dgvActors
            // 
            dgvActors.AllowUserToAddRows = false;
            dgvActors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActors.BackgroundColor = SystemColors.ControlLightLight;
            dgvActors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActors.Location = new Point(330, 305);
            dgvActors.Margin = new Padding(5);
            dgvActors.MultiSelect = false;
            dgvActors.Name = "dgvActors";
            dgvActors.ReadOnly = true;
            dgvActors.RowHeadersVisible = false;
            dgvActors.RowHeadersWidth = 62;
            dgvActors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActors.Size = new Size(648, 405);
            dgvActors.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(387, 255);
            lblStatus.Margin = new Padding(5, 0, 5, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(553, 45);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Select a Actor from the list to remove";
            lblStatus.Click += lblStatus_Click;
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(0, -4);
            lblHeading.Margin = new Padding(5, 0, 5, 0);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(379, 45);
            lblHeading.TabIndex = 6;
            lblHeading.Text = "Movie-Actor Managment";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(330, 40);
            label1.Name = "label1";
            label1.Size = new Size(108, 45);
            label1.TabIndex = 7;
            label1.Text = "Movie";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(698, 40);
            label2.Name = "label2";
            label2.Size = new Size(457, 45);
            label2.TabIndex = 8;
            label2.Text = "Actor to link to selected movie";
            label2.Click += label2_Click;
            // 
            // MovieActorForm
            // 
            AutoScaleDimensions = new SizeF(18F, 45F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1440, 810);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblHeading);
            Controls.Add(lblStatus);
            Controls.Add(dgvActors);
            Controls.Add(btnRemoveActor);
            Controls.Add(btnLinkActor);
            Controls.Add(cmbActors);
            Controls.Add(cmbMovies);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5);
            Name = "MovieActorForm";
            Text = "Movie-Actor";
            Load += MovieActorForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvActors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMovies;
        private ComboBox cmbActors;
        private Button btnLinkActor;
        private Button btnRemoveActor;
        private DataGridView dgvActors;
        private Label lblStatus;
        private Label lblHeading;
        private Label label1;
        private Label label2;
    }
}