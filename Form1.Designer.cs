
namespace ChangeCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnCalculate;
        private Button btnExit;
        private Label lblQuarters, lblDimes, lblNickels, lblPennies;
        private Label lblQuartersResult, lblDimesResult, lblNickelsResult, lblPenniesResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.btnCalculate = new Button();
            this.btnExit = new Button();
            this.lblQuarters = new Label();
            this.lblDimes = new Label();
            this.lblNickels = new Label();
            this.lblPennies = new Label();
            this.lblQuartersResult = new Label();
            this.lblDimesResult = new Label();
            this.lblNickelsResult = new Label();
            this.lblPenniesResult = new Label();
            this.SuspendLayout();

            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(30, 30);
            this.lblAmount.Text = "Enter amount in cents:";

            // txtAmount
            this.txtAmount.Location = new System.Drawing.Point(180, 27);
            this.txtAmount.Name = "txtAmount";

            // btnCalculate
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.Location = new System.Drawing.Point(30, 70);
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // btnExit
            this.btnExit.Text = "Exit";
            this.btnExit.Location = new System.Drawing.Point(180, 70);
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // lblQuarters
            this.lblQuarters.AutoSize = true;
            this.lblQuarters.Location = new System.Drawing.Point(30, 120);
            this.lblQuarters.Text = "Quarters:";

            // lblQuartersResult
            this.lblQuartersResult.AutoSize = true;
            this.lblQuartersResult.Location = new System.Drawing.Point(180, 120);

            // lblDimes
            this.lblDimes.AutoSize = true;
            this.lblDimes.Location = new System.Drawing.Point(30, 150);
            this.lblDimes.Text = "Dimes:";

            // lblDimesResult
            this.lblDimesResult.AutoSize = true;
            this.lblDimesResult.Location = new System.Drawing.Point(180, 150);

            // lblNickels
            this.lblNickels.AutoSize = true;
            this.lblNickels.Location = new System.Drawing.Point(30, 180);
            this.lblNickels.Text = "Nickels:";

            // lblNickelsResult
            this.lblNickelsResult.AutoSize = true;
            this.lblNickelsResult.Location = new System.Drawing.Point(180, 180);

            // lblPennies
            this.lblPennies.AutoSize = true;
            this.lblPennies.Location = new System.Drawing.Point(30, 210);
            this.lblPennies.Text = "Pennies:";

            // lblPenniesResult
            this.lblPenniesResult.AutoSize = true;
            this.lblPenniesResult.Location = new System.Drawing.Point(180, 210);

            // Form1
            this.ClientSize = new System.Drawing.Size(350, 270);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblQuarters);
            this.Controls.Add(this.lblQuartersResult);
            this.Controls.Add(this.lblDimes);
            this.Controls.Add(this.lblDimesResult);
            this.Controls.Add(this.lblNickels);
            this.Controls.Add(this.lblNickelsResult);
            this.Controls.Add(this.lblPennies);
            this.Controls.Add(this.lblPenniesResult);
            this.Text = "Change Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtAmount.Text, out int amount) && amount >= 0)
            {
                int quarters = amount / 25;
                amount %= 25;

                int dimes = amount / 10;
                amount %= 10;

                int nickels = amount / 5;
                amount %= 5;

                int pennies = amount;

                lblQuartersResult.Text = quarters.ToString();
                lblDimesResult.Text = dimes.ToString();
                lblNickelsResult.Text = nickels.ToString();
                lblPenniesResult.Text = pennies.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid non-negative integer.");
            }
        }

    }
}
