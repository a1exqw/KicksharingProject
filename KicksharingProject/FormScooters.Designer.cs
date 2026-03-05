namespace KicksharingProject
{
    partial class FormScooters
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
            panelTop = new Panel();
            label1 = new Label();
            lbUserName = new Label();
            btnLogout = new Button();
            dgvScooters = new DataGridView();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScooters).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(label1);
            panelTop.Controls.Add(lbUserName);
            panelTop.Controls.Add(btnLogout);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(10, 10);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(0, 0, 0, 10);
            panelTop.Size = new Size(914, 50);
            panelTop.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Right;
            label1.Location = new Point(719, 0);
            label1.Name = "label1";
            label1.Size = new Size(45, 19);
            label1.TabIndex = 6;
            label1.Text = "label1";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbUserName
            // 
            lbUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbUserName.Location = new Point(1427, 0);
            lbUserName.Name = "lbUserName";
            lbUserName.Size = new Size(45, 19);
            lbUserName.TabIndex = 0;
            lbUserName.Text = "label1";
            lbUserName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(249, 172, 102);
            btnLogout.Dock = DockStyle.Right;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(764, 0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 40);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Выход";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // dgvScooters
            // 
            dgvScooters.AllowUserToAddRows = false;
            dgvScooters.AllowUserToDeleteRows = false;
            dgvScooters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvScooters.BackgroundColor = Color.White;
            dgvScooters.BorderStyle = BorderStyle.None;
            dgvScooters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScooters.Dock = DockStyle.Fill;
            dgvScooters.Location = new Point(10, 60);
            dgvScooters.MultiSelect = false;
            dgvScooters.Name = "dgvScooters";
            dgvScooters.ReadOnly = true;
            dgvScooters.RowHeadersVisible = false;
            dgvScooters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScooters.Size = new Size(914, 491);
            dgvScooters.TabIndex = 3;
            // 
            // FormScooters
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(934, 561);
            Controls.Add(dgvScooters);
            Controls.Add(panelTop);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "FormScooters";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Список доступных самокатов";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScooters).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label label1;
        private Label lbUserName;
        private Button btnLogout;
        private DataGridView dgvScooters;
    }
}