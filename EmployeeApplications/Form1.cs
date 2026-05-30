using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplications
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblFirstName.Text = "";
            lblLastName.Text = "";
            lblSalary.Text = "";
        }

      

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                PartTimeEmployee emp = new PartTimeEmployee(
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtDepartment.Text,
                    txtJobTitle.Text);

                if (!int.TryParse(txtHoursWorked.Text, out int hoursWorked) ||
                    !double.TryParse(txtRatePerHour.Text, out double ratePerHour))
                {
                    MessageBox.Show("Invalid input. Please enter numeric values for hours and rate.");
                    return;
                }

                emp.ComputeSalary(hoursWorked, ratePerHour);

                lblFirstName.Text = $"First Name <{emp.FirstName}>";
                lblLastName.Text = $"Last Name <{emp.LastName}>";
                lblSalary.Text = $"Basic Salary {emp.BasicSalary:N2}";
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred while computing the salary.");
            }
        }
    }
}
