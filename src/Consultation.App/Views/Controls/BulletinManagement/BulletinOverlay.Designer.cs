namespace Consultation.App.Views.Controls.BulletinManagement
{
    partial class BulletinOverlay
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
            var customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            var customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            panel1 = new Panel();
            tagAuthor = new Guna.UI2.WinForms.Guna2Button();
            tagDate = new Guna.UI2.WinForms.Guna2Button();
            tagId = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Label();
            btnDelete = new Guna.UI2.WinForms.Guna2Button();
            btnBack = new Guna.UI2.WinForms.Guna2Button();
            btnEdit = new Guna.UI2.WinForms.Guna2Button();
            txtContent = new RichTextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.BorderRadius = 12;
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(222, 59, 64);
            panel1.Controls.Add(tagAuthor);
            panel1.Controls.Add(tagDate);
            panel1.Controls.Add(tagId);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnEdit);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(902, 130);
            panel1.TabIndex = 26;
            // 
            // tagAuthor
            // 
            tagAuthor.BackColor = Color.Transparent;
            tagAuthor.BorderRadius = 12;
            tagAuthor.CustomizableEdges = customizableEdges1;
            tagAuthor.DefaultAutoSize = true;
            tagAuthor.DisabledState.BorderColor = Color.DarkGray;
            tagAuthor.DisabledState.CustomBorderColor = Color.DarkGray;
            tagAuthor.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            tagAuthor.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            tagAuthor.FillColor = Color.FromArgb(253, 242, 242);
            tagAuthor.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tagAuthor.ForeColor = Color.FromArgb(222, 59, 64);
            tagAuthor.Image = Properties.Icons.tag_person;
            tagAuthor.ImageSize = new Size(16, 16);
            tagAuthor.Location = new Point(275, 95);
            tagAuthor.Margin = new Padding(3, 3, 10, 3);
            tagAuthor.Name = "tagAuthor";
            tagAuthor.ShadowDecoration.CustomizableEdges = customizableEdges2;
            tagAuthor.Size = new Size(116, 25);
            tagAuthor.TabIndex = 28;
            tagAuthor.Text = "Admin Office";
            // 
            // tagDate
            // 
            tagDate.BackColor = Color.Transparent;
            tagDate.BorderRadius = 12;
            tagDate.CustomizableEdges = customizableEdges3;
            tagDate.DefaultAutoSize = true;
            tagDate.DisabledState.BorderColor = Color.DarkGray;
            tagDate.DisabledState.CustomBorderColor = Color.DarkGray;
            tagDate.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            tagDate.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            tagDate.FillColor = Color.FromArgb(253, 242, 242);
            tagDate.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tagDate.ForeColor = Color.FromArgb(222, 59, 64);
            tagDate.Image = Properties.Icons.tag_date;
            tagDate.ImageOffset = new Point(-1, 0);
            tagDate.ImageSize = new Size(16, 15);
            tagDate.Location = new Point(155, 95);
            tagDate.Margin = new Padding(3, 3, 10, 3);
            tagDate.Name = "tagDate";
            tagDate.ShadowDecoration.CustomizableEdges = customizableEdges4;
            tagDate.Size = new Size(109, 25);
            tagDate.TabIndex = 27;
            tagDate.Text = "2024-05-05";
            // 
            // tagId
            // 
            tagId.BackColor = Color.Transparent;
            tagId.BorderRadius = 12;
            tagId.CustomizableEdges = customizableEdges5;
            tagId.DefaultAutoSize = true;
            tagId.DisabledState.BorderColor = Color.DarkGray;
            tagId.DisabledState.CustomBorderColor = Color.DarkGray;
            tagId.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            tagId.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            tagId.FillColor = Color.FromArgb(253, 242, 242);
            tagId.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tagId.ForeColor = Color.FromArgb(222, 59, 64);
            tagId.Location = new Point(15, 95);
            tagId.Margin = new Padding(3, 3, 10, 3);
            tagId.Name = "tagId";
            tagId.ShadowDecoration.CustomizableEdges = customizableEdges6;
            tagId.Size = new Size(129, 25);
            tagId.TabIndex = 26;
            tagId.Text = "ID: BUL-2025-001";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Archivo", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 60);
            lblTitle.Margin = new Padding(3, 0, 40, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(259, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "School Closure - Faculty Meeting";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Transparent;
            btnDelete.BorderColor = Color.FromArgb(222, 59, 64);
            btnDelete.BorderRadius = 6;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.CustomizableEdges = customizableEdges7;
            btnDelete.DisabledState.BorderColor = Color.DarkGray;
            btnDelete.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDelete.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDelete.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDelete.FillColor = Color.White;
            btnDelete.FocusedColor = Color.Transparent;
            btnDelete.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.FromArgb(222, 59, 64);
            btnDelete.Image = Properties.Icons.delete;
            btnDelete.ImageOffset = new Point(-2, 0);
            btnDelete.ImageSize = new Size(16, 16);
            btnDelete.Location = new Point(780, 85);
            btnDelete.Name = "btnDelete";
            btnDelete.PressedColor = Color.Transparent;
            btnDelete.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnDelete.Size = new Size(100, 30);
            btnDelete.TabIndex = 24;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.BorderColor = Color.FromArgb(222, 59, 64);
            btnBack.BorderRadius = 6;
            btnBack.Cursor = Cursors.Hand;
            btnBack.CustomizableEdges = customizableEdges9;
            btnBack.DisabledState.BorderColor = Color.DarkGray;
            btnBack.DisabledState.CustomBorderColor = Color.DarkGray;
            btnBack.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnBack.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnBack.FillColor = Color.FromArgb(222, 59, 64);
            btnBack.FocusedColor = Color.Transparent;
            btnBack.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Image = Properties.Icons.white_arrow;
            btnBack.ImageOffset = new Point(-2, 0);
            btnBack.ImageSize = new Size(12, 10);
            btnBack.Location = new Point(15, 15);
            btnBack.Name = "btnBack";
            btnBack.PressedColor = Color.Transparent;
            btnBack.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnBack.Size = new Size(150, 35);
            btnBack.TabIndex = 23;
            btnBack.Text = "Back to Bulletins";
            btnBack.Click += btnBack_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Transparent;
            btnEdit.BorderColor = Color.FromArgb(222, 59, 64);
            btnEdit.BorderRadius = 6;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.CustomizableEdges = customizableEdges11;
            btnEdit.DisabledState.BorderColor = Color.DarkGray;
            btnEdit.DisabledState.CustomBorderColor = Color.DarkGray;
            btnEdit.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnEdit.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnEdit.FillColor = Color.White;
            btnEdit.FocusedColor = Color.Transparent;
            btnEdit.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.FromArgb(222, 59, 64);
            btnEdit.Image = Properties.Icons.edit;
            btnEdit.ImageOffset = new Point(-2, 0);
            btnEdit.ImageSize = new Size(16, 16);
            btnEdit.Location = new Point(670, 85);
            btnEdit.Name = "btnEdit";
            btnEdit.PressedColor = Color.Transparent;
            btnEdit.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnEdit.Size = new Size(100, 30);
            btnEdit.TabIndex = 22;
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            // 
            // txtContent
            // 
            txtContent.BackColor = Color.White;
            txtContent.BorderStyle = BorderStyle.None;
            txtContent.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContent.ForeColor = Color.FromArgb(23, 26, 31);
            txtContent.Location = new Point(15, 140);
            txtContent.Name = "txtContent";
            txtContent.ReadOnly = true;
            txtContent.Size = new Size(870, 250);
            txtContent.TabIndex = 27;
            txtContent.Text = "Sample Text is here";
            txtContent.TextChanged += txtContent_TextChanged;
            // 
            // BulletinOverlay
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(900, 400);
            Controls.Add(txtContent);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BulletinOverlay";
            StartPosition = FormStartPosition.CenterScreen;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btnBack;
        private Guna.UI2.WinForms.Guna2Button btnEdit;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        public Label lblTitle;
        public RichTextBox txtContent;
        public Guna.UI2.WinForms.Guna2Button tagAuthor;
        public Guna.UI2.WinForms.Guna2Button tagDate;
        public Guna.UI2.WinForms.Guna2Button tagId;
    }
}