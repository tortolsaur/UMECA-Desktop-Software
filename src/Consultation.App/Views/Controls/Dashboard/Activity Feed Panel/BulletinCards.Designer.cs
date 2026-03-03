namespace Consultation.App.Dashboard.Activity_Feed_Panel
{
    partial class BulletinCards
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
            var customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            BulletinTitle = new Label();
            BulletinBody = new Label();
            panel2 = new Panel();
            guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            BulletinDate = new Label();
            SuspendLayout();
            // 
            // BulletinTitle
            // 
            BulletinTitle.AutoSize = true;
            BulletinTitle.Font = new Font("Archivo", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BulletinTitle.Location = new Point(16, 10);
            BulletinTitle.Name = "BulletinTitle";
            BulletinTitle.Size = new Size(44, 25);
            BulletinTitle.TabIndex = 0;
            BulletinTitle.Text = "Title";
            // 
            // BulletinBody
            // 
            BulletinBody.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BulletinBody.Location = new Point(16, 35);
            BulletinBody.Name = "BulletinBody";
            BulletinBody.Size = new Size(600, 100);
            BulletinBody.TabIndex = 1;
            BulletinBody.Text = "Would you like me to generate a reusable lowercase MaterialButton and help you register it in the Toolbox for drag-and-drop use?";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BackgroundImage = Properties.Icons.schedule;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(475, 143);
            panel2.Name = "panel2";
            panel2.Size = new Size(20, 20);
            panel2.TabIndex = 15;
            // 
            // guna2Button2
            // 
            guna2Button2.BackColor = Color.Transparent;
            guna2Button2.BorderRadius = 10;
            guna2Button2.BorderThickness = 1;
            guna2Button2.CustomizableEdges = customizableEdges1;
            guna2Button2.DisabledState.BorderColor = Color.White;
            guna2Button2.DisabledState.CustomBorderColor = Color.White;
            guna2Button2.DisabledState.FillColor = Color.White;
            guna2Button2.DisabledState.ForeColor = Color.Transparent;
            guna2Button2.Enabled = false;
            guna2Button2.FillColor = Color.White;
            guna2Button2.Font = new Font("Segoe UI", 9F);
            guna2Button2.ForeColor = Color.White;
            guna2Button2.Location = new Point(460, 140);
            guna2Button2.Name = "guna2Button2";
            guna2Button2.ShadowDecoration.BorderRadius = 10;
            customizableEdges2.BottomLeft = false;
            customizableEdges2.BottomRight = false;
            customizableEdges2.TopLeft = false;
            customizableEdges2.TopRight = false;
            guna2Button2.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2Button2.ShadowDecoration.Depth = 29;
            guna2Button2.ShadowDecoration.Shadow = new Padding(0, 0, 0, 5);
            guna2Button2.Size = new Size(160, 25);
            guna2Button2.TabIndex = 14;
            // 
            // BulletinDate
            // 
            BulletinDate.BackColor = Color.White;
            BulletinDate.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BulletinDate.Location = new Point(507, 145);
            BulletinDate.Name = "BulletinDate";
            BulletinDate.Size = new Size(85, 14);
            BulletinDate.TabIndex = 16;
            BulletinDate.Text = "Date Posted";
            BulletinDate.TextAlign = ContentAlignment.MiddleLeft;
            BulletinDate.Click += BulletinDate_Click;
            // 
            // BulletinCards
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(BulletinDate);
            Controls.Add(panel2);
            Controls.Add(guna2Button2);
            Controls.Add(BulletinBody);
            Controls.Add(BulletinTitle);
            Name = "BulletinCards";
            Size = new Size(630, 170);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label BulletinTitle;
        private Label BulletinBody;
        private Panel panel2;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Label BulletinDate;
    }
}
