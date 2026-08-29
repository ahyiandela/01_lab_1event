using Registration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Account_Registration
{
    public partial class FrmRegistraion : Form
    {
        public FrmRegistraion()
        {
            InitializeComponent();

            cmbProgram.Items.Add("BSIT");
            cmbProgram.Items.Add("BSCpE");
            cmbProgram.Items.Add("BSMath");
        }

        private void button1_Click(object sender, EventArgs e)
        {

           
            if (string.IsNullOrWhiteSpace(txtStudentNo.Text))
            {
                MessageBox.Show("Student No is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtStudentNo.Focus();
                return;
            }

            if (cmbProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Program.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbProgram.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLastName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFirstName.Focus();
                return;
            }

            if (!long.TryParse(txtAge.Text, out long age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid Age.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAge.Focus();
                return;
            }

            if (!long.TryParse(txtContactNo.Text, out long contact) || txtContactNo.Text.Length < 7)
            {
                MessageBox.Show("Please enter a valid Contact No.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContactNo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAddress.Focus();
                return;
            }

            
            StudentInfoClass.StudentNo = long.Parse(txtStudentNo.Text);
            StudentInfoClass.Program = cmbProgram.Text;
            StudentInfoClass.LastName = txtLastName.Text;
            StudentInfoClass.FirstName = txtFirstName.Text;
            StudentInfoClass.MiddleName = txtMiddleName.Text;
            StudentInfoClass.Age = age;
            StudentInfoClass.ContactNo = contact;
            StudentInfoClass.Address = txtAddress.Text;

            
            FrmConfirm confirmForm = new FrmConfirm();
            if (confirmForm.ShowDialog() == DialogResult.OK)
            {
               
                txtStudentNo.Clear();
                cmbProgram.SelectedIndex = -1;
                txtLastName.Clear();
                txtFirstName.Clear();
                txtMiddleName.Clear();
                txtAge.Clear();
                txtContactNo.Clear();
                txtAddress.Clear();
            }
        }
    }
}