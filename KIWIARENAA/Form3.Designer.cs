using System;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelSidebar;
        private Panel panelSidebarBrand;
        private Label lblBrandTag;
        private FlowLayoutPanel flowNavButtons;
        private Panel panelSidebarFooter;
        private Label lblSidebarUser;

        private Panel panelTopBar;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private TextBox txtQuickSearch;
        private Button btnQuickSearch;
        private Button btnBlackFridayBadge;

        private Panel panelContentHost;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.flowNavButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.panelSidebarFooter = new System.Windows.Forms.Panel();
            this.lblSidebarUser = new System.Windows.Forms.Label();
            this.panelSidebarBrand = new System.Windows.Forms.Panel();
            this.lblBrandTag = new System.Windows.Forms.Label();
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.btnBlackFridayBadge = new System.Windows.Forms.Button();
            this.btnQuickSearch = new System.Windows.Forms.Button();
            this.txtQuickSearch = new System.Windows.Forms.TextBox();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.panelContentHost = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelSidebar.SuspendLayout();
            this.panelSidebarFooter.SuspendLayout();
            this.panelSidebarBrand.SuspendLayout();
            this.panelTopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(43)))));
            this.panelSidebar.Controls.Add(this.flowNavButtons);
            this.panelSidebar.Controls.Add(this.panelSidebarFooter);
            this.panelSidebar.Controls.Add(this.panelSidebarBrand);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(280, 917);
            this.panelSidebar.TabIndex = 2;
            // 
            // flowNavButtons
            // 
            this.flowNavButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(43)))));
            this.flowNavButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNavButtons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNavButtons.Location = new System.Drawing.Point(0, 92);
            this.flowNavButtons.Name = "flowNavButtons";
            this.flowNavButtons.Padding = new System.Windows.Forms.Padding(11, 15, 11, 11);
            this.flowNavButtons.Size = new System.Drawing.Size(280, 765);
            this.flowNavButtons.TabIndex = 0;
            this.flowNavButtons.WrapContents = false;
            // 
            // panelSidebarFooter
            // 
            this.panelSidebarFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(27)))), ((int)(((byte)(60)))));
            this.panelSidebarFooter.Controls.Add(this.lblSidebarUser);
            this.panelSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSidebarFooter.Location = new System.Drawing.Point(0, 857);
            this.panelSidebarFooter.Name = "panelSidebarFooter";
            this.panelSidebarFooter.Size = new System.Drawing.Size(280, 60);
            this.panelSidebarFooter.TabIndex = 1;
            // 
            // lblSidebarUser
            // 
            this.lblSidebarUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSidebarUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSidebarUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSidebarUser.Location = new System.Drawing.Point(0, 0);
            this.lblSidebarUser.Name = "lblSidebarUser";
            this.lblSidebarUser.Padding = new System.Windows.Forms.Padding(16, 0, 11, 0);
            this.lblSidebarUser.Size = new System.Drawing.Size(280, 60);
            this.lblSidebarUser.TabIndex = 0;
            this.lblSidebarUser.Text = "Fan Member • NZ Ticketing";
            this.lblSidebarUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelSidebarBrand
            // 
            this.panelSidebarBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(14)))), ((int)(((byte)(32)))));
            this.panelSidebarBrand.Controls.Add(this.pictureBox1);
            this.panelSidebarBrand.Controls.Add(this.lblBrandTag);
            this.panelSidebarBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSidebarBrand.Location = new System.Drawing.Point(0, 0);
            this.panelSidebarBrand.Name = "panelSidebarBrand";
            this.panelSidebarBrand.Size = new System.Drawing.Size(280, 92);
            this.panelSidebarBrand.TabIndex = 2;
            // 
            // lblBrandTag
            // 
            this.lblBrandTag.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBrandTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(84)))), ((int)(((byte)(35)))));
            this.lblBrandTag.Location = new System.Drawing.Point(22, 68);
            this.lblBrandTag.Name = "lblBrandTag";
            this.lblBrandTag.Size = new System.Drawing.Size(240, 23);
            this.lblBrandTag.TabIndex = 0;
            this.lblBrandTag.Text = "AOTEAROA LIVE SPORTS HUB";
            // 
            // panelTopBar
            // 
            this.panelTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(66)))));
            this.panelTopBar.Controls.Add(this.btnBlackFridayBadge);
            this.panelTopBar.Controls.Add(this.btnQuickSearch);
            this.panelTopBar.Controls.Add(this.txtQuickSearch);
            this.panelTopBar.Controls.Add(this.lblPageSubtitle);
            this.panelTopBar.Controls.Add(this.lblPageTitle);
            this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopBar.Location = new System.Drawing.Point(280, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Size = new System.Drawing.Size(1446, 81);
            this.panelTopBar.TabIndex = 1;
            // 
            // btnBlackFridayBadge
            // 
            this.btnBlackFridayBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBlackFridayBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnBlackFridayBadge.FlatAppearance.BorderSize = 0;
            this.btnBlackFridayBadge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBlackFridayBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBlackFridayBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(43)))));
            this.btnBlackFridayBadge.Location = new System.Drawing.Point(2449, 23);
            this.btnBlackFridayBadge.Name = "btnBlackFridayBadge";
            this.btnBlackFridayBadge.Size = new System.Drawing.Size(189, 32);
            this.btnBlackFridayBadge.TabIndex = 0;
            this.btnBlackFridayBadge.Text = "🔥 Black Friday 25% OFF";
            this.btnBlackFridayBadge.UseVisualStyleBackColor = false;
            // 
            // btnQuickSearch
            // 
            this.btnQuickSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(84)))), ((int)(((byte)(35)))));
            this.btnQuickSearch.FlatAppearance.BorderSize = 0;
            this.btnQuickSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickSearch.ForeColor = System.Drawing.Color.White;
            this.btnQuickSearch.Location = new System.Drawing.Point(2340, 23);
            this.btnQuickSearch.Name = "btnQuickSearch";
            this.btnQuickSearch.Size = new System.Drawing.Size(98, 32);
            this.btnQuickSearch.TabIndex = 1;
            this.btnQuickSearch.Text = "Search";
            this.btnQuickSearch.UseVisualStyleBackColor = false;
            // 
            // txtQuickSearch
            // 
            this.txtQuickSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuickSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(44)))), ((int)(((byte)(92)))));
            this.txtQuickSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQuickSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQuickSearch.ForeColor = System.Drawing.Color.White;
            this.txtQuickSearch.Location = new System.Drawing.Point(2063, 23);
            this.txtQuickSearch.Name = "txtQuickSearch";
            this.txtQuickSearch.Size = new System.Drawing.Size(268, 30);
            this.txtQuickSearch.TabIndex = 2;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(26, 45);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(432, 20);
            this.lblPageSubtitle.TabIndex = 3;
            this.lblPageSubtitle.Text = "Featured matches, NZ sports highlights, news & Black Friday deals";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(25, 13);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(86, 35);
            this.lblPageTitle.TabIndex = 4;
            this.lblPageTitle.Text = "Home";
            // 
            // panelContentHost
            // 
            this.panelContentHost.AutoScroll = true;
            this.panelContentHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelContentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContentHost.Location = new System.Drawing.Point(280, 81);
            this.panelContentHost.Name = "panelContentHost";
            this.panelContentHost.Size = new System.Drawing.Size(1446, 836);
            this.panelContentHost.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::KIWIARENAA.Properties.Resources.lo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(280, 65);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1726, 917);
            this.Controls.Add(this.panelContentHost);
            this.Controls.Add(this.panelTopBar);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1277, 744);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KIWIARENA — New Zealand Sports Ticketing & Hub";
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebarFooter.ResumeLayout(false);
            this.panelSidebarBrand.ResumeLayout(false);
            this.panelTopBar.ResumeLayout(false);
            this.panelTopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private PictureBox pictureBox1;
    }
}