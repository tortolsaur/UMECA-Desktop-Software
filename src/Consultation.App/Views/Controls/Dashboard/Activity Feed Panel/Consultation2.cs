using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Consultation.App.Dashboard.Activity_Feed_Panel
{
    public partial class Consultation2 : UserControl
    {
        public Consultation2()
        {
            InitializeComponent();

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.ControlAdded += FlowLayoutPanel1_LayoutChanged;
            flowLayoutPanel1.SizeChanged += FlowLayoutPanel1_LayoutChanged;
         
         //   for (int i = 0; i < 10; i++)
         //   {
         //       flowLayoutPanel1.Controls.Add(new ConsultationCard());
         //   }
        }

        public int ConsultationId { get; set; }
        public string ConsultationTitle { get; set; }
        public string ConsultationBody { get; set; }
        public string ConsultationStatus { get; set; }
        public string ConsultationDepartment { get; set; }
        public DateTime ConsultationDateScheduled { get; set; }

        private void FlowLayoutPanel1_LayoutChanged(object sender, EventArgs e)
        {
            var availableWidth = flowLayoutPanel1.ClientSize.Width - flowLayoutPanel1.Padding.Horizontal;
            if (availableWidth <= 0)
            {
                return;
            }

            foreach (Control control in flowLayoutPanel1.Controls)
            {
                var horizontal = Math.Max(0, (availableWidth - control.Width) / 2);
                control.Margin = new Padding(horizontal, control.Margin.Top, horizontal, control.Margin.Bottom);
            }
        }
    }
}
