using LMS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Assignment_4._3_Solution__LMS_for_Teacher_
{
    public partial class Form2 : Form
    {
        private BindingList<Student> students = new BindingList<Student>();

        public Form2()
        {
            InitializeComponent();

            students.Add(new Student
            {
                StudentId = 1,
                StudentName = "John Wick",
                GPA = 3.5
            });

            students.Add(new Student
            {
                StudentId = 2,
                StudentName = "Jones Smith",
                GPA = 3.9
            });

            dataGridView1.DataSource = students;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Student student = new Student();

            student.StudentId = int.Parse(txtStudentId.Text);
            student.StudentName = txtStudentName.Text;
            student.GPA = double.Parse(txtGPA.Text);

            students.Add(student);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null &&
                dataGridView1.CurrentRow.Index >= 0 &&
                dataGridView1.CurrentRow.Index < students.Count)
            {
                students.RemoveAt(dataGridView1.CurrentRow.Index);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (dataGridView1.CurrentRow != null)
                {
                    string text =
                        "ID: " + dataGridView1.CurrentRow.Cells["StudentId"].Value +
                        "\r\nName: " + dataGridView1.CurrentRow.Cells["StudentName"].Value +
                        "\r\nGPA: " + dataGridView1.CurrentRow.Cells["GPA"].Value;

                    string file = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        "Student.txt");

                    System.IO.File.WriteAllText(file, text);

                    System.Diagnostics.Process.Start("notepad.exe", file);
                }
            }
        }
    }
}