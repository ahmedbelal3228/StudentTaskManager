namespace StudentTaskManager.WinForms
{
    partial class frmMain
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
            lblTaskName = new Label();
            txtTaskName = new TextBox();
            panel1 = new Panel();
            btnManageSubjects = new Button();
            label1 = new Label();
            lstSubjects = new ListBox();
            btnCompleted = new Button();
            btnUpcoming = new Button();
            btnOverdue = new Button();
            btnToday = new Button();
            lblTaskViews = new Label();
            btnAllTasks = new Button();
            btnAddTask = new Button();
            label2 = new Label();
            dgvTasks = new DataGridView();
            colTaskName = new DataGridViewTextBoxColumn();
            colSubject = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            btnCompleteTask = new Button();
            btnReopenTask = new Button();
            btnDeleteTask = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            SuspendLayout();
            // 
            // lblTaskName
            // 
            lblTaskName.AutoSize = true;
            lblTaskName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskName.ForeColor = Color.FromArgb(30, 41, 59);
            lblTaskName.Location = new Point(374, 28);
            lblTaskName.Name = "lblTaskName";
            lblTaskName.Size = new Size(222, 65);
            lblTaskName.TabIndex = 0;
            lblTaskName.Text = "All Tasks";
            // 
            // txtTaskName
            // 
            txtTaskName.ForeColor = Color.Gray;
            txtTaskName.Location = new Point(386, 172);
            txtTaskName.Name = "txtTaskName";
            txtTaskName.PlaceholderText = "Enter a task name...";
            txtTaskName.Size = new Size(622, 39);
            txtTaskName.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 246, 248);
            panel1.Controls.Add(btnManageSubjects);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lstSubjects);
            panel1.Controls.Add(btnCompleted);
            panel1.Controls.Add(btnUpcoming);
            panel1.Controls.Add(btnOverdue);
            panel1.Controls.Add(btnToday);
            panel1.Controls.Add(lblTaskViews);
            panel1.Controls.Add(btnAllTasks);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(342, 1125);
            panel1.TabIndex = 3;
            // 
            // btnManageSubjects
            // 
            btnManageSubjects.Anchor = AnchorStyles.Bottom;
            btnManageSubjects.Location = new Point(29, 1015);
            btnManageSubjects.Name = "btnManageSubjects";
            btnManageSubjects.Size = new Size(268, 46);
            btnManageSubjects.TabIndex = 10;
            btnManageSubjects.Text = "Manage Subjects";
            btnManageSubjects.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 41, 59);
            label1.Location = new Point(70, 567);
            label1.Name = "label1";
            label1.Size = new Size(148, 40);
            label1.TabIndex = 9;
            label1.Text = "SUBJECTS";
            // 
            // lstSubjects
            // 
            lstSubjects.ForeColor = Color.FromArgb(51, 65, 85);
            lstSubjects.FormattingEnabled = true;
            lstSubjects.Items.AddRange(new object[] { "Algorithms", "Database", "SWE", "No Subject" });
            lstSubjects.Location = new Point(29, 626);
            lstSubjects.Name = "lstSubjects";
            lstSubjects.Size = new Size(268, 260);
            lstSubjects.TabIndex = 4;
            // 
            // btnCompleted
            // 
            btnCompleted.ForeColor = Color.FromArgb(51, 65, 85);
            btnCompleted.Location = new Point(29, 419);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(268, 46);
            btnCompleted.TabIndex = 8;
            btnCompleted.Text = "Completed";
            btnCompleted.UseVisualStyleBackColor = true;
            // 
            // btnUpcoming
            // 
            btnUpcoming.ForeColor = Color.FromArgb(51, 65, 85);
            btnUpcoming.Location = new Point(29, 345);
            btnUpcoming.Name = "btnUpcoming";
            btnUpcoming.Size = new Size(268, 46);
            btnUpcoming.TabIndex = 7;
            btnUpcoming.Text = "Upcoming";
            btnUpcoming.UseVisualStyleBackColor = true;
            // 
            // btnOverdue
            // 
            btnOverdue.ForeColor = Color.FromArgb(51, 65, 85);
            btnOverdue.Location = new Point(29, 271);
            btnOverdue.Name = "btnOverdue";
            btnOverdue.Size = new Size(268, 46);
            btnOverdue.TabIndex = 6;
            btnOverdue.Text = "Overdue";
            btnOverdue.UseVisualStyleBackColor = true;
            // 
            // btnToday
            // 
            btnToday.ForeColor = Color.FromArgb(51, 65, 85);
            btnToday.Location = new Point(29, 197);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(268, 46);
            btnToday.TabIndex = 5;
            btnToday.Text = "Today";
            btnToday.UseVisualStyleBackColor = true;
            // 
            // lblTaskViews
            // 
            lblTaskViews.AutoSize = true;
            lblTaskViews.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold);
            lblTaskViews.ForeColor = Color.FromArgb(30, 41, 59);
            lblTaskViews.Location = new Point(50, 40);
            lblTaskViews.Name = "lblTaskViews";
            lblTaskViews.Size = new Size(178, 40);
            lblTaskViews.TabIndex = 4;
            lblTaskViews.Text = "TASK VIEWS";
            // 
            // btnAllTasks
            // 
            btnAllTasks.BackColor = Color.FromArgb(214, 233, 255);
            btnAllTasks.ForeColor = Color.FromArgb(51, 65, 85);
            btnAllTasks.Location = new Point(29, 123);
            btnAllTasks.Name = "btnAllTasks";
            btnAllTasks.Size = new Size(268, 46);
            btnAllTasks.TabIndex = 4;
            btnAllTasks.Text = "All Tasks";
            btnAllTasks.UseVisualStyleBackColor = false;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.FromArgb(214, 233, 255);
            btnAddTask.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnAddTask.Location = new Point(1033, 164);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(222, 55);
            btnAddTask.TabIndex = 2;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = false;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(386, 93);
            label2.Name = "label2";
            label2.Size = new Size(323, 32);
            label2.TabIndex = 4;
            label2.Text = "Your study tasks in one place";
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AllowUserToDeleteRows = false;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.BackgroundColor = Color.White;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Columns.AddRange(new DataGridViewColumn[] { colTaskName, colSubject, colDueDate, colPriority, colState });
            dgvTasks.Location = new Point(387, 252);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowHeadersWidth = 82;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(1092, 616);
            dgvTasks.TabIndex = 5;
            // 
            // colTaskName
            // 
            colTaskName.FillWeight = 40F;
            colTaskName.HeaderText = "Task";
            colTaskName.MinimumWidth = 10;
            colTaskName.Name = "colTaskName";
            colTaskName.ReadOnly = true;
            // 
            // colSubject
            // 
            colSubject.FillWeight = 20F;
            colSubject.HeaderText = "Subject";
            colSubject.MinimumWidth = 10;
            colSubject.Name = "colSubject";
            colSubject.ReadOnly = true;
            // 
            // colDueDate
            // 
            colDueDate.FillWeight = 15F;
            colDueDate.HeaderText = "Due Date";
            colDueDate.MinimumWidth = 10;
            colDueDate.Name = "colDueDate";
            colDueDate.ReadOnly = true;
            // 
            // colPriority
            // 
            colPriority.FillWeight = 12F;
            colPriority.HeaderText = "Priority";
            colPriority.MinimumWidth = 10;
            colPriority.Name = "colPriority";
            colPriority.ReadOnly = true;
            // 
            // colState
            // 
            colState.FillWeight = 13F;
            colState.HeaderText = "State";
            colState.MinimumWidth = 10;
            colState.Name = "colState";
            colState.ReadOnly = true;
            // 
            // btnCompleteTask
            // 
            btnCompleteTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnCompleteTask.Location = new Point(387, 885);
            btnCompleteTask.Name = "btnCompleteTask";
            btnCompleteTask.Size = new Size(192, 50);
            btnCompleteTask.TabIndex = 11;
            btnCompleteTask.Text = "Complete";
            btnCompleteTask.UseVisualStyleBackColor = true;
            btnCompleteTask.Click += btnCompleteTask_Click;
            // 
            // btnReopenTask
            // 
            btnReopenTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnReopenTask.Location = new Point(598, 885);
            btnReopenTask.Name = "btnReopenTask";
            btnReopenTask.Size = new Size(192, 50);
            btnReopenTask.TabIndex = 12;
            btnReopenTask.Text = "Reopen";
            btnReopenTask.UseVisualStyleBackColor = true;
            btnReopenTask.Click += btnReopenTask_Click;
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnDeleteTask.Location = new Point(816, 885);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(192, 50);
            btnDeleteTask.TabIndex = 13;
            btnDeleteTask.Text = "Delete";
            btnDeleteTask.UseVisualStyleBackColor = true;
            btnDeleteTask.Click += btnDeleteTask_Click;
            // 
            // frmMain
            // 
            AcceptButton = btnAddTask;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1921, 1125);
            Controls.Add(btnDeleteTask);
            Controls.Add(btnReopenTask);
            Controls.Add(btnCompleteTask);
            Controls.Add(dgvTasks);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(btnAddTask);
            Controls.Add(txtTaskName);
            Controls.Add(lblTaskName);
            Margin = new Padding(5);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Tasks Manager";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTaskName;
        private TextBox txtTaskName;
        private Panel panel1;
        private Label lblTaskViews;
        private Button btnAllTasks;
        private Label label1;
        private Button btnCompleted;
        private Button btnUpcoming;
        private Button btnOverdue;
        private Button btnToday;
        private ListBox lstSubjects;
        private Button btnManageSubjects;
        private Button btnAddTask;
        private Label label2;
        private DataGridView dgvTasks;
        private DataGridViewTextBoxColumn colTaskName;
        private DataGridViewTextBoxColumn colSubject;
        private DataGridViewTextBoxColumn colDueDate;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colState;
        private Button btnCompleteTask;
        private Button btnReopenTask;
        private Button btnDeleteTask;
    }
}
