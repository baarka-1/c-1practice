using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_calculator2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculateResult_Click(object sender, EventArgs e)
        {


            // Creating Variables
            string studentname;
            double programming, database, networking;

            // Reading Student Name
            studentname = txtStudentName.Text.Trim();

            // Checking Student Name
            if (studentname == "")
            {
                MessageBox.Show("enter name");
                return;
            }

            if(studentname.Any(char.IsDigit))
            {
                MessageBox.Show("name can not contain numbers");
                return;
            }
            if(!char.IsUpper(studentname[0])||
                    !studentname.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("must have capital letter");
                return;
                    
            }
            if (studentname.Length < 3)
            {
                MessageBox.Show(" name must have at least 3 characters");
                return;
            }

            try
            {
                // Reading Marks
                programming = double.Parse(txtProgramming.Text);
                database = double.Parse(txtDatabase.Text);
                networking = double.Parse(txtNetworking.Text);

                // Checking Validation Marks
                if (!validateMarks(programming, database, networking))
                {
                    MessageBox.Show("Please enter marks between 0-100");
                    return;
                }


                // Calculating Total Marks
                double sums = sum(programming, database, networking);
                lblTotal.Text = sums.ToString();

                // Calculating Average
                double avg = averagess(sums);
                lblAverage.Text = avg.ToString("F2");

                // Calculating Grade
                string grade = grades(avg);
                lblGrade.Text = grade;

                // Calculating Result Status
                string status = resultStatus(avg);
                lblStatus.Text = status;
            }
            catch
            {
                MessageBox.Show("Please enter valid marks");
            }
        }

        // Creating Methods

        // Validation Method
        public bool validateMarks(double p, double d, double n)
        {
            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
                return false;

            return true;
        }

        // Sum Method
        public double sum(double p, double d, double n)
        {
            double sum = p + d + n;
            return sum;
        }

        // Average Method
        public double averagess(double total)
        {
            double average = total / 3.0;
            return average;
        }

        // Grade Method
        public string grades(double grades)
        {
            if (grades >= 90)
                return "A";
            else if (grades >= 50)
                return "Pass";
            else
                return "Fail";
        }

        // Result Status Method
        public string resultStatus(double avg)
        {
            if (avg >= 50)
                return "Pass";
            else
                return "Fail";

                    

        }
    }
}

