using StudentTaskManager.Core.Models;
using System.Drawing.Text;
using static System.Windows.Forms.AxHost;

namespace StudentTaskManager.WinForms
{
    public partial class frmMain : Form
    {
        // Share one manager across this form's event handlers.
        private readonly clsStudyTaskManager _taskManager = new();

        // The available task views.
        private enum enTaskView
        {
            All,
            Today,
            Overdue,
            Upcoming,
            Completed
        }

        // Remember the selected view between button clicks.
        private enTaskView _currentView = enTaskView.All;

        public frmMain()
        {
            // Create the controls configured in the designer.
            InitializeComponent();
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

            DisplayTasks(_taskManager.GetTasks());
            txtTaskName.Clear();
            txtTaskName.Focus();
        }

        // -------------------------------------------------
        private void DisplayTasks(List<clsStudyTask> tasks)
        {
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

                // ?. reads Name only if Subject isn't null.
                // ?? supplies "No subject" if the result is null.
                string subjectName = task.Subject?.Name ?? "No subject";

                // ?. formats the date only if DueDate has a value.
                // Otherwise, ?? supplies "No date".
                string dueDate =
                    task.DueDate?.ToString("yyyy-MM-dd") ?? "No date";

                // Add values in the same order as the table's columns.
                int rowIndex = dgvTasks.Rows.Add(
                    task.Name,
                    subjectName,
                    dueDate,
                    task.Priority.ToString(), state

                );

                dgvTasks.Rows[rowIndex].Tag = task;
            }




        }


        // ---------------------------------------------
        private void RefreshTasks()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            List<clsStudyTask> tasks;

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

                default:
                    // All is the initial view.
                    tasks = _taskManager.GetTasks();
                    break;
            }

            // Reuse the method that draws the table rows.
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
            DisplayTasks(_taskManager.GetTasks());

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


        // ---------------------------------------------




    }
}