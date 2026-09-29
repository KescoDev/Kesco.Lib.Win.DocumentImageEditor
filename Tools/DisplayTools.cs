using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Kesco.Lib.Win.DocumentImageEditor.Tools
{
        static class DisplayTools
        {
                [DllImport("gdi32.dll")]
                static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

                private enum DeviceCap
                {
                        HORZSIZE = 4,
                        VERTSIZE = 6,
                        HORZRES = 8,
                        VERTRES = 10,
                }

                public static MonitorSizes GetPhysicalDisplaySize()
                {
                        Graphics g = Graphics.FromHwnd(IntPtr.Zero);
                        IntPtr desktop = g.GetHdc();

			int mmScreenHeight = GetDeviceCaps(desktop, (int)DeviceCap.VERTSIZE);
                        int mmScreenWidth = GetDeviceCaps(desktop, (int)DeviceCap.HORZSIZE);
                        int pxlScreenHeight = GetDeviceCaps(desktop, (int)DeviceCap.VERTRES);
                        int pxlScreenWidth = GetDeviceCaps(desktop, (int)DeviceCap.HORZRES);

                        return new MonitorSizes() 
                        { 
                                WidthInMm = mmScreenWidth, 
                                HeightInMm = mmScreenHeight,
                                PxlScreenHeight = pxlScreenHeight,
                                PxlScreenWidth = pxlScreenWidth,
                        };
                }
        }

        public struct MonitorSizes
        {
                public int WidthInMm;
                public int HeightInMm;
                public int PxlScreenHeight;
                public int PxlScreenWidth;
        }
}
