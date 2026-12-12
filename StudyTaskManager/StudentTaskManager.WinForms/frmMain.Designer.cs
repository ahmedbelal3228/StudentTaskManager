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
            lblTaskName.Location = new Point(201, 13);
            lblTaskName.Margin = new Padding(2, 0, 2, 0);
            lblTaskName.Name = "lblTaskName";
            lblTaskName.Size = new Size(112, 32);
            lblTaskName.TabIndex = 0;
            lblTaskName.Text = "All Tasks";
            // 
            // txtTaskName
            // 
            txtTaskName.ForeColor = Color.Gray;
            txtTaskName.Location = new Point(208, 81);
            txtTaskName.Margin = new Padding(2, 1, 2, 1);
            txtTaskName.Name = "txtTaskName";
            txtTaskName.PlaceholderText = "Enter a task name...";
            txtTaskName.Size = new Size(337, 23);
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
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(184, 527);
            panel1.TabIndex = 3;
            // 
            // btnManageSubjects
            // 
            btnManageSubjects.Anchor = AnchorStyles.Bottom;
            btnManageSubjects.Location = new Point(16, 476);
            btnManageSubjects.Margin = new Padding(2, 1, 2, 1);
            btnManageSubjects.Name = "btnManageSubjects";
            btnManageSubjects.Size = new Size(144, 22);
            btnManageSubjects.TabIndex = 10;
            btnManageSubjects.Text = "Manage Subjects";
            btnManageSubjects.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 41, 59);
            label1.Location = new Point(38, 266);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 9;
            label1.Text = "SUBJECTS";
            // 
            // lstSubjects
            // 
            lstSubjects.ForeColor = Color.FromArgb(51, 65, 85);
            lstSubjects.FormattingEnabled = true;
            lstSubjects.Items.AddRange(new object[] { "Algorithms", "Database", "SWE", "No Subject" });
            lstSubjects.Location = new Point(16, 293);
            lstSubjects.Margin = new Padding(2, 1, 2, 1);
            lstSubjects.Name = "lstSubjects";
            lstSubjects.Size = new Size(146, 124);
            lstSubjects.TabIndex = 4;
            // 
            // btnCompleted
            // 
            btnCompleted.ForeColor = Color.FromArgb(51, 65, 85);
            btnCompleted.Location = new Point(16, 196);
            btnCompleted.Margin = new Padding(2, 1, 2, 1);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(144, 22);
            btnCompleted.TabIndex = 8;
            btnCompleted.Text = "Completed";
            btnCompleted.UseVisualStyleBackColor = true;
            btnCompleted.Click += btnCompleted_Click_1;
            // 
            // btnUpcoming
            // 
            btnUpcoming.ForeColor = Color.FromArgb(51, 65, 85);
            btnUpcoming.Location = new Point(16, 162);
            btnUpcoming.Margin = new Padding(2, 1, 2, 1);
            btnUpcoming.Name = "btnUpcoming";
            btnUpcoming.Size = new Size(144, 22);
            btnUpcoming.TabIndex = 7;
            btnUpcoming.Text = "Upcoming";
            btnUpcoming.UseVisualStyleBackColor = true;
            btnUpcoming.Click += btnUpcoming_Click_1;
            // 
            // btnOverdue
            // 
            btnOverdue.ForeColor = Color.FromArgb(51, 65, 85);
            btnOverdue.Location = new Point(16, 127);
            btnOverdue.Margin = new Padding(2, 1, 2, 1);
            btnOverdue.Name = "btnOverdue";
            btnOverdue.Size = new Size(144, 22);
            btnOverdue.TabIndex = 6;
            btnOverdue.Text = "Overdue";
            btnOverdue.UseVisualStyleBackColor = true;
            btnOverdue.Click += btnOverdue_Click_1;
            // 
            // btnToday
            // 
            btnToday.ForeColor = Color.FromArgb(51, 65, 85);
            btnToday.Location = new Point(16, 92);
            btnToday.Margin = new Padding(2, 1, 2, 1);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(144, 22);
            btnToday.TabIndex = 5;
            btnToday.Text = "Today";
            btnToday.UseVisualStyleBackColor = true;
            btnToday.Click += btnToday_Click;
            // 
            // lblTaskViews
            // 
            lblTaskViews.AutoSize = true;
            lblTaskViews.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold);
            lblTaskViews.ForeColor = Color.FromArgb(30, 41, 59);
            lblTaskViews.Location = new Point(27, 19);
            lblTaskViews.Margin = new Padding(2, 0, 2, 0);
            lblTaskViews.Name = "lblTaskViews";
            lblTaskViews.Size = new Size(91, 20);
            lblTaskViews.TabIndex = 4;
            lblTaskViews.Text = "TASK VIEWS";
            // 
            // btnAllTasks
            // 
            btnAllTasks.BackColor = Color.FromArgb(214, 233, 255);
            btnAllTasks.ForeColor = Color.FromArgb(51, 65, 85);
            btnAllTasks.Location = new Point(16, 58);
            btnAllTasks.Margin = new Padding(2, 1, 2, 1);
            btnAllTasks.Name = "btnAllTasks";
            btnAllTasks.Size = new Size(144, 22);
            btnAllTasks.TabIndex = 4;
            btnAllTasks.Text = "All Tasks";
            btnAllTasks.UseVisualStyleBackColor = false;
            btnAllTasks.Click += btnAllTasks_Click;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.FromArgb(214, 233, 255);
            btnAddTask.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnAddTask.Location = new Point(556, 77);
            btnAddTask.Margin = new Padding(2, 1, 2, 1);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(120, 26);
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
            label2.Location = new Point(208, 44);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(159, 15);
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
            dgvTasks.Location = new Point(208, 118);
            dgvTasks.Margin = new Padding(2, 1, 2, 1);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowHeadersWidth = 82;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(588, 289);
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
            btnCompleteTask.Location = new Point(208, 415);
            btnCompleteTask.Margin = new Padding(2, 1, 2, 1);
            btnCompleteTask.Name = "btnCompleteTask";
            btnCompleteTask.Size = new Size(103, 23);
            btnCompleteTask.TabIndex = 11;
            btnCompleteTask.Text = "Complete";
            btnCompleteTask.UseVisualStyleBackColor = true;
            btnCompleteTask.Click += btnCompleteTask_Click;
            // 
            // btnReopenTask
            // 
            btnReopenTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnReopenTask.Location = new Point(322, 415);
            btnReopenTask.Margin = new Padding(2, 1, 2, 1);
            btnReopenTask.Name = "btnReopenTask";
            btnReopenTask.Size = new Size(103, 23);
            btnReopenTask.TabIndex = 12;
            btnReopenTask.Text = "Reopen";
            btnReopenTask.UseVisualStyleBackColor = true;
            btnReopenTask.Click += btnReopenTask_Click;
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnDeleteTask.Location = new Point(439, 415);
            btnDeleteTask.Margin = new Padding(2, 1, 2, 1);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(103, 23);
            btnDeleteTask.TabIndex = 13;
            btnDeleteTask.Text = "Delete";
            btnDeleteTask.UseVisualStyleBackColor = true;
            btnDeleteTask.Click += btnDeleteTask_Click;
            // 
            // frmMain
            // 
            AcceptButton = btnAddTask;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 527);
            Controls.Add(btnDeleteTask);
            Controls.Add(btnReopenTask);
            Controls.Add(btnCompleteTask);
            Controls.Add(dgvTasks);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(btnAddTask);
            Controls.Add(txtTaskName);
            Controls.Add(lblTaskName);
            Margin = new Padding(3, 2, 3, 2);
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
