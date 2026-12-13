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
            pnlTaskViews = new Panel();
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
            pnlTaskDetails = new Panel();
            btnSaveChanges = new Button();
            btnDeleteRSB = new Button();
            btnRenameRSB = new Button();
            btnAddSubTaskRSB = new Button();
            cblSubtasks = new CheckedListBox();
            lblSubtasks = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            cmbPriority = new ComboBox();
            lblPriorityRightSideBar = new Label();
            dtpDueDate = new DateTimePicker();
            lblDueDateRSB = new Label();
            cmbSubject = new ComboBox();
            lblSubjectRSB = new Label();
            txtEditTaskName = new TextBox();
            lblNameRSB = new Label();
            lblTaskDetail = new Label();
            pnlTaskViews.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            pnlTaskDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblTaskName
            // 
            lblTaskName.AutoSize = true;
            lblTaskName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskName.ForeColor = Color.FromArgb(30, 41, 59);
            lblTaskName.Location = new Point(327, 32);
            lblTaskName.Name = "lblTaskName";
            lblTaskName.Size = new Size(194, 57);
            lblTaskName.TabIndex = 0;
            lblTaskName.Text = "All Tasks";
            // 
            // txtTaskName
            // 
            txtTaskName.ForeColor = Color.FromArgb(51, 65, 85);
            txtTaskName.Location = new Point(327, 162);
            txtTaskName.Margin = new Padding(3, 2, 3, 2);
            txtTaskName.Name = "txtTaskName";
            txtTaskName.PlaceholderText = "Enter a task name...";
            txtTaskName.Size = new Size(575, 35);
            txtTaskName.TabIndex = 1;
            // 
            // pnlTaskViews
            // 
            pnlTaskViews.BackColor = Color.FromArgb(245, 246, 248);
            pnlTaskViews.Controls.Add(btnManageSubjects);
            pnlTaskViews.Controls.Add(label1);
            pnlTaskViews.Controls.Add(lstSubjects);
            pnlTaskViews.Controls.Add(btnCompleted);
            pnlTaskViews.Controls.Add(btnUpcoming);
            pnlTaskViews.Controls.Add(btnOverdue);
            pnlTaskViews.Controls.Add(btnToday);
            pnlTaskViews.Controls.Add(lblTaskViews);
            pnlTaskViews.Controls.Add(btnAllTasks);
            pnlTaskViews.Dock = DockStyle.Left;
            pnlTaskViews.Location = new Point(0, 0);
            pnlTaskViews.Margin = new Padding(3, 2, 3, 2);
            pnlTaskViews.Name = "pnlTaskViews";
            pnlTaskViews.Size = new Size(297, 1054);
            pnlTaskViews.TabIndex = 3;
            // 
            // btnManageSubjects
            // 
            btnManageSubjects.Anchor = AnchorStyles.Bottom;
            btnManageSubjects.Location = new Point(17, 952);
            btnManageSubjects.Margin = new Padding(3, 2, 3, 2);
            btnManageSubjects.Name = "btnManageSubjects";
            btnManageSubjects.Size = new Size(247, 44);
            btnManageSubjects.TabIndex = 10;
            btnManageSubjects.Text = "Manage Subjects";
            btnManageSubjects.UseVisualStyleBackColor = true;
            btnManageSubjects.Click += btnManageSubjects_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 41, 59);
            label1.Location = new Point(65, 532);
            label1.Name = "label1";
            label1.Size = new Size(130, 36);
            label1.TabIndex = 9;
            label1.Text = "SUBJECTS";
            // 
            // lstSubjects
            // 
            lstSubjects.ForeColor = Color.FromArgb(51, 65, 85);
            lstSubjects.FormattingEnabled = true;
            lstSubjects.Location = new Point(27, 586);
            lstSubjects.Margin = new Padding(3, 2, 3, 2);
            lstSubjects.Name = "lstSubjects";
            lstSubjects.Size = new Size(247, 244);
            lstSubjects.TabIndex = 4;
            lstSubjects.SelectedIndexChanged += lstSubjects_SelectedIndexChanged;
            // 
            // btnCompleted
            // 
            btnCompleted.ForeColor = Color.FromArgb(51, 65, 85);
            btnCompleted.Location = new Point(27, 392);
            btnCompleted.Margin = new Padding(3, 2, 3, 2);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(247, 44);
            btnCompleted.TabIndex = 8;
            btnCompleted.Text = "Completed";
            btnCompleted.UseVisualStyleBackColor = true;
            btnCompleted.Click += btnCompleted_Click_1;
            // 
            // btnUpcoming
            // 
            btnUpcoming.ForeColor = Color.FromArgb(51, 65, 85);
            btnUpcoming.Location = new Point(27, 324);
            btnUpcoming.Margin = new Padding(3, 2, 3, 2);
            btnUpcoming.Name = "btnUpcoming";
            btnUpcoming.Size = new Size(247, 44);
            btnUpcoming.TabIndex = 7;
            btnUpcoming.Text = "Upcoming";
            btnUpcoming.UseVisualStyleBackColor = true;
            btnUpcoming.Click += btnUpcoming_Click_1;
            // 
            // btnOverdue
            // 
            btnOverdue.ForeColor = Color.FromArgb(51, 65, 85);
            btnOverdue.Location = new Point(27, 254);
            btnOverdue.Margin = new Padding(3, 2, 3, 2);
            btnOverdue.Name = "btnOverdue";
            btnOverdue.Size = new Size(247, 44);
            btnOverdue.TabIndex = 6;
            btnOverdue.Text = "Overdue";
            btnOverdue.UseVisualStyleBackColor = true;
            btnOverdue.Click += btnOverdue_Click_1;
            // 
            // btnToday
            // 
            btnToday.ForeColor = Color.FromArgb(51, 65, 85);
            btnToday.Location = new Point(27, 184);
            btnToday.Margin = new Padding(3, 2, 3, 2);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(247, 44);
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
            lblTaskViews.Location = new Point(46, 38);
            lblTaskViews.Name = "lblTaskViews";
            lblTaskViews.Size = new Size(158, 36);
            lblTaskViews.TabIndex = 4;
            lblTaskViews.Text = "TASK VIEWS";
            // 
            // btnAllTasks
            // 
            btnAllTasks.BackColor = Color.FromArgb(214, 233, 255);
            btnAllTasks.ForeColor = Color.FromArgb(51, 65, 85);
            btnAllTasks.Location = new Point(27, 116);
            btnAllTasks.Margin = new Padding(3, 2, 3, 2);
            btnAllTasks.Name = "btnAllTasks";
            btnAllTasks.Size = new Size(247, 44);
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
            btnAddTask.Location = new Point(924, 156);
            btnAddTask.Margin = new Padding(3, 2, 3, 2);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(206, 52);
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
            label2.Location = new Point(327, 88);
            label2.Name = "label2";
            label2.Size = new Size(281, 30);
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
            dgvTasks.Location = new Point(327, 236);
            dgvTasks.Margin = new Padding(3, 2, 3, 2);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowHeadersWidth = 82;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(1008, 578);
            dgvTasks.TabIndex = 5;
            dgvTasks.SelectionChanged += dgvTasks_SelectionChanged;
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
            btnCompleteTask.Location = new Point(327, 830);
            btnCompleteTask.Margin = new Padding(3, 2, 3, 2);
            btnCompleteTask.Name = "btnCompleteTask";
            btnCompleteTask.Size = new Size(177, 50);
            btnCompleteTask.TabIndex = 11;
            btnCompleteTask.Text = "Complete";
            btnCompleteTask.UseVisualStyleBackColor = true;
            btnCompleteTask.Click += btnCompleteTask_Click;
            // 
            // btnReopenTask
            // 
            btnReopenTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnReopenTask.Location = new Point(523, 830);
            btnReopenTask.Margin = new Padding(3, 2, 3, 2);
            btnReopenTask.Name = "btnReopenTask";
            btnReopenTask.Size = new Size(177, 50);
            btnReopenTask.TabIndex = 12;
            btnReopenTask.Text = "Reopen";
            btnReopenTask.UseVisualStyleBackColor = true;
            btnReopenTask.Click += btnReopenTask_Click;
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.ForeColor = Color.FromArgb(51, 65, 85);
            btnDeleteTask.Location = new Point(723, 830);
            btnDeleteTask.Margin = new Padding(3, 2, 3, 2);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(177, 50);
            btnDeleteTask.TabIndex = 13;
            btnDeleteTask.Text = "Delete";
            btnDeleteTask.UseVisualStyleBackColor = true;
            btnDeleteTask.Click += btnDeleteTask_Click;
            // 
            // pnlTaskDetails
            // 
            pnlTaskDetails.AutoScroll = true;
            pnlTaskDetails.BackColor = Color.FromArgb(245, 246, 248);
            pnlTaskDetails.Controls.Add(btnSaveChanges);
            pnlTaskDetails.Controls.Add(btnDeleteRSB);
            pnlTaskDetails.Controls.Add(btnRenameRSB);
            pnlTaskDetails.Controls.Add(btnAddSubTaskRSB);
            pnlTaskDetails.Controls.Add(cblSubtasks);
            pnlTaskDetails.Controls.Add(lblSubtasks);
            pnlTaskDetails.Controls.Add(txtDescription);
            pnlTaskDetails.Controls.Add(lblDescription);
            pnlTaskDetails.Controls.Add(cmbPriority);
            pnlTaskDetails.Controls.Add(lblPriorityRightSideBar);
            pnlTaskDetails.Controls.Add(dtpDueDate);
            pnlTaskDetails.Controls.Add(lblDueDateRSB);
            pnlTaskDetails.Controls.Add(cmbSubject);
            pnlTaskDetails.Controls.Add(lblSubjectRSB);
            pnlTaskDetails.Controls.Add(txtEditTaskName);
            pnlTaskDetails.Controls.Add(lblNameRSB);
            pnlTaskDetails.Controls.Add(lblTaskDetail);
            pnlTaskDetails.Dock = DockStyle.Right;
            pnlTaskDetails.Location = new Point(1365, 0);
            pnlTaskDetails.Margin = new Padding(3, 4, 3, 4);
            pnlTaskDetails.Name = "pnlTaskDetails";
            pnlTaskDetails.Size = new Size(408, 1054);
            pnlTaskDetails.TabIndex = 14;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.BackColor = Color.FromArgb(214, 233, 255);
            btnSaveChanges.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveChanges.ForeColor = Color.FromArgb(51, 65, 85);
            btnSaveChanges.Location = new Point(17, 948);
            btnSaveChanges.Margin = new Padding(3, 2, 3, 2);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(363, 65);
            btnSaveChanges.TabIndex = 15;
            btnSaveChanges.Text = "Save changes";
            btnSaveChanges.UseVisualStyleBackColor = false;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnDeleteRSB
            // 
            btnDeleteRSB.ForeColor = Color.FromArgb(51, 65, 85);
            btnDeleteRSB.Location = new Point(262, 860);
            btnDeleteRSB.Margin = new Padding(3, 2, 3, 2);
            btnDeleteRSB.Name = "btnDeleteRSB";
            btnDeleteRSB.Size = new Size(118, 44);
            btnDeleteRSB.TabIndex = 29;
            btnDeleteRSB.Text = "Delete";
            btnDeleteRSB.UseVisualStyleBackColor = true;
            btnDeleteRSB.Click += btnDeleteRSB_Click;
            // 
            // btnRenameRSB
            // 
            btnRenameRSB.ForeColor = Color.FromArgb(51, 65, 85);
            btnRenameRSB.Location = new Point(139, 860);
            btnRenameRSB.Margin = new Padding(3, 2, 3, 2);
            btnRenameRSB.Name = "btnRenameRSB";
            btnRenameRSB.Size = new Size(118, 44);
            btnRenameRSB.TabIndex = 28;
            btnRenameRSB.Text = "Rename";
            btnRenameRSB.UseVisualStyleBackColor = true;
            btnRenameRSB.Click += btnRenameRSB_Click_1;
            // 
            // btnAddSubTaskRSB
            // 
            btnAddSubTaskRSB.ForeColor = Color.FromArgb(51, 65, 85);
            btnAddSubTaskRSB.Location = new Point(17, 860);
            btnAddSubTaskRSB.Margin = new Padding(3, 2, 3, 2);
            btnAddSubTaskRSB.Name = "btnAddSubTaskRSB";
            btnAddSubTaskRSB.Size = new Size(118, 44);
            btnAddSubTaskRSB.TabIndex = 15;
            btnAddSubTaskRSB.Text = "Add";
            btnAddSubTaskRSB.UseVisualStyleBackColor = true;
            btnAddSubTaskRSB.Click += btnAddSubTaskRSB_Click;
            // 
            // cblSubtasks
            // 
            cblSubtasks.FormattingEnabled = true;
            cblSubtasks.Location = new Point(17, 686);
            cblSubtasks.Margin = new Padding(3, 4, 3, 4);
            cblSubtasks.Name = "cblSubtasks";
            cblSubtasks.Size = new Size(362, 132);
            cblSubtasks.TabIndex = 27;
            cblSubtasks.ItemCheck += cblSubtasks_ItemCheck;
            // 
            // lblSubtasks
            // 
            lblSubtasks.AutoSize = true;
            lblSubtasks.BackColor = Color.Transparent;
            lblSubtasks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtasks.ForeColor = Color.FromArgb(30, 41, 59);
            lblSubtasks.Location = new Point(15, 644);
            lblSubtasks.Name = "lblSubtasks";
            lblSubtasks.Size = new Size(100, 30);
            lblSubtasks.TabIndex = 26;
            lblSubtasks.Text = "Subtasks";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(17, 540);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(350, 90);
            txtDescription.TabIndex = 25;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(30, 41, 59);
            lblDescription.Location = new Point(15, 498);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(125, 30);
            lblDescription.TabIndex = 24;
            lblDescription.Text = "Description";
            // 
            // cmbPriority
            // 
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(17, 432);
            cmbPriority.Margin = new Padding(3, 4, 3, 4);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(345, 38);
            cmbPriority.TabIndex = 23;
            // 
            // lblPriorityRightSideBar
            // 
            lblPriorityRightSideBar.AutoSize = true;
            lblPriorityRightSideBar.BackColor = Color.Transparent;
            lblPriorityRightSideBar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPriorityRightSideBar.ForeColor = Color.FromArgb(30, 41, 59);
            lblPriorityRightSideBar.Location = new Point(15, 388);
            lblPriorityRightSideBar.Name = "lblPriorityRightSideBar";
            lblPriorityRightSideBar.Size = new Size(86, 30);
            lblPriorityRightSideBar.TabIndex = 22;
            lblPriorityRightSideBar.Text = "Priority";
            // 
            // dtpDueDate
            // 
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(17, 332);
            dtpDueDate.Margin = new Padding(3, 4, 3, 4);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.ShowCheckBox = true;
            dtpDueDate.Size = new Size(277, 35);
            dtpDueDate.TabIndex = 20;
            // 
            // lblDueDateRSB
            // 
            lblDueDateRSB.AutoSize = true;
            lblDueDateRSB.BackColor = Color.Transparent;
            lblDueDateRSB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDueDateRSB.ForeColor = Color.FromArgb(30, 41, 59);
            lblDueDateRSB.Location = new Point(15, 288);
            lblDueDateRSB.Name = "lblDueDateRSB";
            lblDueDateRSB.Size = new Size(101, 30);
            lblDueDateRSB.TabIndex = 19;
            lblDueDateRSB.Text = "Due date";
            // 
            // cmbSubject
            // 
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Location = new Point(17, 228);
            cmbSubject.Margin = new Padding(3, 4, 3, 4);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(345, 38);
            cmbSubject.TabIndex = 18;
            // 
            // lblSubjectRSB
            // 
            lblSubjectRSB.AutoSize = true;
            lblSubjectRSB.BackColor = Color.Transparent;
            lblSubjectRSB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubjectRSB.ForeColor = Color.FromArgb(30, 41, 59);
            lblSubjectRSB.Location = new Point(15, 186);
            lblSubjectRSB.Name = "lblSubjectRSB";
            lblSubjectRSB.Size = new Size(86, 30);
            lblSubjectRSB.TabIndex = 17;
            lblSubjectRSB.Text = "Subject";
            // 
            // txtEditTaskName
            // 
            txtEditTaskName.ForeColor = Color.FromArgb(51, 65, 85);
            txtEditTaskName.Location = new Point(17, 130);
            txtEditTaskName.Margin = new Padding(3, 2, 3, 2);
            txtEditTaskName.Name = "txtEditTaskName";
            txtEditTaskName.Size = new Size(345, 35);
            txtEditTaskName.TabIndex = 15;
            // 
            // lblNameRSB
            // 
            lblNameRSB.AutoSize = true;
            lblNameRSB.BackColor = Color.Transparent;
            lblNameRSB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNameRSB.ForeColor = Color.FromArgb(30, 41, 59);
            lblNameRSB.Location = new Point(15, 92);
            lblNameRSB.Name = "lblNameRSB";
            lblNameRSB.Size = new Size(71, 30);
            lblNameRSB.TabIndex = 16;
            lblNameRSB.Text = "Name";
            // 
            // lblTaskDetail
            // 
            lblTaskDetail.AutoSize = true;
            lblTaskDetail.Font = new Font("Segoe UI", 15.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskDetail.ForeColor = Color.FromArgb(30, 41, 59);
            lblTaskDetail.Location = new Point(3, 24);
            lblTaskDetail.Name = "lblTaskDetail";
            lblTaskDetail.Size = new Size(223, 50);
            lblTaskDetail.TabIndex = 15;
            lblTaskDetail.Text = "Task details";
            // 
            // frmMain
            // 
            AcceptButton = btnAddTask;
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1773, 1054);
            Controls.Add(pnlTaskDetails);
            Controls.Add(btnDeleteTask);
            Controls.Add(btnReopenTask);
            Controls.Add(btnCompleteTask);
            Controls.Add(dgvTasks);
            Controls.Add(label2);
            Controls.Add(pnlTaskViews);
            Controls.Add(btnAddTask);
            Controls.Add(txtTaskName);
            Controls.Add(lblTaskName);
            Margin = new Padding(5, 4, 5, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Tasks Manager";
            pnlTaskViews.ResumeLayout(false);
            pnlTaskViews.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            pnlTaskDetails.ResumeLayout(false);
            pnlTaskDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTaskName;
        private TextBox txtTaskName;
        private Panel pnlTaskViews;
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
        private Panel pnlTaskDetails;
        private Label lblTaskDetail;
        private TextBox txtEditTaskName;
        private Label lblNameRSB;
        private DateTimePicker dtpDueDate;
        private Label lblDueDateRSB;
        private ComboBox cmbSubject;
        private Label lblSubjectRSB;
        private Label lblSubtasks;
        private TextBox txtDescription;
        private Label lblDescription;
        private ComboBox cmbPriority;
        private Label lblPriorityRightSideBar;
        private Button btnDeleteRSB;
        private Button btnRenameRSB;
        private Button btnAddSubTaskRSB;
        private CheckedListBox cblSubtasks;
        private Button btnSaveChanges;
    }
}
