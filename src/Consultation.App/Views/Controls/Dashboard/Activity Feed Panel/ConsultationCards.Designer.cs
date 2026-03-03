namespace Consultation.App.Dashboard.Activity_Feed_Panel
{
    partial class ConsultationCards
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultationCards));
            var customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            ConsultationTitle = new Syncfusion.Windows.Forms.Tools.AutoLabel();
            ConsultationBody = new Syncfusion.Windows.Forms.Tools.AutoLabel();
            ConsultationDepartment = new Label();
            CoursePanel = new Guna.UI2.WinForms.Guna2Button();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            panel2 = new Panel();
            ConsultationDate = new Label();
            SuspendLayout();
            // 
            // ConsultationTitle
            // 
            ConsultationTitle.Font = new Font("Archivo", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConsultationTitle.Location = new Point(16, 10);
            ConsultationTitle.Name = "ConsultationTitle";
            ConsultationTitle.Size = new Size(398, 25);
            ConsultationTitle.TabIndex = 0;
            ConsultationTitle.Text = "Subclass MaterialButton and Override the Behavior";
            // 
            // ConsultationBody
            // 
            ConsultationBody.AutoSize = false;
            ConsultationBody.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConsultationBody.Location = new Point(16, 35);
            ConsultationBody.Name = "ConsultationBody";
            ConsultationBody.Size = new Size(600, 100);
            ConsultationBody.TabIndex = 1;
            ConsultationBody.Text = resources.GetString("ConsultationBody.Text");
            ConsultationBody.Click += ConsultationBody_Click;
            // 
            // ConsultationDepartment
            // 
            ConsultationDepartment.BackColor = Color.White;
            ConsultationDepartment.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic);
            ConsultationDepartment.Location = new Point(450, 143);
            ConsultationDepartment.Name = "ConsultationDepartment";
            ConsultationDepartment.Size = new Size(158, 18);
            ConsultationDepartment.TabIndex = 0;
            ConsultationDepartment.Text = "Electronics Engineering";
            ConsultationDepartment.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CoursePanel
            // 
            CoursePanel.BackColor = Color.Transparent;
            CoursePanel.BorderRadius = 10;
            CoursePanel.BorderThickness = 1;
            CoursePanel.CustomizableEdges = customizableEdges1;
            CoursePanel.DisabledState.BorderColor = Color.White;
            CoursePanel.DisabledState.CustomBorderColor = Color.White;
            CoursePanel.DisabledState.FillColor = Color.White;
            CoursePanel.DisabledState.ForeColor = Color.Transparent;
            CoursePanel.Enabled = false;
            CoursePanel.FillColor = Color.White;
            CoursePanel.Font = new Font("Segoe UI", 9F);
            CoursePanel.ForeColor = Color.White;
            CoursePanel.Location = new Point(434, 139);
            CoursePanel.Name = "CoursePanel";
            CoursePanel.ShadowDecoration.BorderRadius = 10;
            customizableEdges2.BottomLeft = false;
            customizableEdges2.BottomRight = false;
            customizableEdges2.TopLeft = false;
            customizableEdges2.TopRight = false;
            CoursePanel.ShadowDecoration.CustomizableEdges = customizableEdges2;
            CoursePanel.ShadowDecoration.Depth = 29;
            CoursePanel.ShadowDecoration.Shadow = new Padding(0, 0, 0, 5);
            CoursePanel.Size = new Size(191, 25);
            CoursePanel.TabIndex = 8;
            // 
            // guna2Button1
            // 
            guna2Button1.BackColor = Color.Transparent;
            guna2Button1.BorderRadius = 10;
            guna2Button1.BorderThickness = 1;
            guna2Button1.CustomizableEdges = customizableEdges3;
            guna2Button1.DisabledState.BorderColor = Color.White;
            guna2Button1.DisabledState.CustomBorderColor = Color.White;
            guna2Button1.DisabledState.FillColor = Color.White;
            guna2Button1.DisabledState.ForeColor = Color.Transparent;
            guna2Button1.Enabled = false;
            guna2Button1.FillColor = Color.White;
            guna2Button1.Font = new Font("Segoe UI", 9F);
            guna2Button1.ForeColor = Color.White;
            guna2Button1.Location = new Point(245, 139);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.ShadowDecoration.BorderRadius = 10;
            customizableEdges4.BottomLeft = false;
            customizableEdges4.BottomRight = false;
            customizableEdges4.TopLeft = false;
            customizableEdges4.TopRight = false;
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Button1.ShadowDecoration.Depth = 29;
            guna2Button1.ShadowDecoration.Shadow = new Padding(0, 0, 0, 5);
            guna2Button1.Size = new Size(169, 25);
            guna2Button1.TabIndex = 12;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BackgroundImage = Properties.Icons.schedule;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(258, 141);
            panel2.Name = "panel2";
            panel2.Size = new Size(20, 20);
            panel2.TabIndex = 13;
            // 
            // ConsultationDate
            // 
            ConsultationDate.BackColor = Color.White;
            ConsultationDate.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConsultationDate.Location = new Point(294, 144);
            ConsultationDate.Name = "ConsultationDate";
            ConsultationDate.Size = new Size(97, 14);
            ConsultationDate.TabIndex = 14;
            ConsultationDate.Text = "10/20/25";
            ConsultationDate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ConsultationCards
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(ConsultationDate);
            Controls.Add(panel2);
            Controls.Add(guna2Button1);
            Controls.Add(ConsultationDepartment);
            Controls.Add(CoursePanel);
            Controls.Add(ConsultationBody);
            Controls.Add(ConsultationTitle);
            Name = "ConsultationCards";
            Size = new Size(630, 170);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Syncfusion.Windows.Forms.Tools.AutoLabel ConsultationTitle;
        private Syncfusion.Windows.Forms.Tools.AutoLabel ConsultationBody;
        private Label ConsultationDepartment;
        private Guna.UI2.WinForms.Guna2Button CoursePanel;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Panel panel2;
        private Label ConsultationDate;
    }
}
