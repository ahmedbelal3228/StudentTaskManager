using StudentTaskManager.Core.Models;
using StudentTaskManager.Data;
using Microsoft.Data.Sqlite;

namespace StudentTaskManager.WinForms
{
    public partial class frmMain : Form
    {
        // Share one manager across this form's event handlers.
        private readonly clsStudyTaskManager _taskManager = new();

        // Ignore ItemCheck handling while displaying saved completion states.
        // The event still fires, but its handler returns without saving.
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

        // CONSTRUCTOR
        // ---------------------------------------------
        public frmMain()
        {
            InitializeComponent();

            cmbPriority.DataSource =
                Enum.GetValues(typeof(enTaskPriority));

            cmbPriority.SelectedItem = enTaskPriority.None;

            // --------------------
            // Restore subjects first because tasks can reference them.
            foreach (var row in clsSubjectData.GetAll())
            {
                _taskManager.AddSubject(row.Name, row.SubjectId);
            }

            // Read saved tasks, preserving their IDs and subject references.
            List<clsSubject> subjects = _taskManager.GetSubjects();
            List<clsStudyTask> tasks = clsTaskData.GetAll(subjects);

            foreach (clsStudyTask task in tasks)
            {
                // Restore each parent's saved subtasks before displaying it.
                List<clsSubTask> subTasks = clsSubTaskData.GetAll(task.TaskId);

                foreach (clsSubTask subTask in subTasks)
                {
                    task.AddSubTask(subTask);
                }

                _taskManager.AddTask(task);
            }
            // --------------------

            LoadSubjectChoices();
            LoadSidebarSubjects();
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

            try
            {
                // --------------------
                // Create one task, save its values, and assign its generated ID.
                clsStudyTask task = new clsStudyTask(taskName);

                long taskId = clsTaskData.Add(task);
                task.AssignTaskId(taskId);

                // Store the same object in the manager's in-memory list.
                _taskManager.AddTask(task);
                // --------------------

                RefreshTasks();
                txtTaskName.Clear();
                txtTaskName.Focus();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not save the task: {ex.Message}");
            }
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
        // ---------------------------------------------
        /// <summary>
        /// Refreshes the task table using the active filter
        /// and updates the filter buttons.
        /// </summary>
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
        // *******************************************************
        private void LoadSelectedTaskDetails()
        {
            // Clear old details when no task is available.
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                txtEditTaskName.Clear();
                txtDescription.Clear();

                dtpDueDate.Value = DateTime.Today;
                dtpDueDate.Checked = false;

                cmbPriority.SelectedItem = enTaskPriority.None;

                // Index 0 is "No subject"; -1 means nothing is selected.
                cmbSubject.SelectedIndex =
                    cmbSubject.Items.Count > 0 ? 0 : -1;

                // Remove subtasks belonging to the previously selected task.
                cblSubtasks.Items.Clear();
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
                cmbSubject.SelectedIndex =
                    cmbSubject.Items.Count > 0 ? 0 : -1;
            }
            else
            {
                // Select the same subject object held by the manager.
                cmbSubject.SelectedItem = task.Subject;
            }
            // ------------

            // SUBTASKS
            // LoadSubTasks already clears the checklist with its loading guard active.
            LoadSubTasks(task);
            // ------------
        }


        // Fill the Subject dropdown with existing subjects and "No subject" is there isn't any
        // *******************************************************
        // ---------------------------------------------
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
            ChangeTaskCompletion(true);
        }

        // ---------------------------------------------
        private void btnReopenTask_Click(object sender, EventArgs e)
        {
            ChangeTaskCompletion(false);
        }

        // ---------------------------------------------
        /// <summary>
        /// Saves the requested completion state before changing the original task.
        /// </summary>
        private void ChangeTaskCompletion(bool isComplete)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            if (task.IsComplete == isComplete)
                return; // Already in the requested state.

            // --------------------
            // Copy saved details so this operation changes only completion.
            clsStudyTask editedTask = new clsStudyTask(
                task.Name,
                task.Subject,
                task.DueDate,
                task.Priority,
                task.Description,
                task.TaskId);

            if (isComplete)
            {
                editedTask.MarkTaskComplete();
            }
            // Otherwise, the new object's default incomplete state is correct.
            // --------------------

            try
            {
                bool updated = clsTaskData.Update(editedTask);

                if (!updated)
                {
                    MessageBox.Show("This task was not found in the database.");
                    return;
                }

                // Change the original object after database saving succeeds.
                if (isComplete)
                {
                    _taskManager.CompleteTask(task);
                }
                else
                {
                    _taskManager.ReopenTask(task);
                }

                RefreshTasks();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not change completion: {ex.Message}");
            }
        }

        // ---------------------------------------------
        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            try
            {
                // Delete the saved row before removing the in-memory object.
                bool deleted = clsTaskData.Delete(task.TaskId);

                if (!deleted)
                {
                    MessageBox.Show("This task was not found in the database.");
                    return;
                }

                _taskManager.DeleteTask(task);
                RefreshTasks();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not delete the task: {ex.Message}");
            }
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

        // ---------------------------------------------
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            string name = txtEditTaskName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Task name cannot be empty.");
                txtEditTaskName.Focus();
                return;
            }

            if (cmbPriority.SelectedItem is not enTaskPriority priority)
            {
                MessageBox.Show("Choose a priority.");
                return;
            }

            DateOnly? dueDate = dtpDueDate.Checked
                ? DateOnly.FromDateTime(dtpDueDate.Value)
                : null;

            clsSubject? subject = cmbSubject.SelectedItem as clsSubject;

            // --------------------
            // Prepare proposed changes without modifying the original task.
            clsStudyTask editedTask = new clsStudyTask(
                name,
                subject,
                dueDate,
                priority,
                txtDescription.Text,
                task.TaskId);

            // Saving details must preserve the existing completion state.
            if (task.IsComplete)
            {
                editedTask.MarkTaskComplete();
            }
            // --------------------

            try
            {
                bool updated = clsTaskData.Update(editedTask);

                if (!updated)
                {
                    MessageBox.Show("This task was not found in the database.");
                    return;
                }

                // --------------------
                // Apply changes to the existing object only after saving succeeds.
                // Keeping that object also preserves its in-memory subtasks.
                _taskManager.RenameTask(task, editedTask.Name);
                _taskManager.SetTaskDueDate(task, editedTask.DueDate);
                _taskManager.SetTaskDescription(task, editedTask.Description);
                _taskManager.SetTaskPriority(task, editedTask.Priority);
                _taskManager.AssignTaskToSubject(task, editedTask.Subject);
                // --------------------

                RefreshTasks();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not save changes: {ex.Message}");
            }
        }

        private void btnManageSubjects_Click(object sender, EventArgs e)
        {
            using (frmManageSubjects form = new frmManageSubjects(_taskManager))
            {
                form.ShowDialog(this);
            }
            // Refresh subject controls after the dialog closes.
            LoadSidebarSubjects();
            LoadSubjectChoices();
            RefreshTasks();
        }

        private void lstSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clearing or reloading the list also raises this event.
            if (lstSubjects.SelectedIndex < 0)
                return;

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

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter a subtask name:",
                "Add subtask",
                "").Trim();

            // Cancel or empty input leaves everything unchanged.
            if (string.IsNullOrWhiteSpace(name))
                return;

            try
            {
                // --------------------
                // Save first, then attach the same object to its parent.
                clsSubTask subTask = new clsSubTask(name);
                long subTaskId = clsSubTaskData.Add(task.TaskId, subTask);
                subTask.AssignSubTaskId(subTaskId);
                task.AddSubTask(subTask);
                // --------------------

                LoadSubTasks(task);
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not add the subtask: {ex.Message}");
            }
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

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter the new subtask name:",
                "Rename subtask",
                subTask.Name).Trim();

            if (string.IsNullOrWhiteSpace(name))
                return;

            // --------------------
            // Prepare the rename without changing the original object yet.
            clsSubTask editedSubTask = new clsSubTask(name, subTask.SubTaskId);

            // Renaming must preserve completion.
            if (subTask.IsComplete)
            {
                editedSubTask.MarkComplete();
            }
            // --------------------

            try
            {
                bool updated = clsSubTaskData.Update(editedSubTask);

                if (!updated)
                {
                    MessageBox.Show("This subtask was not found in the database.");
                    return;
                }

                // Apply the rename in memory only after saving succeeds.
                subTask.Rename(name);
                LoadSubTasks(task);
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not rename the subtask: {ex.Message}");
            }
        }

        private void btnDeleteRSB_Click(object sender, EventArgs e)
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

            // Use the parent's list position, independent of checklist sorting.
            List<clsSubTask> subTasks = task.GetSubTasks();
            int subTaskIndex = subTasks.IndexOf(subTask);

            if (subTaskIndex < 0)
            {
                MessageBox.Show("This subtask doesn't belong to the selected task.");
                return;
            }

            try
            {
                bool deleted = clsSubTaskData.Delete(subTask.SubTaskId);

                if (!deleted)
                {
                    MessageBox.Show("This subtask was not found in the database.");
                    return;
                }

                // Remove from memory only after database deletion succeeds.
                task.DeleteSubTask(subTaskIndex);
                LoadSubTasks(task);
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not delete the subtask: {ex.Message}");
            }
        }

        private void cblSubtasks_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Displaying saved checkmarks must not trigger database updates.
            if (_loadingSubTasks)
                return;

            if (cblSubtasks.Items[e.Index] is not clsSubTask subTask)
                return;

            // --------------------
            // ItemCheck runs before the visible checkmark changes.
            // Prepare the requested state without changing the original object.
            clsSubTask editedSubTask = new clsSubTask(
                subTask.Name,
                subTask.SubTaskId);

            bool isComplete = e.NewValue == CheckState.Checked;

            if (isComplete)
            {
                editedSubTask.MarkComplete();
            }
            // --------------------

            try
            {
                bool updated = clsSubTaskData.Update(editedSubTask);

                if (!updated)
                {
                    // Cancel the checkbox change because nothing was saved.
                    e.NewValue = e.CurrentValue;
                    MessageBox.Show("This subtask was not found in the database.");
                    return;
                }

                if (isComplete)
                {
                    subTask.MarkComplete();
                }
                else
                {
                    subTask.Reopen();
                }

                // Don't reload the checklist during its ItemCheck event.
            }
            catch (SqliteException ex)
            {
                // Preserve the original checkbox and object state on failure.
                e.NewValue = e.CurrentValue;
                MessageBox.Show(
                    $"Could not save subtask completion: {ex.Message}");
            }
        }



        // ---------------------------------------------

    }
}
