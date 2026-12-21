using System;
using System.Runtime.InteropServices;

namespace MyEmulators2
{
    class ControllerHandler
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct JOYINFOEX
        {
            public uint dwSize;
            public uint dwFlags;
            public uint dwXpos;
            public uint dwYpos;
            public uint dwZpos;
            public uint dwRpos;
            public uint dwUpos;
            public uint dwVpos;
            public uint dwButtons;
            public uint dwButtonNumber;
            public uint dwPOV;
            public uint dwReserved1;
            public uint dwReserved2;
        }

        [DllImport("winmm.dll")]
        private static extern uint joyGetPosEx(uint uJoyID, ref JOYINFOEX pji);

        private const uint JOY_RETURNALL = 0x000000FF;
        private const uint JOYERR_NOERROR = 0;

        public static bool CheckControllerState()
        {
            for (uint id = 0; id < 16; id++)
            {
                JOYINFOEX info = new JOYINFOEX();
                info.dwSize = (uint)Marshal.SizeOf(typeof(JOYINFOEX));
                info.dwFlags = JOY_RETURNALL;
                if (joyGetPosEx(id, ref info) == JOYERR_NOERROR)
                    return true;
            }
            return false;
        }
    }
}
