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
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        // Stores the current sales tax percentage. This value can be changed by the user
        private decimal salesTaxPercent = 7.75m;

        // Handles the form's load event
        private void frmInvoiceTotal_Load_1(object sender, EventArgs e)
        {
            // Sets the text of the sales tax label to display the initial percentage
            lblTax.Text = $"Tax ({salesTaxPercent.ToString("n2")}%):";
        }

        // Handles the click event of the Calculate button
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Checks if the data entered by the user is valid before proceeding with calculations
            if (IsValidData())
            {
                // Converts the product total text from the textbox to a decimal number
                decimal productTotal = Convert.ToDecimal(txtProductTotal.Text);
                decimal discountPercent = .0m; // Initializes discount percentage to 0

                // Determines the discount percentage based on the product total
                if (productTotal < 100)
                    discountPercent = .0m;
                else if (productTotal >= 100 && productTotal < 250)
                    discountPercent = .1m;
                else if (productTotal >= 250)
                    discountPercent = .25m;

                // Calculates the discount amount
                decimal discountAmount = productTotal * discountPercent;
                decimal subtotal = productTotal - discountAmount;
                decimal tax = subtotal * salesTaxPercent / 100;
                decimal total = subtotal + tax;

                // Displays the calculated discount amount, subtotal, tax, and total in their respective text boxes, formatted as currency
                txtDiscountAmount.Text = discountAmount.ToString("c");
                txtSubtotal.Text = subtotal.ToString("c");
                txtTax.Text = tax.ToString("c");
                txtTotal.Text = total.ToString("c");

                // Sets the focus back to the product total text box
                txtProductTotal.Focus();
            }
        }

        // Handles the click event of the Change Percent button
        private void btnChangePercent_Click_1(object sender, EventArgs e)
        {
            // Create an instance of the Sales Tax form
            frmSalesTax salesTaxForm = new frmSalesTax();

            // Display the Sales Tax form as a dialog and get the result
            DialogResult result = salesTaxForm.ShowDialog();

            // If the user clicked OK on the Sales Tax form:
            if (result == DialogResult.OK)
            {
                // Retrieves the new sales tax percentage from the Sales Tax form's Tag property and updates the salesTaxPercent variable
                salesTaxPercent = (decimal)salesTaxForm.Tag;
                // Updates the sales tax label on the main form to show the new percentage
                lblTax.Text = $"Tax ({salesTaxPercent.ToString("n2")}%):";
                // Triggers a recalculation of the invoice totals to reflect the new tax rate immediately
                btnCalculate_Click(sender, e);
            }
            // Disposes of the Sales Tax form instance to free up resources
            salesTaxForm.Dispose();
        }

        // Validates the data entered in the product total text box
        public bool IsValidData()
        {
            // Checks if the product total is present, is a valid decimal, and is within the specified range
            return
                IsPresent(txtProductTotal, "Subtotal") &&
                IsDecimal(txtProductTotal, "Subtotal") &&
                IsWithinRange(txtProductTotal, "Subtotal", 0, 1000000);
        }

        // Checks if a text box contains any input
        public bool IsPresent(TextBox textBox, string name)
        {
            if (textBox.Text == "") // If the text box is empty
            {
                MessageBox.Show(name + " is a required field.", "Entry Error"); // Shows an error message
                textBox.Focus(); // Sets focus back to the empty text box
                return false; // Returns false, indicating validation failed
            }
            return true; // Returns true, indicating validation passed
        }

        // Checks if the text in a text box can be converted to a decimal number
        public bool IsDecimal(TextBox textBox, string name)
        {
            decimal number = 0m;
            // Tries to parse the text to a decimal
            if (Decimal.TryParse(textBox.Text, out number))
            {
                return true; // Returns true if parsing is successful
            }
            else // If parsing fails
            {
                MessageBox.Show(name + " must be a decimal number.", "Entry Error"); // Shows an error message
                textBox.Focus(); // Sets focus back to the text box with invalid input
                return false; // Returns false, indicating validation failed
            }
        }

        // Checks if a numeric value in a text box falls within a specified range (non-inclusive)
        public bool IsWithinRange(TextBox textBox, string name,
            decimal min, decimal max)
        {
            // Converts the text box content to a decimal number. This assumes IsDecimal has already passed
            decimal number = Convert.ToDecimal(textBox.Text);

            // Checks if the number is less than or equal to the minimum OR greater than or equal to the maximum
            if (number <= min || number >= max)
            {
                // Shows an error message if the number is out of range
                MessageBox.Show(name + " must be between " + min +
                    " and " + max + " (non-inclusive).", "Entry Error");
                textBox.Focus(); // Sets focus back to the text box
                return false; // Returns false, indicating validation failed
            }
            return true; // Returns true, indicating validation passed
        }

        // Handles the click event of the Exit button, closing the form
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
