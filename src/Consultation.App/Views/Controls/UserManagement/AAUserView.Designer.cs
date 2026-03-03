namespace Consultation.App.Views.Controls.UserManagement
{
    partial class UserView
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
            guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            cLose = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            Delbutton = new Button();
            gradientDEPT = new Syncfusion.Windows.Forms.Tools.GradientLabel();
            edprof = new Button();
            label10 = new Label();
            gradientRLE = new Syncfusion.Windows.Forms.Tools.GradientLabel();
            label11 = new Label();
            gradientCTC = new Syncfusion.Windows.Forms.Tools.GradientLabel();
            label9 = new Label();
            gradientEM = new Syncfusion.Windows.Forms.Tools.GradientLabel();
            label8 = new Label();
            gradientUID = new Syncfusion.Windows.Forms.Tools.GradientLabel();
            label7 = new Label();
            label6 = new Label();
            USname = new Label();
            guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cLose).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            guna2CustomGradientPanel1.Controls.Add(cLose);
            guna2CustomGradientPanel1.Controls.Add(label1);
            guna2CustomGradientPanel1.CustomizableEdges = customizableEdges1;
            guna2CustomGradientPanel1.FillColor = Color.Brown;
            guna2CustomGradientPanel1.FillColor2 = Color.Maroon;
            guna2CustomGradientPanel1.FillColor3 = Color.Maroon;
            guna2CustomGradientPanel1.FillColor4 = Color.RosyBrown;
            guna2CustomGradientPanel1.Location = new Point(0, 0);
            guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            guna2CustomGradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2CustomGradientPanel1.Size = new Size(720, 70);
            guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // cLose
            // 
            cLose.BackColor = Color.Transparent;
            cLose.BackgroundImage = Properties.Icons.closex1;
            cLose.BackgroundImageLayout = ImageLayout.Zoom;
            cLose.Location = new Point(660, 20);
            cLose.Name = "cLose";
            cLose.Size = new Size(40, 35);
            cLose.TabIndex = 2;
            cLose.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Archivo", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(100, 25);
            label1.TabIndex = 0;
            label1.Text = "User Details";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(Delbutton);
            panel1.Controls.Add(gradientDEPT);
            panel1.Controls.Add(edprof);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(gradientRLE);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(gradientCTC);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(gradientEM);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(gradientUID);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(USname);
            panel1.Location = new Point(15, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 350);
            panel1.TabIndex = 1;
            // 
            // Delbutton
            // 
            Delbutton.FlatAppearance.BorderColor = Color.Brown;
            Delbutton.FlatAppearance.BorderSize = 2;
            Delbutton.FlatStyle = FlatStyle.Flat;
            Delbutton.ForeColor = Color.Red;
            Delbutton.Location = new Point(510, 61);
            Delbutton.Name = "Delbutton";
            Delbutton.Size = new Size(150, 35);
            Delbutton.TabIndex = 6;
            Delbutton.Text = "Delete";
            Delbutton.UseVisualStyleBackColor = true;
            // 
            // gradientDEPT
            // 
            gradientDEPT.BackgroundColor = new Syncfusion.Drawing.BrushInfo(Syncfusion.Drawing.GradientStyle.Vertical, SystemColors.ButtonFace, Color.LightGray);
            gradientDEPT.BeforeTouchSize = new Size(296, 33);
            gradientDEPT.BorderAppearance = BorderStyle.None;
            gradientDEPT.BorderSides = Border3DSide.Left | Border3DSide.Top | Border3DSide.Right | Border3DSide.Bottom;
            gradientDEPT.Font = new Font("Microsoft Sans Serif", 11F);
            gradientDEPT.Location = new Point(360, 310);
            gradientDEPT.Name = "gradientDEPT";
            gradientDEPT.Size = new Size(296, 33);
            gradientDEPT.TabIndex = 17;
            gradientDEPT.Text = "College of Engineering Education";
            gradientDEPT.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // edprof
            // 
            edprof.FlatAppearance.BorderColor = Color.Brown;
            edprof.FlatAppearance.BorderSize = 2;
            edprof.FlatStyle = FlatStyle.Flat;
            edprof.ForeColor = Color.Red;
            edprof.Location = new Point(510, 20);
            edprof.Name = "edprof";
            edprof.Size = new Size(150, 35);
            edprof.TabIndex = 4;
            edprof.Text = "Edit User Profile";
            edprof.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Microsoft Sans Serif", 11F);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(360, 280);
            label10.Name = "label10";
            label10.Size = new Size(85, 18);
            label10.TabIndex = 16;
            label10.Text = "Department";
            // 
            // gradientRLE
            // 
            gradientRLE.BackgroundColor = new Syncfusion.Drawing.BrushInfo(Syncfusion.Drawing.GradientStyle.Vertical, SystemColors.ButtonFace, Color.LightGray);
            gradientRLE.BeforeTouchSize = new Size(296, 33);
            gradientRLE.BorderAppearance = BorderStyle.None;
            gradientRLE.BorderSides = Border3DSide.Left | Border3DSide.Top | Border3DSide.Right | Border3DSide.Bottom;
            gradientRLE.Font = new Font("Microsoft Sans Serif", 11F);
            gradientRLE.Location = new Point(360, 230);
            gradientRLE.Name = "gradientRLE";
            gradientRLE.Size = new Size(296, 33);
            gradientRLE.TabIndex = 15;
            gradientRLE.Text = "Administrator";
            gradientRLE.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Microsoft Sans Serif", 11F);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(360, 200);
            label11.Name = "label11";
            label11.Size = new Size(99, 18);
            label11.TabIndex = 14;
            label11.Text = "Role/Job Title";
            // 
            // gradientCTC
            // 
            gradientCTC.BackgroundColor = new Syncfusion.Drawing.BrushInfo(Syncfusion.Drawing.GradientStyle.Vertical, SystemColors.ButtonFace, Color.LightGray);
            gradientCTC.BeforeTouchSize = new Size(314, 33);
            gradientCTC.BorderAppearance = BorderStyle.None;
            gradientCTC.BorderSides = Border3DSide.Left | Border3DSide.Top | Border3DSide.Right | Border3DSide.Bottom;
            gradientCTC.Font = new Font("Microsoft Sans Serif", 11F);
            gradientCTC.Location = new Point(20, 310);
            gradientCTC.Name = "gradientCTC";
            gradientCTC.Size = new Size(314, 33);
            gradientCTC.TabIndex = 13;
            gradientCTC.Text = "+6398457102447";
            gradientCTC.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Microsoft Sans Serif", 11F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(20, 280);
            label9.Name = "label9";
            label9.Size = new Size(117, 18);
            label9.TabIndex = 12;
            label9.Text = "Contact Number";
            // 
            // gradientEM
            // 
            gradientEM.BackgroundColor = new Syncfusion.Drawing.BrushInfo(Syncfusion.Drawing.GradientStyle.Vertical, SystemColors.ButtonFace, Color.LightGray);
            gradientEM.BeforeTouchSize = new Size(314, 33);
            gradientEM.BorderAppearance = BorderStyle.None;
            gradientEM.BorderSides = Border3DSide.Left | Border3DSide.Top | Border3DSide.Right | Border3DSide.Bottom;
            gradientEM.Font = new Font("Microsoft Sans Serif", 11F);
            gradientEM.Location = new Point(20, 230);
            gradientEM.Name = "gradientEM";
            gradientEM.Size = new Size(314, 33);
            gradientEM.TabIndex = 11;
            gradientEM.Text = "c.rabusa.554780@umindanao.edu.ph";
            gradientEM.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Microsoft Sans Serif", 11F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(20, 200);
            label8.Name = "label8";
            label8.Size = new Size(103, 18);
            label8.TabIndex = 10;
            label8.Text = "Email Address";
            label8.Click += label8_Click;
            // 
            // gradientUID
            // 
            gradientUID.BackgroundColor = new Syncfusion.Drawing.BrushInfo(Syncfusion.Drawing.GradientStyle.Vertical, SystemColors.ButtonFace, Color.LightGray);
            gradientUID.BeforeTouchSize = new Size(145, 33);
            gradientUID.BorderAppearance = BorderStyle.None;
            gradientUID.BorderSides = Border3DSide.Left | Border3DSide.Top | Border3DSide.Right | Border3DSide.Bottom;
            gradientUID.Font = new Font("Microsoft Sans Serif", 11F);
            gradientUID.Location = new Point(20, 155);
            gradientUID.Name = "gradientUID";
            gradientUID.Size = new Size(145, 33);
            gradientUID.TabIndex = 8;
            gradientUID.Text = "745812";
            gradientUID.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Microsoft Sans Serif", 11F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(20, 125);
            label7.Name = "label7";
            label7.Size = new Size(92, 18);
            label7.TabIndex = 7;
            label7.Text = "Employee ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Microsoft Sans Serif", 12F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(20, 76);
            label6.Name = "label6";
            label6.Size = new Size(137, 20);
            label6.TabIndex = 6;
            label6.Text = "Basic Information:";
            label6.Click += label6_Click;
            // 
            // USname
            // 
            USname.AutoSize = true;
            USname.BackColor = Color.Transparent;
            USname.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            USname.ForeColor = Color.Black;
            USname.Location = new Point(20, 20);
            USname.Name = "USname";
            USname.Size = new Size(166, 20);
            USname.TabIndex = 4;
            USname.Text = "Client John Rabusa";
            // 
            // UserView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(panel1);
            Controls.Add(guna2CustomGradientPanel1);
            MaximumSize = new Size(720, 450);
            MinimumSize = new Size(720, 450);
            Name = "UserView";
            Size = new Size(718, 448);
            guna2CustomGradientPanel1.ResumeLayout(false);
            guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cLose).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Panel panel1;
        private PictureBox cLose;
        private Label label1;
        private Label label7;
        private Label label6;
        private Label USname;
        private Syncfusion.Windows.Forms.Tools.GradientLabel gradientEM;
        private Label label8;
        private Syncfusion.Windows.Forms.Tools.GradientLabel gradientUID;
        private Syncfusion.Windows.Forms.Tools.GradientLabel gradientCTC;
        private Label label9;
        private Syncfusion.Windows.Forms.Tools.GradientLabel gradientDEPT;
        private Label label10;
        private Syncfusion.Windows.Forms.Tools.GradientLabel gradientRLE;
        private Label label11;
        private Button edprof;
        private Button Delbutton;
    }
}
