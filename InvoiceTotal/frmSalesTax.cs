using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InvoiceTotal
{
    public partial class frmSalesTax : Form
    {
        public frmSalesTax()
        {
            InitializeComponent();
        }

        // Handles the click event for the OK button
        private void btnOK_Click_1(object sender, EventArgs e)
        {
            // First, validate the data entered by the user
            if (IsValidData())
            {
                // If data is valid, store the entered sales tax percentage in the form's Tag property. The Tag property is used to pass data back to the calling form.
                this.Tag = Convert.ToDecimal(txtTaxPercent.Text);
                this.DialogResult = DialogResult.OK; // Set dialog result to OK
                this.Close(); // Close the form
            }
        }

        // Handles the click event for the Cancel button
        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Set dialog result to Cancel
            this.Close(); // Close the form
        }

        // Checks if the data entered in the sales tax percentage textbox is valid
        public bool IsValidData()
        {
            // This method combines three validation checks:
            // 1. IsPresent: Ensures the textbox is not empty.
            // 2. IsDecimal: Ensures the input can be converted to a decimal number.
            // 3. IsWithinRange: Ensures the decimal number is within the specified valid range (0 to 10, non-inclusive).
            return
                IsPresent(txtTaxPercent, "Sales Tax Percent") &&
                IsDecimal(txtTaxPercent, "Sales Tax Percent") &&
                IsWithinRange(txtTaxPercent, "Sales Tax Percent", 0.000001m, 9.999999m);
        }

        // Checks if a given text box has content (is not empty).
        public bool IsPresent(TextBox textBox, string name)
        {
            // If the textbox is empty, show an error message
            if (textBox.Text == "")
            {
                MessageBox.Show(name + " is a required field.", "Entry Error");
                textBox.Focus(); // Set focus back to the empty textbox
                return false; // Validation failed
            }
            return true; // Validation passed
        }

        // Checks if the text in a given text box can be successfully converted to a decimal
        public bool IsDecimal(TextBox textBox, string name)
        {
            decimal number = 0m;
            // Tries to convert the text to a decimal
            if (Decimal.TryParse(textBox.Text, out number))
            {
                return true; // Conversion successful, validation passed
            }
            else // If conversion fails
            {
                MessageBox.Show(name + " must be a decimal number.", "Entry Error");
                textBox.Focus(); // Set focus back to the textbox with invalid input
                return false; // Validation failed
            }
        }

        // Checks if a decimal value in a given text box falls within a specified numerical range.
        // The range is 'non-inclusive', meaning the value must be strictly greater than min and strictly less than max.
        public bool IsWithinRange(TextBox textBox, string name,
            decimal min, decimal max)
        {
            // Convert the textbox text to a decimal. (Assumes IsDecimal has already passed successfully).
            decimal number = Convert.ToDecimal(textBox.Text);
            // If the number is outside the allowed range (less than or equal to min, OR greater than or equal to max).
            if (number <= min || number >= max)
            {
                // Show an error message indicating the valid range.
                MessageBox.Show(name + " must be between " + min +
                    " and " + max + ".", "Entry Error");
                textBox.Focus(); // Set focus back to the textbox
                return false; // Validation failed
            }
            return true; // Validation passed
        }
    }
}