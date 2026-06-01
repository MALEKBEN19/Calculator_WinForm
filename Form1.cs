using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calaculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            

        }


        void InsertADigit(Button Mybtn,EventArgs g,int Digit=0)
        {
            txbScreen.Text = txbScreen.Text + Digit.ToString();
        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e);
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e,1);
        }

        private void btnTwo_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e,2);
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e, 3);
        }

        private void btnFour_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e, 4);
        }

        private void btnFive_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e, 5);
        }

        private void btnSix_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e, 6);
        }

        private void btnSeven_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e, 7);
        }

        private void btnEight_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e, 8);
        }

        private void btnNine_Click(object sender, EventArgs e)
        {
            InsertADigit((Button)sender, e, 9);
        }


        void InsertAnOperator(char Operator)
        {
            string [] Parts = txbScreen.Text.Split(' ');
            if (Parts.Length >= 3)
            {
                CalculatorResult();
            }
            txbScreen.Text = txbScreen.Text + " " + Operator.ToString() + " ";
        }

        private void btnMultiplication_Click(object sender, EventArgs e)
        {
            InsertAnOperator('*');
        }

        private void btnSubtraction_Click(object sender, EventArgs e)
        {
            InsertAnOperator('-');

        }

        private void btnaddition_Click(object sender, EventArgs e)
        {
            InsertAnOperator('+');

        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            InsertAnOperator('/');

        }

        void CalculatorResult()
        {
            string[] parts = txbScreen.Text.Split(' ');

            if (parts.Length >= 3)
            {
                double Number1=double.Parse(parts[0]);
                string Opt = parts[1];
                double Number2 = double.Parse(parts[2]);
                double Result = 0;
                switch (Opt)
                {
                    case "+":
                        Result=Number1+Number2;
                        break;
                    case "-":
                        Result = Number1 - Number2;
                        break;
                    case "*":
                        Result = Number1 * Number2;
                        break;
                    case "/":
                        if (Number2 != 0){
                            Result = Number1 / Number2;
                        }
                        else
                        {
                            txbScreen.Text = "Error";
                            return;
                        }
                        break;

                }


                txbScreen.Text =Result.ToString();
            

            }

        }


        private void btnEqual_Click(object sender, EventArgs e)
        {
            CalculatorResult();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txbScreen.Clear();
        }

        private void btnDeleteOnChar_Click(object sender, EventArgs e)
        {
            if (txbScreen.Text.Length > 0)
            {
                txbScreen.Text=txbScreen.Text.Substring(0,txbScreen.Text.Length - 1);
            }
            if (txbScreen.Text == "")
            {
                 txbScreen.Text = "0";
            }
        }
    }
}
