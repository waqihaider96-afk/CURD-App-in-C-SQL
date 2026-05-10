namespace CurdEmployee_3._0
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            TxtFullName = new TextBox();
            TxtAge = new TextBox();
            TxtGender = new ComboBox();
            TxtCourse = new ComboBox();
            StudentGrid = new DataGridView();
            BtnAdd = new Button();
            BtnUpdate = new Button();
            BtnDelete = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)StudentGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 43);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 0;
            label1.Text = "Full Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 205);
            label2.Name = "label2";
            label2.Size = new Size(113, 20);
            label2.TabIndex = 1;
            label2.Text = "Course Enrolled";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 153);
            label3.Name = "label3";
            label3.Size = new Size(57, 20);
            label3.TabIndex = 2;
            label3.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 90);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 3;
            label4.Text = "Age";
            // 
            // TxtFullName
            // 
            TxtFullName.Location = new Point(206, 36);
            TxtFullName.Name = "TxtFullName";
            TxtFullName.Size = new Size(125, 27);
            TxtFullName.TabIndex = 4;
            // 
            // TxtAge
            // 
            TxtAge.Location = new Point(206, 83);
            TxtAge.Name = "TxtAge";
            TxtAge.Size = new Size(125, 27);
            TxtAge.TabIndex = 5;
            // 
            // TxtGender
            // 
            TxtGender.FormattingEnabled = true;
            TxtGender.Items.AddRange(new object[] { "Male", "Female" });
            TxtGender.Location = new Point(206, 145);
            TxtGender.Name = "TxtGender";
            TxtGender.Size = new Size(125, 28);
            TxtGender.TabIndex = 6;
            // 
            // TxtCourse
            // 
            TxtCourse.FormattingEnabled = true;
            TxtCourse.Items.AddRange(new object[] { "Bsc (Hons) in Computer Science", "Bsc (Hons) in Software Engineering", "Bsc (Hons) in Information Technology", "Bsc (Hons) in Artificial Intelligence", "Bsc (Hons) in Cyber Security", "Bsc (Hons) in Data Science" });
            TxtCourse.Location = new Point(206, 197);
            TxtCourse.Name = "TxtCourse";
            TxtCourse.Size = new Size(266, 28);
            TxtCourse.TabIndex = 7;
            // 
            // StudentGrid
            // 
            StudentGrid.AllowUserToAddRows = false;
            StudentGrid.AllowUserToDeleteRows = false;
            StudentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            StudentGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            StudentGrid.Location = new Point(24, 235);
            StudentGrid.Name = "StudentGrid";
            StudentGrid.ReadOnly = true;
            StudentGrid.RowHeadersWidth = 51;
            StudentGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            StudentGrid.Size = new Size(613, 282);
            StudentGrid.TabIndex = 8;
            StudentGrid.CellClick += StudentGrid_CellClick;
            // 
            // BtnAdd
            // 
            BtnAdd.Location = new Point(543, 23);
            BtnAdd.Name = "BtnAdd";
            BtnAdd.Size = new Size(94, 29);
            BtnAdd.TabIndex = 9;
            BtnAdd.Text = "Add";
            BtnAdd.UseVisualStyleBackColor = true;
            BtnAdd.Click += BtnAdd_Click;
            // 
            // BtnUpdate
            // 
            BtnUpdate.Location = new Point(543, 81);
            BtnUpdate.Name = "BtnUpdate";
            BtnUpdate.Size = new Size(94, 29);
            BtnUpdate.TabIndex = 10;
            BtnUpdate.Text = "Update";
            BtnUpdate.UseVisualStyleBackColor = true;
            BtnUpdate.Click += BtnUpdate_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.Location = new Point(543, 153);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(94, 29);
            BtnDelete.TabIndex = 11;
            BtnDelete.Text = "Delete";
            BtnDelete.UseVisualStyleBackColor = true;
            BtnDelete.Click += BtnDelete_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(206, 117);
            label5.Name = "label5";
            label5.Size = new Size(298, 20);
            label5.TabIndex = 12;
            label5.Text = "*Age Should be Between 18 to 40 Years Old";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(663, 708);
            Controls.Add(label5);
            Controls.Add(BtnDelete);
            Controls.Add(BtnUpdate);
            Controls.Add(BtnAdd);
            Controls.Add(StudentGrid);
            Controls.Add(TxtCourse);
            Controls.Add(TxtGender);
            Controls.Add(TxtAge);
            Controls.Add(TxtFullName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)StudentGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox TxtFullName;
        private TextBox TxtAge;
        private ComboBox TxtGender;
        private ComboBox TxtCourse;
        private DataGridView StudentGrid;
        private Button BtnAdd;
        private Button BtnUpdate;
        private Button BtnDelete;
        private Label label5;
    }
}
