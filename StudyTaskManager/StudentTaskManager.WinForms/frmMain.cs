using StudentTaskManager.Core.Models;
using static System.Windows.Forms.AxHost;

namespace StudentTaskManager.WinForms
{
    public partial class frmMain : Form
    {
        // Share one manager across this form's event handlers.
        private readonly clsStudyTaskManager _taskManager = new();

        public frmMain()
        {
            // Create the controls configured in the designer.
            InitializeComponent();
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
        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            // it will return task object named "task" if not null . 
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }
            _taskManager.CompleteTask(task);

            DisplayTasks(_taskManager.GetTasks());
        }

        private void btnReopenTask_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task)
            {
                MessageBox.Show("Select a task first.");
                return;
            }
            _taskManager.ReopenTask(task);
            DisplayTasks(_taskManager.GetTasks());


        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {

            if (dgvTasks.CurrentRow?.Tag is not clsStudyTask task )
            {
                MessageBox.Show("Select a task first" ) ;
                return; 
            }

            _taskManager.DeleteTask(task);
            DisplayTasks(_taskManager.GetTasks()); 

        }

        // ---------------------------------------------




    }
}