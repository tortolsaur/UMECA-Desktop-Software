namespace Consultation.App.ConsultationManagement
{
    partial class ConsultationView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            materialCard2 = new MaterialSkin.Controls.MaterialCard();
            btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            btnArchive = new Guna.UI2.WinForms.Guna2Button();
            btnConsultation = new Guna.UI2.WinForms.Guna2Button();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            materialCard1 = new MaterialSkin.Controls.MaterialCard();
            LabelHeader = new Guna.UI2.WinForms.Guna2HtmlLabel();
            materialCard3 = new MaterialSkin.Controls.MaterialCard();
            WindowPanelConsultation = new Consultation.App.Dashboard.Activity_Feed_Panel.NoScrollFlowLayoutPanel();
            panel1 = new Panel();
            materialCard2.SuspendLayout();
            materialCard1.SuspendLayout();
            materialCard3.SuspendLayout();
            SuspendLayout();
            // 
            // materialCard2
            // 
            materialCard2.BackColor = Color.FromArgb(255, 255, 255);
            materialCard2.Controls.Add(btnRefresh);
            materialCard2.Controls.Add(btnArchive);
            materialCard2.Controls.Add(btnConsultation);
            materialCard2.Depth = 0;
            materialCard2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard2.Location = new Point(21, 15);
            materialCard2.Margin = new Padding(14);
            materialCard2.MouseState = MaterialSkin.MouseState.HOVER;
            materialCard2.Name = "materialCard2";
            materialCard2.Padding = new Padding(14);
            materialCard2.Size = new Size(1138, 50);
            materialCard2.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.BorderColor = Color.Red;
            btnRefresh.BorderRadius = 8;
            btnRefresh.CustomizableEdges = customizableEdges1;
            btnRefresh.DisabledState.BorderColor = Color.DarkGray;
            btnRefresh.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRefresh.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRefresh.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRefresh.FillColor = Color.FromArgb(190, 0, 2);
            btnRefresh.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Image = Properties.Icons.images_removebg_preview;
            btnRefresh.ImageAlign = HorizontalAlignment.Left;
            btnRefresh.ImageSize = new Size(15, 15);
            btnRefresh.Location = new Point(1025, 7);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnRefresh.Size = new Size(97, 36);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.TextOffset = new Point(10, 0);
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // btnArchive
            // 
            btnArchive.BorderColor = Color.Transparent;
            btnArchive.CustomizableEdges = customizableEdges3;
            btnArchive.DisabledState.BorderColor = Color.DarkGray;
            btnArchive.DisabledState.CustomBorderColor = Color.DarkGray;
            btnArchive.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnArchive.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnArchive.FillColor = Color.Transparent;
            btnArchive.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnArchive.ForeColor = Color.FromArgb(86, 93, 109);
            btnArchive.Location = new Point(152, 10);
            btnArchive.Name = "btnArchive";
            btnArchive.PressedColor = Color.Transparent;
            btnArchive.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnArchive.Size = new Size(120, 30);
            btnArchive.TabIndex = 3;
            btnArchive.Text = "Archive";
            // 
            // btnConsultation
            // 
            btnConsultation.BorderColor = Color.Transparent;
            btnConsultation.CustomizableEdges = customizableEdges5;
            btnConsultation.DisabledState.BorderColor = Color.DarkGray;
            btnConsultation.DisabledState.CustomBorderColor = Color.DarkGray;
            btnConsultation.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnConsultation.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnConsultation.FillColor = Color.Transparent;
            btnConsultation.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultation.ForeColor = Color.FromArgb(190, 0, 2);
            btnConsultation.Location = new Point(0, 10);
            btnConsultation.Name = "btnConsultation";
            btnConsultation.PressedColor = Color.Transparent;
            btnConsultation.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnConsultation.Size = new Size(137, 30);
            btnConsultation.TabIndex = 2;
            btnConsultation.Text = "Consultation";
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(LabelHeader);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(21, 74);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(1138, 50);
            materialCard1.TabIndex = 2;
            // 
            // LabelHeader
            // 
            LabelHeader.BackColor = Color.Transparent;
            LabelHeader.Font = new Font("Archivo", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelHeader.Location = new Point(15, 12);
            LabelHeader.Name = "LabelHeader";
            LabelHeader.Size = new Size(58, 27);
            LabelHeader.TabIndex = 0;
            LabelHeader.Text = "Header";
            // 
            // materialCard3
            // 
            materialCard3.BackColor = Color.FromArgb(255, 255, 255);
            materialCard3.Controls.Add(WindowPanelConsultation);
            materialCard3.Depth = 0;
            materialCard3.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard3.Location = new Point(21, 125);
            materialCard3.Margin = new Padding(14);
            materialCard3.MouseState = MaterialSkin.MouseState.HOVER;
            materialCard3.Name = "materialCard3";
            materialCard3.Padding = new Padding(14);
            materialCard3.Size = new Size(1138, 569);
            materialCard3.TabIndex = 3;
            // 
            // WindowPanelConsultation
            // 
            WindowPanelConsultation.AutoScroll = true;
            WindowPanelConsultation.FlowDirection = FlowDirection.TopDown;
            WindowPanelConsultation.Location = new Point(13, 6);
            WindowPanelConsultation.Margin = new Padding(0);
            WindowPanelConsultation.Name = "WindowPanelConsultation";
            WindowPanelConsultation.Size = new Size(1111, 555);
            WindowPanelConsultation.TabIndex = 0;
            WindowPanelConsultation.WrapContents = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(190, 0, 2);
            panel1.Location = new Point(21, 61);
            panel1.Name = "panel1";
            panel1.Size = new Size(135, 4);
            panel1.TabIndex = 5;
            panel1.Visible = false;
            panel1.Paint += panel1_Paint;
            // 
            // ConsultationView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(panel1);
            Controls.Add(materialCard3);
            Controls.Add(materialCard1);
            Controls.Add(materialCard2);
            DoubleBuffered = true;
            Name = "ConsultationView";
            Size = new Size(1186, 703);
            materialCard2.ResumeLayout(false);
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            materialCard3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btnConsultation;
        private MaterialSkin.Controls.MaterialCard materialCard2;
        private Guna.UI2.WinForms.Guna2Button btnArchive;
        private ConsultationCard consultationCard1;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private MaterialSkin.Controls.MaterialCard materialCard3;
        private Consultation.App.Dashboard.Activity_Feed_Panel.NoScrollFlowLayoutPanel WindowPanelConsultation;
        public Guna.UI2.WinForms.Guna2HtmlLabel LabelHeader;
        private Panel panel1;
    }
}
