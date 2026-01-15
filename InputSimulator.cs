using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace ShiftPush
{
    public static class InputSimulator
    {
        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);


        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);


        private struct POINT
        {
            public int X;
            public int Y;
        }


        public static void PressKey(KeyCode key)
        {
            byte vkCode = (byte)key;
            keybd_event(vkCode, 0, 0, UIntPtr.Zero); // KEYDOWN
            Thread.Sleep(50);
            keybd_event(vkCode, 0, 2, UIntPtr.Zero); // KEYUP
        }


        public static void SendChar(char c)
        {
            // Verifica se o caractere é maiúsculo ou está na lista de caracteres especiais
            bool shift = char.IsUpper(c) || "~!@#$%^&*()_+{}|:\"<>?".Contains(c.ToString());

            // Pressiona a tecla Shift se necessário
            if (shift) PressKey(KeyCode.Shift);

            // Obtém o código da tecla virtual correspondente ao caractere
            byte vkCode = GetVirtualKeyCode(c);

            // Verifica se o código da tecla virtual é válido
            if (vkCode == 0)
            {
                throw new ArgumentException($"Caractere '{c}' não é suportado.");
            }

            // Pressiona a tecla correspondente
            PressKey((KeyCode)vkCode);

            // Solta a tecla Shift se ela foi pressionada
            if (shift) PressKey(KeyCode.Shift);
        }

        public static void MoveMouseSmooth(int targetX, int targetY)
        {
            GetCursorPos(out POINT start);
            int startX = start.X;
            int startY = start.Y;
            int steps = new Random().Next(15, 30);

            for (int i = 1; i <= steps; i++)
            {
                int x = startX + (targetX - startX) * i / steps;
                int y = startY + (targetY - startY) * i / steps;
                SetCursorPos(x, y);
                Thread.Sleep(new Random().Next(15, 50));
            }
        }

        private static byte GetVirtualKeyCode(char c)
        {
            // Mapeamento básico para letras e números
            if (char.IsLetterOrDigit(c))
            {
                return (byte)char.ToUpper(c);
            }

            // Mapeamento manual para símbolos comuns
            switch (c)
            {
                case ' ':
                    return (byte)KeyCode.Space;
                case '\n':
                    return (byte)KeyCode.Enter;
                case '\t':
                    return (byte)KeyCode.Tab;
                default:
                    return (byte)KeyCode.Space; // fallback
            }
        }

    }
}
