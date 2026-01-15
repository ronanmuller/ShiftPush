using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShiftPush
{
    public class ScheduleModel
    {
        private Random rnd = new Random();

        public DateTime NextWordPad => DateTime.Now.AddMinutes(rnd.Next(15, 29));
        public DateTime NextMouseMove => DateTime.Now.AddSeconds(rnd.Next(100, 300));
        public DateTime NextSpecialKey => DateTime.Now.AddSeconds(rnd.Next(200, 900));
        public DateTime NextWinKey => DateTime.Now.AddSeconds(rnd.Next(45, 90));
        public DateTime NextInputSim => DateTime.Now.AddSeconds(rnd.Next(30, 120));

    }
}
