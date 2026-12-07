using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace лаба_14
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSword_Click(object sender, EventArgs e)
        {
            Hero hero = new Hero(new Sword());
            lblResult.Text = hero.Attack();
        }

        private void btnBow_Click(object sender, EventArgs e)
        {
            Hero hero = new Hero(new Bow());
            lblResult.Text = hero.Attack();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hero hero = new Hero(new MagicWand());
            lblResult.Text = hero.Attack();
        }
    }
}
