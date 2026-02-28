using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gepulane_LabAct1_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double basic_income, honorarium_income, other_income, gross_income, regular_deductions, total_deductions, net_income;
            double basic_rate_per_hour, basic_num_of_hours_cutoff;
            double honorarium_rate_per_hour, honorarium_num_of_hours_cutoff;
            double other_rate_per_hour, other_num_of_hours_cutoff;
            double gross_rate_per_hour, gross_num_of_hours_cutoff;

            double.TryParse(textBox3.Text, out basic_rate_per_hour);
            double.TryParse(textBox4.Text, out basic_num_of_hours_cutoff);

            double.TryParse(textBox6.Text, out honorarium_rate_per_hour);
            double.TryParse(textBox7.Text, out honorarium_num_of_hours_cutoff);

            double.TryParse(textBox9.Text, out other_rate_per_hour);
            double.TryParse(textBox10.Text, out other_num_of_hours_cutoff);

            basic_income = basic_rate_per_hour * basic_num_of_hours_cutoff;
            honorarium_income = honorarium_rate_per_hour * honorarium_num_of_hours_cutoff;
            other_income = other_rate_per_hour * other_num_of_hours_cutoff;

            textBox5.Text = basic_income.ToString();
            textBox8.Text = honorarium_income.ToString();
            textBox11.Text = other_income.ToString();


            textBox12.Text = (basic_income + honorarium_income + other_income).ToString();




        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double sss_loan, pag_ibig_loan, faculty_savings_deposit, faculty_savings_loan, salary_loan, other_loans;
            double sss_contribution, phil_health_contribution, pagibig_contribution, income_tax_contribution;
            double total_deduction;
            double gross_income;

            double.TryParse(b.Text, out sss_contribution);
            double.TryParse(bb.Text, out phil_health_contribution);
            double.TryParse(bbb.Text, out pagibig_contribution);
            double.TryParse(bbbb.Text, out income_tax_contribution);

            double.TryParse(c.Text, out sss_loan);
            double.TryParse(cc.Text, out pag_ibig_loan);
            double.TryParse(ccc.Text, out faculty_savings_deposit);
            double.TryParse(cccc.Text, out faculty_savings_loan);
            double.TryParse(ccccc.Text, out salary_loan);
            double.TryParse(cccccc.Text, out other_loans);

            total_deduction = sss_loan + pag_ibig_loan + faculty_savings_loan + salary_loan + other_loans + sss_contribution + phil_health_contribution + pagibig_contribution + income_tax_contribution;
            d.Text = total_deduction.ToString();

            double.TryParse(textBox12.Text, out gross_income);

            textBox13.Text = (gross_income - total_deduction).ToString();
        }
    }
}
