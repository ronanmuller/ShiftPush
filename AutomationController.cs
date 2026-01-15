using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShiftPush
{
    public class AutomationController
    {
        private readonly IAutomationStrategy wordPadStrategy;
        private readonly IAutomationStrategy mouseStrategy;
        private readonly IAutomationStrategy inputStrategy;
        private readonly ScheduleModel scheduleModel;

        private DateTime nextWordPad;
        private DateTime nextMouseMove;
        private DateTime nextSpecialKey;
        private DateTime nextWinKey;
        private DateTime nextInputSim;

        public AutomationController(IAutomationStrategy wordPadStrategy, IAutomationStrategy mouseStrategy, IAutomationStrategy inputStrategy)
        {
            this.wordPadStrategy = wordPadStrategy;
            this.mouseStrategy = mouseStrategy;
            this.inputStrategy = inputStrategy;

            // Instancia o ScheduleModel para fornecer os tempos
            scheduleModel = new ScheduleModel();

            // Inicializa os tempos
            ResetTimers();
        }

        public void Run()
        {
            while (true)
            {
                if (DateTime.Now >= nextWinKey)
                {
                    InputSimulator.PressKey(KeyCode.Shift); // LWin
                    nextWinKey = scheduleModel.NextWinKey;
                }

                if (DateTime.Now >= nextSpecialKey)
                {
                    InputSimulator.PressKey(KeyCode.CapsLock);
                    nextSpecialKey = scheduleModel.NextSpecialKey;
                }

                if (DateTime.Now >= nextMouseMove)
                {
                    mouseStrategy.Execute();
                    nextMouseMove = scheduleModel.NextMouseMove;
                }

                //if (DateTime.Now >= nextWordPad)
                //{
                //    wordPadStrategy.Execute();
                //    nextWordPad = scheduleModel.NextWordPad;
                //}

                if (DateTime.Now >= nextInputSim)
                {
                    inputStrategy.Execute();
                    nextInputSim = scheduleModel.NextInputSim;
                }

                Thread.Sleep(300);
            }
        }

        private void ResetTimers()
        {
            nextWordPad = scheduleModel.NextWordPad;
            nextMouseMove = scheduleModel.NextMouseMove;
            nextSpecialKey = scheduleModel.NextSpecialKey;
            nextWinKey = scheduleModel.NextWinKey;
            nextInputSim = scheduleModel.NextInputSim;
        }
    }
}
