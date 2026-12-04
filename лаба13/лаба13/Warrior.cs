using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба13
{
   public class Warrior: IAttacker
    {
        public string Attack()
        {
            return "Воин атаковал мечом .";
        }
    }
}
