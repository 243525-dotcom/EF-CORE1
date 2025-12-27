using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EF_CORE1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student student = new Student
            {
                RollNo = Convert.ToInt32(txtRollNo.Text),
                Name = txtName.Text
            };

            StudentDb db = new StudentDb();
            db.Students.Add(student);
            db.SaveChanges();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Student student = new Student
            {
                RollNo = Convert.ToInt32(txtRollNo.Text),
                Name = txtName.Text
            };

            StudentDb db = new StudentDb();
            db.Students.Update(student);
            db.SaveChanges();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Student student = new Student
            {
                RollNo = Convert.ToInt32(txtRollNo.Text),
            };

            StudentDb db = new StudentDb();
            db.Students.Remove(student);
            db.SaveChanges();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int rollno = Convert.ToInt32(txtRollNo.Text);
            StudentDb db = new StudentDb();

            var found = db.Students.FirstOrDefault(s => s.RollNo == rollno);

            if (found != null)
            {
                List<Student> students = new List<Student> { found };
                dataGridView1.DataSource = students;
            }
            else
            {
                MessageBox.Show("Student not found.");
                dataGridView1.DataSource = null;
            }

        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            StudentDb db = new StudentDb();
            dataGridView1.DataSource = db.Students.ToList();

        }
    }
}
