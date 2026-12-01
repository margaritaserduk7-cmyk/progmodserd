using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace компазиция
{
    public class Hous
    {
        private Room LivingRoom;
        private Room bedroom;
        public Hous()
        {
            LivingRoom = new Room { Name = "Living Room" };
            bedroom = new Room { Name = "Bedroom" };
        }
        public string GetRoomsInfo()
        {
            return LivingRoom.Name + ", " + bedroom.Name;
        }
    }
}

