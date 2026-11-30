using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace лабороторная_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Calculator
        {
            public virtual double Calculate(double a, double b)
            {
                return a + b;
            }
        }

        public class SubtractCalculator : Calculator
        {
            public override double Calculate(double a, double b)
            {
                return a - b;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Calculator calculator = new Calculator();
            CalculateAndShow(calculator, "Результат сложения: ");
        }

        private void btnSubstract_Click(object sender, EventArgs e)
        {
            Calculator calculator = new SubtractCalculator();
            CalculateAndShow(calculator, "Результат вычитания: ");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBox1.Clear();
            txtBox2.Clear();
            lblResult.Text = "";
            txtBox1.Focus();
        }
        private void CalculateAndShow(Calculator calculator, string resultText)
        {
            double num1;
            double num2;
            if (!double.TryParse(txtBox1.Text, out num1) ||
                !double.TryParse(txtBox2.Text, out num2))
            {
                lblResult.Text = "Введите два числа.";
                return;
            }
            double result = calculator.Calculate(num1, num2);
            lblResult.Text = resultText + result;
        }
    }
}
