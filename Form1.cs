using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BasicCalculator
{
    //Lets update our program to add more numbers!
    public partial class BasicCalculator : Form
    {
        public int NumberVar;
        public int Runningtotal;
        public string Operation;

        /* This isnt the best method, but the one we will use. */

        public BasicCalculator()
        {
            InitializeComponent();
        }
        private void CalcText1_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddBut_Click(object sender, EventArgs e)
        {
            NumberVar = int.Parse(CalcText1.Text);
            Operation = "+";
            CalcText1.Clear();
        }

        private void SubBut_Click(object sender, EventArgs e)
        {
            NumberVar = int.Parse(CalcText1.Text);
            Operation = "-";
            CalcText1.Clear();

        }
        private void EqualBut_Click(object sender, EventArgs e)
        {
            int Numbertwo =  int.Parse(CalcText1.Text);
            int Solution = 0;
            switch(Operation)
            {
                case "+":
                    Solution = NumberVar + Numbertwo;
                    break;
                case "-":
                    Solution = NumberVar - Numbertwo;
                    break;
                case "*":
                    Solution = NumberVar * Numbertwo;
                    break;
                case "/":
                    Solution = NumberVar / Numbertwo;
                    break;
            }
            CalcText1.Text = Solution.ToString();

            
        }

        private void ClearBut_Click(object sender, EventArgs e)
        {
            CalcText1.Clear();
            Operation = "";
            NumberVar = 0;
        }

        // Number
        // Buttons
        private void ButNum1_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 1;

        }

        private void ButNum2_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 2;

        }

        private void ButNum3_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 3;

        }

        private void ButNum4_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 4;
        }

        private void ButNum5_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 5;
        }

        private void ButNum6_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 6;
        }

        private void ButNum7_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 7;
        }

        private void ButNum8_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 8;
        }

        private void ButNum9_Click(object sender, EventArgs e)
        {
            CalcText1.Text += 9;
        }
    }
}
