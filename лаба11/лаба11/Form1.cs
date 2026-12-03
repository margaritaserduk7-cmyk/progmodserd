using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace лаба11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private Battle battle = new Battle();
        private void btnSword_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Урон: " + battle.CalculateDamage(new Sword());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Урон: " + battle.CalculateDamage(new Bow());
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Урон: " + battle.CalculateDamage(new Staff());
        }
    }
}
