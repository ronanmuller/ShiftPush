using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShiftPush
{
    public class WordPadSimulatorStrategy : IAutomationStrategy
    {
        private Random rnd = new Random();

        public void Execute()
        {
            System.Console.WriteLine("WordPadSimulatorStrategy");

            string tempFile = Path.Combine(Path.GetTempPath(), "temp.txt");
            File.WriteAllText(tempFile, "");

            Process wordpad = Process.Start("write", tempFile);
            Thread.Sleep(3000);

            string[] lines = {
            "Lorem ipsum dolor sit amet,",
            "consectetur adipiscing elit.",
            "Sed do eiusmod tempor incididunt."
        };

            foreach (var line in lines)
            {
                foreach (var c in line)
                {
                    InputSimulator.SendChar(c);
                    Thread.Sleep(rnd.Next(50, 300));
                }

                InputSimulator.PressKey(KeyCode.Enter); // Enter
            }

            Thread.Sleep(10000);
            for (int i = 0; i < 100; i++)
            {

                InputSimulator.PressKey(KeyCode.Backspace); // Backspace
                Thread.Sleep(rnd.Next(50, 150));
            }

            if (!wordpad.HasExited)
                wordpad.Kill();

            File.Delete(tempFile);
        }
    }
}
