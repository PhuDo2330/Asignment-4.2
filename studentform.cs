using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Asignment_4._2
{
    public partial class StudentForm : Form
    {
        private TextBox txtId, txtName, txtGpa;
        private Button btnAdd, btnDelete, btnSaveHighest;
        private ListBox lstStudents;
        private List<Student> students = new List<Student>();

        public StudentForm()
        {
            
            SetupControls();
        }

        private void SetupControls()
        {
            this.Text = "Student Management";
            this.Size = new System.Drawing.Size(400, 400);

            Label lblId = new Label { Text = "ID", Location = new System.Drawing.Point(20, 20) };
            txtId = new TextBox { Location = new System.Drawing.Point(100, 20), Width = 200 };

            Label lblName = new Label { Text = "Name", Location = new System.Drawing.Point(20, 60) };
            txtName = new TextBox { Location = new System.Drawing.Point(100, 60), Width = 200 };

            Label lblGpa = new Label { Text = "GPA", Location = new System.Drawing.Point(20, 100) };
            txtGpa = new TextBox { Location = new System.Drawing.Point(100, 100), Width = 200 };

            btnAdd = new Button { Text = "Add", Location = new System.Drawing.Point(20, 140) };
            btnAdd.Click += BtnAdd_Click;

            btnDelete = new Button { Text = "Delete", Location = new System.Drawing.Point(120, 140) };
            btnDelete.Click += BtnDelete_Click;

            btnSaveHighest = new Button { Text = "Save Top GPA", Location = new System.Drawing.Point(220, 140) };
            btnSaveHighest.Click += BtnSaveHighest_Click;

            lstStudents = new ListBox { Location = new System.Drawing.Point(20, 180), Width = 340, Height = 150 };

            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblGpa);
            Controls.Add(txtGpa);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnSaveHighest);
            Controls.Add(lstStudents);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtGpa.Text, out double gpa))
            {
                var student = new Student
                {
                    StudentId = txtId.Text,
                    Name = txtName.Text,
                    GPA = gpa
                };
                students.Add(student);
                lstStudents.Items.Add($"{student.StudentId} - {student.Name} - {student.GPA:F2}");
                txtId.Clear();
                txtName.Clear();
                txtGpa.Clear();
            }
            else
            {
                MessageBox.Show("Invalid GPA");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int index = lstStudents.SelectedIndex;
            if (index >= 0)
            {
                students.RemoveAt(index);
                lstStudents.Items.RemoveAt(index);
            }
        }

        private void BtnSaveHighest_Click(object sender, EventArgs e)
        {
            if (students.Count > 0)
            {
                var topStudent = students.OrderByDescending(s => s.GPA).First();
                File.WriteAllText("TopStudent.txt", $"ID: {topStudent.StudentId}, Name: {topStudent.Name}, GPA: {topStudent.GPA:F2}");
                MessageBox.Show("Top GPA student saved to TopStudent.txt");
            }
            else
            {
                MessageBox.Show("No students to evaluate.");
            }
        }
    }
}
