using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace PizzaOrderProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void UpdateTotalPrice()
        {
            lbTotalPrice.Text = "$" + CalculateTotalPrice().ToString();

        }

        float GetSelectedToppingsPrice()
        {
            float price = 0;

            if (cbExtraChees.Checked)
            {
                price += Convert.ToSingle(cbExtraChees.Tag);
            }

            if (cbGreenPeppers.Checked)
            {
                price += Convert.ToSingle(cbGreenPeppers.Tag);
            }

            if (cbMushrooms.Checked)
            {
                price += Convert.ToSingle(cbMushrooms.Tag);
            }

            if (cbOlives.Checked)
            {
                price += Convert.ToSingle(cbOlives.Tag);
            }

            if (cbOnion.Checked)
            {
                price += Convert.ToSingle(cbOnion.Tag);
            }

            if (cbTomatos.Checked)
            {
                price += Convert.ToSingle(cbTomatos.Tag);
            }

            return price;

        }
        float GetSelectedCrustTypePrice()
        {
            if (rbThin.Checked) 
                return Convert.ToSingle(rbThin.Tag);
            else 
                return Convert.ToSingle(rbThick.Tag);
        }
        float GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
            else if (rbMedium.Checked)
            {
                return Convert.ToSingle(rbMedium.Tag);
            }
            else 
            {
                return Convert.ToSingle(rbLarge.Tag);
            }
        }

        float CalculateTotalPrice()
        {
            return GetSelectedSizePrice() + GetSelectedToppingsPrice() + GetSelectedCrustTypePrice();
        }
        void UpdateSize()
        {
            UpdateTotalPrice(); 

            if (rbSmall.Checked)
            { 
                lbSize.Text = "Small";
                return;
            }
            if (rbMedium.Checked)
            { 
                lbSize.Text = "Medium";
                return;
            }
            if (rbLarge.Checked)
            { 
                lbSize.Text = "Large";
                return;
            }

        }

        void UpdateCrustType()
        {
            UpdateTotalPrice();

            if (rbThin.Checked)
            {
                lbCrustType.Text = "Thin Crust";
                return;
            }
            else
                lbCrustType.Text = "Thick Crust";

        }

        void UpdateToppings()
        {
            UpdateTotalPrice();
            string Toppings = ""; 

            if (cbExtraChees.Checked)
            {
                Toppings = "Extra Chees"; 
            }
            if (cbGreenPeppers.Checked)
            {
                Toppings += ", Green Peppers";
            }
            if (cbMushrooms.Checked)
            {
                Toppings += ", Mushrooms";
            }
            if (cbOlives.Checked)
            {
                Toppings += ", Olives";
            }
            if (cbOnion.Checked)
            {
                Toppings += ", Onion";
            }
            if (cbTomatos.Checked)
            {
                Toppings += ", Tomatos";
            }

            if (Toppings.StartsWith(","))
            {
                Toppings = Toppings.Substring(1, Toppings.Length-1).Trim();
            }
            if (Toppings == "")
                Toppings = "No Toppings";

            lbToppings.Text = Toppings;
        }

        void UpdateWhereToEat()
        {
            if (rbEatIn.Checked)
                lbWhereToEat.Text = "Eat In";
            else
                lbWhereToEat.Text = "Take Out";
        }

        void ResetForm()
        {
            gbCrustType.Enabled = true;
            gbSize.Enabled = true;
            gbToppings.Enabled = true; 
            gbWhereToEat.Enabled = true;

            rbMedium.Checked = true;

            cbExtraChees.Checked = false;
            cbMushrooms.Checked = false;
            cbOlives.Checked = false;
            cbOnion.Checked = false;
            cbTomatos.Checked = false;
            cbGreenPeppers.Checked = false;
           
            rbThin.Checked = true;

            rbEatIn.Checked = true;  

            btnOrderPizza.Enabled = true;
        }

        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateWhereToEat();
            UpdateTotalPrice();
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat(); 
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lbTotalPrice_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }



        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OKCancel , MessageBoxIcon.Information);
                btnOrderPizza.Enabled = false;
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbCrustType.Enabled = false;
                gbWhereToEat.Enabled = false;   
            }

        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void cbExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void gbCrustType_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }
    }
}
