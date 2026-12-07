using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба_14
{
    public interface IWeapon
    {
        string Use();
    }
    internal class Sword : IWeapon 
    {
        public string Use() { return "Удар мечом!"; }
    }
}
