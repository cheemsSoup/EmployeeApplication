using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespace;

namespace EmployeeApplicationv2
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text) ||
            string.IsNullOrEmpty(txtLastName.Text) ||
            string.IsNullOrEmpty(txtDepartment.Text) ||
            string.IsNullOrEmpty(txtJobTitle.Text))
            {
                MessageBox.Show("Please fill in all information needed.",
                    "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtRate.Text, out double ratePerHour))
            {
                MessageBox.Show("Please enter a valid Rate Per Hour.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                return;
            }
            if (!int.TryParse(txtHours.Text, out int hoursWorked))
            {
                MessageBox.Show("Please enter a valid Total Hours.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PartTimeEmployee employee = new PartTimeEmployee(
                txtFirstName.Text,
                txtLastName.Text,
                txtDepartment.Text,
                txtJobTitle.Text);
            employee.computeSalary(hoursWorked, ratePerHour);

            lblFirstName.Text = employee.FirstName;
            lblLastName.Text = employee.LastName;
            lblSalary.Text = employee.getSalary().ToString("F2");
        }
    }
}
