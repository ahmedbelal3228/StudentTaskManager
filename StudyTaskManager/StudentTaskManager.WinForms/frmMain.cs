using StudentTaskManager.Core.Models;
using System.Drawing.Text;
using static System.Windows.Forms.AxHost;

namespace StudentTaskManager.WinForms
{
    public partial class frmMain : Form
    {
        // Share one manager across this form's event handlers.
        private readonly clsStudyTaskManager _taskManager = new();


        // telling the checklist “I’m just displaying the saved checkmark. Don’t treat this as a user edit.”
        // this prevents him from triggering the ItemCheck event . when loading or updating the checklist
        private bool _loadingSubTasks;

        // The available task views.
        private enum enTaskView
        {
            All,
            Today,
            Overdue,
            Upcoming,
            Completed, 
            Subject
        }

        // Remember the selected view between button clicks.
        private enTaskView _currentView = enTaskView.All;

        public frmMain()
        {
            // Create the controls configured in the designer.
            InitializeComponent();
            // Store enum values in the dropdown, not just their text.
            cmbPriority.DataSource = Enum.GetValues(typeof(enTaskPriority));
            cmbPriority.SelectedItem = enTaskPriority.None;
            LoadSubjectChoices();

            RefreshTasks();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {

            string taskName = txtTaskName.Text.Trim();

            if (string.IsNullOrWhiteSpace(taskName))
            {
                MessageBox.Show("Enter a task name.");
                txtTaskName.Focus();
                return;
            }

            _taskManager.AddTask(taskName);

            RefreshTasks(); 
            txtTaskName.Clear();
            txtTaskName.Focus();
        }

        // ---------------------------------------------
        private void DisplayTasks(List<clsStudyTask> tasks)
        {
            // Clear displayed rows without deleting the manager's tasks.
            dgvTasks.Rows.Clear();

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            foreach (clsStudyTask task in tasks)
            {
                string state;

                if (task.IsComplete)
                    state = "Completed";
                else if (task.IsOverdue(today))
                    state = "Overdue";
                else
                    state = "Pending";

                // Use fallback text when the subject or date is missing.
                string subjectName = task.Subject?.Name ?? "No subject";
                string dueDate =
                    task.DueDate?.ToString("yyyy-MM-dd") ?? "No date";

                // Values follow the table's column order.
                int rowIndex = dgvTasks.Rows.Add(
                    task.Name,
                    subjectName,
                    dueDate,
                    task.Priority.ToString(),
                    state
                );

                // Link this displayed row to its actual task object.
                dgvTasks.Rows[rowIndex].Tag = task;
            }

            // All rows now have their Tags assigned.
            // Load the selected task, or clear the details if no row exists.
            LoadSelectedTaskDetails();
        }


        // ---------------------------------------------
        private void RefreshTasks()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            List<clsStudyTask> tasks;

            // --------------------
            // If the subject list was cleared, return to All Tasks.
            if (_currentView == enTaskView.Subject &&
                lstSubjects.SelectedIndex < 0)
            {
                _currentView = enTaskView.All;
            }

            // Clear the subject selection when a view button is used.
            if (_currentView != enTaskView.Subject)
            {
                lstSubjects.ClearSelected();
            }
            // --------------------

            switch (_currentView)
            {
                case enTaskView.Today:
                    tasks = _taskManager.GetTodayTasks(today);
                    break;

                case enTaskView.Overdue:
                    tasks = _taskManager.GetOverdueTasks(today);
                    break;

                case enTaskView.Upcoming:
                    tasks = _taskManager.GetUpcomingTasks(today);
                    break;

                case enTaskView.Completed:
                    tasks = _taskManager.GetCompletedTasks();
                    break;

                // --------------------
                case enTaskView.Subject:
                    {
                        tasks = new List<clsStudyTask>();

                        // Real subjects become objects; "No subject" becomes null.
                        clsSubject? selectedSubject =
                            lstSubjects.SelectedItem as clsSubject;

                        foreach (clsStudyTask task in _taskManager.GetTasks())
                        {
                            // A null subject also matches tasks without a subject.
                            if (task.Subject == selectedSubject)
                            {
                                tasks.Add(task);
                            }
                        }

                        break;
                    }
                // --------------------

                default:
                    tasks = _taskManager.GetTasks();
                    break;
            }

            // Draw the matching tasks and update button highlighting.
            DisplayTasks(tasks);
            UpdateFilterButtons();
        }


        // ---------------------------------------------
        private void UpdateFilterButtons()
        {
            Color selected = Color.FromArgb(214, 233, 255);
            Color normal = Color.FromArgb(245, 246, 248);

            // Each button is blue only when its view is active.
            btnAllTasks.BackColor =
                _currentView == enTaskView.All ? selected : normal;

            btnToday.BackColor =
                _currentView == enTaskView.Today ? selected : normal;

            btnOverdue.BackColor =
                _currentView == enTaskView.Overdue ? selected : normal;

            btnUpcoming.BackColor =
                _currentView == enTaskView.Upcoming ? selected : normal;

            btnCompleted.BackColor =
                _currentView == enTaskView.Completed ? selected : normal;
        }


        // *******************************************************
        private void LoadSelectedTaskDetails()
        {
            // Clear old details when no task is available.
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                txtEditTaskName.Clear();
                txtDescription.Clear();
                dtpDueDate.Checked = false;

                cmbPriority.SelectedItem = enTaskPriority.None;

                // Index 0 is "No subject"; -1 means nothing is selected.
                cmbSubject.SelectedIndex = cmbSubject.Items.Count > 0 ? 0 : -1;
                return;
            }

            // Display the task's values without modifying the task.
            txtEditTaskName.Text = task.Name;
            txtDescription.Text = task.Description;

            // ------------
            // DATE
            // The picker needs a date even when unchecked.
            dtpDueDate.Value = task.DueDate.HasValue
                ? task.DueDate.Value.ToDateTime(TimeOnly.MinValue)
                : DateTime.Today;

            dtpDueDate.Checked = task.DueDate.HasValue;
            // ------------

            // Select the task's stored priority.
            cmbPriority.SelectedItem = task.Priority;

            // ------------
            // SUBJECT 
            if (task.Subject is null)
            {
                // The first dropdown item represents no subject.
                cmbSubject.SelectedIndex = cmbSubject.Items.Count > 0 ? 0 : -1;
            }
            else
            {
                // Select the actual subject object stored in the dropdown.
                cmbSubject.SelectedItem = task.Subject;
            }
            // -----------
            // SUBTASKS
            cblSubtasks.Items.Clear();
            LoadSubTasks(task);  // Load subtasks belonging to this task.

            // -----------




        }// *******************************************************

        // ---------------------------------------------
        // Fill the Subject dropdown with existing subjects and "No subject" is there isn't any
        private void LoadSubjectChoices()
        {
            cmbSubject.Items.Clear();

            // Show each subject's Name instead of its class name.
            cmbSubject.DisplayMember = nameof(clsSubject.Name);

            // This option represents a null subject assignment.
            cmbSubject.Items.Add("No subject");

            foreach (clsSubject subject in _taskManager.GetSubjects())
            {
                // Store the actual subject object in the dropdown.
                cmbSubject.Items.Add(subject);
            }

            cmbSubject.SelectedIndex = 0;
        }

        // ---------------------------------------------
        private void LoadSidebarSubjects()
        {
            // Replace preview items with the manager's real subjects.
            lstSubjects.Items.Clear();
            lstSubjects.DisplayMember = nameof(clsSubject.Name);

            foreach (clsSubject subject in _taskManager.GetSubjects())
            {
                lstSubjects.Items.Add(subject);
            }

            // This is a filter option, not a real subject.
            lstSubjects.Items.Add("No subject");
        }



        // Fill the checklist with the selected task's subtasks.
        // ---------------------------------------------
        private void LoadSubTasks(clsStudyTask task)
        {
            _loadingSubTasks = true;

            try
            {
                cblSubtasks.Items.Clear();
                cblSubtasks.DisplayMember = nameof(clsSubTask.Name);
                foreach (clsSubTask subtask in task.GetSubTasks())
                {
                    // Display its name and check the box if it is complete.
                    cblSubtasks.Items.Add(subtask, subtask.IsComplete);
                }
            }
            finally
            {
                // Restore event handling even if loading fails.

                _loadingSubTasks = false; 
            }
        }

        // --------------------------------------------- ------------------------------- ------------------------------- ------------------------------- ------------------------------- -------------------------------
        // --------------------------------------------- ------------------------------- ------------------------------- ------------------------------- ------------------------------- -------------------------------


        // ---------------------------------------------
        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            // it will return task object named "task" if not null . 
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }
            _taskManager.CompleteTask(task);

            RefreshTasks();
        }

        private void btnReopenTask_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }
            _taskManager.ReopenTask(task);
            RefreshTasks();

        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {

            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first");
                return;
            }

            _taskManager.DeleteTask(task);
            RefreshTasks();

        }

        // ---------------------------------------------
        private void btnAllTasks_Click(object sender, EventArgs e)
        {
            _currentView = enTaskView.All;
            RefreshTasks();
        }

        // ---------------------------------------------
        private void btnToday_Click(object sender, EventArgs e)
        {
            _currentView = enTaskView.Today;
            RefreshTasks();
        }
        // ---------------------------------------------
        private void btnOverdue_Click_1(object sender, EventArgs e)
        {
            _currentView = enTaskView.Overdue;
            RefreshTasks();
        }






        // ---------------------------------------------
        private void btnUpcoming_Click_1(object sender, EventArgs e)
        {
            _currentView = enTaskView.Upcoming;
            RefreshTasks();
        }


        // ---------------------------------------------
        private void btnCompleted_Click_1(object sender, EventArgs e)
        {
            _currentView = enTaskView.Completed;
            RefreshTasks();
        }

        private void dgvTasks_SelectionChanged(object sender, EventArgs e)
        {
            // Load details whenever the current selection changes.
            LoadSelectedTaskDetails();
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            string name = txtEditTaskName.Text.Trim();

            // Validate before changing any task values.
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Task name cannot be empty.");
                txtEditTaskName.Focus();
                return;
            }

            // --------------------
            // Read the selected priority before changing the task.
            if (cmbPriority.SelectedItem is not enTaskPriority priority)
            {
                MessageBox.Show("Choose a priority.");
                return;
            }
            // --------------------

            // Checked means use the date; unchecked means remove it.
            DateOnly? dueDate = dtpDueDate.Checked
                ? DateOnly.FromDateTime(dtpDueDate.Value)
                : null;

            // --------------------
            // Start with no subject assigned.
            clsSubject? subject = null;

            // Index 0 is the "No subject" option.
            if (cmbSubject.SelectedIndex > 0)
            {
                // Read the actual subject object from the dropdown.
                subject = cmbSubject.SelectedItem as clsSubject;
            }
            // --------------------

            _taskManager.RenameTask(task, name);
            _taskManager.SetTaskDueDate(task, dueDate);
            _taskManager.SetTaskDescription(task, txtDescription.Text);

            // --------------------
            // Save the selected priority and subject.
            _taskManager.SetTaskPriority(task, priority);
            _taskManager.AssignTaskToSubject(task, subject);
            // --------------------

            // Update the table while keeping the active filter.
            RefreshTasks();
        }


        private void btnManageSubjects_Click(object sender, EventArgs e)
        {
            using (frmManageSubjects form = new frmManageSubjects(_taskManager))
            {
                form.ShowDialog(this);
            }
            // Run after the dialog closese so that the chnages appear in the main form
            LoadSidebarSubjects();
            LoadSubjectChoices();
            RefreshTasks();
        }

        private void lstSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {
               // Clearing or reloading the list also triggers this event.
    // Ignore it when no item is selected.
    if (lstSubjects.SelectedIndex < 0)
        return;

    // Show tasks belonging to the selected subject.
    _currentView = enTaskView.Subject;
    RefreshTasks();
        }

        private void btnAddSubTaskRSB_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            // Show a small input dialog. Cancel returns an empty string.
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter a subtask name:",
                "Add subtask",
                ""
            ).Trim();

            // Ignore cancelled, empty, or whitespace-only input.
            if (string.IsNullOrWhiteSpace(name))
                return;

            // The parent task owns and manages its subtasks.
            task.AddSubTask(name);

            // Refresh only this checklist, keeping the current task selected.
            LoadSubTasks(task);
        }

        private void btnRenameRSB_Click_1(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            if (cblSubtasks.SelectedItem is not clsSubTask subTask)
            {
                MessageBox.Show("Select a subtask first.");
                return;
            }

            // Pre-fill the dialog with the current name.
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter the new subtask name:",
                "Rename subtask",
                subTask.Name
            ).Trim();

            // Cancel or empty input leaves the subtask unchanged.
            if (string.IsNullOrWhiteSpace(name))
                return;

            subTask.Rename(name);
            LoadSubTasks(task);
        }

        private void btnDeleteRSB_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            int subtaskIndex = cblSubtasks.SelectedIndex;
            if (subtaskIndex < 0)
            {
                MessageBox.Show("Select a subtask first.");
                return;
            }

            task.DeleteSubTask(subtaskIndex);
            LoadSubTasks(task);
        }

        private void cblSubtasks_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // checks wehter it's triggered from a user check, or from updating or reloading the checklist
            if (_loadingSubTasks)
                return;

            if (cblSubtasks.Items[e.Index] is not clsSubTask subTask)
                return;

            // if it wasn't completed -> mark it checked, if it's already completed -> reopen it . 
            if (e.NewValue == CheckState.Checked)
                subTask.MarkComplete();

            else
                subTask.Reopen(); 
        }




        // ---------------------------------------------




    }
}