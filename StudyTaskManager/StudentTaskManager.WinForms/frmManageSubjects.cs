using StudentTaskManager.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using StudentTaskManager.Data;
using Microsoft.Data.Sqlite;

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

        // ---------------------------------------------
        private void btnAddTaskMS_Click(object sender, EventArgs e)
        {
            string name = txtSubjectNameMS.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter a subject name.");
                txtSubjectNameMS.Focus();
                return;
            }

            try
            {
                // ------------------
                // Save first. If this fails, don't add an unsaved object to memory.
                long subjectId = clsSubjectData.Add(name);

                // Keep the generated ID in the manager's subject object.
                _taskManager.AddSubject(name, subjectId);
                // -----------------

                LoadSubjects();

                txtSubjectNameMS.Clear();
                txtSubjectNameMS.Focus();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not save the subject: {ex.Message}");
            }
        }


        // ---------------------------------------------
        private void btnCloseMS_Click(object sender, EventArgs e)
        {
            Close();
        }
        
        
        // ---------------------------------------------
        private void btnDeleteSelectedMS_Click(object sender, EventArgs e)
        {
            if (lstSubjectsMS.SelectedItem is not clsSubject subject)
            {
                MessageBox.Show("Select a subject first.");
                return;
            }

            try
            {
                // --------------------
                // Delete the saved row using its database ID.
                bool deleted = clsSubjectData.Delete(subject.SubjectId);

                if (!deleted)
                {
                    MessageBox.Show("This subject was not found in the database.");
                    return;
                }

                // Update memory only after database deletion succeeds.
                // This also clears the subject from its in-memory tasks.
                _taskManager.DeleteSubject(subject);
                // --------------------

                LoadSubjects();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Could not delete the subject: {ex.Message}");
            }
        }
    }
}
