using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudResCalculator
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            //creating variable
            string names;
            double programming, database, networking;
            //reading names
            names=txtStudentName.Text.Trim();
            //checking validation
            if(names == "")
            {
                MessageBox.Show("please enter a name");
                return;
            }
            try
            {
                //reading other inputs=Data conversion parse
                programming = double.Parse(txtProgramming.Text);
                database = double.Parse(txtboxDatabase.Text);
                networking = double.Parse(txtboxNetworking.Text);
                //checking validation marks=0-100
                if (ValidateMarks(programming, database, networking)) {
                    MessageBox.Show("Pleasw input 0 to 100");
                    return;
                }

                //sum
                double total=sum(programming, database, networking);
                lblTotal.Text = total.ToString();

                //average
                double avg = average(total);
                lblAverage.Text = avg.ToString("f2");

                //grade
                string grd = grade(avg);
                lblGrade.Text = grd;

                //displaying the status of the student
                lblStatus.Text = status(avg);
            }
            catch (Exception ex){ 
                  MessageBox.Show(ex.Message);
                MessageBox.Show("waxaa la ogolyahy double kaliya");
            }
        }
        //creating methods
        //validation method=checking (marks>0 <100
        public bool ValidateMarks(double p,double d, double n)
        {
            //making Decision
            if(p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100) {
                return true; }
            return false;

        }
        //creating a function to calculate sum
        public double sum(double p, double d, double n) {
            return p + d + n;
        }
        //creating a function to calculate average
        public double average(double total)
        {
            return total / 3;
        }
        //Function to calculate grade
        public string grade(double avg)
        {
            if (avg >= 90)
                return "A";
            else if (avg >= 80)
                return "B";
            else if (avg >= 70)
                return "C";
            else if (avg >= 60)
                return "D";
            else
                return "F";
        }

        //Function to calculate status
        public string status(double avg)
        {
            if (avg >= 50)
            {
                return "passed";
            }
            else
            {
                return "Failed";
            }
        }
    }
}
