namespace Consultation.App.Views.Controls.UserManagement
{
    partial class AAaddUser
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
            var customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            editprofileusm = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            ADDexit = new PictureBox();
            label2 = new Label();
            panel1 = new Panel();
            ADDsp = new Guna.UI2.WinForms.Guna2CheckBox();
            ADDcancel = new Guna.UI2.WinForms.Guna2Button();
            ADDchanges = new Guna.UI2.WinForms.Guna2Button();
            ADDdept = new Guna.UI2.WinForms.Guna2ComboBox();
            ADDrole = new Guna.UI2.WinForms.Guna2ComboBox();
            ADDuid = new Guna.UI2.WinForms.Guna2TextBox();
            ADDps = new Guna.UI2.WinForms.Guna2TextBox();
            ADDea = new Guna.UI2.WinForms.Guna2TextBox();
            ADDfn = new Guna.UI2.WinForms.Guna2TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            editprofileusm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ADDexit).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // editprofileusm
            // 
            editprofileusm.Controls.Add(ADDexit);
            editprofileusm.Controls.Add(label2);
            editprofileusm.CustomizableEdges = customizableEdges1;
            editprofileusm.FillColor = Color.Brown;
            editprofileusm.FillColor2 = Color.Maroon;
            editprofileusm.FillColor3 = Color.Maroon;
            editprofileusm.FillColor4 = Color.RosyBrown;
            editprofileusm.Location = new Point(0, 0);
            editprofileusm.Name = "editprofileusm";
            editprofileusm.ShadowDecoration.CustomizableEdges = customizableEdges2;
            editprofileusm.Size = new Size(720, 70);
            editprofileusm.TabIndex = 1;
            // 
            // ADDexit
            // 
            ADDexit.BackColor = Color.Transparent;
            ADDexit.BackgroundImage = Properties.Icons.closex;
            ADDexit.BackgroundImageLayout = ImageLayout.Zoom;
            ADDexit.Location = new Point(660, 20);
            ADDexit.Name = "ADDexit";
            ADDexit.Size = new Size(40, 35);
            ADDexit.TabIndex = 2;
            ADDexit.TabStop = false;
            ADDexit.Click += ADDexit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Archivo", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(20, 20);
            label2.Name = "label2";
            label2.Size = new Size(127, 25);
            label2.TabIndex = 1;
            label2.Text = "Add User Profile";
            label2.Click += label2_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(ADDsp);
            panel1.Controls.Add(ADDcancel);
            panel1.Controls.Add(ADDchanges);
            panel1.Controls.Add(ADDdept);
            panel1.Controls.Add(ADDrole);
            panel1.Controls.Add(ADDuid);
            panel1.Controls.Add(ADDps);
            panel1.Controls.Add(ADDea);
            panel1.Controls.Add(ADDfn);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(15, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 350);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // ADDsp
            // 
            ADDsp.AutoSize = true;
            ADDsp.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDsp.CheckedState.BorderRadius = 0;
            ADDsp.CheckedState.BorderThickness = 0;
            ADDsp.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            ADDsp.Location = new Point(263, 224);
            ADDsp.Name = "ADDsp";
            ADDsp.Size = new Size(108, 19);
            ADDsp.TabIndex = 33;
            ADDsp.Text = "Show Password";
            ADDsp.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            ADDsp.UncheckedState.BorderRadius = 0;
            ADDsp.UncheckedState.BorderThickness = 0;
            ADDsp.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            // 
            // ADDcancel
            // 
            ADDcancel.BorderColor = Color.DarkRed;
            ADDcancel.BorderRadius = 8;
            ADDcancel.BorderThickness = 2;
            ADDcancel.CustomizableEdges = customizableEdges3;
            ADDcancel.DisabledState.BorderColor = Color.DarkGray;
            ADDcancel.DisabledState.CustomBorderColor = Color.DarkGray;
            ADDcancel.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            ADDcancel.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            ADDcancel.FillColor = Color.WhiteSmoke;
            ADDcancel.Font = new Font("Segoe UI", 9F);
            ADDcancel.ForeColor = Color.Black;
            ADDcancel.Location = new Point(374, 299);
            ADDcancel.Name = "ADDcancel";
            ADDcancel.ShadowDecoration.CustomizableEdges = customizableEdges4;
            ADDcancel.Size = new Size(90, 35);
            ADDcancel.TabIndex = 32;
            ADDcancel.Text = "Cancel";
            ADDcancel.Click += ADDcancel_Click_1;
            // 
            // ADDchanges
            // 
            ADDchanges.BorderRadius = 8;
            ADDchanges.CustomizableEdges = customizableEdges5;
            ADDchanges.DisabledState.BorderColor = Color.DarkGray;
            ADDchanges.DisabledState.CustomBorderColor = Color.DarkGray;
            ADDchanges.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            ADDchanges.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            ADDchanges.FillColor = Color.DarkRed;
            ADDchanges.Font = new Font("Segoe UI", 9F);
            ADDchanges.ForeColor = Color.White;
            ADDchanges.Location = new Point(488, 299);
            ADDchanges.Name = "ADDchanges";
            ADDchanges.ShadowDecoration.CustomizableEdges = customizableEdges6;
            ADDchanges.Size = new Size(113, 35);
            ADDchanges.TabIndex = 31;
            ADDchanges.Text = "Add User";
            // 
            // ADDdept
            // 
            ADDdept.BackColor = Color.Transparent;
            ADDdept.BorderRadius = 8;
            ADDdept.CustomizableEdges = customizableEdges7;
            ADDdept.DrawMode = DrawMode.OwnerDrawFixed;
            ADDdept.DropDownStyle = ComboBoxStyle.DropDownList;
            ADDdept.FocusedColor = Color.FromArgb(94, 148, 255);
            ADDdept.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDdept.Font = new Font("Segoe UI", 10F);
            ADDdept.ForeColor = Color.FromArgb(68, 88, 112);
            ADDdept.ItemHeight = 30;
            ADDdept.Location = new Point(461, 245);
            ADDdept.Name = "ADDdept";
            ADDdept.ShadowDecoration.CustomizableEdges = customizableEdges8;
            ADDdept.Size = new Size(140, 36);
            ADDdept.TabIndex = 30;
            ADDdept.SelectedIndexChanged += guna2ComboBox2_SelectedIndexChanged;
            // 
            // ADDrole
            // 
            ADDrole.BackColor = Color.Transparent;
            ADDrole.BorderRadius = 8;
            ADDrole.CustomizableEdges = customizableEdges9;
            ADDrole.DrawMode = DrawMode.OwnerDrawFixed;
            ADDrole.DropDownStyle = ComboBoxStyle.DropDownList;
            ADDrole.FocusedColor = Color.FromArgb(94, 148, 255);
            ADDrole.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDrole.Font = new Font("Segoe UI", 10F);
            ADDrole.ForeColor = Color.FromArgb(68, 88, 112);
            ADDrole.ItemHeight = 30;
            ADDrole.Location = new Point(461, 170);
            ADDrole.Name = "ADDrole";
            ADDrole.ShadowDecoration.CustomizableEdges = customizableEdges10;
            ADDrole.Size = new Size(140, 36);
            ADDrole.TabIndex = 29;
            // 
            // ADDuid
            // 
            ADDuid.BorderRadius = 8;
            ADDuid.CustomizableEdges = customizableEdges11;
            ADDuid.DefaultText = "";
            ADDuid.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            ADDuid.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            ADDuid.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            ADDuid.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            ADDuid.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDuid.Font = new Font("Segoe UI", 9F);
            ADDuid.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDuid.Location = new Point(461, 96);
            ADDuid.Name = "ADDuid";
            ADDuid.PlaceholderText = "";
            ADDuid.SelectedText = "";
            ADDuid.ShadowDecoration.CustomizableEdges = customizableEdges12;
            ADDuid.Size = new Size(140, 36);
            ADDuid.TabIndex = 28;
            // 
            // ADDps
            // 
            ADDps.BorderRadius = 8;
            ADDps.CustomizableEdges = customizableEdges13;
            ADDps.DefaultText = "";
            ADDps.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            ADDps.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            ADDps.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            ADDps.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            ADDps.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDps.Font = new Font("Segoe UI", 9F);
            ADDps.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDps.Location = new Point(71, 245);
            ADDps.Name = "ADDps";
            ADDps.PlaceholderText = "";
            ADDps.SelectedText = "";
            ADDps.ShadowDecoration.CustomizableEdges = customizableEdges14;
            ADDps.Size = new Size(300, 36);
            ADDps.TabIndex = 27;
            // 
            // ADDea
            // 
            ADDea.BorderRadius = 8;
            ADDea.CustomizableEdges = customizableEdges15;
            ADDea.DefaultText = "";
            ADDea.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            ADDea.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            ADDea.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            ADDea.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            ADDea.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDea.Font = new Font("Segoe UI", 9F);
            ADDea.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDea.Location = new Point(71, 170);
            ADDea.Name = "ADDea";
            ADDea.PlaceholderText = "";
            ADDea.SelectedText = "";
            ADDea.ShadowDecoration.CustomizableEdges = customizableEdges16;
            ADDea.Size = new Size(300, 36);
            ADDea.TabIndex = 26;
            // 
            // ADDfn
            // 
            ADDfn.BorderRadius = 8;
            ADDfn.CustomizableEdges = customizableEdges17;
            ADDfn.DefaultText = "";
            ADDfn.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            ADDfn.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            ADDfn.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            ADDfn.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            ADDfn.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDfn.Font = new Font("Segoe UI", 9F);
            ADDfn.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            ADDfn.Location = new Point(71, 96);
            ADDfn.Name = "ADDfn";
            ADDfn.PlaceholderText = "";
            ADDfn.SelectedText = "";
            ADDfn.ShadowDecoration.CustomizableEdges = customizableEdges18;
            ADDfn.Size = new Size(300, 36);
            ADDfn.TabIndex = 25;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Microsoft Sans Serif", 9F);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(461, 222);
            label12.Name = "label12";
            label12.Size = new Size(72, 15);
            label12.TabIndex = 19;
            label12.Text = "Department";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Microsoft Sans Serif", 9F);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(461, 147);
            label11.Name = "label11";
            label11.Size = new Size(79, 15);
            label11.TabIndex = 17;
            label11.Text = "Role/JobTitle";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Microsoft Sans Serif", 9F);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(461, 73);
            label10.Name = "label10";
            label10.Size = new Size(48, 15);
            label10.TabIndex = 15;
            label10.Text = "User ID";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Archivo", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(461, 31);
            label9.Name = "label9";
            label9.Size = new Size(134, 19);
            label9.TabIndex = 14;
            label9.Text = "Academic Information";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Microsoft Sans Serif", 9F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(71, 222);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 8;
            label6.Text = "Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Microsoft Sans Serif", 9F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(71, 147);
            label5.Name = "label5";
            label5.Size = new Size(86, 15);
            label5.TabIndex = 6;
            label5.Text = "Email Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(71, 73);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 4;
            label4.Text = "Full Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Archivo", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(71, 31);
            label3.Name = "label3";
            label3.Size = new Size(104, 19);
            label3.TabIndex = 3;
            label3.Text = "User Information";
            // 
            // AAaddUser
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoValidate = AutoValidate.Disable;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(panel1);
            Controls.Add(editprofileusm);
            Margin = new Padding(0);
            MaximumSize = new Size(720, 450);
            MinimumSize = new Size(720, 450);
            Name = "AAaddUser";
            Size = new Size(718, 448);
            Load += AAaddUser_Load;
            editprofileusm.ResumeLayout(false);
            editprofileusm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ADDexit).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel editprofileusm;
        private PictureBox ADDexit;
        private Label label2;
        private Panel panel1;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Guna.UI2.WinForms.Guna2ComboBox ADDdept;
        private Guna.UI2.WinForms.Guna2ComboBox ADDrole;
        private Guna.UI2.WinForms.Guna2TextBox ADDuid;
        private Guna.UI2.WinForms.Guna2TextBox ADDps;
        private Guna.UI2.WinForms.Guna2TextBox ADDea;
        private Guna.UI2.WinForms.Guna2TextBox ADDfn;
        private Guna.UI2.WinForms.Guna2Button ADDcancel;
        private Guna.UI2.WinForms.Guna2Button ADDchanges;
        private Guna.UI2.WinForms.Guna2CheckBox ADDsp;
    }
}
