using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace лаба_14
{
    internal class Hero
    {
        private IWeapon weapon;
        public Hero(IWeapon weapon)
        {
            this.weapon = weapon;
        }
        public string Attack()
        {
            return weapon.Use();
        }
    }
}
    

