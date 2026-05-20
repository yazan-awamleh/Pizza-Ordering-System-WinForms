using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class frmMakePizzaForm : Form
    {
        public frmMakePizzaForm()
        {
            InitializeComponent();
        }



     

        void ResetForm()
        {
            // Enable all group boxes
            gbSize.Enabled = true;
            gbCrustTyoe.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;

            // Reset Size 
            rdSmall.Checked = true;

            // Reset Crust Type 
            rdThinCrust.Checked = true;

            //Reset Toppings 
            chExtraCheese.Checked = false;
            chOlives.Checked = false;
            chOnion.Checked = false;
            chMushrooms.Checked = false;
            chGreenPappers.Checked = false;
            chtomatoes.Checked = false;

            // Reset Where To Eat 
            rdEatIn.Checked = true;

            // Enable Order Pizza button 
            btnOrderPizza.Enabled = true;
            UpdateOrderSummary();
        }

        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateCrustType();
            UpdateWhereToEat();
            UpdateTotalPrice();
        }

        float GetSelectedCrustTypePrice()
        {
            if (rdThinCrust.Checked)
                return Convert.ToSingle(rdThinCrust.Tag);
            else
                return Convert.ToSingle(rdThickCrust.Tag);
        }
        float GetSelectedToppingsPrice()
        {
            float ToppingsTotalPrice = 0;

            if (chExtraCheese.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chExtraCheese.Tag);
            if (chMushrooms.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chMushrooms.Tag);
            if (chOlives.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chOlives.Tag);
            if (chGreenPappers.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chGreenPappers.Tag);
            if (chOnion.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chOnion.Tag);
            if (chtomatoes.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chtomatoes.Tag);

            return ToppingsTotalPrice;
        }
        float GetSelectedSizePrice()
        {
            if (rdSmall.Checked)
                return Convert.ToSingle(rdSmall.Tag);
            if (rdMeduim.Checked)
                return Convert.ToSingle(rdMeduim.Tag);
            else
                return Convert.ToSingle(rdLarge.Tag);

        }
        float CalcualteTotalPrice()
        {
            return GetSelectedSizePrice() + GetSelectedCrustTypePrice() + GetSelectedToppingsPrice();
        }
        void UpdateTotalPrice()
        {
            lblPrice.Text = CalcualteTotalPrice().ToString() + "JD";
        }

        void UpdateSize()
        {
           
            if (rdSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }
            if(rdMeduim.Checked)
            {
                lblSize.Text = "Meduim";
                return;
            }
            if(rdLarge.Checked)
            {
                lblSize.Text = "Large";
            }
        }

        void UpdateCrustType()
        {
            

            if(rdThinCrust.Checked)
            {
                lblCrustType.Text = "Thin Crust";
                return;
            }
            if(rdThickCrust.Checked) 
            {
                lblCrustType.Text = "Thick Crust";
                return;
            }
        }

        void UpdateWhereToEat()
        {
            if(rdEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In";
                return;
            }
            if(rdTakeOut.Checked)
            {
                lblWhereToEat.Text = "Take Out";
            }
        }

        void UpdateToppings()
        {
           

            string ToppingsText = "";

            if(chExtraCheese.Checked)
            {
                ToppingsText = "Extra Cheese";
            }
             if (chOnion.Checked)
            {
                ToppingsText += ", Onion";
            }
             if (chMushrooms.Checked)
            {
                ToppingsText += ", Mushrooms";
            }
            if (chOlives.Checked)
            {
                ToppingsText += ", Olives";
            }
            if(chtomatoes.Checked)
            {
                ToppingsText += ", Tomatoes";
            }
            if(chGreenPappers.Checked)
            {
                ToppingsText += ", Green Pappers";
            }

            if (ToppingsText.StartsWith(","))
                ToppingsText = ToppingsText.Substring(1, ToppingsText.Length - 1).Trim();

            if (ToppingsText == "")
                ToppingsText = "No Toppings";

         

            lblToppings.Text = ToppingsText;
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            DialogResult msConfirm = MessageBox.Show("Confirm order", "Confirm", MessageBoxButtons.OKCancel, 
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if(msConfirm == DialogResult.OK)
            {
                MessageBox.Show("Order placed successfully." , "Success" , MessageBoxButtons.OK , MessageBoxIcon.Asterisk);
                gbSize.Enabled = false;
                gbCrustTyoe.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
                btnOrderPizza.Enabled = false;
            }
            else if (msConfirm == DialogResult.Cancel)
            {
               // 
            }

            
        }

        private void rdSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rdMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rdLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rdThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary(); 
        }

        private void rdThickCrust_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }


        private void rdEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rdTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chtomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chGreenPappers_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }


        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void frmMakePizzaForm_Load(object sender, EventArgs e)
        {
            ResetForm();
        }

      
    }
}
