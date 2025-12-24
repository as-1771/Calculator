using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        double firstNumber = 0;
        string operation = "";
        bool isNewNumber = true;

        public Form1()
        {
            InitializeComponent();
        }
        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (labelDisplay.Text == "0" || isNewNumber)
            {
                labelDisplay.Text = btn.Text;
                isNewNumber = false;
            }
            else
            {
                labelDisplay.Text += btn.Text;
            }
        }
        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            firstNumber = double.Parse(labelDisplay.Text);
            operation = btn.Text;   
            isNewNumber = true;

        }

        

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (labelDisplay.Text.Length > 1)
                labelDisplay.Text = labelDisplay.Text.Substring(0, labelDisplay.Text.Length - 1);
            else
                labelDisplay.Text = "0";
        }

        private void buttonCE_Click(object sender, EventArgs e)
        {
            labelDisplay.Text = "0";

        }

        private void button0_Click(object sender, EventArgs e)
        {
           

        }

        private void buttonDot_Click(object sender, EventArgs e)
        {

        }

        private void buttonAns_Click(object sender, EventArgs e)
        {
            double secondNumber = double.Parse(labelDisplay.Text);
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "X":
                    result = firstNumber * secondNumber;
                    break;
                case "÷":
                    result = secondNumber != 0 ? firstNumber / secondNumber : 0;
                    break;
            }

            labelDisplay.Text = result.ToString();
            isNewNumber = true;

        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
           

        }

        private void buttonThree_Click(object sender, EventArgs e)
        {

        }

        private void buttonTwo_Click(object sender, EventArgs e)
        {

        }

        private void buttonOne_Click(object sender, EventArgs e)
        {

        }

        private void buttonMultiplication_Click(object sender, EventArgs e)
        {

        }

        private void buttonFive_Click(object sender, EventArgs e)
        {

        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {

        }

        private void buttonNine_Click(object sender, EventArgs e)
        {

        }

        private void buttonEight_Click(object sender, EventArgs e)
        {

        }

        private void buttonSeven_Click(object sender, EventArgs e)
        {

        }
    }
}
