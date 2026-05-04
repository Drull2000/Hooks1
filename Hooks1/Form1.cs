using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;

namespace Hooks1
{
    public partial class Form1 : Form
    {
        private static IntPtr keyboardHookId = IntPtr.Zero;
        private static LowLevelKeyboardProc keyboardProc;

        private static IntPtr mouseHookId = IntPtr.Zero;
        private static LowLevelMouseProc mouseProc;

        private bool isVisible = true;

        public Form1()
        {
            InitializeComponent();

            keyboardProc = klava;
            keyboardHookId = ystanovklava(keyboardProc);

            mouseProc = mishka;
            mouseHookId = ystanovmishka(mouseProc);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            okno(keyboardHookId);
            okno(mouseHookId);
            base.OnFormClosing(e);
        }

        private IntPtr klava(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int vkontakte = Marshal.ReadInt32(lParam);

                bool ctrl = (asyncknopka(Keys.ControlKey) & 0x8000) != 0;
                bool shift = (asyncknopka(Keys.ShiftKey) & 0x8000) != 0;

                if (ctrl && shift && vkontakte == (int)Keys.Q)
                {
                    obscheeokno();
                }
            }

            return sledhook(keyboardHookId, nCode, wParam, lParam);
        }

        private void obscheeokno()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(obscheeokno));
                return;
            }

            if (isVisible)
                this.Hide();
            else
            {
                this.Show();
                this.WindowState = FormWindowState.Normal;
            }

            isVisible = !isVisible;
        }

        private IntPtr mishka(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                bool alt = (asyncknopka(Keys.Menu) & 0x8000) != 0;

                if (alt)
                {
                    MSLLHOOKSTRUCT hook = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);

                    var screen = Screen.PrimaryScreen.Bounds;

                    int centerX = screen.Width / 2;
                    int centerY = screen.Height / 2;

                    int half = 250;

                    int left = centerX - half;
                    int right = centerX + half;
                    int top = centerY - half;
                    int bottom = centerY + half;

                    int x = hook.pt.x;
                    int y = hook.pt.y;

                    if (x < left) x = left;
                    if (x > right) x = right;
                    if (y < top) y = top;
                    if (y > bottom) y = bottom;

                    Cursor.Position = new Point(x, y);
                }
            }

            return sledhook(mouseHookId, nCode, wParam, lParam);
        }

        private static IntPtr ystanovklava(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return ystanovokna(13, proc,
                    modylehandle(curModule.ModuleName), 0);
            }
        }

        private static IntPtr ystanovmishka(LowLevelMouseProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return ystanovokna(14, proc,
                    modylehandle(curModule.ModuleName), 0);
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public int mouseData;
            public int flags;
            public int time;
            public IntPtr dwExtraInfo;
        }

        [DllImport("user32.dll", EntryPoint = "SetWindowsHookEx")]
        private static extern IntPtr ystanovokna(int idHook,
            Delegate lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", EntryPoint = "UnhookWindowsHookEx")]
        private static extern bool okno(IntPtr hhk);

        [DllImport("user32.dll", EntryPoint = "CallNextHookEx")]
        private static extern IntPtr sledhook(IntPtr hhk,
            int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
        private static extern short asyncknopka(Keys vKey);

        [DllImport("kernel32.dll", EntryPoint = "GetModuleHandle")]
        private static extern IntPtr modylehandle(string lpModuleName);
    }
}// дальше у меня просто отключилась фантазия и мне лень было придумывать дальше "креативные" имена для функций