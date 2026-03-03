namespace Consultation.App.Views.Controls.BulletinManagement
{
    partial class BulletinCard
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(BulletinCard));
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
            lblTitle = new Label();
            txtContent = new RichTextBox();
            btnMore = new Guna.UI2.WinForms.Guna2Button();
            tagStatus = new Guna.UI2.WinForms.Guna2Button();
            tagId = new Guna.UI2.WinForms.Guna2Button();
            tagDate = new Guna.UI2.WinForms.Guna2Button();
            tagAuthor = new Guna.UI2.WinForms.Guna2Button();
            materialCard1 = new MaterialSkin.Controls.MaterialCard();
            flpTags = new FlowLayoutPanel();
            materialCard1.SuspendLayout();
            flpTags.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(23, 26, 31);
            lblTitle.Location = new Point(15, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(273, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "School Closure - Faculty Meeting";
            // 
            // txtContent
            // 
            txtContent.BackColor = Color.White;
            txtContent.BorderStyle = BorderStyle.None;
            txtContent.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContent.ForeColor = Color.FromArgb(23, 26, 31);
            txtContent.Location = new Point(15, 70);
            txtContent.Name = "txtContent";
            txtContent.ReadOnly = true;
            txtContent.ScrollBars = RichTextBoxScrollBars.None;
            txtContent.Size = new Size(1060, 55);
            txtContent.TabIndex = 1;
            txtContent.Text = resources.GetString("txtContent.Text");
            // 
            // btnMore
            // 
            btnMore.Cursor = Cursors.Hand;
            btnMore.CustomizableEdges = customizableEdges1;
            btnMore.DisabledState.BorderColor = Color.DarkGray;
            btnMore.DisabledState.CustomBorderColor = Color.DarkGray;
            btnMore.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnMore.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnMore.FillColor = Color.Transparent;
            btnMore.Font = new Font("Segoe UI", 9F);
            btnMore.ForeColor = Color.White;
            btnMore.Image = Properties.Icons.more;
            btnMore.ImageSize = new Size(24, 6);
            btnMore.Location = new Point(1050, 15);
            btnMore.Name = "btnMore";
            btnMore.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnMore.Size = new Size(36, 36);
            btnMore.TabIndex = 2;
            btnMore.Click += btnMore_Click;
            // 
            // tagStatus
            // 
            tagStatus.BackColor = Color.White;
            tagStatus.BorderColor = Color.Transparent;
            tagStatus.BorderRadius = 12;
            tagStatus.CustomizableEdges = customizableEdges3;
            tagStatus.DisabledState.BorderColor = Color.DarkGray;
            tagStatus.DisabledState.CustomBorderColor = Color.DarkGray;
            tagStatus.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            tagStatus.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            tagStatus.FillColor = Color.FromArgb(255, 240, 240);
            tagStatus.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tagStatus.ForeColor = Color.FromArgb(190, 0, 2);
            tagStatus.ImageSize = new Size(16, 16);
            tagStatus.Location = new Point(930, 15);
            tagStatus.Name = "tagStatus";
            tagStatus.ShadowDecoration.CustomizableEdges = customizableEdges4;
            tagStatus.Size = new Size(110, 30);
            tagStatus.TabIndex = 29;
            tagStatus.Text = "Pending";
            tagStatus.Click += tagStatus_Click;
            // 
            // tagId
            // 
            tagId.BackColor = Color.White;
            tagId.BorderRadius = 12;
            tagId.CustomizableEdges = customizableEdges5;
            tagId.DefaultAutoSize = true;
            tagId.DisabledState.BorderColor = Color.DarkGray;
            tagId.DisabledState.CustomBorderColor = Color.DarkGray;
            tagId.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            tagId.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            tagId.FillColor = Color.FromArgb(243, 244, 246);
            tagId.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tagId.ForeColor = Color.FromArgb(50, 55, 67);
            tagId.Location = new Point(125, 3);
            tagId.Margin = new Padding(3, 3, 10, 3);
            tagId.Name = "tagId";
            tagId.ShadowDecoration.CustomizableEdges = customizableEdges6;
            tagId.Size = new Size(129, 25);
            tagId.TabIndex = 30;
            tagId.Text = "ID: BUL-2025-001";
            // 
            // tagDate
            // 
            tagDate.BackColor = Color.White;
            tagDate.BorderRadius = 12;
            tagDate.CustomizableEdges = customizableEdges7;
            tagDate.DefaultAutoSize = true;
            tagDate.DisabledState.BorderColor = Color.DarkGray;
            tagDate.DisabledState.CustomBorderColor = Color.DarkGray;
            tagDate.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            tagDate.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            tagDate.FillColor = Color.FromArgb(243, 244, 246);
            tagDate.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tagDate.ForeColor = Color.FromArgb(50, 55, 67);
            tagDate.Image = Properties.Icons.tag_date2;
            tagDate.ImageOffset = new Point(-1, 0);
            tagDate.ImageSize = new Size(16, 15);
            tagDate.Location = new Point(3, 3);
            tagDate.Margin = new Padding(3, 3, 10, 3);
            tagDate.Name = "tagDate";
            tagDate.ShadowDecoration.CustomizableEdges = customizableEdges8;
            tagDate.Size = new Size(109, 25);
            tagDate.TabIndex = 31;
            tagDate.Text = "2024-05-05";
            // 
            // tagAuthor
            // 
            tagAuthor.BackColor = Color.White;
            tagAuthor.BorderRadius = 12;
            tagAuthor.CustomizableEdges = customizableEdges9;
            tagAuthor.DefaultAutoSize = true;
            tagAuthor.DisabledState.BorderColor = Color.DarkGray;
            tagAuthor.DisabledState.CustomBorderColor = Color.DarkGray;
            tagAuthor.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            tagAuthor.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            tagAuthor.FillColor = Color.FromArgb(243, 244, 246);
            tagAuthor.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tagAuthor.ForeColor = Color.FromArgb(50, 55, 67);
            tagAuthor.Image = Properties.Icons.tag_person2;
            tagAuthor.ImageSize = new Size(16, 16);
            tagAuthor.Location = new Point(267, 3);
            tagAuthor.Margin = new Padding(3, 3, 10, 3);
            tagAuthor.Name = "tagAuthor";
            tagAuthor.ShadowDecoration.CustomizableEdges = customizableEdges10;
            tagAuthor.Size = new Size(116, 25);
            tagAuthor.TabIndex = 32;
            tagAuthor.Text = "Admin Office";
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(txtContent);
            materialCard1.Controls.Add(tagStatus);
            materialCard1.Controls.Add(lblTitle);
            materialCard1.Controls.Add(btnMore);
            materialCard1.Controls.Add(flpTags);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(5, 7);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(1100, 180);
            materialCard1.TabIndex = 34;
            // 
            // flpTags
            // 
            flpTags.AutoSize = true;
            flpTags.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTags.Controls.Add(tagDate);
            flpTags.Controls.Add(tagId);
            flpTags.Controls.Add(tagAuthor);
            flpTags.Location = new Point(15, 140);
            flpTags.Name = "flpTags";
            flpTags.Size = new Size(393, 31);
            flpTags.TabIndex = 0;
            // 
            // BulletinCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            Controls.Add(materialCard1);
            Margin = new Padding(20, 0, 0, 0);
            Name = "BulletinCard";
            Size = new Size(1110, 195);
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            flpTags.ResumeLayout(false);
            flpTags.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private RichTextBox txtContent;
        private Guna.UI2.WinForms.Guna2Button btnMore;
        private Guna.UI2.WinForms.Guna2Button tagStatus;
        private Guna.UI2.WinForms.Guna2Button tagId;
        private Guna.UI2.WinForms.Guna2Button tagDate;
        private Guna.UI2.WinForms.Guna2Button tagAuthor;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private FlowLayoutPanel flpTags;
    }
}
