using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BillingSystem
{
    
    public partial class Form1 : Form
    {
        // Batch ledger accumulators updated via ref parameters
        private int _totalStudentsProcessed = 0;
        private decimal _totalGrossTuition = 0m;
        private decimal _totalScholarshipsAwarded = 0m;
        private decimal _totalNetRevenueCollected = 0m;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string studentId = txtboxID.Text.Trim();
            string firstName = txtboxfirstName.Text.Trim();
            string lastName = txtboxLastName.Text.Trim();
            string middleName = txtboxMiddleName.Text.Trim();
            bool honorTrack = checkBoxHonorstrack.Checked;
            if (firstName == "" || lastName == "")
            {
                MessageBox.Show("Please Input first and last name");
                return;
            }
            //validateID
            if (!IsValidStudentId(studentId))
            {
                MessageBox.Show("Invalid Student ID. Must be 7 characters starting with 'HU' followed by 5 digits (e.g., HU10001).",
                    "Validation Error");
                return;
            }
            //validateCredit

            if (!validateCredit(txtboxCreditHours.Text.Trim(),out int credits))
            {
                MessageBox.Show("credit hours must be Integers and between 3-21");
                return;
            }
            //validate gba
            if(!validateGBA(txtboxCummulativeGBA.Text.Trim(),out double gba))
            {
                MessageBox.Show("GBA must be doube and between 0-4");
                return;
            }
            //validateLab ACTIVITY
            if (!decimal.TryParse(txtboxLabActivityFee.Text.Trim(), out decimal labFee) || labFee < 0m)
            {
                MessageBox.Show(
                    "Invalid Lab/Activity Fee. Enter a non-negative dollar amount.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                
                return;
            }
            //calculateTuitionFee
            decimal adjustedTuition = 0m;
            if (decimal.TryParse(txtboxRatePerCredithour.Text.Trim(),out decimal ratePerCredits) && ratePerCredits > 0)
            {
                adjustedTuition+=calculateTuition(credits, ratePerCredits);
            }
            else
            {
                adjustedTuition+= calculateTuition(credits);
            }
            //calculateDiscount
            decimal discount=ScholarshipDiscountCalculator(adjustedTuition, gba, honorTrack);
            decimal netBalance = NetBalanceCalculator(adjustedTuition, discount, labFee);
            //StandingLabelGenerator
            string StandingLabel = StandingLabelGenerator(gba);
            //recordBatcher
            stateUpdating(ref _totalStudentsProcessed, ref _totalGrossTuition,
                ref _totalScholarshipsAwarded, ref _totalNetRevenueCollected, adjustedTuition, discount, netBalance);
            //displaying the output
            listBox1.Items.Add("This is the students Result");
            listBox1.Items.Add("Firstname: "+firstName);
            listBox1.Items.Add("Middlename: " + middleName);
            listBox1.Items.Add("lastname: " +lastName);
            listBox1.Items.Add("------------------- ");
            listBox1.Items.Add("StudentID: " + studentId);
            listBox1.Items.Add("LabFee: " + labFee);
            listBox1.Items.Add("SCHOLARSHIPS DISCOUNT: " + discount);
            listBox1.Items.Add("STANDING LABEL: " + StandingLabel);
            listBox1.Items.Add("NetBalance: " + netBalance);
            //displayBatchSummary
            displayBatchSummary(_totalStudentsProcessed, _totalGrossTuition, _totalScholarshipsAwarded, _totalNetRevenueCollected);
        }
        public void displayBatchSummary(int totalStudents,decimal totalGross,decimal totalscholar,decimal totalRevenue)
        {
            labelTotalStudents.Text = totalStudents.ToString();
            labelTotalGross.Text = totalGross.ToString();
            labelTotalRevenue.Text = totalRevenue.ToString();
            labelTotalScholarships.Text = totalscholar.ToString();
            decimal averageNet = totalRevenue / totalStudents;
            labelAverageNetBalance.Text = averageNet.ToString();
        }
        public string StandingLabelGenerator(double gba)
        {
            if (gba >= 3.75)
            {
                return "Dean's Honors Standing";
            }
            else if (gba>=2.00 && gba < 3.75)
            {
                return "Good Academic Standing";
            }
            return "Academic Probation";
        }
        public bool IsValidStudentId(string studentId)
        {
            if (studentId == "")
            {
                return false;
            }
            else if(studentId.Length < 7)
            {
                return false;
            }
            else if (!studentId.StartsWith("HU"))
            {
                return false;
            }
            for(int i = 2; i < studentId.Length; i++)
            {
                if (!char.IsDigit(studentId[i]))
                {
                    return false;
                }
            }
            return true;
        }
        public bool validateCredit(string rawData,out int credits)
        {
            if(int.TryParse(rawData,out int parse) && (parse >= 3 && parse <= 21))
            {
                credits = parse;
                return true;
            }
            credits = 0;
            return false;
        }
        public bool validateGBA(string rawgba,out double gba)
        {
            if(double.TryParse(rawgba,out double parsegba) && (parsegba > 0 && parsegba <= 4))
            {
                gba = parsegba;
                return true;
            }
            gba = 0;
            return false;
        }
        public decimal calculateTuition(int creditHours,decimal ratePerCredit = 240m)
        {
            decimal coreTuition = creditHours * ratePerCredit;
            //Evaluate enrollment load tier
            decimal adjustedTuition = 0m;
            if (creditHours < 12)
            {
                adjustedTuition= coreTuition + 75m;
            }
            else if(creditHours>18){
                adjustedTuition = coreTuition + ((creditHours - 18) * 120m);
            }
            else
            {
                adjustedTuition= coreTuition;
            }
            return adjustedTuition;
        }
        public decimal ScholarshipDiscountCalculator(decimal adjustedTuition,double gba,bool honorTrack)
        {
            decimal discount = 0.00m;
            
            if (gba >= 3.80 && gba <= 4.00)
            {
                discount+= adjustedTuition * 0.35m;
                if (honorTrack)
                {
                    discount += adjustedTuition *0.05m;
                    return discount;
                }
                return discount;
            }
            else if(gba>=3.50 && gba <= 3.79)
            {
                discount+= adjustedTuition * 0.2m;
                if (honorTrack)
                {
                    discount += adjustedTuition * 0.05m;
                    return discount;
                }
                return discount;
            }
            else if (gba >= 3.00 && gba <= 3.49)
            {
                discount += adjustedTuition * 0.1m;
                return discount;
            }
            return discount;
        }
        public decimal NetBalanceCalculator(decimal adjustedTuition, decimal discount, decimal labFee)
        {
            decimal netBalance = adjustedTuition - discount + labFee;
            return netBalance;
        }
        public void stateUpdating(ref int studentcount,ref decimal totalAdjustedTuition,ref decimal totalscholarAwards,ref decimal totalNetRevenue,decimal adtuition,decimal discounts,decimal finalBalance)
        {
            studentcount++;
            totalAdjustedTuition += adtuition;
            totalscholarAwards += discounts;
            totalNetRevenue += finalBalance;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            //clearing the textboxes and listbox
            txtboxID.Clear();
            txtboxfirstName.Clear();
            txtboxLastName.Clear();
            txtboxMiddleName.Clear();
            txtboxCreditHours.Clear();
            txtboxCummulativeGBA.Clear();
            txtboxLabActivityFee.Clear();
            txtboxRatePerCredithour.Clear();
            checkBoxHonorstrack.Checked = false;
            listBox1.Items.Clear();
        }
    }
}
