using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace ShiftPush
{
    public class InputSimulatorStrategy : IAutomationStrategy
    {
        private Random rnd = new Random();

        public void
        Execute()
        {
            System.Console.WriteLine("InputSimulatorStrategy");
            KeyCode[] keys = {
    
                KeyCode.CapsLock, 
                KeyCode.NumLock, 
                KeyCode.ScrollLock,    
                KeyCode.Enter, 
                KeyCode.Tab, 
                KeyCode.Space,    
                KeyCode.LeftArrow, 
                KeyCode.RightArrow, 
                KeyCode.UpArrow, 
                KeyCode.DownArrow
};

            int count = rnd.Next(1, 4); // número de teclas a pressionar

            for (int i = 0; i < count; i++)
            {
                var key = keys[rnd.Next(keys.Length)];
                InputSimulator.PressKey(key);
                Thread.Sleep(rnd.Next(100, 500));
            }
        }
    }
}
