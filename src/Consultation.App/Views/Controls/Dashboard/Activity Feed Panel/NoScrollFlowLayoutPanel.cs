using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Consultation.App.Dashboard.Activity_Feed_Panel
{
    public class NoScrollFlowLayoutPanel : FlowLayoutPanel
    {
        private const int SB_BOTH = 3;

        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);

        protected override CreateParams CreateParams
        {
            get
            {
                var createParams = base.CreateParams;
                createParams.Style &= ~0x200000; // WS_VSCROLL
                createParams.Style &= ~0x100000; // WS_HSCROLL
                return createParams;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            HideScrollbars();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            HideScrollbars();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x0115 || m.Msg == 0x0114 || m.Msg == 0x0005)
            {
                HideScrollbars();
            }
        }

        private void HideScrollbars()
        {
            if (!IsHandleCreated)
            {
                return;
            }

            ShowScrollBar(Handle, SB_BOTH, false);
        }
    }
}
