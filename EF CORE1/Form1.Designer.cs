namespace EF_CORE1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnViewAll = new Button();
            lblRoll = new Label();
            lblRollNo = new Label();
            txtRollNo = new TextBox();
            txtName = new TextBox();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnInsert.Location = new Point(76, 179);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(79, 28);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += button1_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnUpdate.Location = new Point(187, 179);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(79, 28);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnDelete.Location = new Point(76, 240);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(79, 28);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnSearch.Location = new Point(187, 240);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(79, 28);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnViewAll.Location = new Point(134, 307);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(79, 28);
            btnViewAll.TabIndex = 4;
            btnViewAll.Text = "ViewAll";
            btnViewAll.UseVisualStyleBackColor = true;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // lblRoll
            // 
            lblRoll.AutoSize = true;
            lblRoll.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            lblRoll.Location = new Point(76, 43);
            lblRoll.Name = "lblRoll";
            lblRoll.Size = new Size(50, 17);
            lblRoll.TabIndex = 5;
            lblRoll.Text = "Roll No";
            // 
            // lblRollNo
            // 
            lblRollNo.AutoSize = true;
            lblRollNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            lblRollNo.Location = new Point(76, 88);
            lblRollNo.Name = "lblRollNo";
            lblRollNo.Size = new Size(42, 17);
            lblRollNo.TabIndex = 6;
            lblRollNo.Text = "Name";
            // 
            // txtRollNo
            // 
            txtRollNo.Location = new Point(166, 42);
            txtRollNo.Name = "txtRollNo";
            txtRollNo.Size = new Size(120, 23);
            txtRollNo.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(166, 87);
            txtName.Name = "txtName";
            txtName.Size = new Size(120, 23);
            txtName.TabIndex = 8;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(376, 32);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(427, 354);
            dataGridView1.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(txtName);
            Controls.Add(txtRollNo);
            Controls.Add(lblRollNo);
            Controls.Add(lblRoll);
            Controls.Add(btnViewAll);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnViewAll;
        private Label lblRoll;
        private Label lblRollNo;
        private TextBox txtRollNo;
        private TextBox txtName;
        private DataGridView dataGridView1;
    }
}
