using StudentTaskManager.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentTaskManager.WinForms
{


    public partial class frmManageSubjects : Form
    {
        private readonly clsStudyTaskManager _taskManager;
        public frmManageSubjects(clsStudyTaskManager taskManager)
        {
            InitializeComponent();
            _taskManager = taskManager;
            LoadSubjects();

        }


        // ---------------------------------------------
        private void LoadSubjects()
        {
            // Remove old displayed items without deleting real subjects.
            lstSubjectsMS.Items.Clear();

            // Display each subject's Name property.
            lstSubjectsMS.DisplayMember = nameof(clsSubject.Name);

            foreach (clsSubject subject in _taskManager.GetSubjects())
            {
                // Store the actual subject object in the list.
                lstSubjectsMS.Items.Add(subject);
            }
        }

        private void btnAddTaskMS_Click(object sender, EventArgs e)
        {
            string name = txtSubjectNameMS.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter a subject name.");
                txtSubjectNameMS.Focus();
                return;
            }

            _taskManager.AddSubject(name);
            LoadSubjects();


            txtSubjectNameMS.Clear();
            txtSubjectNameMS.Focus();
        }

        private void btnCloseMS_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDeleteSelectedMS_Click(object sender, EventArgs e)
        {
            if(lstSubjectsMS.SelectedItem is not clsSubject subject)
            {
                MessageBox.Show("Select a subject first.");
                return;
            }

            _taskManager.DeleteSubject(subject);
            LoadSubjects(); 
        }
    }
}
