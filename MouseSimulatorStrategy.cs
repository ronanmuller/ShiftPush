using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ShiftPush
{
    public class MouseSimulatorStrategy : IAutomationStrategy
    {
        private Random rnd = new Random();

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        public async void Execute()
        {
            System.Console.WriteLine("MouseSimulatorStrategy");

            int screenWidth = GetSystemMetrics(0); // SM_CXSCREEN

            int screenHeight = GetSystemMetrics(1); // SM_CYSCREEN

            // Executa movimentos aleatórios por um tempo determinado
            for (int i = 0; i < 10; i++)
            {
                int newX = rnd.Next(0, screenWidth);
                int newY = rnd.Next(0, screenHeight);

                InputSimulator.MoveMouseSmooth(newX, newY);

                // Espera um tempo aleatório entre 500ms e 3000ms
                int delay = rnd.Next(500, 3000);
                await Task.Delay(delay);
            }
        }
    }
}
