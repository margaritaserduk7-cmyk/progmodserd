using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace лаба13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void ShowAttack(IAttacker character)
        {
            lblResult.Text = character.Attack();
        }

        private void ShowHeal(IHealer character)
        {
            lblResult.Text = character.Heal();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ShowAttack(new Warrior());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowHeal(new Healer());
        }
    }
}
