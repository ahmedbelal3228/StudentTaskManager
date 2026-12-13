namespace StudentTaskManager.WinForms
{
    partial class frmManageSubjects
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
            label2 = new Label();
            lblManageSubjects = new Label();
            btnAddTaskMS = new Button();
            txtSubjectNameMS = new TextBox();
            lblSubjectNameRSB = new Label();
            lstSubjectsMS = new ListBox();
            lblSubject = new Label();
            btnDeleteSelectedMS = new Button();
            btnCloseMS = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(7, 42);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(208, 15);
            label2.TabIndex = 6;
            label2.Text = "Create subjects to organize your tasks.";
            // 
            // lblManageSubjects
            // 
            lblManageSubjects.AutoSize = true;
            lblManageSubjects.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManageSubjects.ForeColor = Color.FromArgb(30, 41, 59);
            lblManageSubjects.Location = new Point(7, 9);
            lblManageSubjects.Margin = new Padding(2, 0, 2, 0);
            lblManageSubjects.Name = "lblManageSubjects";
            lblManageSubjects.Size = new Size(208, 32);
            lblManageSubjects.TabIndex = 5;
            lblManageSubjects.Text = "Manage Subjects";
            // 
            // btnAddTaskMS
            // 
            btnAddTaskMS.BackColor = Color.FromArgb(214, 233, 255);
            btnAddTaskMS.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTaskMS.ForeColor = Color.FromArgb(51, 65, 85);
            btnAddTaskMS.Location = new Point(258, 91);
            btnAddTaskMS.Margin = new Padding(2, 1, 2, 1);
            btnAddTaskMS.Name = "btnAddTaskMS";
            btnAddTaskMS.Size = new Size(75, 25);
            btnAddTaskMS.TabIndex = 8;
            btnAddTaskMS.Text = "Add";
            btnAddTaskMS.UseVisualStyleBackColor = false;
            btnAddTaskMS.Click += btnAddTaskMS_Click;
            // 
            // txtSubjectNameMS
            // 
            txtSubjectNameMS.ForeColor = Color.FromArgb(51, 65, 85);
            txtSubjectNameMS.Location = new Point(7, 91);
            txtSubjectNameMS.Margin = new Padding(2, 1, 2, 1);
            txtSubjectNameMS.Name = "txtSubjectNameMS";
            txtSubjectNameMS.PlaceholderText = "Enter a subject name";
            txtSubjectNameMS.Size = new Size(243, 23);
            txtSubjectNameMS.TabIndex = 7;
            // 
            // lblSubjectNameRSB
            // 
            lblSubjectNameRSB.AutoSize = true;
            lblSubjectNameRSB.BackColor = Color.Transparent;
            lblSubjectNameRSB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubjectNameRSB.ForeColor = Color.FromArgb(30, 41, 59);
            lblSubjectNameRSB.Location = new Point(7, 71);
            lblSubjectNameRSB.Margin = new Padding(2, 0, 2, 0);
            lblSubjectNameRSB.Name = "lblSubjectNameRSB";
            lblSubjectNameRSB.Size = new Size(83, 15);
            lblSubjectNameRSB.TabIndex = 18;
            lblSubjectNameRSB.Text = "Subject name";
            // 
            // lstSubjectsMS
            // 
            lstSubjectsMS.FormattingEnabled = true;
            lstSubjectsMS.Items.AddRange(new object[] { "Algorithms", "Database", "SWE" });
            lstSubjectsMS.Location = new Point(7, 152);
            lstSubjectsMS.Margin = new Padding(2);
            lstSubjectsMS.Name = "lstSubjectsMS";
            lstSubjectsMS.Size = new Size(354, 124);
            lstSubjectsMS.TabIndex = 19;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.BackColor = Color.Transparent;
            lblSubject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubject.ForeColor = Color.FromArgb(30, 41, 59);
            lblSubject.Location = new Point(7, 130);
            lblSubject.Margin = new Padding(2, 0, 2, 0);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(54, 15);
            lblSubject.TabIndex = 20;
            lblSubject.Text = "Subjects";
            // 
            // btnDeleteSelectedMS
            // 
            btnDeleteSelectedMS.ForeColor = Color.FromArgb(51, 65, 85);
            btnDeleteSelectedMS.Location = new Point(7, 281);
            btnDeleteSelectedMS.Margin = new Padding(2, 1, 2, 1);
            btnDeleteSelectedMS.Name = "btnDeleteSelectedMS";
            btnDeleteSelectedMS.Size = new Size(103, 28);
            btnDeleteSelectedMS.TabIndex = 21;
            btnDeleteSelectedMS.Text = "Delete selected";
            btnDeleteSelectedMS.UseVisualStyleBackColor = true;
            btnDeleteSelectedMS.Click += btnDeleteSelectedMS_Click;
            // 
            // btnCloseMS
            // 
            btnCloseMS.ForeColor = Color.FromArgb(51, 65, 85);
            btnCloseMS.Location = new Point(258, 281);
            btnCloseMS.Margin = new Padding(2, 1, 2, 1);
            btnCloseMS.Name = "btnCloseMS";
            btnCloseMS.Size = new Size(103, 28);
            btnCloseMS.TabIndex = 22;
            btnCloseMS.Text = "Close";
            btnCloseMS.UseVisualStyleBackColor = true;
            btnCloseMS.Click += btnCloseMS_Click;
            // 
            // frmManageSubjects
            // 
            AcceptButton = btnAddTaskMS;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 344);
            Controls.Add(btnCloseMS);
            Controls.Add(btnDeleteSelectedMS);
            Controls.Add(lblSubject);
            Controls.Add(lstSubjectsMS);
            Controls.Add(lblSubjectNameRSB);
            Controls.Add(btnAddTaskMS);
            Controls.Add(txtSubjectNameMS);
            Controls.Add(label2);
            Controls.Add(lblManageSubjects);
            Margin = new Padding(2);
            Name = "frmManageSubjects";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manage Subjects";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label lblManageSubjects;
        private Button btnAddTaskMS;
        private TextBox txtSubjectNameMS;
        private Label lblSubjectNameRSB;
        private ListBox lstSubjectsMS;
        private Label lblSubject;
        private Button btnDeleteSelectedMS;
        private Button btnCloseMS;
    }
}