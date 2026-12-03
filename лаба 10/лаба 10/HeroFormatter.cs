using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба_10
{
    internal class HeroFormatter
    {
        public string GetInfo(Hero hero)
        {
            return "Герой: " + hero.Name + "\nУровень: " + hero.Level;
        }
    }
}
