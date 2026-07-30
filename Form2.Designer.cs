namespace Assignment_4._3_Solution__LMS_for_Teacher_
{
    partial class Form2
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
            txtStudentId = new TextBox();
            txtStudentName = new TextBox();
            txtGPA = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            dataGridView1 = new DataGridView();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(133, 32);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(245, 31);
            txtStudentId.TabIndex = 0;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(446, 32);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(245, 31);
            txtStudentName.TabIndex = 1;
            // 
            // txtGPA
            // 
            txtGPA.Location = new Point(745, 32);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(252, 31);
            txtGPA.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(250, 497);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(191, 35);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(570, 497);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(199, 35);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete Student";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(133, 101);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(864, 336);
            dataGridView1.TabIndex = 5;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(904, 497);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(200, 35);
            btnExport.TabIndex = 6;
            btnExport.Text = "Export Student";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 566);
            Controls.Add(btnExport);
            Controls.Add(dataGridView1);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtGPA);
            Controls.Add(txtStudentName);
            Controls.Add(txtStudentId);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStudentId;
        private TextBox txtStudentName;
        private TextBox txtGPA;
        private Button btnAdd;
        private Button btnDelete;
        private DataGridView dataGridView1;
        private Button btnExport;
    }
}