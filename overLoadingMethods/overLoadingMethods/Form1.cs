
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

namespace overLoadingMethods
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int Calculate(int a, int b)
        {
            return a + b;
        }

        private double Calculate(double a, double b)
        {
            return a + b;
        }
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtBox1.Text);
            int num2 = int.Parse(txtBox2.Text);
            int result = Calculate(num1, num2);
            lblResult.Text = "Результат сложения: " + result;
        }

        private void btnSubtract_Click_1(object sender, EventArgs e)
        {

            int num1 = int.Parse(txtBox1.Text);
            int num2 = int.Parse(txtBox2.Text);
            int result = num1 - num2;
            lblResult.Text = "Результат вычитания: " + result;
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtBox1.Clear();
            txtBox2.Clear();
            lblResult.Text = "";
        }
    }
}
